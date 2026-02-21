using System;
using System.Collections.Generic;

namespace Game.Domain.Models
{
    public enum OperationStatus { Pending, Completed, Failed }

    public class Operation
    {
        public Guid Id { get; set; }
        public Guid PlayerId { get; set; }
        public Guid DistrictId { get; set; }
        // Navigation links to crew via join table
        public List<OperationCrew> CrewLinks { get; set; } = new();
        public string OperationType { get; set; } = "";
        public DateTime StartTimeUtc { get; set; }
        public DateTime EndTimeUtc { get; set; }
        public OperationStatus Status { get; set; } = OperationStatus.Pending;
        public string? OutcomePayload { get; set; }
    }
}
