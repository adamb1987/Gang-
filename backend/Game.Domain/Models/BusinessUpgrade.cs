using System;

namespace Game.Domain.Models
{
    public class BusinessUpgrade
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public string Name { get; set; } = "";
        public int Level { get; set; }
    }
}
