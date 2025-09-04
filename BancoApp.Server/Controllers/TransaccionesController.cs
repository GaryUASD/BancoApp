using Microsoft.AspNetCore.Mvc;
using BancoApp.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace BancoApp.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransaccionesController : ControllerBase
    {
        private readonly BancoContexto _contexto;

        public TransaccionesController(BancoContexto contexto)
        {
            _contexto = contexto;
        }

        [HttpGet("cuenta/{cuentaId}")]
        public async Task<ActionResult<IEnumerable<Transaccion>>> GetTransacciones(int cuentaId)
        {
            return await _contexto.Transacciones
                .Where(t => t.CuentaOrigenId == cuentaId || t.CuentaDestinoId == cuentaId)
                .ToListAsync();
        }

        [HttpPost("transferir")]
        public async Task<ActionResult> Transferir(int origenId, int destinoId, decimal monto)
        {
            var cuentaOrigen = await _contexto.Cuentas.FindAsync(origenId);
            var cuentaDestino = await _contexto.Cuentas.FindAsync(destinoId);

            if (cuentaOrigen == null || cuentaDestino == null) return NotFound("Cuenta no encontrada");
            if (cuentaOrigen.Saldo < monto) return BadRequest("Saldo insuficiente");

            cuentaOrigen.Saldo -= monto;
            cuentaDestino.Saldo += monto;

            var transaccion = new Transaccion
            {
                CuentaOrigenId = origenId,
                CuentaDestinoId = destinoId,
                Monto = monto
            };

            _contexto.Transacciones.Add(transaccion);
            await _contexto.SaveChangesAsync();

            return Ok("Transferencia realizada correctamente");
        }
    }
}
