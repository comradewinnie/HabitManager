using HabitManager.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HabitManager.Data
{
    // loģiku saģenerēja MI, bet testa dati izņemti no DataGenerator.cs
    public static class DbSeeder
    {
        public static void Seed(IServiceProvider sp)
        {
            using var context = new AppDbContext(
                sp.GetRequiredService<DbContextOptions<AppDbContext>>());

            if (context.Users.Any())  // ja datubāzē jau ir lietotāji, testa dati netiks pievienoti
                return;

            var hasher = new PasswordHasher<User>();

            // Lietotāji
            User u1 = new User(
                id: "demo-user-1",
                username: "demo",
                registeredAt: new DateTime(2026, 07, 12, 09, 38, 52)
            );
            u1.PasswordHash = hasher.HashPassword(u1, "pass123");
            User u2 = new User(
                id: "demo-user-2",
                username: "johndoe",
                registeredAt: new DateTime(2026, 11, 29, 22, 20, 10)
            );
            u2.PasswordHash = hasher.HashPassword(u2, "johndoe");

            // Izpildes ieraksti
            var h1history = new List<CompletionRecord>
            {
                new CompletionRecord(
                    habitId: Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d"),
                    completedAt: new DateTime(2026, 09, 24, 16, 31, 24)
                )
            };
            var h2history = new List<CompletionRecord>
            {
                new CompletionRecord(
                    habitId: Guid.Parse("7f8e9d0c-1b2a-4f3e-9d8c-7b6a5f4e3d2c"),
                    completedAt: new DateTime(2026, 09, 27, 23, 46, 51)
                )
            };
            var h4history = new List<CompletionRecord>
            {
                new CompletionRecord(
                    habitId: Guid.Parse("9e8d7c6b-5a4f-4e3d-2c1b-0a9f8e7d6c5b"),
                    completedAt: new DateTime(2026, 09, 21, 22, 54, 15)
                ),

                new CompletionRecord(
                    habitId: Guid.Parse("9e8d7c6b-5a4f-4e3d-2c1b-0a9f8e7d6c5b"),
                    completedAt: new DateTime(2026, 09, 23, 07, 29, 53)
                ),

                new CompletionRecord(
                    habitId: Guid.Parse("9e8d7c6b-5a4f-4e3d-2c1b-0a9f8e7d6c5b"),
                    completedAt: new DateTime(2026, 09, 25, 10, 07, 48)
                )
            };

            // Aktīvi ieradumi
            Habit h1 = new Habit(
                id: Guid.Parse("1a2b3c4d-5e6f-4a7b-8c9d-0e1f2a3b4c5d"),  // ievadīti konkrēti GUID, lai uzreiz piesaistītu izpildes ierakstus ieradumiem
                userId: "demo-user-1",
                title: "Learn Spanish",
                description: null,
                status: Status.Active,
                periodicity: Enum.GetValues<DayOfWeek>().ToList(),  // MI piedāvāja izmantot Enum.GetValues<DayOfWeek>().ToList(), lai iegūtu visus DayOfWeek vērtības
                history: h1history,
                createdAt: new DateTime(2026, 09, 23, 12, 54, 41),
                updatedAt: new DateTime(2026, 09, 23, 12, 54, 41)
            );
            h1.MarkAsComplete(DateTime.Now);
            Habit h2 = new Habit(
                id: Guid.Parse("7f8e9d0c-1b2a-4f3e-9d8c-7b6a5f4e3d2c"),
                userId: "demo-user-2",
                title: "Play piano",
                description: "Only my favorite songs...",
                status: Status.Active,
                periodicity: new List<DayOfWeek> { DayOfWeek.Saturday, DayOfWeek.Sunday },
                history: h2history,
                createdAt: new DateTime(2026, 9, 27, 15, 46, 04),
                updatedAt: new DateTime(2026, 9, 27, 16, 10, 11)
            );
            Habit h3 = new Habit(
                id: Guid.Parse("4c3b2a1e-0f9e-4d8c-b7a6-5f4e3d2c1b0a"),
                userId: "demo-user-1",
                title: "Read books",
                description: "I created this habit right now!!",
                status: Status.Active,
                periodicity: Enum.GetValues<DayOfWeek>().ToList(),
                history: new List<CompletionRecord>(),
                createdAt: DateTime.Now,
                updatedAt: DateTime.Now
            );

            // Arhivēts ieradums
            Habit h4 = new Habit(
                id: Guid.Parse("9e8d7c6b-5a4f-4e3d-2c1b-0a9f8e7d6c5b"),
                userId: "demo-user-1",
                title: "Do some sport",
                description: "It is important!",
                status: Status.Archived,
                periodicity: new List<DayOfWeek> { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday },
                history: h4history,
                createdAt: new DateTime(2026, 09, 21, 20, 58, 02),
                updatedAt: new DateTime(2026, 09, 26, 11, 05, 15)
            );

            u1.AddHabit(h1);
            u1.AddHabit(h3);
            u1.AddHabit(h4);
            u2.AddHabit(h2);

            context.Users.Add(u1);
            context.Users.Add(u2);
            context.SaveChanges();
        }
    }
}