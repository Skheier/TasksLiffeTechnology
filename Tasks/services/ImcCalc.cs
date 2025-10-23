using System;
//1

namespace tasks.services
{
    public class ImcCalc
    {
        public string Calc(float pesoKg, float alturaM)
        {
            if (pesoKg <= 0 || alturaM <= 0)
            {
                return "Dados Inválidos!";
            }
            //pesoKg = 90.7f; alturaM = 1.70f; //valores teste
            float imc = pesoKg / (alturaM * alturaM); //não consumi a potência, só multipliquei pelo mesmo.

            switch(imc){ //nada mais pratico que um switch case...
                case < 18.5f:
                    return $"Abaixo do peso, imc: {imc}";
                case < 24.9f:
                    return $"Peso normal, imc: {imc}";
                case < 29.9f:
                    return $"Sobrepeso, imc: {imc}";
                case < 34.9f:
                    return $"Obesidade grau I, imc: {imc}";
                case < 39.9f:
                    return $"Obesidade grau II, imc: {imc}";
                default: //todas as possibilidades estressadas default poupa uma comparação.
                    return "Obesidade grau III, imc: " + imc.ToString(); //só pra brincar com a linguagem
            }
        }

    }
}
