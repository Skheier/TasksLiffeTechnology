using System;
//4

namespace tasks.services
{
    public class AgeCalc
    {
        public int Calc(int ano, int mes, int dia)
        {
            // O problema de imprecisão quanto ao mês me incomodou logo de cara,
            // então já dei o passo extra e pedi a data completa.

            //int year = 2000, month = 12, day = 21; valores teste
            try
            {
                DateTime birthDate = new DateTime(ano, mes, dia); //"Validate" é feito com a tentativa de se criar um objeto de data,
            }
            catch (Exception e){
                Console.WriteLine($"Data de nascimento invalida! Error: {e.Message}");
            }


            // Classe padrão do C# usando o namespace "System". Utilisei "UtcNow"
            // e não "Now" pra pegar um horário mais preciso do que o local
            DateTime currDate = DateTime.UtcNow;

            //Console.WriteLine($"current date: {currDate}"); prints test...
            //Console.WriteLine($"birth date: {dia}/{mes}/{ano}");

            ano = currDate.Year - ano; // Caso não usa-se mes & dia, só retornaria o valor dessa conta.
            mes = currDate.Month - mes;
            dia = currDate.Day - dia;


            // se o mes for negativo significa que o numero de meses vividos exede os meses
            // passados, a pessoa ainda não fez aniversário, portanto é um ano menor do que
            // a conta basica envolvendo só o ano. O mesmo ocorre para o dia, se o usuário
            // fizer aniversário no mês mas, após o dia de hoje.
            if (mes < 0 || mes == 0 && dia < 0)
            {
                ano--;
            }

            return ano;
        }

        public static void OtherWay(DateTime birthDate) { //Sem a abstração das "int"    suando só o "DateTime" A lógica se mantém a mesma...

            DateTime currDate = DateTime.UtcNow;
            
            //sem validade já que o tipo já acusaria um erro ainda no código cliente.

            int age = currDate.Year - birthDate.Year;
            if (birthDate.Month > currDate.Month || birthDate.Month == currDate.Month && birthDate.Day > currDate.Day)
            {
                age--;
            }

            Console.WriteLine(age);

        }
    }
}
