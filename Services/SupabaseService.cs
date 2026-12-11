// Services/SupabaseService.cs
using Microsoft.Extensions.Configuration;
using Supabase;
using System;
using System.Threading.Tasks;

namespace Learning_site.Services
{
    public class SupabaseService
    {
        private readonly string _url;
        private readonly string _key;

        public Client? Client { get; private set; }

        public SupabaseService(IConfiguration configuration)
        {
            var url = configuration["Supabase:Url"];
            if (string.IsNullOrWhiteSpace(url))
                throw new InvalidOperationException("Configuration key 'Supabase:Url' is missing.");
            _url = url;

            var key = configuration["Supabase:Key"];
            if (string.IsNullOrWhiteSpace(key))
                throw new InvalidOperationException("Configuration key 'Supabase:Key' is missing.");
            _key = key;
        }

        public async Task InitializeAsync()
        {
            Client = new Client(_url, _key);
            await Client.InitializeAsync();
        }
    }
}
