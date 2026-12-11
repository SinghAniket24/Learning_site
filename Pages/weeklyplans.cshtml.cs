using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using Learning_site.Services;


namespace Learning_site.Pages
{
    public class WeeklyPlansModel : PageModel
    {
        private readonly PlanRepository _planRepository;

        public WeeklyPlansModel(PlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public int PlanId { get; set; }
        public string PlanTitle { get; set; } = string.Empty;
        public List<DailyPlan> DailyPlan { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var saved = await _planRepository.GetPlanAsync(userId, id);
            if (saved == null)
                return NotFound();

            PlanId = saved.Id;
            PlanTitle = saved.Plan.Title;
            DailyPlan = saved.DailyPlans;

            return Page();
        }

        public async Task<IActionResult> OnPostToggleCompleteAsync(int id, int day, int videoIndex, bool completed)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var updated = await _planRepository.SetVideoCompletedAsync(userId, id, day, videoIndex, completed);
            if (!updated)
                return NotFound();

            return RedirectToPage(new { id });
        }
    }
}
