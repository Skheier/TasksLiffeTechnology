using ageCalc;
using ageCalc.models;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using tasks;
using tasks.models;
using tasks.services;

public class Program
{
    public static void Main(string[] args)
    {
        Tests executer = new Tests();

        //1
        executer.TestImc();

        //2
        executer.TestValorAtendimentos();

        //4
        executer.TestAgeCalc();

        //5
        executer.TestTemperatureCalc();

        //6
        executer.TestDocParticipation();

        //7
        executer.TestConsultasConcluidas();

        //8
        executer.TestSearchName();

        //9
        executer.TestDiscount();

    }
}
