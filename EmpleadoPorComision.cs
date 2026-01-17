namespace SistemaNomina2
{
    public class EmpleadoPorComision : Empleado
    {
        public decimal Ventas { get; set; }
        public decimal TarifaComision { get; set; }

        public EmpleadoPorComision(string nombre, string apellido, string seguroSocial,
                                   decimal ventas, decimal tarifa)
            : base(nombre, apellido, seguroSocial, "Por Comisión")
        {
            Ventas = ventas;
            TarifaComision = tarifa;
        }

        public override decimal CalcularPago()
        {
            return Ventas * TarifaComision;
        }
    }
}

