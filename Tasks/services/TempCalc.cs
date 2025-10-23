using System;
//5

namespace tasks.services
{
    public class tempCalc
    {
        public string Status(float temperaturaC)
        {
            switch (temperaturaC)
            { // no mesmo modelo usado pelo calculo do "IMC"
                case < 36f:
                    return "Hipotermia"; // sem devolver o valor pois seria o mesmo recebido pela função.
                case < 37.5f:
                    return "Normal";
                case < 38.6f:
                    return "Febre leve";
                default:
                    return "Febre alta";
            }
        }
        /*
         * https://semiologiamedica.ufop.br/temperatura-corporal
             - Febre leve ou febrícula ou subfebril: até 37,5°C

            - Febre moderada : 37,5 a 38,5°C

            - Febre alta ou elevada: acima de 38,5°C

             * Depende da causa e da capacidade de reação do organismo 
         */
    }
}
