using Learning_site.Models.Entities;
using Learning_site.Pages;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using static Supabase.Postgrest.Constants;

namespace Learning_site.Services
{
    public class SavedPlan
    {
        public int Id { get; set; }
        public PlanData Plan { get; set; } = new();
        public List<DailyPlan> DailyPlans { get; set; } = new();
    }

    public class PendingPlan
    {
        public PlanData PlanInfo { get; set; } = new();
        public List<DailyPlan> DailyPlan { get; set; } = new();
    }

    public class PlanRepository
    {
        private readonly SupabaseService _supabase;
        private readonly ILogger<PlanRepository> _logger;

        public PlanRepository(SupabaseService supabase, ILogger<PlanRepository> logger)
        {
            _supabase = supabase;
            _logger = logger;
        }

        private Supabase.Client Client => _supabase.Client
            ?? throw new InvalidOperationException("Supabase client has not been initialized.");

        public static string GetPendingPlanCacheKey(string userId) => $"pending-plan:{userId}";

        public async Task<List<SavedPlan>> GetUserPlansAsync(string userId)
        {
            var result = new List<SavedPlan>();
            if (string.IsNullOrWhiteSpace(userId))
                return result;

            var planResponse = await Client
                .From<PlanEntity>()
                .Filter("user_id", Operator.Equals, userId)
                .Get();

            var sortedPlans = planResponse?.Models ?? new List<PlanEntity>();
            sortedPlans.Sort((a, b) => a.Id.CompareTo(b.Id));

            foreach (var planEntity in sortedPlans)
            {
                var dailyPlans = await LoadDailyPlansAsync(planEntity.Id);
                result.Add(ToSavedPlan(planEntity, dailyPlans));
            }

            return result;
        }

        public async Task<SavedPlan?> GetPlanAsync(string userId, int planId)
        {
            if (string.IsNullOrWhiteSpace(userId) || planId <= 0)
                return null;

            var planResponse = await Client
                .From<PlanEntity>()
                .Filter("user_id", Operator.Equals, userId)
                .Filter("id", Operator.Equals, planId)
                .Get();

            var planEntity = planResponse?.Models?.Count > 0 ? planResponse.Models[0] : null;
            if (planEntity == null)
                return null;

            var dailyPlans = await LoadDailyPlansAsync(planEntity.Id);
            return ToSavedPlan(planEntity, dailyPlans);
        }

        public async Task<int> SavePlanAsync(string userId, PlanData planData, List<DailyPlan> dailyPlans)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required.", nameof(userId));

            var planEntity = new PlanEntity
            {
                UserId = userId,
                Title = planData.Title,
                Description = planData.Description,
                DailyTime = planData.DailyTime,
                Days = planData.Days
            };

            var insertResponse = await Client
                .From<PlanEntity>()
                .Insert(planEntity);

            var insertedPlan = insertResponse.Models.Count > 0 ? insertResponse.Models[0] : null;
            if (insertedPlan == null)
                throw new InvalidOperationException("Failed to save plan.");

            foreach (var day in dailyPlans)
            {
                var dailyEntity = new DailyPlanEntity
                {
                    PlanId = insertedPlan.Id,
                    Day = day.Day,
                    Videos = JsonSerializer.Serialize(day.Videos)
                };
                await Client.From<DailyPlanEntity>().Insert(dailyEntity);
            }

            return insertedPlan.Id;
        }

        public async Task<bool> SetVideoCompletedAsync(string userId, int planId, int day, int videoIndex, bool completed)
        {
            if (videoIndex < 0)
                return false;

            var plan = await GetPlanAsync(userId, planId);
            if (plan == null)
                return false;

            var dailyResponse = await Client
                .From<DailyPlanEntity>()
                .Filter("plan_id", Operator.Equals, planId)
                .Filter("day", Operator.Equals, day)
                .Get();

            var dailyEntity = dailyResponse?.Models?.Count > 0 ? dailyResponse.Models[0] : null;
            if (dailyEntity == null)
                return false;

            var videos = DeserializeVideos(dailyEntity.Videos, dailyEntity.Id, planId);
            if (videoIndex >= videos.Count)
                return false;

            videos[videoIndex].IsCompleted = completed;
            dailyEntity.Videos = JsonSerializer.Serialize(videos);

            await Client
                .From<DailyPlanEntity>()
                .Where(d => d.Id == dailyEntity.Id)
                .Set(d => d.Videos, dailyEntity.Videos)
                .Update();

            return true;
        }

        private async Task<List<DailyPlan>> LoadDailyPlansAsync(int planId)
        {
            var dailyResponse = await Client
                .From<DailyPlanEntity>()
                .Filter("plan_id", Operator.Equals, planId)
                .Get();

            var dailyPlans = new List<DailyPlan>();
            foreach (var d in dailyResponse?.Models ?? new List<DailyPlanEntity>())
            {
                dailyPlans.Add(new DailyPlan
                {
                    Day = d.Day,
                    Videos = DeserializeVideos(d.Videos, d.Id, planId)
                });
            }

            dailyPlans.Sort((a, b) => a.Day.CompareTo(b.Day));
            return dailyPlans;
        }

        private List<VideoData> DeserializeVideos(string? videosJson, int dailyPlanId, int planId)
        {
            try
            {
                return string.IsNullOrWhiteSpace(videosJson)
                    ? new List<VideoData>()
                    : JsonSerializer.Deserialize<List<VideoData>>(videosJson) ?? new List<VideoData>();
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to deserialize videos for daily plan {DailyPlanId} in plan {PlanId}.", dailyPlanId, planId);
                return new List<VideoData>();
            }
        }

        private static SavedPlan ToSavedPlan(PlanEntity planEntity, List<DailyPlan> dailyPlans)
        {
            return new SavedPlan
            {
                Id = planEntity.Id,
                Plan = new PlanData
                {
                    Title = planEntity.Title,
                    Description = planEntity.Description,
                    DailyTime = planEntity.DailyTime,
                    Days = planEntity.Days
                },
                DailyPlans = dailyPlans
            };
        }
    }
}
