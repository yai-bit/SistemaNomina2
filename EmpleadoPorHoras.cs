namespace SistemaNomina2
{
    public class EmpleadoPorHoras : Empleado
    {
        public decimal SueldoHora { get; set; }
        public int HorasTrabajadas { get; set; }

        public EmpleadoPorHoras(string nombre, string apellido, string seguroSocial,
                                decimal sueldoHora, int horas)
            : base(nombre, apellido, seguroSocial, "Por Horas")
        {
            SueldoHora = sueldoHora;
            HorasTrabajadas = horas;
        }

        public override decimal CalcularPago()
        {
            return SueldoHora * HorasTrabajadas;
        }
    }
}
