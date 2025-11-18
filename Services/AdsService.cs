using System.Text.Json;
using AdsBoardApi.Data.Interfaces;
using AdsBoardApi.Services.Interfaces;

namespace AdsBoardApi.Services
{
    public class AdsService : IAdsService
    {
        private readonly IAdsRepository _repo;
        private readonly IFileStorageService _files;
        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public AdsService(IAdsRepository repo, IFileStorageService files)
        {
            _repo = repo;
            _files = files;
        }

        public async Task<IEnumerable<Ad>> GetAllAsync(string? q = null, string? category = null)
        {
            var all = await _repo.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(q))
            {
                var qLower = q.ToLowerInvariant();
                all = all.Where(a =>
                    (a.Title?.ToLowerInvariant().Contains(qLower) ?? false) ||
                    (a.Description?.ToLowerInvariant().Contains(qLower) ?? false)
                ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(category))
            {
                all = all.Where(a =>
                    string.Equals(a.Category, category, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return all;
        }

        public Task<Ad?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task<Ad> CreateAsync(Ad ad) => _repo.AddAsync(ad);

        public async Task<bool> UpdateAsync(int id, Ad ad)
        {
            ad.Id = id;
            return await _repo.UpdateAsync(ad);
        }

        public Task<bool> DeleteAsync(int id) => _repo.DeleteAsync(id);

        // ------------ יצירה עם קובץ ------------
        public async Task<Ad?> CreateWithFileAsync(string data, IFormFile? file)
        {
            if (!TryDeserializeAd(data, out var ad))
                return null;

            if (file != null)
                ad.ImageUrl = await _files.SaveImageAsync(file);

            return await _repo.AddAsync(ad);
        }

        public async Task<bool> UpdateWithFileAsync(int id, string data, IFormFile? file)
        {
            if (!TryDeserializeAd(data, out var incoming))
                return false;

            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                return false;

            incoming.Id = id;
            incoming.CreatedAtUtc = existing.CreatedAtUtc;

            incoming.ImageUrl = file != null
                ? await _files.SaveImageAsync(file)
                : existing.ImageUrl;

            return await _repo.UpdateAsync(incoming);
        }

        private bool TryDeserializeAd(string data, out Ad? ad)
        {
            try
            {
                ad = JsonSerializer.Deserialize<Ad>(data, _jsonOptions);
                return ad != null;
            }
            catch
            {
                ad = null;
                return false;
            }
        }
    }
}
