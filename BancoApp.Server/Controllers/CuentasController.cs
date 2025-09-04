using Microsoft.AspNetCore.Mvc;
using BancoApp.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CuentasController : ControllerBase
    {
        private readonly BancoContexto _contexto;

        public CuentasController(BancoContexto contexto)
        {
            _contexto = contexto;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cuenta>>> GetCuentas()
        {
            return await _contexto.Cuentas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cuenta>> GetCuenta(int id)
        {
            var cuenta = await _contexto.Cuentas
                .Include(c => c.TransaccionesOrigen)
                .Include(c => c.TransaccionesDestino)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cuenta == null) return NotFound();
            return cuenta;
        }
    }
}
