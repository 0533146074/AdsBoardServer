
namespace AdsBoardApi.Data.Interfaces
{
    public interface IAdsRepository
    {
        Task<List<Ad>> GetAllAsync();
        Task<Ad?> GetByIdAsync(int id);
        Task<Ad> AddAsync(Ad ad);
        Task<bool> UpdateAsync(Ad ad);
        Task<bool> DeleteAsync(int id);
    }
}
