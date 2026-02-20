using System.Collections.Generic;
using System;
using System.Linq;
 
namespace RealEstate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            List<Ad> ads = Ad.LoadFromCsv("realestates.csv");
            Console.WriteLine("Beolvasott hirdetések száma: " + ads.Count);

            
            
            List<Ad> groundSaleAds = ads
                .Where(a => a.Floors == 0 && a.FreeOfCharge == true)
                .ToList();

            if (groundSaleAds.Count == 0)
            {
                Console.WriteLine("Nincs eladásra kínált földszinti ingatlan.");
            }
            else
            {
                double avgArea = groundSaleAds.Average(a => a.Area);

                
                Console.WriteLine(
                    "Eladasra kinált foldszinti ingatlanok atlagos alapterulete: " +
                    avgArea.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
                );
            }
            
            double ovodaLat = 47.4164220114023;
            double ovodaLon = 19.066342425796986;

            Ad closest = ads
                .Where(a => a.FreeOfCharge == true)
                .OrderBy(a => a.DistanceTo(ovodaLat, ovodaLon))
                .First();

            Console.WriteLine("A Mesevar ovodahoz legkozelebbi tehermentes ingatlan adatai:");
            Console.WriteLine("Azonosito: " + closest.Id);
            Console.WriteLine("Szobak szama: " + closest.Rooms);
            Console.WriteLine("Alapterulet: " + closest.Area);
            Console.WriteLine("Elado neve: " + closest.Seller.Name);

            Console.ReadKey();
        }
    }
}