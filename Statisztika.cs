using System;
using System.Collections.Generic;
using System.Text;

namespace MovieDesktop
{
    internal class Statisztika
    {
        private static List<Movie> movies = new List<Movie>();
        public static void Run()
        {
            try
            {
                movies = Database.GetMovies();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hiba történt: {ex.Message}");
                Environment.Exit(1);
            }

            //fv-nyek meghívása
            AtlagosErtekeles();
            LegmagasabbErtekeles();
            FilmekSzama2000Utan();
            KeresesMufajAlapjan();

            Console.WriteLine(movies.Count);
        }

        private static void AtlagosErtekeles()
        {
            double atlag = movies.Average(m => m.Rating);

            Console.WriteLine($"A filmek átlagos értékelése: {atlag:F2}");
        }

        private static void LegmagasabbErtekeles()
        {
            Movie film = movies.OrderByDescending(m => m.Rating).First();

            Console.WriteLine("A legmagasabb értékelés film:");
            Console.WriteLine($"Cím: {film.Title}");
            Console.WriteLine($"Megjelenés éve: {film.Year}");
            Console.WriteLine($"Értékelés: {film.Rating}");
        }

        private static void FilmekSzama2000Utan()
        {
            int db = movies.Count(m => m.Year == 2000);

            Console.WriteLine($"2000 után megjelent filmek száma: {db}");
        }
        private static void KeresesMufajAlapjan()
        {
            Console.Write("Add meg a keresett műfajt: ");
            string mufaj = Console.ReadLine();

            var talalatok = movies.Where(m => m.Genre == mufaj).OrderByDescending(m => m.Year).ToList();

            if (talalatok.Count == 0)
            {
                Console.WriteLine("Nincs ilyen műfajú film");
            } else
            {
                foreach (var film in talalatok)
                {
                    Console.WriteLine($"{film.Title} - {film.Year} - {film.Rating}");
                }
            }
        }
    }
}
