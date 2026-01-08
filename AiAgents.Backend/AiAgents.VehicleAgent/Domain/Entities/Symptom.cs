using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiAgents.VehicleAgent.Domain.Entities
{

    public class Symptom
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime ReportedAt { get; set; }
        public SymptomCategory Category { get; set; }
        public SymptomStatus Status { get; set; }
        public List<string> Tags { get; set; } = new();
    }

    public enum SymptomCategory
    {
        Engine,
        Transmission,
        Electrical,
        Brakes,
        Suspension,
        Other
    }

    public enum SymptomStatus
    {
        New,
        Analyzing,
        DiagnosisReady,
        TestRecommended,
        Resolved,
        LearningFromFeedback
    }

}
