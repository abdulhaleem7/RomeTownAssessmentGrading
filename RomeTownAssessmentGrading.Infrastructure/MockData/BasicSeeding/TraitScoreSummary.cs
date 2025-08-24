using RomeTownAssessmentGrading.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RomeTownAssessmentGrading.Infrastructure.MockData.BasicSeeding
{
    public class TraitScoreSummary
    {
        public string Id { get; set; }
        public TraitCategory TraitCategory { get; set; }
        public ClassificationType Classification { get; set; }
        public string Summary { get; set; }

        public static List<TraitScoreSummary> MockSummaries => new List<TraitScoreSummary>
        {
            new TraitScoreSummary { Id = "60b5d16c-2978-4d34-98ff-43ff35a08d13", TraitCategory = TraitCategory.Extraversion, Classification = ClassificationType.High, Summary = "You are very outgoing and social." },
            new TraitScoreSummary { Id = "c72adaa6-d928-4941-bcc5-f6d5d1c75d23", TraitCategory = TraitCategory.Extraversion, Classification = ClassificationType.Moderate, Summary = "You balance social interaction and solitude." },
            new TraitScoreSummary { Id = "1b31e4c6-7371-44ca-82d7-225e7b00cf7b", TraitCategory = TraitCategory.Extraversion, Classification = ClassificationType.Low, Summary = "You are reserved and introspective." },
            new TraitScoreSummary { Id = "e911e1d1-033a-412b-ba02-30a42948683a", TraitCategory = TraitCategory.Agreeableness, Classification = ClassificationType.High, Summary = "You are empathetic and cooperative." },
            new TraitScoreSummary { Id = "01d03260-4a78-481d-a4ff-21248fc7ccd8", TraitCategory = TraitCategory.Agreeableness, Classification = ClassificationType.Moderate, Summary = "You are generally kind but assertive when needed." },
            new TraitScoreSummary { Id = "bb71c234-5840-47fb-bc95-8fc329f00694", TraitCategory = TraitCategory.Agreeableness, Classification = ClassificationType.Low, Summary = "You may be more competitive and less focused on harmony." },
            new TraitScoreSummary { Id = "6f02b866-69a5-4dda-b283-fc440790886b", TraitCategory = TraitCategory.Conscientiousness, Classification = ClassificationType.High, Summary = "You are organized, dependable, and goal-oriented." },
            new TraitScoreSummary { Id = "a9c99ad0-61f7-4a40-8e84-1cdd2aa80f0a", TraitCategory = TraitCategory.Conscientiousness, Classification = ClassificationType.Moderate, Summary = "You are reasonably organized but flexible." },
            new TraitScoreSummary { Id = "3da339c6-cb57-480e-88e9-363718965739", TraitCategory = TraitCategory.Conscientiousness, Classification = ClassificationType.Low, Summary = "You may prefer spontaneity and dislike rigid rules." },
            new TraitScoreSummary { Id = "d78e64d8-6c33-4730-b2db-f6ab801ca5d5", TraitCategory = TraitCategory.Neuroticism, Classification = ClassificationType.High, Summary = "You are sensitive to stress and emotional fluctuations." },
            new TraitScoreSummary { Id = "30648414-0eba-4440-b75f-9eb5e2edd655", TraitCategory = TraitCategory.Neuroticism, Classification = ClassificationType.Moderate, Summary = "You experience some stress but manage it well." },
            new TraitScoreSummary { Id = "4f224ffb-133e-4aae-9283-bd00e2b0b21a", TraitCategory = TraitCategory.Neuroticism, Classification = ClassificationType.Low, Summary = "You are emotionally stable and resilient." },
            new TraitScoreSummary { Id = "d73c407e-4b05-4752-879a-a1a2b31f87d1", TraitCategory = TraitCategory.OpennessToExperience, Classification = ClassificationType.High, Summary = "You are imaginative, creative, and curious." },
            new TraitScoreSummary { Id = "0ce59827-8171-40b0-b772-ec5a5f3df9d0", TraitCategory = TraitCategory.OpennessToExperience, Classification = ClassificationType.Moderate, Summary = "You are open to new ideas while being practical." },
            new TraitScoreSummary { Id = "b38770e7-e02e-491f-b4d8-a502f3e85996", TraitCategory = TraitCategory.OpennessToExperience, Classification = ClassificationType.Low, Summary = "You prefer familiarity and traditional approaches." }
        };
    }
}
