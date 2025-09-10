using Microsoft.AspNetCore.Mvc;
using BancoApi.Services;

namespace BancoApi.Controllers
{
    [ApiController]
    [Route("api/cuentas")]
    public class CuentasController : ControllerBase
    {
        private readonly CuentaService _service = new();

        public CuentasController()
        {
            // No se recibe nada por parámetro, se crea la instancia aquí
        }

        [HttpGet]
        public IActionResult GetCuentas()
        {
            var cuentas = _service.ObtenerCuentas();
            return Ok(cuentas);
        }

        [HttpGet("{numeroCuenta}")]
        public IActionResult GetCuenta(string numeroCuenta)
        {
            var cuenta = _service.ObtenerCuentaPorNumero(numeroCuenta);
            if (cuenta == null)
                return NotFound("Cuenta no encontrada");

            return Ok(cuenta);
        }

        public class TransaccionRequest
        {
            public string NumeroCuenta { get; set; } = string.Empty;
            public decimal Monto { get; set; }
        }

        [HttpPost("depositar")]
        public IActionResult Depositar([FromBody] TransaccionRequest request)
        {
            if (_service.Depositar(request.NumeroCuenta, request.Monto))
                return Ok("Depósito exitoso");

            return BadRequest("Error en el depósito");
        }

        [HttpPost("retirar")]
        public IActionResult Retirar([FromBody] TransaccionRequest request)
        {
            if (_service.Retirar(request.NumeroCuenta, request.Monto))
                return Ok("Retiro exitoso");

            return BadRequest("Error en el retiro");
        }
    }
}
