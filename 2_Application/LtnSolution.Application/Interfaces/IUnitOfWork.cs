using System.Threading;
using System.Threading.Tasks;

namespace LtnSolution.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Khai báo các repository chuyên biệt tại đây
        // IUserRepository Users { get; }
        
        Task<int> CompleteAsync(); // Lưu tất cả thay đổi vào DB
    }
}
