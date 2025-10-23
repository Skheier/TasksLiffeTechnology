using ageCalc.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tasks.services
{
    public class AmountCalc
    {
        public int ConvenioCount(List<Consulta> consultas)
        {
            // A mesma operação de contagem usada em outras.
            return consultas.Count(item => item.Convenio);
        }

        public decimal TotalCalc(List<Consulta> consultas)
        {
            // Loop somando um valor são a base de uma "ULA".
            decimal total = 0;
            foreach (Consulta c in consultas)
            {
                total += c.Valor;
            }
            return total;
        }
        public decimal MediaAtendimentoCalc(decimal valorTotal , int totalConsultas)
        {
            //fiquei apreencivo de arredondar mas entendo isso com suficiente
            //margem de erro que médias tem, acho que é seguro
            return Math.Round( valorTotal / totalConsultas, 2);
        }
    }
}
