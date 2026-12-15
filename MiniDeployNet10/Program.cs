using System.IO;
using Microsoft.Extensions.Configuration;
using System.Diagnostics;

namespace MiniDeployNet10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IConfiguration config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();
            string? source = config["Source"];
            string? destination = config["Destination"];

            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(destination))
            {
                Console.WriteLine("Réglage manquant dans appsettings.json");
                return;
            }

            Console.WriteLine(source);
            Console.WriteLine(destination);

            if (!Directory.Exists(source))
            {
                Console.WriteLine("Dossier introuvable");
                return;
            }

            if (!Directory.Exists(destination))
            {
                Directory.CreateDirectory(destination);
                Console.WriteLine("destination créé");
            }

            int compteur = 0;
            foreach (string fichier in Directory.GetFiles(source))
            {
                string nom = Path.GetFileName(fichier);
                string arrivee = Path.Combine(destination, nom);
                File.Copy(fichier, arrivee, true);
                Console.WriteLine(nom);
                compteur++;
            }
            Console.WriteLine(compteur + " fichiers copiés");
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = destination;
            info.UseShellExecute = true;
            Process.Start(info);
        }
    }
}

