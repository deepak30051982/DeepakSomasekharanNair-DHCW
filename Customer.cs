using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuoteFormAutomation
{
    public class Customer
    {
        public string Name { get; set; } = "John Doe";
        public string FirstName { get; set; } = "John";
        public string MiddleName { get; set; } = "William";
        public string LastName { get; set; } = "Smith";
        public string Username { get; set; } = "jsmith89";
        public string Email { get; set; } = "jsmith@example.com";
        public string Password { get; set; } = "SecurePass123!";
        public string ConfirmPassword { get; set; } = "SecurePass123!";
        public bool AgreedToPrivacyPolicy { get; set; } = true;
    }
}
