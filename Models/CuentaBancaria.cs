namespace BancoApi.Models
{
    public class CuentaBancaria
    {
        public int Id { get; set; }
        public string Titular { get; set; } = string.Empty;
        public string NumeroCuenta { get; set; } = string.Empty;
        public decimal Saldo { get; set; }

        public CuentaBancaria(int id, string titular, string numeroCuenta, decimal saldo)
        {
            Id = id;
            Titular = titular;
            NumeroCuenta = numeroCuenta;
            Saldo = saldo;
        }
    }
}

