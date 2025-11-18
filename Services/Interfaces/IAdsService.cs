namespace AdsBoardApi.Services.Interfaces
{
    public interface IAdsService
    {
        Task<IEnumerable<Ad>> GetAllAsync(string? q = null, string? category = null);
        Task<Ad?> GetByIdAsync(int id);
        Task<Ad> CreateAsync(Ad ad);
        Task<bool> UpdateAsync(int id, Ad ad);
        Task<bool> DeleteAsync(int id);
        Task<Ad?> CreateWithFileAsync(string data, IFormFile? file);
        Task<bool> UpdateWithFileAsync(int id, string data, IFormFile? file);
    }
}
