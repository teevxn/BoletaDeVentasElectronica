using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trabajo_Final_Fundamentos_Programación;

namespace ProyectoFinal_GrupoPanConPalta
{

    class Program
    {
        static void Main(string[] args)
        {
            // Creamos el objeto controlador del sistema
            MenuSistema sistema = new MenuSistema();
            sistema.MostrarMenu();
        }
    }
}
