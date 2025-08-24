using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace RomeTownAssessmentGrading.Infrastructure.MockData.BasicSeeding
{
    public static class DbInitializerHelper
    {

        public static async void UseSeeding(this IApplicationBuilder applicationBuilder)
        {
            using var serviceScoped = applicationBuilder.ApplicationServices.CreateScope();
            var context = serviceScoped.ServiceProvider.GetService<AppDbContext>();

            if (!context.Questions.Any())
            {
                context.Questions.AddRange(InMemoryQuestionsStore.Questions);
            }
            if (!context.TraitScoreSummaries.Any())
            {
                context.TraitScoreSummaries.AddRange(TraitScoreSummary.MockSummaries);
            }
            context.SaveChanges();
        }
    }
}
