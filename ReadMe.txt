Erros do Arquivo

1-A apostila ensina como conectar csharp com banco de dados MySql mas na conexão aparece: 
string conexaoString = "server=localhost;uid=root;pwd=SuaSenhaAqui;database=escola;port=5432";
sendo o 5432 um numero que não é do MySql.

2-Inversão nos valores dos parametros:
cmd.Parameters.AddWithValue("@nome", idadeDigitada);
cmd.Parameters.AddWithValue("@idade", nomeDigitado);

3-Falta da clausula where:
string sqlUpdate = "UPDATE alunos SET Nome=@nome, Idade=@idade";
a maneira correta com where seria:
string sqlUpdate = "UPDATE alunos SET Nome=@nome, Idade=@idade WHERE Id=@id";

4-Na criação da tabela possui um nome inteiro:
CREATE TABLE IF NOT EXISTS alunos (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Nome INT NOT NULL, 
    Idade INT NOT NULL,
    Curso VARCHAR(50) NOT NULL
);

5- Não o achei 
