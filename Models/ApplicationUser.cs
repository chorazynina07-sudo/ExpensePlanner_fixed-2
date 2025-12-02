using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace ExpensePlanner.Models
{
    public class ApplicationUser : IdentityUser
    {
        // właściwości dodane (używane w widokach)
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public string AvatarUrl { get; set; } = string.Empty;
        public decimal MonthlyBudget { get; set; }
    }
}
