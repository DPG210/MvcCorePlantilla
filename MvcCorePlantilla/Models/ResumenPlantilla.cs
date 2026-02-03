namespace MvcCorePlantilla.Models
{
    public class ResumenPlantilla
    {
        public int Empleados { get; set; }
        public int MaxSalario { get; set; }
        public double MedSalario { get; set; }
        public List<Trabajador> Plantilla { get; set; }
    }
}
