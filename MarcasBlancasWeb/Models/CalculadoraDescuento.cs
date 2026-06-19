namespace MarcasBlancasWeb.Models
{
    public class CalculadoraDescuento
    {
        public decimal CalcularPrecio(decimal precioOriginal, string categoria)
        {
            if (categoria.ToLower() == "bebida" || categoria.ToLower() == "lacteo")
                return precioOriginal * 0.55m; // 45% de descuento
            else if (categoria.ToLower() == "postre")
                return precioOriginal * 0.50m; // 50% de descuento
                
            return precioOriginal;
        }
    }
}