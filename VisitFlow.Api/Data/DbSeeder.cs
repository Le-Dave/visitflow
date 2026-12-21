using Microsoft.AspNetCore.Identity;
using VisitFlow.Api.Models;

namespace VisitFlow.Api.Data;

public static class DbSeeder
{
    public static void SeedUsers(AppDbContext db, IPasswordHasher<User> hasher)
    {
        if (!db.Users.Any())
        {
            var officer = new User { Email = "officer@visitflow.test", Role = "Officer" };
            officer.PasswordHash = hasher.HashPassword(officer, "Officer123!");

            var visitor = new User { Email = "visitor@visitflow.test", Role = "Visitor", VisitorId = 1 };
            visitor.PasswordHash = hasher.HashPassword(visitor, "Visitor123!");

            db.Users.AddRange(officer, visitor);
            db.SaveChanges();
        }

        // Comptes créés avant le lien : rattacher le visiteur à sa fiche (Visitor One)
        var visitorUser = db.Users.FirstOrDefault(u => u.Email == "visitor@visitflow.test");
        if (visitorUser is not null && visitorUser.VisitorId is null)
        {
            visitorUser.VisitorId = 1;
            db.SaveChanges();
        }
    }
}