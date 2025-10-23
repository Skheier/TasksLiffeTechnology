using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//9

namespace tasks.services
{
    public class Discount
    {
        //o ideal era que esse método estivesse já inserido na classe "consulta", assim já guardando a
        // regra de negócio em uma classe fundamental. A classe "Convenio" guardaria seu valor
        // e o id do convenio estaria acessível para a classe "Consulta" pela classe "Paciente".
        public Decimal CalcDiscount(Decimal valorConsulta, int discount)
        {
            // Deixando isso de lado, nessa abstração o calculo da função é extremamente simples
            // Usando um "throw exception" só por teste.
            if (discount < 1){
                throw new ArgumentOutOfRangeException(nameof(discount), "O Disconto não pode ser zero ou negativo!");
            }

            return valorConsulta - ( valorConsulta * ( (decimal)discount/100) );
        }
    }
}
