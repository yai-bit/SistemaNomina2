using SistemaNomina2;

namespace SistemaNomina2
{
    public class EmpleadoAsalariadoPorComision : Empleado
    {
        public decimal SalarioBase { get; set; }
        public decimal Ventas { get; set; }
        public decimal TarifaComision { get; set; }

        public EmpleadoAsalariadoPorComision(string nombre, string apellido, string seguroSocial,
                                             decimal salarioBase, decimal ventas, decimal tarifa)
            : base(nombre, apellido, seguroSocial, "Asalariado por Comisión")
        {
            SalarioBase = salarioBase;
            Ventas = ventas;
            TarifaComision = tarifa;
        }

        public override decimal CalcularPago()
        {
            return SalarioBase + (Ventas * TarifaComision);
        }
    }
}
