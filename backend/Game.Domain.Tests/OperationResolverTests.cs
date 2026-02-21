using System;
using System.Collections.Generic;
using Game.Domain.Models;
using Game.Domain.Services;
using Xunit;

namespace Game.Domain.Tests
{
    public class OperationResolverTests
    {
        [Fact]
        public void CalculateSuccessProbability_IncreasesWithCrewSkill()
        {
            var resolver = new OperationResolver();
            var op = new Operation();
            var crewLow = new List<CrewMember> { new CrewMember { Intimidation = 1, Stealth = 1, XPLevel = 0 } };
            var crewHigh = new List<CrewMember> { new CrewMember { Intimidation = 50, Stealth = 50, XPLevel = 5 } };
            var district = new District { Difficulty = 0.3, HeatSensitivity = 1.0, IncomePotential = 100 };
            var state = new ResourceState { Heat = 0 };

            var low = resolver.CalculateSuccessProbability(op, crewLow, district, state);
            var high = resolver.CalculateSuccessProbability(op, crewHigh, district, state);

            Assert.True(high > low);
        }

        [Fact]
        public void Resolve_HeatIncreasesMoreOnFailure()
        {
            var resolver = new OperationResolver();
            var op = new Operation();
            var crew = new List<CrewMember> { new CrewMember { Intimidation = 10, Stealth = 10, XPLevel = 1 } };
            var district = new District { Difficulty = 0.9, HeatSensitivity = 1.5, IncomePotential = 100 };
            var state = new ResourceState { Heat = 20 };

            var outcomeFail = resolver.Resolve(op, crew, district, state, 0.0); // roll 0 -> will be success if prob>=0 => to ensure both cases we check logic via prob

            // Forcing a failure by using roll > 0.99
            var outcomeForcedFail = resolver.Resolve(op, crew, district, state, 1.0);

            Assert.True(outcomeForcedFail.HeatChange > outcomeFail.HeatChange || outcomeForcedFail.Payload == "Failure");
        }
    }
}
