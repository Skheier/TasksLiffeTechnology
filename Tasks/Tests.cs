using ageCalc.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using tasks.models;
using tasks.services;

namespace tasks
{
    public class Tests
    {
        // Criei a indireção da classe tests pra ficar mais fácil de apresentar cada Task
        // Já que o C# tem um ponto único de entrada fica mais facil só chamar cada teste pela
        // classe "Tests" na "Program.cs".
        // Estes testes simulam código cliente de qualquer natureza que utilize estas funções.

        List<Consulta> consultas = new List<Consulta>
        {
            new Consulta { Id = 1, IdPaciente = 12, IdProfissional = 1, Completa = true, Convenio = true, Data = new DateTime(2025, 10, 22), Valor = 90.12m },
            new Consulta { Id = 2, IdPaciente = 7, IdProfissional = 2, Completa = true, Convenio = false, Data = new DateTime(2025, 10, 22), Valor = 100.12m },
            new Consulta { Id = 3, IdPaciente = 1, IdProfissional = 3, Completa = true, Convenio = false, Data = new DateTime(2025, 10, 22), Valor = 40.11m },
            new Consulta { Id = 4, IdPaciente = 4, IdProfissional = 2, Completa = false, Convenio = true, Data = new DateTime(2025, 10, 22), Valor = 70.7m },
            new Consulta { Id = 5, IdPaciente = 5, IdProfissional = 3, Completa = true, Convenio = true, Data = new DateTime(2025, 10, 22), Valor = 0.00m },
            new Consulta { Id = 6, IdPaciente = 6, IdProfissional = 2, Completa = true, Convenio = false, Data = new DateTime(2025, 10, 22), Valor = 93.71m },
            new Consulta { Id = 7, IdPaciente = 8, IdProfissional = 4, Completa = false, Convenio = true, Data = new DateTime(2025, 10, 22), Valor = 74.35m },
            new Consulta { Id = 8, IdPaciente = 3, IdProfissional = 2, Completa = true, Convenio = true, Data = new DateTime(2025, 10, 22), Valor = 55.105m },
            new Consulta { Id = 9, IdPaciente = 2, IdProfissional = 5, Completa = false, Convenio = true, Data = new DateTime(2025, 10, 22), Valor = 90.81m },
            new Consulta { Id = 10, IdPaciente = 13, IdProfissional = 5, Completa = true, Convenio = false, Data = new DateTime(2025, 10, 22), Valor = 110.15m },
            new Consulta { Id = 11, IdPaciente = 9, IdProfissional = 1, Completa = true, Convenio = true, Data = new DateTime(2025, 10, 22), Valor = 60.22m }
        };
        List<Paciente> pacientes = new List<Paciente>
        {
            new Paciente {Id = 1, Nome = "Marlon"},
            new Paciente {Id = 2, Nome = "Maria Clara"},
            new Paciente {Id = 3, Nome = "Henrique"},
            new Paciente {Id = 4, Nome = "Vanessa"},
            new Paciente {Id = 5, Nome = "Andressa"},
            new Paciente {Id = 6, Nome = "Miguel"},
            new Paciente {Id = 7, Nome = "Cintia"},
            new Paciente {Id = 8, Nome = "Martha"},
            new Paciente {Id = 9, Nome = "Joao Pedro"},
            new Paciente {Id = 10, Nome = "Caio"},
            new Paciente {Id = 12, Nome = "Bruno"},
            new Paciente {Id = 13, Nome = "Fabio"},
        };
        List<Profissional> profissionals = new List<Profissional>
        {
            new Profissional {Id = 1, Nome = "Marcio"},
            new Profissional {Id = 2, Nome = "Daniela"},
            new Profissional {Id = 3, Nome = "Vivianne"},
            new Profissional {Id = 4, Nome = "Jonathan"},
            new Profissional {Id = 5, Nome = "Christian"},
            new Profissional {Id = 6, Nome = "Tiago"},
            new Profissional {Id = 7, Nome = "Steffany"},
            new Profissional {Id = 8, Nome = "Paola"},
            new Profissional {Id = 9, Nome = "Diana"},
        };

        //1
        public void TestImc()
        {
            Console.WriteLine("Task 1: Cálculo de IMC.");
            ImcCalc status = new ImcCalc();

            float pesoKg = 70.5f, alturaM = 1.70f;

            Console.WriteLine("O imc é de: " + status.Calc(pesoKg, alturaM) + ".\n");
        }

        //2
        public void TestValorAtendimentos()
        {
            Console.WriteLine("Task 2: Valor Total de Atendimentos."); 
            AmountCalc amounter = new AmountCalc();

            int totalConsultas = consultas.Count;
            int conveniados = amounter.ConvenioCount(consultas);
            decimal valorTotal = amounter.TotalCalc(consultas) ;
            decimal valorMedioAtendimento = amounter.MediaAtendimentoCalc(valorTotal, totalConsultas) ;

            Console.WriteLine($"Total arrecadado: R${valorTotal}.\nTipo - Convênio: {conveniados} " +
                $"/ Particular: {totalConsultas-conveniados}\nMédia por atendimento: R${valorMedioAtendimento}.\n");
        }

        //3
        public void TestTimeBump()
        {
        
        }

        //4
        public void TestAgeCalc()
        {            
            Console.WriteLine("Task 4: Idade do Paciente.");
            AgeCalc ageCalc = new AgeCalc();

            Console.WriteLine("Você tem " + ageCalc.Calc(2000, 10, 28) + " anos.\n" );
        }

        //5
        public void TestTemperatureCalc()
        {
            Console.WriteLine("Task 5: Classificação de Temperatura Corporal.");
            float temperatura = 36.5f;
            tempCalc temper = new tempCalc();
            Console.WriteLine("Você está com " + temperatura + " graus, " + temper.Status(temperatura) + ".\n");
        }

        //6
        public void TestDocParticipation()
        {
            Console.WriteLine("Task 6: Estatísticas da Clínica.");
            DocPart Statistics = new DocPart();
         
            Dictionary<int, int> docPart = Statistics.NumberOfConsultasByProffessional(consultas);

            // primeiro pensei em retornar um dicionario complexo <string, float> baseado no dicionario "docPart <int, int>"
            // Mas percebi que poderia criar as funções de uso geral que calculam a porcentagem e encontram
            // o nome do proficional baseado no dicionario original.

            int mostConsultasID = Statistics.MostConsultas(docPart);
            Console.WriteLine(Statistics.NameDocPart(profissionals, mostConsultasID) + " foi quem realizou mais consultas, com " + docPart[mostConsultasID] + " Consultas.");

            int totalConsultas = consultas.Count;
            foreach (var item in docPart) // iteração simples pelo dicionário
            {
                Console.WriteLine($"{Statistics.NameDocPart(profissionals, item.Key)}, com {item.Value} consulta(s), ou {Statistics.PercentageDocPart(item.Value, totalConsultas)}% delas. ");
            }
            Console.WriteLine("");
        }

        //7
        public void TestConsultasConcluidas()
        {
            Console.WriteLine("Task 7: Contagem de Consultas.");
            CountConsultas counter = new CountConsultas();
            
            // abistraí uma query só pra manter o padrão de manter as operações nas classes "service".
            int consultasConcluidas = counter.TotalConsultasRealizadas(consultas);
            int totalConsultas = consultas.Count;
            float porcentagemConclusao = counter.PorcentagemConclusao(consultasConcluidas, totalConsultas);

            Console.WriteLine($"Com {consultasConcluidas} consultas concluídas de {totalConsultas} a taxa de conclusão é de {porcentagemConclusao}%.\n");
        }

        //8
        public void TestSearchName()
        {
            Console.WriteLine("Task 8: Busca de Nome.");
            SearchName test = new SearchName(); //instanciamento

            string searchedNome = "Maria";

            if (test.Found(pacientes, searchedNome)) // poderia ser a lista de profissionais também
            {
                Console.WriteLine("O nome '" + searchedNome + "' está contido na lista.\n");
            }
            else
            {
                Console.WriteLine("O nome '" + searchedNome + "' NÃO está contido na lista.\n");
            }
        }

        //9
        public void TestDiscount()
        {
            Console.WriteLine("Task 9: Cálculo de Desconto.");
            Discount discount = new Discount();

            decimal valorConsulta = consultas[10].Valor;
            int disconto = 20;

            decimal novoValor = discount.CalcDiscount(valorConsulta, disconto);

            Console.WriteLine($"Valor com disconto: {novoValor}");
        }

        //10
        public void Test()
        {
           
        }

    }
}
