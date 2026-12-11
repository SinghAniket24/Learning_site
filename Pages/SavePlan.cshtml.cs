using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Caching.Memory;
using Learning_site.Services;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Learning_site.Pages
{
    public class SavePlanModel : PageModel
    {
        private readonly PlanRepository _planRepository;
        private readonly IMemoryCache _cache;

        public SavePlanModel(PlanRepository planRepository, IMemoryCache cache)
        {
            _planRepository = planRepository;
            _cache = cache;
        }

        public PlanData PlanInfo { get; set; } = new();
        public List<DailyPlan> DailyPlan { get; set; } = new();

        public IActionResult OnGet()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            if (!_cache.TryGetValue(PlanRepository.GetPendingPlanCacheKey(userId), out PendingPlan? pending) || pending == null)
            {
                TempData["ErrorMessage"] = "Your draft plan has expired or was not found. Please create a new plan.";
                return RedirectToPage("/CreatePlan");
            }

            PlanInfo = pending.PlanInfo;
            DailyPlan = pending.DailyPlan;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var cacheKey = PlanRepository.GetPendingPlanCacheKey(userId);
            if (!_cache.TryGetValue(cacheKey, out PendingPlan? pending) || pending?.PlanInfo == null || pending.DailyPlan == null)
                return BadRequest("No plan data to save.");

            await _planRepository.SavePlanAsync(userId, pending.PlanInfo, pending.DailyPlan);
            _cache.Remove(cacheKey);

            TempData["SuccessMessage"] = "Plan saved successfully!";

            return RedirectToPage("/MyPlans");
        }
    }
}
