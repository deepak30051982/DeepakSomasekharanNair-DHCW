using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation
{
    public class Customer
    {
        public string Name { get; set; } = "Deepak S Nair";
        public string FirstName { get; set; } = "Deepak";
        public string MiddleName { get; set; } = "S";
        public string LastName { get; set; } = "Nair";
        public string Username { get; set; } = "deepak2025";
        public string Email { get; set; } = "deepak@email.com";
        public string Password { get; set; } = "Password123!";
        public string ConfirmPassword { get; set; } = "Password123!";
        public bool AgreedToPrivacyPolicy { get; set; } = true;
    }
}
