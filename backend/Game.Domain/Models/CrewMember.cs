using System;

namespace Game.Domain.Models
{
    public enum AvailabilityState { Available, Injured, Locked }

    public class CrewMember
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = "";
        public int Intimidation { get; set; }
        public int Stealth { get; set; }
        public int Loyalty { get; set; }
        public int XPLevel { get; set; }
        public AvailabilityState Availability { get; set; } = AvailabilityState.Available;
    }
}
