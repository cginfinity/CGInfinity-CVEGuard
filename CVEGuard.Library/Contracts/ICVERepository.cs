using CVEGuard.Model;

namespace CVEGuard.Library.Contracts
{
    public interface ICVERepository
    {
        Task<List<Cve>> GetAllAsync();
        Task<Cve?> GetByIdAsync(int id);
        Task AddAsync(Cve user);
        Task DeleteAsync(int id);
        Task<int> CountAsync();
    }
}
