using System.Text.Json;
using AdsBoardApi.Data.Interfaces;
using Microsoft.Extensions.Options;

namespace AdsBoardApi.Data
{
    public class FileAdsRepository : IAdsRepository
    {
        private readonly string _filePath;
        private readonly JsonSerializerOptions _json = new() { WriteIndented = true };
        private static readonly SemaphoreSlim _gate = new(1, 1);

        public FileAdsRepository(IHostEnvironment env, IOptions<AdsStorageOptions> opts)
        {
            _filePath = Path.Combine(env.ContentRootPath, opts.Value.FileName);
        }

        public async Task<List<Ad>> GetAllAsync()
        {
            await EnsureFileExistsAsync();
            await _gate.WaitAsync();
            try
            {
                using var fs = File.OpenRead(_filePath);
                var ads = await JsonSerializer.DeserializeAsync<List<Ad>>(fs) ?? new();
                return ads.OrderByDescending(a => a.CreatedAtUtc).ToList();
            }
            finally { _gate.Release(); }
        }

        public async Task<Ad?> GetByIdAsync(int id)
            => (await GetAllAsync()).FirstOrDefault(a => a.Id == id);

        public async Task<Ad> AddAsync(Ad ad)
        {
            var ads = await GetAllAsync();
            ad.Id = ads.Count == 0 ? 1 : ads.Max(a => a.Id) + 1;
            ad.CreatedAtUtc = DateTime.UtcNow;

            ads.Add(ad);
            await SaveAsync(ads);
            return ad;
        }

        public async Task<bool> UpdateAsync(Ad ad)
        {
            var ads = await GetAllAsync();
            var idx = ads.FindIndex(a => a.Id == ad.Id);
            if (idx < 0) return false;

            // שמירה על תאריך יצירה מקורי
            ad.CreatedAtUtc = ads[idx].CreatedAtUtc;
            ads[idx] = ad;
            await SaveAsync(ads);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var ads = await GetAllAsync();
            var removed = ads.RemoveAll(a => a.Id == id) > 0;
            if (removed) await SaveAsync(ads);
            return removed;
        }

        private async Task SaveAsync(List<Ad> ads)
        {
            await _gate.WaitAsync();
            try
            {
                using var fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                await JsonSerializer.SerializeAsync(fs, ads, _json);
                await fs.FlushAsync();
            }
            finally { _gate.Release(); }
        }

        private async Task EnsureFileExistsAsync()
        {
            if (!File.Exists(_filePath))
            {
                await _gate.WaitAsync();
                try
                {
                    if (!File.Exists(_filePath))
                        await File.WriteAllTextAsync(_filePath, "[]");
                }
                finally { _gate.Release(); }
            }
        }
    }
}
