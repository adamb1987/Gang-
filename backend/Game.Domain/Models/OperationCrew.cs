using System;

namespace Game.Domain.Models
{
    public class OperationCrew
    {
        public Guid OperationId { get; set; }
        public Operation? Operation { get; set; }

        public Guid CrewMemberId { get; set; }
        public CrewMember? CrewMember { get; set; }
    }
}
