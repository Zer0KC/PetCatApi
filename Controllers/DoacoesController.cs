using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PetCatApi.Data;
using PetCatApi.Models;

namespace PetCatApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class DoacoesController : ControllerBase
    {
        private readonly DataContext _context;

        public DoacoesController(DataContext context)
        {
            _context = context;
        }

        // Buscar doação pelo Id (traz os itens da doação)
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSingle(int id)
        {
            try
            {
                Doacao? d = await _context.TB_DOACOES
                    .Include(i => i.Itens)
                    .FirstOrDefaultAsync(dBusca => dBusca.Id == id);

                if (d == null)
                    return NotFound("Doação não encontrada.");

                return Ok(d);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Buscar todas as doações
        [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
            try
            {
                List<Doacao> lista = await _context.TB_DOACOES
                    .ToListAsync();

                return Ok(lista);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Adicionar uma doação
        [HttpPost]
        public async Task<IActionResult> Add(Doacao novaDoacao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novaDoacao.EnderecoDoador))
                    throw new Exception("O endereço do doador é obrigatório.");

                if (novaDoacao.DataPrevisao != null && novaDoacao.DataPrevisao.Value.Date < DateTime.Today)
                    throw new Exception("A data de previsão não pode ser anterior a hoje.");

                await _context.TB_DOACOES.AddAsync(novaDoacao);
                await _context.SaveChangesAsync();

                return Ok(novaDoacao.Id);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Atualizar uma doação
        [HttpPut]
        public async Task<IActionResult> Update(Doacao novaDoacao)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novaDoacao.EnderecoDoador))
                    throw new Exception("O endereço do doador é obrigatório.");

                _context.TB_DOACOES.Update(novaDoacao);
                int linhasAfetadas = await _context.SaveChangesAsync();

                return Ok(linhasAfetadas);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Excluir uma doação (os itens dela são excluídos junto)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                Doacao? dRemover = await _context.TB_DOACOES
                    .FirstOrDefaultAsync(d => d.Id == id);

                if (dRemover == null)
                    throw new Exception("Doação não encontrada.");

                _context.TB_DOACOES.Remove(dRemover);
                int linhasAfetadas = await _context.SaveChangesAsync();

                return Ok(linhasAfetadas);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }
    }
}
