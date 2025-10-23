using ageCalc.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tasks.models;

namespace tasks.services
{
    public class CountConsultas
    {
        // Sei que o documento pedia para que a função recebesse o total & o total de consultas realizadas
        // mas achei que manteria padrão cirar um método que verdadeiramente manipulasse dados de maneira
        // mais proxima de uma aplicação real. Então vou criar esses métodos que efetivamente operam uma
        // lista de consultas diversas.

        public int TotalConsultasRealizadas(List<Consulta> consultas)
        {
            // incrementando o ".Count" só onde "Completa" for true.
            return consultas.Count(item => item.Completa);
        }
        public float PorcentagemConclusao(int consultasConcluidas, int totalConsultas)
        {
            // Ao sacar que eu podia realizar o casting na função .Round já atualisei
            // na "PercentageDocPart" da classe "DocPart". São a mesma função
            return (float) Math.Round(((float)consultasConcluidas / (float)totalConsultas) * 100, 2);
        }
    }
}
