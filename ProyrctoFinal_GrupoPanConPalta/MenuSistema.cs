using ProyrctoFinal_GrupoPanConPalta;
using System;
using System.Collections.Generic;
using Trabajo_Final_Fundamentos_Programación;

namespace Trabajo_Final_Fundamentos_Programación
{
    public class MenuSistema
    {

        //CSe crea un solo almacén, una caja y una impresora para todo el ciclo de vida del programa.
        private Almacen almacen = new Almacen();
        private Caja caja = new Caja();
        private ImpresoraTicket impresora = new ImpresoraTicket();

        public void MostrarMenu()
        {
            while (true) // Bucle infinito para mantener el programa vivo hasta que el usuario decida salir.
            {
                Console.WriteLine("\n═════════════════════════════════════════");
                Console.WriteLine("   SISTEMA DE GESTIÓN LIBRERÍA (CON DICCIONARIOS)");
                Console.WriteLine("═════════════════════════════════════════");
                Console.WriteLine("  1. Nueva Venta (Búsqueda por Diccionario)");
                Console.WriteLine("  2. Ver Alertas e Informe Financiero");
                Console.WriteLine("  3. Registrar Gasto Operativo");
                Console.WriteLine("  0. Salir");
                Console.WriteLine("=========================================");
                Console.Write("Seleccione Acción: ");

                switch (Console.ReadLine()) // Evalúa la opción digitada
                { 
                    case "1": ProcesarVentaRapida(); break;
                    case "2": impresora.MostrarReporteGerencial(almacen, caja); break;
                    case "3": RegistrarGasto(); break;
                    case "0": return;
                    default: Console.WriteLine("Opción inválida."); break;
                }
            }
        }

        private void ProcesarVentaRapida()
        {
            Console.Clear();
            Console.WriteLine("--- PUNTO DE VENTA (BÚSQUEDA EN MILISEGUNDOS) ---");
            Console.Write("DNI del Cliente: ");
            string dni = Console.ReadLine();
            Console.Write("Nombre del Cliente: ");
            string cliente = Console.ReadLine().ToUpper();

            List<Producto> carrito = new List<Producto>(); // Lista temporal para guardar lo que compra este cliente.
            double totalVenta = 0;
            double costoTotalVenta = 0;

            while (true)
            {
                Console.Write("\nIngrese Código de Producto (o 'FIN' para cobrar): ");
                string codigo = Console.ReadLine();
                if (codigo.Equals("FIN", StringComparison.OrdinalIgnoreCase)) break; // Rompe el bucle si digita FIN

                // BÚSQUEDA DIRECTA EN EL DICCIONARIO DEL ALMACÉN
                Producto prodInventario = almacen.BuscarPorCodigo(codigo);

                if (prodInventario == null)
                {
                    Console.WriteLine("¡El código no existe en el Diccionario del inventario!");
                    continue;
                }


                // LOGÍSTICA EN TIEMPO REAL: Muestra el anaquel en pantalla al cajero instantáneamente
                Console.WriteLine($"[LOGÍSTICA] Ubicación en Anaquel: >> {prodInventario.UbicacionAnaquel} <<");
                Console.WriteLine($"Producto: {prodInventario.Descripcion} | Stock: {prodInventario.StockActual}");

                Console.Write("Cantidad a vender: ");
                int cant = Convert.ToInt32(Console.ReadLine());


                // Validación de Reglas de Negocio (No vender lo que no hay)
                if (cant > prodInventario.StockActual)
                {
                    Console.WriteLine("Error: Stock insuficiente.");
                    continue;
                }

                // DESCUENTO AUTOMÁTICO DE INVENTARIO
                prodInventario.StockActual -= cant;

                Producto prodCarrito = new Producto
                {
                    Descripcion = prodInventario.Descripcion,
                    Cantidad = cant,
                    PrecioVenta = prodInventario.PrecioVenta
                };

                carrito.Add(prodCarrito);
                totalVenta += prodInventario.PrecioVenta * cant; // Suma el precio público
                costoTotalVenta += prodInventario.PrecioCosto * cant; // Suma el precio costo para la caja
            }

            // Si el carrito tiene productos, ejecuta la impresión y guarda el flujo monetario
            if (carrito.Count > 0)
            {
                impresora.ImprimirBoleta(cliente, dni, carrito, totalVenta);
                caja.RegistrarVenta(totalVenta, costoTotalVenta);
            }
        }

        private void RegistrarGasto()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRO DE EGRESOS ---");
            Console.Write("Concepto del Gasto: ");
            string detalle = Console.ReadLine();
            Console.Write("Monto S/: ");
            double monto = Convert.ToDouble(Console.ReadLine());

            caja.RegistrarGasto(detalle, monto); // Lo manda a guardar al historial de la caja
            Console.WriteLine("Gasto registrado con éxito.");
        }
    }
}