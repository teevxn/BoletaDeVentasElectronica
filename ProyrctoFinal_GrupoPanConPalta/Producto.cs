using System;

namespace Trabajo_Final_Fundamentos_Programación
{
    public class Producto
    {
        public string Codigo { get; set; } // Código único de producto, clave para el diccionario
        public string Descripcion { get; set; } // Nombre del artículo (ej: "CORRECTOR LIQUIDO").
        public string UnidadMedida { get; set; } // Cómo se vende (UND, KG).
        public double PrecioCosto { get; set; } // Lo que nos costó comprarlo (para calcular ganancia real).
        public double PrecioVenta { get; set; } // Precio al público.
        public int StockActual { get; set; } // Cantidad disponible en estantes.
        public int StockMinimo { get; set; } // Límite de seguridad para saber cuándo comprar más.
        public string UbicacionAnaquel { get; set; } // Ubicación física exacta (Soluciona el desorden en tienda).
        public DateTime FechaIngreso { get; set; } // Cuándo llegó el producto.
        public int Cantidad { get; set; } // Cuántas unidades está llevando el cliente en su boleta actual.
    }
}