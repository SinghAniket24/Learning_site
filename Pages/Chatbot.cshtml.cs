using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Learning_site.Pages
{
    public class ChatBotModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ChatBotModel> _logger;
        private readonly string _ytApiKey;
        private readonly string _geminiApiKey;

        public ChatBotModel(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<ChatBotModel> logger)
        {
            _httpClientFactory = httpClientFactory;
            _logger = logger;

            var ytApiKey = configuration["YouTube:ApiKey"];
            if (string.IsNullOrWhiteSpace(ytApiKey))
                throw new InvalidOperationException("Configuration key 'YouTube:ApiKey' is missing.");
            _ytApiKey = ytApiKey;

            var geminiApiKey = configuration["Gemini:ApiKey"];
            if (string.IsNullOrWhiteSpace(geminiApiKey))
                throw new InvalidOperationException("Configuration key 'Gemini:ApiKey' is missing.");
            _geminiApiKey = geminiApiKey;
        }

        [BindProperty]
        public string Prompt { get; set; } = string.Empty;

        public string? ErrorMessage { get; set; }

        public List<ChatMessage> Messages { get; set; } = new List<ChatMessage>();

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!string.IsNullOrWhiteSpace(Prompt))
            {
                Messages.Add(new ChatMessage { Role = "user", Text = Prompt });

         
                string processedPrompt = ProcessPrompt(Prompt);

                var aiResponse = await AskGeminiAsync(processedPrompt);
                string formatted = aiResponse.Replace("\n", "<br/>");


                var ytVideos = await GetYouTubeVideosAsync(processedPrompt);

                Messages.Add(new ChatMessage
                {
                    Role = "bot",
                    Text = aiResponse,
                    TextFormatted = formatted,
                    YouTubeVideos = ytVideos
                });
            }

            return Page();
        }

        private string ProcessPrompt(string prompt)
        {

            string pattern = @"\b(tell me about|explain|what is|give me info on)\b";
            string processed = Regex.Replace(prompt.ToLower(), pattern, "", RegexOptions.IgnoreCase).Trim();
            return string.IsNullOrEmpty(processed) ? prompt : processed;
        }

        private async Task<string> AskGeminiAsync(string prompt)
        {
            var payload = new
            {
                contents = new[]
                {
                    new
                    {
                        role = "user",
                        parts = new[] { new { text = $"You are an educational AI assistant. Explain clearly in professional, simple paragraphs. Question: {prompt}" } }
                    }
                }
            };

            var client = _httpClientFactory.CreateClient();
            var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent"
            );

            request.Headers.Add("x-goog-api-key", _geminiApiKey);
            request.Content = JsonContent.Create(payload);

            var response = await client.SendAsync(request);
            var json = await response.Content.ReadAsStringAsync();

            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                if (root.TryGetProperty("candidates", out var candidates) && candidates.GetArrayLength() > 0)
                {
                    var parts = candidates[0].GetProperty("content").GetProperty("parts");
                    var sb = new StringBuilder();
                    foreach (var p in parts.EnumerateArray())
                    {
                        if (p.TryGetProperty("text", out var t) && t.ValueKind == JsonValueKind.String)
                            sb.AppendLine(t.GetString());
                    }
                    return sb.ToString();
                }
                return "No response generated.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing Gemini API response.");
                return "Sorry, I couldn't process that response right now. Please try again.";
            }
        }

        private async Task<List<YouTubeVideo>> GetYouTubeVideosAsync(string query)
        {
            var videos = new List<YouTubeVideo>();
            try
            {
                var client = _httpClientFactory.CreateClient();
                var url = $"https://www.googleapis.com/youtube/v3/search?part=snippet&q={System.Net.WebUtility.UrlEncode(query)}&key={_ytApiKey}&type=video&maxResults=3";
                var response = await client.GetFromJsonAsync<YouTubeApiResponse>(url);

                if (response?.Items != null)
                {
                    foreach (var item in response.Items)
                    {
                        videos.Add(new YouTubeVideo
                        {
                            Title = item.Snippet?.Title ?? string.Empty,
                            Url = $"https://www.youtube.com/watch?v={item.Id?.VideoId}",
                            Thumbnail = item.Snippet?.Thumbnails?.Medium?.Url ?? string.Empty
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch YouTube videos for chatbot query.");
                ErrorMessage = "Unable to load suggested YouTube videos right now. Please try again later.";
            }

            return videos;
        }

        // YouTube API response models
        public class YouTubeApiResponse
        {
            public List<YouTubeItem>? Items { get; set; }
        }

        public class YouTubeItem
        {
            public YouTubeId? Id { get; set; }
            public YouTubeSnippet? Snippet { get; set; }
        }

        public class YouTubeId { public string? VideoId { get; set; } }
        public class YouTubeSnippet
        {
            public string? Title { get; set; }
            public YouTubeThumbnails? Thumbnails { get; set; }
        }

        public class YouTubeThumbnails { public YouTubeThumbnail? Medium { get; set; } }
        public class YouTubeThumbnail { public string? Url { get; set; } }
    }

    public class ChatMessage
    {
        public string Role { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string TextFormatted { get; set; } = string.Empty;
        public List<YouTubeVideo> YouTubeVideos { get; set; } = new List<YouTubeVideo>();
    }

    public class YouTubeVideo
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Thumbnail { get; set; } = string.Empty;
    }
}
