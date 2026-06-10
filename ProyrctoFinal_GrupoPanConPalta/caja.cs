using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyrctoFinal_GrupoPanConPalta
{

    //Clase para estructurar cada movimiento económico.
    public class Movimiento
    {
        public string Tipo { get; set; }  // "INGRESO" (Venta) o "EGRESO" (Gasto)
        public string Detalle { get; set; } // Explicación del pago
        public double Monto { get; set; } // Dinero en soles.
    }

    public class Caja

       // Historial dinámico que almacena todos los movimientos del día.
    {
        public List<Movimiento> Historial { get; set; } = new List<Movimiento>();
        public double TotalVentas { get; private set; } = 0; // Acumulador de ingresos brutos.
        public double TotalCostos { get; private set; } = 0;// Acumulador del costo de la mercadería vendida.



        // Registra los montos cada vez que se cierra una venta exitosa.
        public void RegistrarVenta(double totalVenta, double costoTotal)
        {
            Historial.Add(new Movimiento { Tipo = "INGRESO", Detalle = "Venta de productos", Monto = totalVenta });
            TotalVentas += totalVenta; // Suma al dinero total en caja.
            TotalCostos += costoTotal; // Registra cuánto costó esa mercadería para calcular la ganancia real.
        }


        // Registra salidas de dinero (pagos, proveedores).
        public void RegistrarGasto(string detalle, double monto)
        {
            Historial.Add(new Movimiento { Tipo = "SALIDA", Detalle = detalle, Monto = monto });
        }

        public double CalcularGananciaNeta()
        {
            double egresosGastos = 0;

            // Recorre el historial sumando únicamente los egresos operativos.

            foreach (var m in Historial)
            {
                if (m.Tipo == "SALIDA") egresosGastos += m.Monto;
            }

            // FÓRMULA: Ventas Totales - Lo que costó la mercadería - Gastos extra del negocio.

            return TotalVentas - TotalCostos - egresosGastos;
        }
    }
}
