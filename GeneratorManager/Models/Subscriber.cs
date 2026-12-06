using System;
using System.Collections.Generic;
using System.Text;

namespace GeneratorManager.Models
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string Address { get; set; } = "";
        public string Phone { get; set; } = "";
        public int Amperes { get; set; }
        public DateTime StartDate { get; set; }

        public override string ToString()
        {
            return $"{FullName} ({Amperes}A)";
        }
    }
}
