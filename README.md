# 10 Tasks Liffe Tecnology

## Requisitos
- visual Studio 2022 17.14.18 ou superior.
- SDK .NET 8.0 instalado.

## Execução
- Execução típica de uma solução do Visual Studio
- Dentro do diretório principal abra o diretório "Tasks"
- E execute Program.cs

## Anotações

Escolhi C# pra realizar as tarefas pra desenvolver mais ainda familiariade com a
linguágem e por este ser o padrão da empresa, com o benefício de facilitar um pouco
quaisquer críticas ao código escrito.

A ordem de resolução das tarefas foi quase aleatória, portanto lógica de uma, me
ajudou a refatorar outra mesmo que ela seja que uma tarefa supostamente anterior.

## Estrutura geral da solução
O código se divide entre o Program.cs, o entrypoint da aplicação, Classe "Tests",
que guarda algumas variáveis de uso da lógica fundamental da resolução 
do problema, mas são principalemente o "Mock-up" de um código cliente, e a 
carne da solução as classes "service".

Além dos Models que organizam os tipos compostos que me utilizei pra padronizar
a manipulação de dados & trazer as tarefas pra um pouco mais próximo de exemplos
concretos.

Listas dos tipos "Paciente", "Consulta" & "Profissional" a serem manipulada pelas
"services" também declaradas em "Tests".

