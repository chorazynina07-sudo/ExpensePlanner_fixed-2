using ExpensePlanner.Models;
using Microsoft.AspNetCore.Identity;
using System;
using System.Linq;

namespace ExpensePlanner.Data
{
    public static class SeeData
    {
        public static void Initialize(ApplicationDbContext db, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            try
            {
                // Ensure database is created
                db.Database.EnsureCreated();

                // Add default roles
                if (!roleManager.Roles.Any())
                {
                    roleManager.CreateAsync(new IdentityRole("Admin")).Wait();
                    roleManager.CreateAsync(new IdentityRole("User")).Wait();
                }

                // Declare admin variable outside the conditional block
                ApplicationUser? admin = null;

                // Add default admin user
                if (!userManager.Users.Any())
                {
                    admin = new ApplicationUser
                    {
                        UserName = "admin@example.com",
                        Email = "admin@example.com",
                        EmailConfirmed = true
                        // don't set CreatedAt (not persisted)
                    };
                    userManager.CreateAsync(admin, "Admin123!").Wait();
                    userManager.AddToRoleAsync(admin, "Admin").Wait();
                }
                else
                {
                    // Retrieve the existing admin user
                    admin = userManager.Users.FirstOrDefault(u => u.UserName == "admin@example.com");
                }

                if (admin == null)
                {
                    Console.WriteLine("[ERROR] Admin user could not be created or retrieved.");
                    throw new InvalidOperationException("Admin user is null.");
                }

                // Seed example expenses
                if (admin != null && !db.Expenses.Any())
                {
                    db.Expenses.AddRange(
                        new Expense { Title = "Czynsz", Price = 1200m, TransactionDate = DateTime.UtcNow, UserId = admin.Id, Category = "Mieszkanie" },
                        new Expense { Title = "Zakupy spożywcze", Price = 200m, TransactionDate = DateTime.UtcNow, UserId = admin.Id, Category = "Zakupy" }
                    );
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred during database initialization: {ex.Message}");
                throw;
            }
        }
    }
}
