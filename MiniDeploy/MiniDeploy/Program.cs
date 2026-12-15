using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.IO;
using System.Diagnostics;


namespace MiniDeploy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string source = ConfigurationManager.AppSettings["Source"];
            string destination = ConfigurationManager.AppSettings["Destination"];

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
            Process.Start(destination);
        }
    }
}
