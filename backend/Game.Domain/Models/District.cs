using System;

namespace Game.Domain.Models
{
    public class District
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public int Index { get; set; }
        public double Difficulty { get; set; } // e.g., 0.0 - 1.0
        public double HeatSensitivity { get; set; } // multiplier for heat impact
        public double IncomePotential { get; set; }
    }
}
