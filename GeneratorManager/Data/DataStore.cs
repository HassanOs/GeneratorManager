using System;
using System.Collections.Generic;
using System.Text;
using GeneratorManager.Models;

namespace GeneratorManager.Data
{
    public static class DataStore
    {
        public static List<User> Users { get; } = new List<User>();
        public static List<Subscriber> Subscribers { get; } = new List<Subscriber>();
        public static List<Bill> Bills { get; } = new List<Bill>();

        public static User? CurrentUser { get; set; }

        public static decimal CurrentFeePerAmp { get; set; } = 1.5m;
        public static decimal CurrentPricePerKwh { get; set; } = 0.40m;

        static DataStore()
        {
            SeedData();
        }

        public static int NextSubscriberId()
        {
            return Subscribers.Count == 0 ? 1 : Subscribers.Max(s => s.Id) + 1;
        }

        public static int NextBillId()
        {
            return Bills.Count == 0 ? 1 : Bills.Max(b => b.Id) + 1;
        }

        private static void SeedData()
        {
            Users.Add(new User { Id = 1, Username = "admin", Password = "admin123", FullName = "Generator Owner" });
            Users.Add(new User { Id = 2, Username = "staff", Password = "staff123", FullName = "Staff Member" });

            Subscribers.Add(new Subscriber { Id = 1, FullName = "Ali Hassan", Address = "Hamra, Bldg 4", Phone = "71123456", Amperes = 5, StartDate = new DateTime(2025, 3, 1) });
            Subscribers.Add(new Subscriber { Id = 2, FullName = "Rima Khoury", Address = "Achrafieh, Bldg 12", Phone = "03456789", Amperes = 10, StartDate = new DateTime(2024, 9, 15) });
            Subscribers.Add(new Subscriber { Id = 3, FullName = "Hadi Saleh", Address = "Verdun, Bldg 7", Phone = "76987654", Amperes = 15, StartDate = new DateTime(2025, 1, 10) });
            Subscribers.Add(new Subscriber { Id = 4, FullName = "Nour Haddad", Address = "Mar Elias, Bldg 2", Phone = "70111222", Amperes = 5, StartDate = new DateTime(2026, 2, 1) });
            Subscribers.Add(new Subscriber { Id = 5, FullName = "Karim Daher", Address = "Hamra, Bldg 9", Phone = "81333444", Amperes = 20, StartDate = new DateTime(2023, 11, 20) });

            DateTime lastMonth = DateTime.Now.AddMonths(-1);
            DateTime thisMonth = DateTime.Now;

            AddSeedBill(1, lastMonth, 1000, 1180, true);
            AddSeedBill(2, lastMonth, 2000, 2350, true);
            AddSeedBill(3, lastMonth, 500, 640, false);
            AddSeedBill(5, lastMonth, 3000, 3420, false);
            AddSeedBill(1, thisMonth, 1180, 1370, false);
            AddSeedBill(2, thisMonth, 2350, 2700, true);
        }

        private static void AddSeedBill(int subscriberId, DateTime date, int previous, int current, bool paid)
        {
            Subscriber sub = Subscribers.First(s => s.Id == subscriberId);

            Bill bill = new Bill
            {
                Id = NextBillId(),
                SubscriberId = subscriberId,
                Month = date.Month,
                Year = date.Year,
                PreviousReading = previous,
                CurrentReading = current,
                FeePerAmp = CurrentFeePerAmp,
                PricePerKwh = CurrentPricePerKwh,
                IsPaid = paid,
                PaymentDate = paid ? date : null
            };

            bill.CalculateAmount(sub.Amperes);
            Bills.Add(bill);
        }
    }
}