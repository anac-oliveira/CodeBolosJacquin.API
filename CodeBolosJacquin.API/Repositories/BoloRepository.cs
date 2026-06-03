using CodeBolosJacquin.API.Context;
using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace CodeBolosJacquin.API.Repositories
{
    public class BoloRepository : IBoloRepository
    {
        //injetar BolosJaqcuinContext com um metodo construtor
        private readonly BolosJacquinContext _context;

        public string imagem { get; private set; }

        public BoloRepository(BolosJacquinContext context)
        {
            _context = context;
        }

        public async Task<bool> AtualizarAsync(int id, BoloRequestViewModel boloAtualizado)
        {
            var bolo = await _context.Bolos
                .Include(b => b.Categoria)
                .Include(b => b.BoloImagens)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (bolo == null)
                throw new KeyNotFoundException($"Bolo não encontrado.");

           // Atualizar as propriedades do bolo
           bolo.Nome = boloAtualizado.Nome ?? bolo.Nome;
           bolo.Descricao = boloAtualizado.Descricao;
           bolo.Preco = boloAtualizado.Preco;
           bolo.Peso = boloAtualizado.Peso;

            // Limpar categorias existentes e adicionar as novas categorias
            bolo.Categoria.Clear();

            // Obter as categorias do banco de dados com base nos nomes fornecidos
            var categorias = await ObterCategoriasAsync(boloAtualizado.Categoria);
            // Adicionar as categorias ao bolo
            foreach (var categoria in categorias)
            {
                bolo.Categoria.Add(categoria);
            }
            // Remover as imagens existentes
            if (bolo.BoloImagens.Any())
            {
                _context.BoloImagens.RemoveRange(bolo.BoloImagens);
                bolo.BoloImagens.Clear();
            }

            if (boloAtualizado.Imagens != null)
            {
                foreach (var imagem in boloAtualizado.Imagens)
                {
                    bolo.BoloImagens.Add(new BoloImagen 
                    { 
                        CaminhoImagem = imagem
                    });
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<BoloResponseViewModel?> BuscarPorIdAsync(int id)
        {
           var bolo = await _context.Bolos
                .Include(b => b.Categoria)
                 .Include(b => b.BoloImagens)
                 .FirstOrDefaultAsync(b => b.Id == id);

            return bolo == null ? null : MapToResponse(bolo);
        }

        public async Task<BoloResponseViewModel> CadastrarAsync(BoloRequestViewModel bolo)
        {   // Criar um novo objeto Bolo com os dados fornecidos
            var novoBolo = new Bolo
            {
                Nome = bolo.Nome,
                Descricao = bolo.Descricao,
                Preco = bolo.Preco,
                Peso = bolo.Peso
            };
            // Obter as categorias do banco de dados com base nos nomes fornecidos e associá-las ao novo bolo
            novoBolo.Categoria = await ObterCategoriasAsync(bolo.Categoria);
            // Adicionar as imagens ao novo bolo
            novoBolo.BoloImagens = bolo.Imagens?
                .Select(img => new BoloImagen { CaminhoImagem = img })
                .ToList() ?? new List<BoloImagen>();
            // Adicionar o novo bolo ao contexto e salvar as alterações
            _context.Bolos.Add(novoBolo);
            await _context.SaveChangesAsync();

            // Retornar o bolo recém-criado como um BoloResponseViewModel
            return MapToResponse(novoBolo);
        }

        public async Task<IEnumerable<BoloResponseViewModel>> ListarTodosAsync()
        {
            var bolos = await _context.Bolos.Include(b => b.Categoria)
                 .Include(b => b.BoloImagens)
                 .ToListAsync();

            return bolos.Select(MapToResponse);


        }

        public async Task<bool> RemoverAsync(int id)
        {
            var bolo = await _context.Bolos
                .Include (b => b.Categoria)// Incluir as categorias para garantir que as relações sejam carregadas
                .Include(b => b.BoloImagens)// Incluir as imagens para garantir que as relações sejam carregadas
                .FirstOrDefaultAsync(b => b.Id == id);// Buscar o bolo pelo ID, incluindo as categorias e imagens associadas

            if (bolo == null)// Verificar se o bolo existe
               throw new KeyNotFoundException($"Bolo não encontrado.");

            if (bolo.BoloImagens.Any())
               _context.BoloImagens.RemoveRange(bolo.BoloImagens);// Remover as imagens associadas ao bolo
            
            if(bolo.Categoria.Any())
               bolo.Categoria.Clear();// Limpar as categorias associadas ao bolo

            _context.Bolos.Remove(bolo);// Remover o bolo do contexto
            await _context.SaveChangesAsync();// Salvar as alterações no banco de dados

            return true;// Retornar true para indicar que a remoção foi bem-sucedida
        }

        private static BoloResponseViewModel MapToResponse(Bolo bolo)
        {
            return new BoloResponseViewModel
            {
                Id = bolo.Id,
                Nome = bolo.Nome,
                Descricao = bolo.Descricao,
                Preco = bolo.Preco,
                Peso = bolo.Peso,
                Categorias = bolo.Categoria.Select(c => c.Nome).ToList(),
                Imagens = bolo.BoloImagens.Select(i => i.CaminhoImagem).ToList()
            };
        }

        // Método auxiliar para obter ou criar categorias com base nos nomes fornecidos
        private async Task<List<Categoria>> ObterCategoriasAsync(IEnumerable<string>? categorias)
        {
            var lista = new List<Categoria>();
            if (categorias == null)
                return lista;
            // Processar cada nome de categoria, buscando no banco ou criando se não existir
            foreach (var nome in categorias
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim()).Distinct(StringComparer.OrdinalIgnoreCase)
                )
            {
                var categoria = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Nome == nome);
                if (categoria == null)
                {
                    categoria = new Categoria 
                    { 
                        Nome = nome 
                    };
                    _context.Categorias.Add(categoria);
                }
                lista.Add(categoria);
            }
            return lista;
        }
    } 
}
