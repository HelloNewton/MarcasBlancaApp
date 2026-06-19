using Xunit;
using MarcasBlancasWeb.Models;

namespace MarcasBlancasWeb.Tests
{
    public class CalculadoraDescuentoTests
    {
        [Fact]
        public void ValidarDescuentoBebidas_DeberiaAplicar45Porciento()
        {
            var calculadora = new CalculadoraDescuento();
            decimal precio = calculadora.CalcularPrecio(100.0m, "bebida");
            Assert.Equal(55.0m, precio);
        }

        [Fact]
        public void ValidarDescuentoPostres_DeberiaAplicar50Porciento()
        {
            var calculadora = new CalculadoraDescuento();
            decimal precio = calculadora.CalcularPrecio(20.0m, "postre");
            Assert.Equal(10.0m, precio);
        }
    }
}