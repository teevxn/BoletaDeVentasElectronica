using System;
using System.Collections.Generic;
using System.Linq;
using Trabajo_Final_Fundamentos_Programación;

namespace Trabajo_Final_Fundamentos_Programación
{
    public class Almacen
    {
        //Esta clase controla el stock físico del negocio utilizando un diccionario para búsquedas veloces.
        public Dictionary<string, Producto> Inventario { get; set; } = new Dictionary<string, Producto>(StringComparer.OrdinalIgnoreCase);

        // StringComparer.OrdinalIgnoreCase hace que no importe si escribes "p01" o "P01" mayuscula o minuscula.


        public Almacen()
        {
            // CONSTRUCTOR: Se ejecuta al iniciar el sistema para precargar datos de prueba.
            Inventario.Add("P01", new Producto { Codigo = "P01", Descripcion = "GOMA LI250ML", UnidadMedida = "UND", PrecioCosto = 2.00, PrecioVenta = 3.50, StockActual = 15, StockMinimo = 5, UbicacionAnaquel = "Sector A - Fila 2", FechaIngreso = DateTime.Now.AddMonths(-4) });
            Inventario.Add("P02", new Producto { Codigo = "P02", Descripcion = "CORRECTOR LIQUIDO", UnidadMedida = "UND", PrecioCosto = 1.50, PrecioVenta = 2.80, StockActual = 3, StockMinimo = 6, UbicacionAnaquel = "Sector A - Fila 1", FechaIngreso = DateTime.Now.AddMonths(-1) });
            Inventario.Add("P03", new Producto { Codigo = "P03", Descripcion = "CARTULINA DUPLEX", UnidadMedida = "UND", PrecioCosto = 0.80, PrecioVenta = 1.50, StockActual = 40, StockMinimo = 10, UbicacionAnaquel = "Sector B - Fila 3", FechaIngreso = DateTime.Now.AddMonths(-5) });
        }

        // MÉTODO DE BÚSQUEDA 
        public Producto BuscarPorCodigo(string codigo)
        {
            // TryGetValue busca la clave directamente en memoria.

            if (Inventario.TryGetValue(codigo, out Producto productoEncontrado)) // Si existe, nos devuelve el producto con todos sus datos.
            {
                return productoEncontrado;
            }
            return null; // Si no existe, devuelve vacío.
        }

        // REPORTE DE ALERTAS
        public List<Producto> ObtenerProductosEnRiesgo()
        {
            // Filtra los valores del diccionario (.Values) cuya fecha de ingreso sea mayor a 90 días (3 meses).
            return Inventario.Values.Where(p => (DateTime.Now - p.FechaIngreso).Days > 90).ToList();
        }
        // REPORTE DE ALERTAS: REPOSICIÓN DE STOCK
        public List<Producto> ObtenerProductosPorReponer()
        {
         // Filtra los productos cuyo StockActual sea menor o igual al StockMinimo configurado.
            return Inventario.Values.Where(p => p.StockActual <= p.StockMinimo).ToList();
        }
    }
}