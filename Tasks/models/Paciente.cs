using System;

namespace tasks.models
{
    public class Paciente
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }
        public string Endereco { get; set; } // Possivel abistrair pra uma classe própria
        public string Convenio { get; set; } // Necessário abistrair pra uma classe propria
    
    }
}
