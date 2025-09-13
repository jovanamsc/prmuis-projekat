using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization.Formatters.Binary;
using TeleBiblioteka;

namespace TeleServer
{
    internal class Server
    {
        static void Main(string[] args)
        {
            Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPEndPoint serverEP = new IPEndPoint(IPAddress.Any, 50001);
            serverSocket.Bind(serverEP);
            serverSocket.Blocking = false;
            int maxKlijenata = 5;
            serverSocket.Listen(maxKlijenata);

            Console.WriteLine($"Server osluškuje na {serverEP}");

            List<Socket> klijenti = new List<Socket>();
            Dictionary<int, Rezultat> rezultati = new Dictionary<int, Rezultat>();
            byte[] buffer = new byte[4096];
            bool serverRadi = true;

            Console.WriteLine("Server pokrenut! Pritisnite Escape za kraj.");

            // Slanje parametara eksperimenta klijentu

            Console.WriteLine("Unesite broj stimulusa:");
            int brojStimula = int.Parse(Console.ReadLine());

            Console.WriteLine("Unesite trajanje (u sekundama) za prikaz simbola:");
            int trajanje = int.Parse(Console.ReadLine());

            Console.WriteLine("Unesite poziciju simbola (levo/sredina/desno):");
            string pozicija = Console.ReadLine();

            ParametriEksperimenta param = new ParametriEksperimenta
            {
                BrojStimula = brojStimula,
                TrajanjeSekundi = trajanje,
                PozicijaSimbola = pozicija
            };
            

            while (serverRadi)
            {
                List<Socket> checkRead = new List<Socket>();
                List<Socket> checkError = new List<Socket>();

                if (klijenti.Count < maxKlijenata)
                    checkRead.Add(serverSocket);

                checkError.Add(serverSocket);

                foreach (Socket s in klijenti)
                {
                    checkRead.Add(s);
                    checkError.Add(s);
                }

                Socket.Select(checkRead, null, checkError, 1000);

                foreach (Socket s in checkRead)
                {
                    if (s == serverSocket)
                    {
                        Socket client = serverSocket.Accept();
                        client.Blocking = false;
                        klijenti.Add(client);
                        Console.WriteLine($"Klijent povezan: {client.RemoteEndPoint}");
                    }
                    else
                    {
                        try
                        {
                            int brBajta = s.Receive(buffer);
                            if (brBajta == 0)
                            {
                                Console.WriteLine("Klijent je prekinuo komunikaciju");
                                s.Close();
                                klijenti.Remove(s);
                                continue;
                            }

                            using (MemoryStream msBuffer = new MemoryStream(buffer, 0, brBajta))
                            {
                                BinaryFormatter bf = new BinaryFormatter();
                                Poruka poruka = bf.Deserialize(msBuffer) as Poruka;
                                if (poruka == null) continue;

                                switch (poruka.Tip)
                                {
                                    case "PRIJAVA":
                                        if (poruka.Sadrzaj is Ispitanik isp)
                                        {
                                            if (!rezultati.ContainsKey(isp.ID))
                                                rezultati[isp.ID] = new Rezultat { Ucesnik = isp };

                                            Console.WriteLine($"Prijavljen ispitanik: {isp.ID} {isp.Ime} {isp.Prezime}");

                                            SendMessage(s, new Poruka { Tip = "PARAMETRI", Sadrzaj = param });

                                        }
                                        break;


                                    case "STIMULUS":
                                        if (poruka.Sadrzaj is Stimulus stim)
                                            Console.WriteLine($"Simbol prikazan: {stim.Simbol} u {stim.VremePrikaza}");
                                        break;

                                    case "REAKCIJA":
                                        if (poruka.Sadrzaj is Reakcija reak)
                                        {
                                            if (rezultati.ContainsKey(reak.IspitanikID))
                                            {
                                                rezultati[reak.IspitanikID].Reakcije.Add(reak);
                                                Console.WriteLine($"Reakcija od {rezultati[reak.IspitanikID].Ucesnik.Ime}: {reak.Simbol}, Tacno: {reak.Tacno}, ms: {(reak.VremePritiska - reak.VremePrikaza).TotalMilliseconds:F2}");
                                            }
                                        }
                                        break;

                                    case "KRAJ":
                                        if (poruka.Sadrzaj is Ispitanik k)
                                            Console.WriteLine($"Eksperiment završen za ispitanika: {k.Ime}");
                                        break;
                                }
                            }
                        }
                        catch
                        {
                            s.Close();
                            klijenti.Remove(s);
                        }
                    }
                }

                if (Console.KeyAvailable && Console.ReadKey(true).Key == ConsoleKey.Escape)
                    serverRadi = false;
            }

            Console.WriteLine("\n=== IZVEŠTAJ ===");
            foreach (var r in rezultati.Values)
            {
                if (!r.Reakcije.Any()) continue;

                double prosek = r.Reakcije.Average(rk => (rk.VremePritiska - rk.VremePrikaza).TotalMilliseconds);
                double min = r.Reakcije.Min(rk => (rk.VremePritiska - rk.VremePrikaza).TotalMilliseconds);
                double tacnost = r.Reakcije.Count(rk => rk.Tacno) * 100.0 / r.Reakcije.Count;
                int laznoPoz = r.Reakcije.Count(rk => rk.Simbol == 'X' && rk.Tacno == false);
                int laznoNeg = r.Reakcije.Count(rk => rk.Simbol == 'O' && rk.Tacno == false);

                Console.WriteLine($"ID: {r.Ucesnik.ID}, Ime: {r.Ucesnik.Ime}, Prosek: {prosek:F2} ms, Min: {min:F2} ms, Tacnost: {tacnost:F2}%, Lažno poz: {laznoPoz}, Lažno neg: {laznoNeg}");
            }

            foreach (Socket s in klijenti)
            {
                try
                {
                    s.Send(System.Text.Encoding.UTF8.GetBytes("Server zavrsava"));
                    s.Close();
                }
                catch { }
            }

            serverSocket.Close();
            Console.WriteLine("Server zatvoren.");
        }

        static void SendMessage(Socket s, Poruka p)
        {
            using MemoryStream ms = new MemoryStream();
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(ms, p);

            byte[] data = ms.ToArray();
            while (true)
            {
                if (s.Poll(1000, SelectMode.SelectWrite))
                {
                    s.Send(data);
                    break;
                }
            }

        }
    }
}
