using System;
using System.Collections.Generic;
using System.Linq;
using Game.Domain.Models;

namespace Game.Domain.Services
{
    public class OperationOutcome
    {
        public bool Success { get; set; }
        public double MoneyChange { get; set; }
        public double HeatChange { get; set; }
        public string Payload { get; set; } = "";
    }

    public class OperationResolver
    {
        // Calculate success probability (0-1) deterministically for tests via injected roll
        public double CalculateSuccessProbability(Operation op, List<CrewMember> crew, District district, ResourceState state)
        {
            if (crew == null || crew.Count == 0) return 0.0;

            double crewScore = crew.Sum(c => (c.Intimidation + c.Stealth) * (1 + c.XPLevel * 0.05));
            double avgCrewScore = crewScore / crew.Count;

            double baseChance = 0.5;
            double crewBonus = Math.Min(0.4, avgCrewScore / 100.0); // normalize
            double difficultyPenalty = district.Difficulty * 0.35;
            double heatPenalty = Math.Min(0.3, state.Heat / 100.0 * district.HeatSensitivity);

            double result = baseChance + crewBonus - difficultyPenalty - heatPenalty;
            return Math.Clamp(result, 0.01, 0.99);
        }

        public OperationOutcome Resolve(Operation op, List<CrewMember> crew, District district, ResourceState state, double roll)
        {
            var prob = CalculateSuccessProbability(op, crew, district, state);
            bool success = roll <= prob;

            var outcome = new OperationOutcome();
            outcome.Success = success;

            if (success)
            {
                outcome.MoneyChange = district.IncomePotential * (1 + crew.Average(c => c.XPLevel) * 0.1);
                outcome.HeatChange = 5 * district.HeatSensitivity;
                outcome.Payload = "Success";
            }
            else
            {
                outcome.MoneyChange = -district.IncomePotential * 0.2;
                outcome.HeatChange = 10 * district.HeatSensitivity;
                outcome.Payload = "Failure";
            }

            return outcome;
        }
    }
}
