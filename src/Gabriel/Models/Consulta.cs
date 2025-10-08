using System;

namespace Gabriel.Models
{
    public class Consulta
    {
        public int Id { get; set; }
        public int PacienteId { get; set; }
        public Paciente? Paciente { get; set; }
        public int MedicoId { get; set; }
        public Medico? Medico { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public bool Pago { get; set; }
    }
}
