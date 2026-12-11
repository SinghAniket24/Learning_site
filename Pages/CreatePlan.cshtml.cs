using Learning_site.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Learning_site.Pages
{
    public class CreatePlanModel : PageModel
    {
        private readonly YouTubePlanService _ytService;
        private readonly IMemoryCache _cache;

        public CreatePlanModel(YouTubePlanService ytService, IMemoryCache cache)
        {
            _ytService = ytService;
            _cache = cache;
        }

        [BindProperty]
        public PlanData Plan { get; set; } = new();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var videos = await _ytService.SearchVideosAsync(Plan.Title, Plan.Channel);

            var dailyPlan = _ytService.CreateDailyPlan(videos, Plan.Days, Plan.DailyTime);

            _cache.Set(
                PlanRepository.GetPendingPlanCacheKey(userId),
                new PendingPlan
                {
                    PlanInfo = Plan,
                    DailyPlan = dailyPlan
                },
                TimeSpan.FromMinutes(30));

            return RedirectToPage("/SavePlan");
        }
    }

    public class PlanData
    {
        public string Title { get; set; } = string.Empty;
        public string? Channel { get; set; }
        public string Description { get; set; } = string.Empty;
        public double DailyTime { get; set; }
        public int Days { get; set; }
    }
}
