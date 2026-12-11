using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Learning_site.Services;


namespace Learning_site.Pages
{
    public class MyPlansModel : PageModel
    {
        private readonly PlanRepository _planRepository;

        public MyPlansModel(PlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public List<StudyPlan> Plans { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var savedPlans = await _planRepository.GetUserPlansAsync(userId);
            Plans = savedPlans.Select(p => new StudyPlan
            {
                Id = p.Id,
                Name = p.Plan.Title,
                IconUrl = GetTopicIcon(p.Plan.Title),
                CompletedLessons = p.DailyPlans.Sum(d => d.Videos.Count(v => v.IsCompleted)),
                TotalLessons = p.DailyPlans.Sum(d => d.Videos.Count)
            }).ToList();

            return Page();
        }

      
        private string GetTopicIcon(string topic)
        {
            topic = topic.ToLower();

            var techMap = new[] { "python", "java", "javascript", "html", "css", "react", "node", "csharp", "php", "sql" };
            foreach (var tech in techMap)
            {
                if (topic.Contains(tech))
                    return $"https://cdn.jsdelivr.net/gh/devicons/devicon/icons/{tech}/{tech}-original.svg";
            }

            // Otherwise use Flaticon general education icon
            return "https://cdn-icons-png.flaticon.com/512/3135/3135715.png";
        }
    }

    public class StudyPlan
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string IconUrl { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalLessons { get; set; }
    }

}
