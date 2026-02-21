using System;
using System.Collections.Generic;
using System.Linq;
using Game.Domain.Models;
using Game.Infrastructure.Data;

namespace Game.Infrastructure.Seed
{
    public static class SeedData
    {
        public static void EnsureSeedData(GameDbContext db)
        {
            db.Database.EnsureCreated();

            if (!db.Districts.Any())
            {
                var districts = new List<District>();
                for (int i = 0; i < 5; i++)
                {
                    districts.Add(new District
                    {
                        Id = Guid.NewGuid(),
                        Name = $"District {i + 1}",
                        Index = i,
                        Difficulty = 0.2 + i * 0.15,
                        HeatSensitivity = 0.8 + i * 0.1,
                        IncomePotential = 50 + i * 50
                    });
                }

                db.Districts.AddRange(districts);
                db.SaveChanges();
            }

            if (!db.Players.Any())
            {
                var player = new Player
                {
                    Id = Guid.NewGuid(),
                    Name = "Player",
                    Resources = new ResourceState { Money = 500, Influence = 0, Heat = 0, CrewXP = 0 },
                    CrewIds = new List<Guid>()
                };

                // create a couple of crew
                var crew1 = new CrewMember { Id = Guid.NewGuid(), Name = "Vince", Intimidation = 10, Stealth = 8, Loyalty = 8, XPLevel = 1 };
                var crew2 = new CrewMember { Id = Guid.NewGuid(), Name = "Rico", Intimidation = 6, Stealth = 12, Loyalty = 7, XPLevel = 1 };

                db.CrewMembers.AddRange(crew1, crew2);
                player.CrewIds.Add(crew1.Id);
                player.CrewIds.Add(crew2.Id);

                db.Players.Add(player);
                db.SaveChanges();
            }
        }
    }
}
