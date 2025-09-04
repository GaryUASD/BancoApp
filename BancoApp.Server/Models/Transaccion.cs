namespace BancoApp.Server.Models
{
    public class Transaccion
    {
        public int Id { get; set; }
        public int CuentaOrigenId { get; set; }
        public int CuentaDestinoId { get; set; }
        public decimal Monto { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;

        // Navegación
        public Cuenta? CuentaOrigen { get; set; }
        public Cuenta? CuentaDestino { get; set; }
    }
}
