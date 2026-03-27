namespace _03._27_erettsegi
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Kiadasok> kiadasok = new List<Kiadasok>();
            StreamReader sr = new StreamReader("kiadas.txt");
            while (!sr.EndOfStream)
            {
                string[]sor=sr.ReadLine().Split(";");
                kiadasok.Add(new Kiadasok(Convert.ToInt32(sor[0]), Convert.ToInt32(sor[1]), sor[2], sor[3], Convert.ToInt32(sor[4])));

            }
            sr.Close();
            //foreach (var item in kiadasok)
            //{
            //    Console.WriteLine(item);
            //}

            // 2.FELADAT


            Console.Write("2. feladat: \n Szerző:");
            string nev = Console.ReadLine();


            int db=kiadasok.Count(x => x.Leiras.Contains(nev));
            if (db!=0)
            {
                Console.WriteLine($"{db} könyvkiadás");
            }
            else
            {
                Console.WriteLine("Nem adtak ki");
            }


            //3.FELADAT

            Console.WriteLine($"3. feladat: \nLegnagyobb példányszám: {kiadasok.MaxBy(x=> x.PeldanySzam).PeldanySzam} előfordult {kiadasok.Count(x=> x== kiadasok.MaxBy(x => x.PeldanySzam))} alkalommal");

            //4.FELADAT

            var kulfoldi = kiadasok.Where(x => x.Eredete.ToString()!="ma" && x.PeldanySzam>40000).First();
            Console.WriteLine($"{kulfoldi.KiadasEv}/{kulfoldi.KiadasNegyedEv}. {kulfoldi.Leiras}");

            //5.FELADAT

            Console.WriteLine("5. feladat: \nÉv\tMagyar kiadás\tMagyar pédányszám\tKülföldi kiadás\tKülföldi példányszám");

        }
    }
}
