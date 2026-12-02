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
    public class MovimentosController : ControllerBase
    {
        private readonly DataContext _context;

        public MovimentosController(DataContext context)
        {
            _context = context;
        }

        // Buscar movimento pelo Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSingle(int id)
        {
            try
            {
                Movimento? m = await _context.TB_MOVIMENTOS
                    .FirstOrDefaultAsync(mBusca => mBusca.Id == id);

                if (m == null)
                    return NotFound("Movimento não encontrado.");

                return Ok(m);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Buscar todos os movimentos
        [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
            try
            {
                List<Movimento> lista = await _context.TB_MOVIMENTOS
                    .ToListAsync();

                return Ok(lista);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Adicionar um movimento
        [HttpPost]
        public async Task<IActionResult> Add(Movimento novoMovimento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novoMovimento.NomeDoador))
                    throw new Exception("O nome do doador é obrigatório.");

                if (string.IsNullOrWhiteSpace(novoMovimento.Quantidade))
                    throw new Exception("A quantidade é obrigatória.");

                await _context.TB_MOVIMENTOS.AddAsync(novoMovimento);
                await _context.SaveChangesAsync();

                return Ok(novoMovimento.Id);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Atualizar um movimento
        [HttpPut]
        public async Task<IActionResult> Update(Movimento novoMovimento)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(novoMovimento.NomeDoador))
                    throw new Exception("O nome do doador é obrigatório.");

                if (string.IsNullOrWhiteSpace(novoMovimento.Quantidade))
                    throw new Exception("A quantidade é obrigatória.");

                _context.TB_MOVIMENTOS.Update(novoMovimento);
                int linhasAfetadas = await _context.SaveChangesAsync();

                return Ok(linhasAfetadas);
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message + " - " + ex.InnerException);
            }
        }

        // Excluir um movimento (os itens ligados a ele ficam sem movimento)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                Movimento? mRemover = await _context.TB_MOVIMENTOS
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (mRemover == null)
                    throw new Exception("Movimento não encontrado.");

                _context.TB_MOVIMENTOS.Remove(mRemover);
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
