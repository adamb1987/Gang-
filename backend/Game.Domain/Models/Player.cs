using System;
using System.Collections.Generic;

namespace Game.Domain.Models
{
    public class Player
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public ResourceState Resources { get; set; } = new ResourceState();
        // For MVP keep simple lists; these can be normalized later
        public List<Guid> CrewIds { get; set; } = new();
        public List<int> UnlockedDistrictIndexes { get; set; } = new();
    }
}
