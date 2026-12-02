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
    public class ItensController : ControllerBase
    {
        private readonly DataContext _context;

        public ItensController(DataContext context)
        {
            _context = context;
        }

        // Buscar item pelo Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSingle(int id)
        {
            try
            {
                Item? i = await _context.TB_ITENS
                    .Include(m => m.Movimento)
                    .FirstOrDefaultAsync(iBusca => iBusca.Id == id);

                if (i == null)
                    return NotFound("Item não encontrado.");

                return Ok(i);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Buscar todos os itens
        [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
            try
            {
                List<Item> lista = await _context.TB_ITENS
                    .ToListAsync();

                return Ok(lista);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Buscar os itens de uma doação
        [HttpGet("GetByDoacao/{doacaoId}")]
        public async Task<IActionResult> GetByDoacao(int doacaoId)
        {
            try
            {
                List<Item> lista = await _context.TB_ITENS
                    .Include(m => m.Movimento)
                    .Where(i => i.DoacaoId == doacaoId)
                    .ToListAsync();

                return Ok(lista);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Adicionar um item
        [HttpPost]
        public async Task<IActionResult> Add(Item novoItem)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novoItem.QuantidadePrevista))
                    throw new Exception("A quantidade prevista é obrigatória.");

                Doacao? d = await _context.TB_DOACOES
                    .FirstOrDefaultAsync(x => x.Id == novoItem.DoacaoId);

                if (d == null)
                    throw new Exception("Não existe doação com o Id informado.");

                if (novoItem.MovimentoId != null)
                {
                    Movimento? m = await _context.TB_MOVIMENTOS
                        .FirstOrDefaultAsync(x => x.Id == novoItem.MovimentoId);

                    if (m == null)
                        throw new Exception("Não existe movimento com o Id informado.");
                }

                await _context.TB_ITENS.AddAsync(novoItem);
                await _context.SaveChangesAsync();

                return Ok(novoItem.Id);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Atualizar um item
        [HttpPut]
        public async Task<IActionResult> Update(Item novoItem)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novoItem.QuantidadePrevista))
                    throw new Exception("A quantidade prevista é obrigatória.");

                Doacao? d = await _context.TB_DOACOES
                    .FirstOrDefaultAsync(x => x.Id == novoItem.DoacaoId);

                if (d == null)
                    throw new Exception("Não existe doação com o Id informado.");

                _context.TB_ITENS.Update(novoItem);
                int linhasAfetadas = await _context.SaveChangesAsync();

                return Ok(linhasAfetadas);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Excluir um item
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                Item? iRemover = await _context.TB_ITENS
                    .FirstOrDefaultAsync(i => i.Id == id);

                if (iRemover == null)
                    throw new Exception("Item não encontrado.");

                _context.TB_ITENS.Remove(iRemover);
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
