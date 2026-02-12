using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ispit
{
    public static class Admin
    {
        public static void SaveEmployee(string zapis)
        {
            using(StreamWriter sw = new StreamWriter("zaposlenik.txt"))
            {
                sw.WriteLine(zapis);
                sw.Close();
            }
        }
        public static List<string>SearchByNameOrSurename(string kriterij)
        {
            List<string> lstZaposlenici = new List<string>();
            if (File.Exists(kriterij))
            {
                StreamReader sr = new StreamReader(kriterij);
                string linija;
                while ((linija = sr.ReadLine()) != null)
                {
                    {
                        string[] dijelovi = linija.Split(new char[] { ' ' });
                        if (string.Equals(dijelovi[0], kriterij) == true || string.Equals(dijelovi[1], kriterij) == true)
                        {
                            zaposlenik.Add(linija);
                        }
                        sr.Close();
                    }
                    return zaposlenik;
                }
            }
            public static List<string> GetAllAsStrings()
            {
               List<string> lstZaposlenici = new List<string>();
                if (File.Exists(kriterij))
                {
                     StreamReader sr = new List<string>();
                     string linija;
                     while ((linija = sr.ReadLine()) != null)
                     {
                           zaposlenici.Add(linija);

                     }
                       sr.Close();
                }
              return zaposlenik;
            }
    }
}
