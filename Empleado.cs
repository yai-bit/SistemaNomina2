using System;

namespace SistemaNomina2
{
    public abstract class Empleado
    {
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string SeguroSocial { get; set; }
        public string TipoEmpleado { get; set; }

        public Empleado(string nombre, string apellido, string seguroSocial, string tipoEmpleado)
        {
            Nombre = nombre;
            Apellido = apellido;
            SeguroSocial = seguroSocial;
            TipoEmpleado = tipoEmpleado;
        }

        public abstract decimal CalcularPago();
    }
}

