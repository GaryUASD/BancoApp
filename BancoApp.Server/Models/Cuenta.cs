namespace BancoApp.Server.Models
{
    public class Cuenta
    {
        public int Id { get; set; }
        public string NumeroCuenta { get; set; } = string.Empty;
        public decimal Saldo { get; set; }

        // Relación con transacciones
        public List<Transaccion> TransaccionesOrigen { get; set; } = new();
        public List<Transaccion> TransaccionesDestino { get; set; } = new();
    }
}
