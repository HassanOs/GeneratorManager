using System;
using System.Collections.Generic;
using System.Text;

namespace GeneratorManager.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string FullName { get; set; } = "";
    }
}
