using Microsoft.AspNetCore.Identity;
using VisitFlow.Api.Models;

namespace VisitFlow.Api.Data;

public static class DbSeeder
{
    public static void SeedUsers(AppDbContext db, IPasswordHasher<User> hasher)
    {
        if (db.Users.Any()) return;     // déjà fait

        var officer = new User { Email = "officer@visitflow.test", Role = "Officer" };
        officer.PasswordHash = hasher.HashPassword(officer, "Officer123!");

        var visitor = new User { Email = "visitor@visitflow.test", Role = "Visitor" };
        visitor.PasswordHash = hasher.HashPassword(visitor, "Visitor123!");

        db.Users.AddRange(officer, visitor);
        db.SaveChanges();
    }
}