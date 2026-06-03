using CodeBolosJacquin.API.ViewModel;

namespace CodeBolosJacquin.API.Interfaces
{
    public interface IBoloRepository
    {
        Task <IEnumerable<BoloResponseViewModel>>ListarTodosAsync();//Listar todos os bolos 
        Task<BoloResponseViewModel?> BuscarPorIdAsync(int id);//Buscar um bolo por id
        Task<BoloResponseViewModel> CadastrarAsync(BoloRequestViewModel bolo);//Cadastrar um novo bolo
        Task<bool> AtualizarAsync(int id, BoloRequestViewModel bolo);//Atualizar um bolo existente
        Task<bool> RemoverAsync(int id);//Deletar um bolo por id
    }
}
