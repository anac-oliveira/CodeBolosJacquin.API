using CodeBolosJacquin.API.Context;
using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.Utils;
using CodeBolosJacquin.API.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace CodeBolosJacquin.API.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly BolosJacquinContext _context;

        public UsuarioRepository(BolosJacquinContext context)
        {
            _context = context;
        }

        public async Task<Usuario?> ValidarEmaileSenhaAsync(LoginViewModel login)
        {
            // Verificar se o email existe
            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == login.Email );
            // Se o usuário não for encontrado, retorna null
            if (usuario == null)
                return null;
            // Verificar se a senha está hashada
            if (SenhaUtils.EstaHashada(usuario.Senha))
            {
                if (SenhaUtils.VerificarSenha(login.Senha, usuario.Senha))
                return usuario;

                return null;
            }
            // Se a senha não estiver hashada, compara diretamente e, se for igual, hash a senha e atualiza o usuário
            else
            {// Comparar a senha informada com a senha armazenada
                if (usuario.Senha == login.Senha)// vai começar a criptografafr
                {
                   usuario.Senha = SenhaUtils.HashSenha(login.Senha);
                    _context.Usuarios.Update(usuario);
                    await _context.SaveChangesAsync();
                    return usuario;
                }
                // Se a senha não for igual, retorna null
                return null;
            }
        }
    }
}
