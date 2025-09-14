using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using TeleBiblioteka;

internal class Client
{
    static void Main()
    {
        Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        IPEndPoint serverEP = new IPEndPoint(IPAddress.Loopback, 50001);

        try
        {
            clientSocket.Connect(serverEP);
            Console.WriteLine("Klijent povezan sa serverom!");
        }
        catch (SocketException ex)
        {
            Console.WriteLine($"Greška pri povezivanju sa serverom: {ex.SocketErrorCode}");
            return;
        }

        // Unos ispitanika
        Ispitanik isp = new Ispitanik();
        Console.WriteLine("ID:");
        isp.ID = int.Parse(Console.ReadLine());
        Console.WriteLine("Ime:");
        isp.Ime = Console.ReadLine();
        Console.WriteLine("Prezime:");
        isp.Prezime = Console.ReadLine();
        Console.WriteLine("Starost:");
        isp.Starost = int.Parse(Console.ReadLine());

        // Prijava
        SendMessage(clientSocket, new Poruka { Tip = "PRIJAVA", Sadrzaj = isp });
        
        // Default vrijednosti 
        int brojStimula = 5;       
        int trajanjeSekundi = 1;  
        string pozicijaSimbola = "sredina";   

        // Primanje parametara eksperimenta od servera
        byte[] buffer = new byte[1024];
        int brBajta = 0;

        while (true)
        {
            if (clientSocket.Poll(1000, SelectMode.SelectRead))
            {
                brBajta = clientSocket.Receive(buffer);
                break;
            }
        }


        using (MemoryStream msParam = new MemoryStream(buffer, 0, brBajta))
        {
            BinaryFormatter bf = new BinaryFormatter();
            Poruka poruka = bf.Deserialize(msParam) as Poruka;

            if (poruka != null && poruka.Tip == "PARAMETRI" && poruka.Sadrzaj is ParametriEksperimenta param)
            {
                brojStimula = param.BrojStimula;
                trajanjeSekundi = param.TrajanjeSekundi;
                pozicijaSimbola = param.PozicijaSimbola;

                Console.WriteLine($"Eksperiment: Trajanje {trajanjeSekundi}s, Stimuli {brojStimula}, Pozicija {pozicijaSimbola}");
            }
        }

        Console.WriteLine("Početak eksperimenta... pritisnite Enter kada ste spremni.");
        Console.ReadLine();

        Random rand = new Random();
        for (int i = 0; i < brojStimula; i++) // koristi parametar od servera
        {
            char simbol = rand.Next(0, 2) == 0 ? 'X' : 'O';
            Stimulus stim = new Stimulus { Simbol = simbol, VremePrikaza = DateTime.Now };

            Console.Clear();
            Console.WriteLine($"Simbol: {simbol}");

            bool tacno = false;
            DateTime start = DateTime.Now;
            DateTime end = start.AddSeconds(trajanjeSekundi); // koristi trajanje od servera

            bool tasterPritisnut = false;

            while (DateTime.Now < end)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true);
                    tasterPritisnut = true;

                    if (simbol == 'O' && key.Key == ConsoleKey.Spacebar)
                        tacno = true;
                    if (simbol == 'X')
                        tacno = false; // X treba da ignorise, bilo koji taster = netacno
                    break;
                }
            }

            if (!tasterPritisnut && simbol == 'X')
                tacno = true; // nijedan taster za X = tacno

            DateTime vremePritiska;
            if (tasterPritisnut)
                vremePritiska = DateTime.Now;
            else
                vremePritiska = stim.VremePrikaza; // ako nije bilo pritiska, vrijeme pritiska = vrijeme prikaza

            Reakcija reakcija = new Reakcija
            {
                Simbol = simbol,
                VremePritiska = vremePritiska,  
                VremePrikaza = stim.VremePrikaza,
                Tacno = tacno,
                IspitanikID = isp.ID
            };


            // Slanje stimulusa i reakcije serveru
            SendMessage(clientSocket, new Poruka { Tip = "STIMULUS", Sadrzaj = stim });
            SendMessage(clientSocket, new Poruka { Tip = "REAKCIJA", Sadrzaj = reakcija });

            Thread.Sleep(500); 
        }

        // Kraj eksperimenta
        SendMessage(clientSocket, new Poruka { Tip = "KRAJ", Sadrzaj = isp });

        Console.WriteLine("Eksperiment završen. Pritisnite Enter za izlaz.");
        Console.ReadLine();
        clientSocket.Close();
    }

    static void SendMessage(Socket s, Poruka p)
    {
        using MemoryStream ms = new MemoryStream();
        BinaryFormatter bf = new BinaryFormatter();
        bf.Serialize(ms, p);
        s.Send(ms.ToArray());
    }
}
