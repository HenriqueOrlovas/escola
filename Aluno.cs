using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Escola
{
    internal class Aluno
    {
        // -------------------------------
        // Atributos (dados do aluno)
        // -------------------------------
        public string nome;
        public int idade;
        public string curso;

        // -------------------------------
        // Método para cadastrar um novo aluno no banco
        // -------------------------------
        public static void CadastrarAluno(MySqlConnection conexao)
        {
            // Criação do objeto aluno temporário
            Aluno NovoA = new Aluno();

            // Coleta dos dados pelo console
            Console.Write("Digite seu nome: ");
            NovoA.nome = Console.ReadLine();

            Console.Write("Digite sua idade: ");
            NovoA.idade = int.Parse(Console.ReadLine());

            Console.Write("Digite seu curso: ");
            NovoA.curso = Console.ReadLine();

            try
            {
                // Comando SQL para inserir os dados no banco
                string sql = "INSERT INTO alunos (Nome, Idade, Curso) VALUES (@nome, @idade, @curso)";

                // Cria o comando SQL
                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    // Envia os valores para os parâmetros da query
                    cmd.Parameters.AddWithValue("@nome", NovoA.nome);
                    cmd.Parameters.AddWithValue("@idade", NovoA.idade);
                    cmd.Parameters.AddWithValue("@curso", NovoA.curso);

                    // Executa o comando
                    int linhas = cmd.ExecuteNonQuery();
                    Console.WriteLine($"\n{linhas} aluno(s) cadastrado(s) com sucesso!");
                }
            }
            catch (Exception ex)
            {
                // Se der erro, exibe no console
                Console.WriteLine("Erro ao cadastrar aluno: " + ex.Message);
            }
        }

        // -------------------------------
        // Método para listar todos os alunos do banco
        // -------------------------------
        public static void ListarAlunos(MySqlConnection conexao)
        {
            try
            {
                // Comando SQL para selecionar os alunos
                string sql = "SELECT Id, Nome, Idade, Curso FROM alunos";

                // Cria o comando SQL
                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    // Executa e lê os dados retornados
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n--- Lista de Alunos ---");

                        // Analisa linha por linha do resultado
                        while (reader.Read())
                        {
                            Console.WriteLine(
                                string.Format("ID: {0} | Nome: {1} | Idade: {2} | Curso: {3}",
                                reader["Id"], reader["Nome"], reader["Idade"], reader["Curso"])
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao listar alunos: " + ex.Message);
            }
        }

        // -------------------------------
        // Método para pesquisar um aluno por nome
        // -------------------------------
        public static void PesquisarAluno(MySqlConnection conexao)
        {
            Console.Write("\nDigite parte do nome do aluno: ");
            string procura = Console.ReadLine();

            try
            {
                // Comando SQL busca parcial
                string sql = "SELECT Id, Nome, Idade, Curso FROM alunos WHERE Nome LIKE @procura";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    // Define o parâmetro @procura com os caracteres %
                    cmd.Parameters.AddWithValue("@procura", "%" + procura + "%");

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("\n--- Resultados da busca ---");

                        while (reader.Read())
                        {
                            Console.WriteLine(
                                string.Format("ID: {0} | Nome: {1} | Idade: {2} | Curso: {3}",
                                reader["Id"], reader["Nome"], reader["Idade"], reader["Curso"])
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao buscar aluno: " + ex.Message);
            }
        }

        // -------------------------------
        // Atualizar aluno
        // -------------------------------
        public static void AtualizarAluno(MySqlConnection conexao)
        {
            Console.Write("\nDigite o ID do aluno que deseja atualizar: ");
            int id = int.Parse(Console.ReadLine());

            Console.Write("Novo nome: ");
            string novoNome = Console.ReadLine();

            Console.Write("Nova idade: ");
            int novaIdade = int.Parse(Console.ReadLine());

            Console.Write("Novo curso: ");
            string novoCurso = Console.ReadLine();

            try
            {
                string sql = "UPDATE alunos SET Nome=@nome, Idade=@idade, Curso=@curso WHERE Id=@id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@nome", novoNome);
                    cmd.Parameters.AddWithValue("@idade", novaIdade);
                    cmd.Parameters.AddWithValue("@curso", novoCurso);
                    cmd.Parameters.AddWithValue("@id", id);

                    int linhas = cmd.ExecuteNonQuery();
                    Console.WriteLine($"\n{linhas} aluno(s) atualizado(s) com sucesso!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao atualizar aluno: " + ex.Message);
            }
        }

        // -------------------------------
        // Excluir aluno
        // -------------------------------
        public static void ExcluirAluno(MySqlConnection conexao)
        {
            Console.Write("\nDigite o ID do aluno que deseja excluir: ");
            int id = int.Parse(Console.ReadLine());

            try
            {
                string sql = "DELETE FROM alunos WHERE Id=@id";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int linhas = cmd.ExecuteNonQuery();
                    Console.WriteLine($"\n{linhas} aluno(s) excluído(s) com sucesso!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao excluir aluno: " + ex.Message);
            }
        }

        // -------------------------------
        // Exibir total de alunos
        // -------------------------------
        public static void TotalAlunos(MySqlConnection conexao)
        {
            try
            {
                string sql = "SELECT COUNT(*) FROM alunos";

                using (MySqlCommand cmd = new MySqlCommand(sql, conexao))
                {
                    object resultado = cmd.ExecuteScalar();
                    int total = Convert.ToInt32(resultado);
                    Console.WriteLine($"\nTotal de alunos cadastrados: {total}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao contar alunos: " + ex.Message);
            }
        }
    }
}
