using System;
using System.Collections.Generic;
using System.Text;

namespace GeneratorManager.Models
{
    public class Bill
    {
        public int Id { get; set; }
        public int SubscriberId { get; set; }
        public int Month { get; set; }
        public int Year { get; set; }
        public int PreviousReading { get; set; }
        public int CurrentReading { get; set; }
        public decimal FeePerAmp { get; set; }
        public decimal PricePerKwh { get; set; }
        public decimal Amount { get; set; }
        public bool IsPaid { get; set; }
        public DateTime? PaymentDate { get; set; }

        public int KwhUsed => CurrentReading - PreviousReading;

        public void CalculateAmount(int amperes)
        {
            Amount = amperes * FeePerAmp + KwhUsed * PricePerKwh;
        }
    }
}
