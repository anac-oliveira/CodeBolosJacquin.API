using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeBolosJacquin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BolosController : ControllerBase
    {
        private readonly IBoloRepository _boloRepository;

        public BolosController(IBoloRepository boloRepository)
        {
            _boloRepository = boloRepository;
        }


        [HttpGet]
        
        public async Task<IActionResult> Get()
        {
            try
            {
                var bolos = await _boloRepository.ListarTodosAsync();
                return Ok(bolos);
            }
            catch (Exception ex)
            {

                return StatusCode(500, new
                { mensagem = "Erro ao listar os bolos", erro = ex.Message });
            }
        }

        [HttpGet("{id}")]//api/bolos/1
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var bolos = await _boloRepository.BuscarPorIdAsync(id);

                if (bolos == null)
                    return NotFound(new { mensagem = "Bolo não encontrado" });
                return Ok(bolos);

            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                { mensagem = "Erro ao obter o bolo", erro = ex.Message });

            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, BoloRequestViewModel request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var resultado = await _boloRepository.AtualizarAsync(id, request);

                if (!resultado)
                    return NotFound(new { mensagem = "Bolo não encontrado" });
                return NoContent();

            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                { mensagem = "Erro ao atualizar o bolo", erro = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(BoloRequestViewModel request)//requisito de cadastro de bolo
        {
            if (!ModelState.IsValid)// se model state não for valido, retorna bad request
                return BadRequest(ModelState);

            try
            {   // chama o método de cadastro do repositório, passando a request como parâmetro
                var bolo = await _boloRepository.CadastrarAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = bolo.Id }, bolo);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                { mensagem = "Erro ao cadastrar o bolo", erro = ex.Message });
            }

        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {// chama o método de remoção do repositório, passando o id como parâmetro
                var resultado = await _boloRepository.RemoverAsync(id);
                if (!resultado)
                    return NotFound(new { mensagem = "Bolo não encontrado" });

                return Ok(new { mensagem = "Bolo deletado com sucesso" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                { mensagem = "Erro ao excluir o bolo", erro = ex.Message });

            }
        }


} }
