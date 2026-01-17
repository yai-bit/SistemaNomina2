namespace SistemaNomina2
{
    public class EmpleadoAsalariado : Empleado
    {
        public decimal SalarioSemanal { get; set; }

        public EmpleadoAsalariado(string nombre, string apellido, string seguroSocial, decimal salarioSemanal)
            : base(nombre, apellido, seguroSocial, "Asalariado")
        {
            SalarioSemanal = salarioSemanal;
        }

        public override decimal CalcularPago()
        {
            return SalarioSemanal;
        }
    }
}

