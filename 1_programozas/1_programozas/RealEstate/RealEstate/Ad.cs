using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Globalization;

namespace RealEstate
{
    public class Ad
    {
        public Ad(int area, Category category, DateTime createAt, string description, int floors, bool freeOfCharge, int id, string imageUrl, string latLong, int rooms, Seller seller)
        {
            Area = area;
            Category = category;
            CreateAt = createAt;
            Description = description;
            Floors = floors;
            FreeOfCharge = freeOfCharge;
            Id = id;
            ImageUrl = imageUrl;
            LatLong = latLong;
            Rooms = rooms;
            Seller = seller;
        }

        public int Area { get; }
        public Category Category { get; }
        public DateTime CreateAt { get; }
        public string Description { get; }
        public int Floors { get; }
        public bool FreeOfCharge { get; }
        public int Id { get; }
        public string ImageUrl { get; }
        public string LatLong { get; }
        public int Rooms { get; }
        public Seller Seller { get; }

        
        public double DistanceTo(double lat, double lon)
        {
            
            string[] parts = LatLong.Split(',');

            double adLat = double.Parse(parts[0], System.Globalization.CultureInfo.InvariantCulture);
            double adLon = double.Parse(parts[1], System.Globalization.CultureInfo.InvariantCulture);

            double dLat = adLat - lat;
            double dLon = adLon - lon;

            
            return Math.Sqrt(dLat * dLat + dLon * dLon);
        }

        public static List<Ad> LoadFromCsv(string fileName)
        {
            List<Ad> result = new List<Ad>();

            using (StreamReader reader = new StreamReader(fileName, Encoding.UTF8))
            {
                string header = reader.ReadLine(); 
                if (header == null) return result;

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] t = line.Split(';');

                    

                    int id = int.Parse(t[0], CultureInfo.InvariantCulture);
                    int rooms = int.Parse(t[1], CultureInfo.InvariantCulture);
                    string latLong = t[2];
                    int floors = int.Parse(t[3], CultureInfo.InvariantCulture);
                    int area = int.Parse(t[4], CultureInfo.InvariantCulture);

                    string description = t[5];
                    bool freeOfCharge = t[6] == "1";

                    string imageUrl = t[7];
                    DateTime createAt = DateTime.Parse(t[8], CultureInfo.InvariantCulture);

                    int sellerId = int.Parse(t[9], CultureInfo.InvariantCulture);
                    string sellerName = t[10];
                    string sellerPhone = t[11];

                    int categoryId = int.Parse(t[12], CultureInfo.InvariantCulture);
                    string categoryName = t[13];

                    Seller seller = new Seller(sellerId, sellerName, sellerPhone);
                    Category category = new Category(categoryId, categoryName);

                   
                    Ad ad = new Ad(
                        area,
                        category,
                        createAt,
                        description,
                        floors,
                        freeOfCharge,
                        id,
                        imageUrl,
                        latLong,
                        rooms,
                        seller
                    );

                    result.Add(ad);
                }
            }

            return result;
        }
    }
}