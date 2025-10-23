# 3. Agenda de Consultas 
## Raciocínio:

Este foi um dos primeiros problemas que pensei em encarar.
Sabia que usaria a Classe "DataTime" e iteraria pela 

Pensei ser muito complexo de primeira e parti pra tentar fazer
aquelhes que eu já tinha uma idéa mais formada da solução.

E depois de usar "Linq" algumas vezes pude ter uma idéia bem mais
concreta de como eu o faria se tivesse mais tempo...

Primeiro agruparia Consultas do mesmo dia ".GroupBy..." e então
Iteraria em cada grupo por consultas na exata mesma hora e minuto.
	
Mas então lembrei que uma consulta não tem tempo definido então eu
teria que criar um sistema que dá uma tolerancia media para o tempo
de uma consulta, & fazer a "query" por todos os "Time Bumps", todas
as intersecções entre o inicio e o provavel fim da consulta ->
(consulta + tolerancia).
	
Por este link comecei a pesquisar e entender melhor o problema mas 
nessa altura já havia abandonado este problema para outra Task.
	https://stackoverflow.com/questions/13513932/algorithm-to-detect-overlapping-periods