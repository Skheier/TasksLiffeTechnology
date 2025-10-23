using System;
using System.Collections;
using System.Collections.Generic;
using tasks.models;

//8
namespace tasks.services
{
    public class SearchName
    {
        public bool Found(List<Paciente> pacientes, string searchedNome)
        {
            //dessa vez o uso do Linq foi comletamente meu 
            return pacientes.Any(p => p.Nome == searchedNome); // retorna true se o encontra, ou falso se não...
        }

    }
}
