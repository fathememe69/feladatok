namespace Collections_gyakorlas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Gyumolcs alma = new Gyumolcs("alma", 0.4, "piros", 120);
            Gyumolcs korte = new Gyumolcs("korte", 0.3, "zöld", 120);
            Gyumolcs narancs = new Gyumolcs("narancs", 1.4, "narancssárga", 89);
            Gyumolcs banan = new Gyumolcs("banan", 0.8, "zöld", 45);
            Gyumolcs szilva = new Gyumolcs("szilva", 0.2, "piros", 100);

            List<Gyumolcs> gyumolcsok = new List<Gyumolcs>() { alma, korte, narancs, banan, szilva};

            #region Elso feladat - legnagyobb/legkisebb
            /*
                Írd ki minden gyümölcs nevét a gyumolcsok listából
                Keresd meg a legnehezebb gyümölcsöt és írd ki a nevét és súlyát
             */
            Console.WriteLine("\nElső feladat");

            foreach(Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Nev);
            }

            Gyumolcs legnehezebbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if(gy.Suly > legnehezebbGyumolcs.Suly)
                {
                    legnehezebbGyumolcs = gy;
                }
            }

            Console.WriteLine($"Legnehezebb gyümölcs: {legnehezebbGyumolcs.Nev}, {legnehezebbGyumolcs.Suly}");



            /*
                Írd ki minden gyümölcs súlyát a gyumolcsok listából
                Keresd meg a legkonnyebb gyumolcsot és írd ki a nevét és súlyát
             */

            Console.WriteLine("\n");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Suly);
            }

            Gyumolcs legkonnyebbGyumolcs = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < legkonnyebbGyumolcs.Suly)
                {
                    legkonnyebbGyumolcs = gy;
                }
            }

            Console.WriteLine("\n");

            Console.WriteLine($"Legkönnyebb gyümölcs: {legkonnyebbGyumolcs.Nev}, {legkonnyebbGyumolcs.Suly}");


            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából 
                Keresd meg a legolcsóbb gyumolcsot és írd ki a nevét és az árát
             */

            Console.WriteLine("\n");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Nev, gyumolcs.Ar);
            }

            Gyumolcs legolcsobb = gyumolcsok[0];

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Ar < legolcsobb.Suly)
                {
                    legolcsobb = gy;
                }
            }

            Console.WriteLine("\n");

            Console.WriteLine($"legolcsobb gyümölcs: {legolcsobb.Nev}, {legolcsobb.Ar}");


            /*
                Írd ki minden gyümölcs nevét és árát a gyumolcsok listából
                Keresd meg a legdrágább gyumolcsot és írd ki a nevét és az árát
                Ha több gyümölcs is van, ami legdrágább, akkor írd ki mindegyik nevét + árát
             */

            Console.WriteLine("\n");

            foreach (Gyumolcs gyumolcs in gyumolcsok)
            {
                Console.WriteLine(gyumolcs.Nev, gyumolcs.Ar);
            }




            /*
                Írd ki minden gyümölcs nevét és súlyát a gyumolcsok listából
                Keresd meg a KÉT legkönyebb gyümölcsöt és írd ki a nveüket és súlyukat
             */


            #endregion

            #region Masodik feladat - átlag számítás

            /*
             * Írd ki a gyümölcsök átlag súlyát
             */

            int gyumolcsokSzama = gyumolcsok.Count;
            double osszSuly = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszSuly += gy.Suly;
            }
            double atlagSuly = osszSuly / gyumolcsokSzama;
            Console.WriteLine($"A gyumolcsok átlag súlya: {Math.Round(atlagSuly, 2)}");




            /*
             * Írd ki a gyümölcsök átlag árát
             */

            Console.WriteLine("\n");

            
            int osszAr = 0;
            foreach (Gyumolcs gy in gyumolcsok)
            {
                osszAr += gy.Ar;
            }
            int atlagAr = osszAr / gyumolcsokSzama;
            Console.WriteLine($"A gyumolcsok átlag ára: {atlagAr} Ft");

            /*
             * Írd ki a piros gyümölcsök átlag árát
             */

            Console.WriteLine("\n");

            
            int osszPirosAr = 0;
            foreach (Gyumolcs pirosgyumi in gyumolcsok)
            {
                if (pirosgyumi.Szin == "piros")
                {
                    osszPirosAr += pirosgyumi.Ar;
                    
                }
               
            }
            
            




            /*
             * Írd ki azon gyümölcsök átlag súlyát, amik 1.0 súly alatt vannak
             */

            Console.WriteLine("\n");

            foreach (Gyumolcs gy in gyumolcsok)
            {
                if (gy.Suly < 1.0)
                {
                    osszSuly += gy.Suly;
                }
                
            }
            
            Console.WriteLine($"A gyumolcsok átlag súlya: {Math.Round(atlagSuly, 2)}");

            #endregion

            #region Harmadik feladat - beépített metódusok

            /*
             * Hozz létre egy új gyümölcsöt
             * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
             * Helyezd be a listában az utolsó előtti helyre
             * Írd ki, mi van a 4-es indexű helyen a listában
             */

            Console.WriteLine("\n");

            Gyumolcs kiwi = new Gyumolcs("kiwi", 0.3, "zöld", 56);
            bool kiwiBenneVane = gyumolcsok.Contains(kiwi);
            Console.WriteLine($"Benne van-e a kiwi: {kiwiBenneVane}");


            gyumolcsok.Insert(gyumolcsok.Count - 2, kiwi);
            Console.WriteLine($"Negyedik index gyümölcs neve: {gyumolcsok[4].Nev}");

            /*
             * Hozz létre egy új gyümölcsöt
             * Nézd meg, hogy benne van-e a gyümölcs listában - még nem szabad benne lennie
             * Helyezd be a listában az utolsó helyre
             * Írd ki, mi van a 0 indexű helyen a listában
             */

            Console.WriteLine("\n");

            Gyumolcs eper2 = new Gyumolcs("eper2", 0.4, "piros", 67);
            bool eperBenneVane2 = gyumolcsok.Contains(eper2);
            Console.WriteLine($"Benne van-e a eper2: {eperBenneVane2}");

            gyumolcsok.Insert(gyumolcsok.Count - 1, eper2);
            Console.WriteLine($"Nulladik index gyümölcs neve: {gyumolcsok[0].Nev}");

            /*
             * Hozz létre 2 új gyümölcsöt, hozz létre egy új listát és helyezd bele a 2  gyümölcsöt.
             * Nézd meg mindkét listában, hogy benne van-e az 'alma' - az újban benne kell lennie, a régiben nem
             * Helyezd az új listát a régi végére
             * Írd ki, mi van a az utolsó és utolsó előtti indexű helyen a régi listában
             * 
             * Helyezd az új listát a régi listába megint, de most úgy, hogy a 2-es indexről kezdődve illeszd be
             */

            Gyumolcs alma2 = new Gyumolcs("alma2", 0.1, "piros", 67);
            Gyumolcs banan2 = new Gyumolcs("banan2", 0.6, "zöld", 23);

            List<Gyumolcs> gyumolcsok2 = new List<Gyumolcs>() { alma2, banan2};

            Console.WriteLine(gyumolcsok.Contains(alma));
            Console.WriteLine(gyumolcsok2.Contains(alma));

            

            


            #endregion

            #region Negyedik feladat - dictionary kiírás

            Dictionary<string, Gyumolcs> kedvencGyumolcs = new Dictionary<string, Gyumolcs>()
            {
                ["béla"] = alma,
                ["jános"] = korte,
                ["géza"] = narancs,
                ["ildi"] = alma
            };

            /*
                Írd ki a kedvenc gyümölcs szótárban lévő összes ember nevét és a kedvenc gyümölcsük nevét
                Írd ki, hogy 'jános'-nak mi a kedvenc gyümölcse (a nevét)
                Változtasd meg 'jános' kedvenc gyümölcsét szilva-ra
             */

            Console.WriteLine("\n");

            foreach (KeyValuePair<string, Gyumolcs> kvp in kedvencGyumolcs)
            {
                string nev = kvp.Key;
                Gyumolcs kedvencGYumolcs = kvp.Value;

                Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev}");
            }

            Gyumolcs janosGyumolcse = kedvencGyumolcs["jános"];
            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse.Nev}");

            kedvencGyumolcs["jános"] = szilva;
            Gyumolcs janosGyumolcse2 = kedvencGyumolcs["jános"];
            Console.WriteLine($"János kedvenc gyümölcse: {janosGyumolcse2.Nev}");

            /*
                Írd ki azoknak az embereknek a nevét, kedvenc gyümölcsének nevét és súlyát, akiknek a kedvenc gyümölcse 0.5 súly fölött van
                Írd ki, hogy mi 'géza a kedvenc gyümölcse (neve és súlya)
                Vedd fel 'ödön'-t a dictionary-be és legyen a kedvencs gyümölcse az alma
             */

            Console.WriteLine("\n");

            foreach (KeyValuePair<string, Gyumolcs> kvp in kedvencGyumolcs)
            {
                string nev = kvp.Key;
                Gyumolcs kedvencGYumolcs = kvp.Value;

                if (kedvencGYumolcs.Suly > 0.5)
                {
                    Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev}, sulya {kedvencGYumolcs.Suly}");
                }
            }

            Gyumolcs gezaGyumolcse = kedvencGyumolcs["géza"];
            Console.WriteLine($"Géza kedvenc gyümölcse: {gezaGyumolcse.Nev}, súlya: {gezaGyumolcse.Suly}");

            kedvencGyumolcs.Add("ödön", alma);

            /*
* Írd ki azon emberek nevét , kedvenc gyümölcsének nevét, színét és árát
* akik kedvenc gyümölcse 'piros' ÉS az ára 90 fölött van
* 
* 
*/
            Console.WriteLine("\n"); 

            foreach (KeyValuePair<string, Gyumolcs> kvp in kedvencGyumolcs)
            {
                string nev = kvp.Key;
                Gyumolcs kedvencGYumolcs = kvp.Value;

               if (kedvencGYumolcs.Szin == "piros" && kedvencGYumolcs.Ar > 90)
                {
                    Console.WriteLine($"{nev} kedvenc gyumolcse {kedvencGYumolcs.Nev}, szine {kedvencGYumolcs.Szin}, ara {kedvencGYumolcs.Ar}");
                }
                   
            
            }

            /* !!!!! Az egészet egy for/foreach ciklussal oldd meg:
            * 
            * Azok az emberek, akiknek a kedvenc gyümölcse 'piros':
            *  - írd ki az ember nevét és a gyümölcs nevét és színét és súlyát
            * Azok az emberek, akinek a kedvenc gyümölcse 'zöld'
            *  - ha a gyümölcs súlya 0.5 alatt van: 
            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és súlyát
            *  - ha a gyümölcs súlya 0.5 felett van: 
            *      -  írd ki az ember nevét és a gyümölcs nevét és színét és árát
            */

            #endregion

            #region Otodik feladat - dictionary számolás

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos súlya
             */

            /*
             * Írd ki, hogy a dictionary-ben lévő gyümölcsök-nek mi az átlagos ára
             */

            /*
                Írd ki a 'zöld' gyümölcsök átlagos árát és súlyát
             */

            /*
                Írd ki, hogy a dictionary-ben lévő gyümölcsök közül melyik a 2 legnehezebb
             */


            #endregion

            #region Hatodik feladat - dictionary beépitett metódus
            #endregion

            #region Hetedik feladat - dictionary listával
            #endregion
        }
    }
}
