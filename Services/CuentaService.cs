using System.Collections.Generic;
using System.Linq;
using BancoApi.Models;

namespace BancoApi.Services
{
    public class CuentaService
    {
        private static readonly List<CuentaBancaria> cuentas = new()
        {
            new CuentaBancaria(1, "Valentina Camacho", "1234567890", 1000m),
            new CuentaBancaria(2, "Juan Perez", "0987654321", 2500m),
            new CuentaBancaria(3, "Maria Gomez", "1122334455", 500m)
        };

        public List<CuentaBancaria> ObtenerCuentas() => cuentas;

        public CuentaBancaria? ObtenerCuentaPorNumero(string numeroCuenta) =>
            cuentas.FirstOrDefault(c => c.NumeroCuenta == numeroCuenta);

        public bool Depositar(string numeroCuenta, decimal monto)
        {
            var cuenta = ObtenerCuentaPorNumero(numeroCuenta);
            if (cuenta == null || monto <= 0)
                return false;

            cuenta.Saldo += monto;
            return true;
        }

        public bool Retirar(string numeroCuenta, decimal monto)
        {
            var cuenta = ObtenerCuentaPorNumero(numeroCuenta);
            if (cuenta == null || monto <= 0 || cuenta.Saldo < monto)
                return false;

            cuenta.Saldo -= monto;
            return true;
        }
    }
}
