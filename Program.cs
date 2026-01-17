using SistemaNomina2;
using System;

namespace SistemaNomina2
{
    class Program
    {
        static void Main()
        {
            int opcion;

            do
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE NOMINA ===");
                Console.WriteLine("1. Registrar empleado");
                Console.WriteLine("2. Ver reporte");
                Console.WriteLine("3. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        RegistrarEmpleado();
                        break;
                    case 2:
                        MostrarReporte();
                        break;
                }

            } while (opcion != 3);
        }

        static void RegistrarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("Seleccione tipo de empleado:");
            Console.WriteLine("1. Asalariado");
            Console.WriteLine("2. Por Horas");
            Console.WriteLine("3. Por Comisión");
            Console.WriteLine("4. Asalariado por Comisión");

            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido: ");
            string apellido = Console.ReadLine();

            Console.Write("Seguro Social: ");
            string seguro = Console.ReadLine();

            Empleado emp = null;

            switch (tipo)
            {
                case 1:
                    Console.Write("Salario semanal: ");
                    decimal salario = decimal.Parse(Console.ReadLine());
                    emp = new EmpleadoAsalariado(nombre, apellido, seguro, salario);
                    break;

                case 2:
                    Console.Write("Sueldo por hora: ");
                    decimal sueldoHora = decimal.Parse(Console.ReadLine());
                    Console.Write("Horas trabajadas: ");
                    int horas = int.Parse(Console.ReadLine());
                    emp = new EmpleadoPorHoras(nombre, apellido, seguro, sueldoHora, horas);
                    break;

                case 3:
                    Console.Write("Ventas: ");
                    decimal ventas = decimal.Parse(Console.ReadLine());
                    Console.Write("Tarifa comisión (ej: 0.10): ");
                    decimal tarifa = decimal.Parse(Console.ReadLine());
                    emp = new EmpleadoPorComision(nombre, apellido, seguro, ventas, tarifa);
                    break;

                case 4:
                    Console.Write("Salario base: ");
                    decimal salarioBase = decimal.Parse(Console.ReadLine());
                    Console.Write("Ventas: ");
                    decimal ventas2 = decimal.Parse(Console.ReadLine());
                    Console.Write("Tarifa comisión: ");
                    decimal tarifa2 = decimal.Parse(Console.ReadLine());
                    emp = new EmpleadoAsalariadoPorComision(nombre, apellido, seguro, salarioBase, ventas2, tarifa2);
                    break;
            }

            RepositorioEmpleados.Empleados.Add(emp);

            Console.WriteLine("Empleado registrado con éxito.");
            Console.ReadKey();
        }

        static void MostrarReporte()
        {
            Console.Clear();
            Console.WriteLine("=== REPORTE DE NOMINA ===");

            foreach (var emp in RepositorioEmpleados.Empleados)
            {
                Console.WriteLine($"{emp.Nombre} {emp.Apellido} | {emp.TipoEmpleado} | {emp.SeguroSocial} | Pago: {emp.CalcularPago():C}");
            }

            Console.ReadKey();
        }
    }
}
