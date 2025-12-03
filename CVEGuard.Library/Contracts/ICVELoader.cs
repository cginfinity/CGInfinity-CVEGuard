using CVEGuard.Model;

namespace CVEGuard.Library.Contracts
{
    public interface ICVELoaderService
    {
        Task ExecuteTaskAsync(Action<List<Vulnerability>> save, int count = 0);
    }
}
