using ageCalc.models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using tasks.models;
//6

namespace tasks.services
{
    public class DocPart
    {
        // Novamente decidi retornar um objeto mais complexo pra simular um uso real por uma aplicação maior.
        public Dictionary<int, int> NumberOfConsultasByProffessional(List <Consulta> consultas) // receberia uma List<Consulta> consultas
        {
            // A primeira vista pensei que teria que fazer a pesquisa por força bruta com "for loops".
            // Então pesquisei um pouco e encontrei uma solução com "Linq" e a partir deste exemplo
            // comecei a estudar essa ferramenta do C#.
            //usa Linq para agrupar em uma lista as consultas feitas por cada Profissional baseado no IdProfissional 
            var counts = consultas.GroupBy(item => item.IdProfissional) 
                            .Select(group => new { Value = group.Key, Count = group.Count() }) //
                            .ToList();
         
            Dictionary<int, int> partCount = new Dictionary<int, int>(); // cria o dicionário com o id do médico e participação do mesmo
            foreach (var item in counts)
            {
                partCount.Add(item.Value, item.Count);
            }

            return partCount; //dicionario
        }

        public string NameDocPart(List<Profissional> proficionais, int professionalId) // só pedindo o total para não ter que passar a lista toda
        {
            return proficionais.FirstOrDefault(o => o.Id == professionalId)?.Nome;
        }

        public float PercentageDocPart(int consultasRealizadas, int totalConsultas)
        {
            // estava retornando "0" ao usar ints então fui atrás de como C# fazia "Casting"
            // Não gostei de como o float foi mostrada adicionei o "Math.Round". Math.Round(value, 2);
            return (float) Math.Round(((float)consultasRealizadas / (float)totalConsultas) * 100, 2);
        }

        public int MostConsultas(Dictionary<int, int> docPart)
        {
            // solução usando Linq também onde já realizo a query pelo "KeyValuePair" com maior "value".
            //var mostConsultasIKvp = docPart.MaxBy(kvp => kvp.Value);
            // Não chequei por dublicatas nessa coleta, por uma questão de tempo, mas é
            // possível devolver uma lista dos profissionais que compartilhem o "Record" de consultas. 
            return docPart.MaxBy(kvp => kvp.Value).Key;
        }
            
    }
}
