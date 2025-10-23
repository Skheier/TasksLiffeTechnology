using System;

namespace ageCalc.models
{
    public class Consulta
    {
        public int Id { get; set; }
        public int IdProfissional { get; set; }
        public int IdPaciente { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public bool Convenio {  get; set; }
        public bool Completa { get; set; }

    }
}
