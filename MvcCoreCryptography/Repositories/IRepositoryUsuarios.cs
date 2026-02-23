using MvcCoreCryptography.Models;

namespace MvcCoreCryptography.Repositories
{
    public interface IRepositoryUsuarios
    {
        Task<int> GetMaxIdUsuariosAsync();
        Task RegisterUserAsync(string nombre, string email, string imagen, string pass);
        Task<Usuario> LogInUserAsync(string email, string pass);
    }
}
