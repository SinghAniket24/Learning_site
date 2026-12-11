using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Learning_site.Services;


namespace Learning_site.Pages
{
    public class VideoPlayerModel : PageModel
    {
        private readonly PlanRepository _planRepository;

        public VideoPlayerModel(PlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        [BindProperty(SupportsGet = true)]
        public string VideoId { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public int PlanId { get; set; }

        public string VideoTitle { get; set; } = string.Empty;
        public string ChannelName { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;

        public async Task<IActionResult> OnGetAsync(string videoId, int planId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            VideoId = videoId;
            PlanId = planId;

            var saved = await _planRepository.GetPlanAsync(userId, planId);
            if (saved == null) return NotFound();

            var video = saved.DailyPlans
                           .SelectMany(d => d.Videos)
                           .FirstOrDefault(v =>
                           {
                               var urlParts = v.VideoUrl.Split("id=");
                               return urlParts.Length > 1 && urlParts[1] == videoId;
                           });

            if (video == null) return NotFound();

            VideoTitle = video.Title;
            ChannelName = video.ChannelName;
            Duration = video.Duration; // hh:mm:ss

            return Page();
        }
    }
}