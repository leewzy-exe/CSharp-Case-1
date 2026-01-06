using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _01_TemelŞeyler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Yazdırma Komutları

            //Console.WriteLine("Merhaba Dünya");
            //Console.Write("Selam");

            //Console.WriteLine("***** YEMEK KATEGORİLERİ *****");
            //Console.WriteLine();
            //Console.WriteLine("1- Çorbalar");
            //Console.WriteLine("2- Ana Yemekler");
            //Console.WriteLine("3- Soğuk Başlangıçlar");
            //Console.WriteLine("4- Salatalar");
            //Console.WriteLine("5- Tatlılar");
            //Console.WriteLine("6- İçecekler");
            //Console.WriteLine();
            //Console.WriteLine("***** YEMEK KATEGORİLERİ *****");
            #endregion

            #region String Değişkenler

            //string
            //değişken_türü değişken_adı;

            //string name;
            //name = "Şevket";
            //Console.Write(name);


            //string customerName;
            //string customerSurname;
            //string customerPhone;
            //string customerEmail, district, city;

            //customerName = "Ali";
            //customerSurname = "Çetin";
            //customerPhone = "+90 500 400 30 20";
            //customerEmail = "alicetin@gmail.com";
            //district = "Selçuklu";
            //city = "Konya";

            //Console.WriteLine("***** Rezervasyon Kartı *****");
            //Console.WriteLine();
            //Console.WriteLine("-------------------------------------------");
            //Console.WriteLine("Müşteri: " + customerName + "  " + customerSurname);
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("Mail Adresi: " + customerEmail);
            //Console.WriteLine("Adres: " + district + "/" + city);
            //Console.WriteLine("-------------------------------------------");

            //Console.WriteLine();

            //customerName = "Ayşegül";
            //customerSurname = "Tepe";
            //customerPhone = "+90 900 800 70 60";
            //customerEmail = "aysegultepe@hotmail.com";
            //district = "Bornova";
            //city = "İzmir";
            //Console.WriteLine("-------------------------------------------");
            //Console.WriteLine("Müşteri: " + customerName + "  " + customerSurname);
            //Console.WriteLine("İletişim: " + customerPhone);
            //Console.WriteLine("Mail Adresi: " + customerEmail);
            //Console.WriteLine("Adres: " + district + "/" + city);
            //Console.WriteLine("-------------------------------------------");

            #endregion

            #region Int Değişkenler

            //int number = 24;
            //Console.WriteLine(number);

            int burgerPrice = 300;
            int cokePrice = 35;
            int waterPrice = 15;
            int friesPrice = 50;
            int pizzaPrice = 350;
            int lemonadePrice= 25;

            Console.WriteLine("***** Fiyat Kataloğu *****");
            Console.WriteLine();
            Console.WriteLine("-) Kola: " + cokePrice + "TL");
            Console.WriteLine("-) Limonata: " + lemonadePrice + "TL");
            Console.WriteLine("-) Su: " + waterPrice + "TL");
            Console.WriteLine("-) Hamburger: " + burgerPrice + "TL");
            Console.WriteLine("-) Pizza: " + pizzaPrice + "TL");
            Console.WriteLine("-) Patates Kızartması: " + friesPrice + "TL");
            Console.WriteLine();
            Console.WriteLine("**************************");
            Console.WriteLine();

            int burgerCount;
            int cokeCount;
            int lemonadecount;
            int friesCount;
            int pizzaCount;
            int waterCount;

            int totalBurgerPrice;
            int totalFriesPrice;
            int totalPizzaPrice;
            int totalLemonadePrice;
            int totalWaterPrice;
            int totalCokePrice;

            burgerCount = 3;
            cokeCount = 3;
            waterCount = 3;
            friesCount = 1;
            pizzaCount = 0;
            lemonadecount = 0;

            totalBurgerPrice = burgerCount * burgerPrice;
            totalCokePrice = cokeCount * cokePrice;
            totalWaterPrice = waterCount * waterPrice;
            totalPizzaPrice = pizzaCount * pizzaPrice;
            totalFriesPrice = friesCount * friesPrice;
            totalLemonadePrice = lemonadecount * lemonadePrice;

            Console.WriteLine("--------------------------------------");
            Console.WriteLine("Hamburger Tutarı: " + totalBurgerPrice + "TL");
            Console.WriteLine("Pizza Tutarı: " + totalPizzaPrice + "TL");
            Console.WriteLine("Patates Kızartması Tutarı: " + totalFriesPrice + "TL");
            Console.WriteLine("Limonata Tutarı: " + totalLemonadePrice + "TL");
            Console.WriteLine("Su Tutarı: " + totalWaterPrice + "TL");
            Console.WriteLine("Kola Tutarı: " + totalCokePrice + "TL");
            Console.WriteLine();

            int totalprice = totalBurgerPrice + totalCokePrice + totalWaterPrice + totalPizzaPrice + totalFriesPrice + totalLemonadePrice;

            Console.WriteLine("TOPLAM TUTAR: " + totalprice + "TL");






            #endregion

            Console.Read();
        }
    }
}