using Data;
using DTO.Donos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model;

namespace Controllers
{
    [ApiController]
    [Route("api/donos")]
    public class DonosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public DonosController(AppDbContext context)
        {
            _context = context;
        }

        private static DonoResponseDto ParaDto(Dono dono)
        {
            return new DonoResponseDto
            {
                Id = dono.Id,
                Nome = dono.Nome,
                Telefone = dono.Telefone
            };
        }

        //[HttpGet]
        //public async Task<ActionResult<List<DonoResponseDto>>> Listar(int pagina = 1, int tamanho = 10)
        //{
        //    List<Dono> donos = await _context.Donos.ToListAsync();
        //    List<DonoResponseDto> res = new List<DonoResponseDto>();

        //    foreach(Dono dono in donos)
        //    {
        //        res.Add(ParaDto(dono));
        //    }
        //    return Ok(res);

        //}

        [HttpGet]
        public async Task<ActionResult<List<DonoResponseDto>>> Listar(int pagina = 1, int tamanho = 10)
        {
            if (pagina < 1) pagina = 1;
            if (tamanho < 1 || tamanho > 50) tamanho = 10;

            List<Dono> donos = await _context.Donos
                .AsNoTracking()
                .OrderBy(d => d.Nome)
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .ToListAsync();

            List<DonoResponseDto> res = new List<DonoResponseDto>();

            foreach (Dono dono in donos)
            {
                res.Add(ParaDto(dono));
            }
            return Ok(res);

        }
        [HttpPost]
        public async Task<ActionResult<DonoResponseDto>> Cadastrar(DonoRequestDto dto)
        {
            Dono dono = new Dono
            {
                Nome = dto.Nome.Trim(),
                Telefone = dto.Telefone?.Trim()
            };

            _context.Donos.Add(dono);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(BuscarPorId), new { id = dono.Id }, ParaDto(dono));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DonoResponseDto>> BuscarPorId(int id)
        {
            Dono? dono = await _context.Donos
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);

            if (dono == null)
                return NotFound();

            return Ok(ParaDto(dono));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, DonoRequestDto dto)
        {
            Dono? dono = await _context.Donos.FindAsync(id);

            if(dono == null)
                return NotFound();

            dono.Nome = dto.Nome.Trim();
            dono.Telefone = dto.Telefone?.Trim();

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            Dono? dono = await _context.Donos.FindAsync(id);

            if (dono == null)
                return NotFound();

            bool temAnimais = await _context.Animais.AnyAsync(a => a.DonoId == id);
            if (temAnimais)
                return Conflict("Não é possivel excluir um dono que possui animais cadastrados");

            _context.Donos.Remove(dono);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}
