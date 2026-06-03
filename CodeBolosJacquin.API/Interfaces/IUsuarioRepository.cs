using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.ViewModel;

namespace CodeBolosJacquin.API.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario?> ValidarEmaileSenhaAsync(LoginViewModel login);// Método para validar email e senha
        
    }
}
