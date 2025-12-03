using CVEGuard.Model;

namespace CVEGuard.Library
{
    public interface IUnitOfWork
    {
        Task<int> CompleteAsync();
        Task AddVulnerabilityAsync(Vulnerability vulnerability);
        Task<List<Cve>> GetAllCveAsync();
        Task<int> CountVulnerabilitiesAsync();
        Task<List<Cve>> CurrentCVEsAsync();
        Task<DateTime> MaxCVEPublishDateAsync();
    }
}
