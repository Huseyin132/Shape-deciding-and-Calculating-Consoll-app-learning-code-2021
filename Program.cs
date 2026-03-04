using System;
using System.Dynamic;

namespace metotlar_kemal_HOCA_2ders
{
    class Program
    {
        static void Main(string[] args)
        {
            #region METOTLAR VE ÇAĞIRMALARI
            
            Console.WriteLine("hangi şeklin alanını gireceksiniz");
            string secim = Console.ReadLine();
        
            if (secim == "üçgen")
            {
                decimal taban, yukselik, sonuc;
                Console.WriteLine("taban alanını girin (cm cinsinden)");
                taban = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("yüksekliği girin  (cm cinsinden)");
                yukselik = Convert.ToDecimal(Console.ReadLine());

                sonuc = ucgeninAlani(taban, yukselik);
                Console.WriteLine("üçgenin alanı :" + sonuc + "cm kare");
             // Console.WriteLine(ucgeninAlani(taban, yukselik));
            }
             else if (secim == "kare"|| secim=="dikdörtgen"||secim =="dörtgen")
            {
                decimal taban, yukseklik, sonuc;
                Console.WriteLine("tabanı girin");
                taban = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("yukseklik girin");
                yukseklik = Convert.ToDecimal(Console.ReadLine());

                sonuc = dortgenAlani(taban,yukseklik);
                Console.WriteLine("dörtgenin alanı(kare de olabilir)  " + sonuc);
//              Console.WriteLine(dortgenAlani(taban, yukseklik));

            }
            else if (secim == "eşkenardörtgen")
            {
                decimal yatayY, dikeyY, sonuc;
                Console.WriteLine("yatay köşegeni çizin");
                yatayY =Convert.ToDecimal( Console.ReadLine());
                Console.WriteLine("dikey köşegeni çizin");
                dikeyY = Convert.ToDecimal(Console.ReadLine());
                sonuc = eskenarDortgen(yatayY, dikeyY);
                Console.WriteLine("sonuc ="+sonuc);
            //  Console.WriteLine(eskenarDortgen(yatayY, dikeyY));
            }
            else if (secim == "yamuk")
            {
                decimal ustTaban, altTaban, yukseklik, sonuc;
                Console.WriteLine("üsttabanı girin");
                ustTaban = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("alttabanı girin");
                altTaban = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("yükseklik girin");
                yukseklik = Convert.ToDecimal(Console.ReadLine());
                sonuc = yamuk(ustTaban, altTaban, yukseklik);
                Console.WriteLine("sonuc =" + sonuc ) ;
       //       Console.WriteLine(yamuk(ustTaban, altTaban, yukseklik));
            }
            else if (secim == "büyük sayıyı bulma") 
            {
                decimal sayi1, sayi2;
                string sonuc;
                Console.WriteLine("sayı 1 i girin");
                sayi1 = Convert.ToDecimal(Console.ReadLine());
                Console.WriteLine("sayı 2 i girin");
                sayi2 = Convert.ToDecimal(Console.ReadLine());

                sonuc =  BuyukSayiBulma(sayi1, sayi2);
                Console.WriteLine(sonuc);
             // Console.WriteLine(BuyukSayiBulma(sayi1, sayi2));
            }
            else
            {
                Console.WriteLine("yanlış yada eksik giriş -(hepsini küçük harf girin)-");
            }

            #endregion
            #region mod ( % )
            /*
            // mod = % (kalan)
            Console.WriteLine("sayıyı giriniz");
            int sayi = Convert.ToInt32(Console.ReadLine());
            int sonuc;
            sonuc = sayi % 2;   //mod alma
            if (sonuc ==0)
            {
                Console.WriteLine("sayı çifttir");
            }
            else
            {
                Console.WriteLine("sayı tektir");
            }
            */
            #endregion

        }
        static decimal  ucgeninAlani(decimal tabanA,decimal yukseklik )
        {
            decimal sonuc = (tabanA*yukseklik)/2;
            return sonuc;
        }
        static decimal dortgenAlani(decimal taban,decimal yukseklik)
        {
           decimal sonuc = (taban * yukseklik);
            return sonuc;
        }
        static decimal eskenarDortgen(decimal yatayY,decimal dikeyY)
        { decimal sonuc= (yatayY * dikeyY) /2  ;
            return sonuc;
        }
        static decimal yamuk(decimal üstTaban, decimal altTaban,decimal yukseklik)
        {
            decimal sonuc = ((üstTaban + altTaban) * yukseklik) / 2;
            return sonuc;
        }
        static string BuyukSayiBulma(decimal sayi1,decimal sayi2)
        {
            string sonuc;
            if (sayi1 > sayi2)
            {
                sonuc = sayi1+" sayı büyük "+sayi2+"den";
            }
            else if (sayi2 > sayi1)
            {
                sonuc = sayi2 + " sayı büyük " + sayi1 + "den";
            }
            else
            {
                sonuc = "iki sayı da eşittir ";
            }

            return sonuc;

        }


    }
}
