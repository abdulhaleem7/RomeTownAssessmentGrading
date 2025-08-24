using System;
using System.Collections.Generic;
using RomeTownAssessmentGrading.Domain.Enums;
using RomeTownAssessmentGrading.Domain.Models;

namespace RomeTownAssessmentGrading.Infrastructure.MockData.BasicSeeding
{
    public static class InMemoryQuestionsStore
    {
        public static List<Question> Questions => new List<Question>
        {
            new Question { Id = "5b050e3e-71c3-4f46-9fc5-dbfc66bb1ba5", QuestionNumber = 1, Text = "I enjoy being the center of attention.", TraitCategory = TraitCategory.Extraversion },
            new Question { Id = "20a5623f-9b1a-4ab2-afc0-5c96677c526d", QuestionNumber = 2, Text = "I sympathize with others’ feelings.", TraitCategory = TraitCategory.Agreeableness },
            new Question { Id = "d44a8467-df25-43bf-9907-726cc2a6bb97", QuestionNumber = 3, Text = "I am always prepared.", TraitCategory = TraitCategory.Conscientiousness },
            new Question { Id = "2d33882e-8f1a-4655-bbb2-fb52c7ee5ae5", QuestionNumber = 4, Text = "I get stressed out easily.", TraitCategory = TraitCategory.Neuroticism },
            new Question { Id = "d9aff0ad-6044-4b0f-9b60-1c803c1e766b", QuestionNumber = 5, Text = "I have a rich vocabulary.", TraitCategory = TraitCategory.OpennessToExperience },
            new Question { Id = "9e96056c-64f1-472f-bba7-2b120a0b399c", QuestionNumber = 6, Text = "I don't talk a lot.", TraitCategory = TraitCategory.Extraversion },
            new Question { Id = "84f3e671-0d66-44c9-92f8-27518e93121f", QuestionNumber = 7, Text = "I make people feel at ease.", TraitCategory = TraitCategory.Agreeableness },
            new Question { Id = "6ff85034-6c72-4882-9a48-eed1b14203de", QuestionNumber = 8, Text = "I leave my belongings around.", TraitCategory = TraitCategory.Conscientiousness },
            new Question { Id = "1e987b98-197b-4a1f-ba6d-8e2d2c172e22", QuestionNumber = 9, Text = "I worry about things.", TraitCategory = TraitCategory.Neuroticism },
            new Question { Id = "426c1e58-eb1b-458a-8a14-990631f89117", QuestionNumber = 10, Text = "I am quick to understand things.", TraitCategory = TraitCategory.OpennessToExperience },
            new Question { Id = "eecfe478-52b5-4bd7-b9cf-08b708ec6a1c", QuestionNumber = 11, Text = "I feel comfortable around people.", TraitCategory = TraitCategory.Extraversion },
            new Question { Id = "894122d7-810f-4dcb-b680-5e1a4ba07958", QuestionNumber = 12, Text = "I am interested in people’s problems.", TraitCategory = TraitCategory.Agreeableness },
            new Question { Id = "4fc989d2-153c-4e9d-b3b8-692ed1a5fc1b", QuestionNumber = 13, Text = "I follow a schedule.", TraitCategory = TraitCategory.Conscientiousness },
            new Question { Id = "fb36a7d4-1b85-444a-b465-0ce615d9a9eb", QuestionNumber = 14, Text = "I am easily disturbed.", TraitCategory = TraitCategory.Neuroticism },
            new Question { Id = "05f46139-f70c-4d1d-8e71-fadd502bbd18", QuestionNumber = 15, Text = "I have a vivid imagination.", TraitCategory = TraitCategory.OpennessToExperience },
            new Question { Id = "2a5649f0-c131-4b08-b2d2-4b0711dc6a88", QuestionNumber = 16, Text = "I keep in the background.", TraitCategory = TraitCategory.Extraversion },
            new Question { Id = "684e46e2-d726-41b7-8316-d319337c5a2f", QuestionNumber = 17, Text = "I take time out for others.", TraitCategory = TraitCategory.Agreeableness },
            new Question { Id = "bb58814a-1783-4357-98ac-ed5bddadc77c", QuestionNumber = 18, Text = "I forget to put things back in their proper place.", TraitCategory = TraitCategory.Conscientiousness },
            new Question { Id = "5c781d62-a4cf-4dac-bb9e-965224353b59", QuestionNumber = 19, Text = "I seldom feel blue.", TraitCategory = TraitCategory.Neuroticism },
            new Question { Id = "4b535b20-dde3-4dfa-82c0-f153265bd4e5", QuestionNumber = 20, Text = "I enjoy philosophical discussions.", TraitCategory = TraitCategory.OpennessToExperience }
        };

    }
}
