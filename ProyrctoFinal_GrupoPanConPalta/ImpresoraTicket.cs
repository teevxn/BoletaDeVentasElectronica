using ProyrctoFinal_GrupoPanConPalta;
using System;
using System.Collections.Generic;
using Trabajo_Final_Fundamentos_Programación;
using static ProyrctoFinal_GrupoPanConPalta.Caja;

namespace Trabajo_Final_Fundamentos_Programación
{
    public class ImpresoraTicket
    {
        // DIBUJA LA BOLETA ESTILO SUNATxd
        public void ImprimirBoleta(string cliente, string dni, List<Producto> carrito, double total)
        {
            Console.Clear();  // Limpia la pantalla para simular la impresión limpia de un ticket.
            Console.WriteLine("       De: Azañero Velásquez Steven");
            Console.WriteLine("           RUC: 10099847871");
            Console.WriteLine("           Ca. Santa Martha ");
            Console.WriteLine("    SAN MARTIN DE PORRES - LIMA - LIMA");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("      BOLETA DE VENTA ELECTRONICA");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"CLIENTE: {cliente}   DNI: {dni}");
            Console.WriteLine($"FECHA  : {DateTime.Now:dd/MM/yyyy HH:mm}");
            Console.WriteLine("==========================================");
            //alinea los texto
            Console.WriteLine($"{"Cant",-5} {"Descripcion",-18} {"P.Unit",8} {"Total",8}");
            Console.WriteLine("==========================================");


            // Bucle que recorre los productos comprados (carrito) e imprime sus filas.
            foreach (var p in carrito)
            {
                double sub = p.PrecioVenta * p.Cantidad;
                Console.WriteLine($"{p.Cantidad,-5} {p.Descripcion,-18} {p.PrecioVenta,8:F2} {sub,8:F2}");
            }

            Console.WriteLine("==========================================");
            // CÁLCULOS TRIBUTARIOS PERUANOS (IGV 18%)
            double opGravada = total / 1.18;
            double igv = opGravada * 0.18;
            Console.WriteLine($"{"OP. GRAVADA:",-30} S/ {opGravada,6:F2}");
            Console.WriteLine($"{"I.G.V. (18%):",-30} S/ {igv,6:F2}");
            Console.WriteLine($"{"TOTAL A PAGAR:",-30} S/ {total,6:F2}");
            Console.WriteLine("==========================================");
            Console.WriteLine("GRACIAS POR SU COMPRA");
            Console.WriteLine("==========================================");
        }



        public void MostrarReporteGerencial(Almacen almacen, Caja caja)
        // MUESTRA EL CUADRO DE CONTROL PARA EL DUEÑO
        {
            Console.Clear();
            Console.WriteLine("==================================================");
            Console.WriteLine("      REPORTE DE CONTROL ESTADÍSTICO Y FINANZAS   ");
            Console.WriteLine("==================================================");
            Console.WriteLine($" ► Ingresos Totales por Ventas : S/ {caja.TotalVentas:F2}");
            Console.WriteLine($" ► Ganancia Neta Real Estimada : S/ {caja.CalcularGananciaNeta():F2}");
            Console.WriteLine("--------------------------------------------------");

            Console.WriteLine("\n [ALERTA] BAJA ROTACIÓN (RIESGO DE SECADO/DEFORMACIÓN):");
            var enRiesgo = almacen.ObtenerProductosEnRiesgo();
            if (enRiesgo.Count == 0) Console.WriteLine("   Ninguno por el momento.");
            foreach (var p in enRiesgo)
            {
                Console.WriteLine($"   • {p.Descripcion} ({p.UbicacionAnaquel}) -> {(DateTime.Now - p.FechaIngreso).Days} días guardado.");
            }

            Console.WriteLine("\n [REPOSICIÓN] PRODUCTOS POR AGOTARSE (STOCK MÍNIMO):");
            var porReponer = almacen.ObtenerProductosPorReponer();
            if (porReponer.Count == 0) Console.WriteLine("   Inventario óptimo.");
            foreach (var p in porReponer)
            {
                Console.WriteLine($"   • {p.Descripcion} -> Stock: {p.StockActual} (Mínimo: {p.StockMinimo})");
            }
            Console.WriteLine("==================================================");
        }
    }

}