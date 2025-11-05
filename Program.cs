using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Escola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Configuração da conexão com o banco MySQL
            string conexaoString = "server=localhost;uid=root;pwd=12345;database=escola;";

            MySqlConnection conexao = new MySqlConnection(conexaoString);

            try
            {
                conexao.Open();
                Console.WriteLine("Conexão estabelecida com sucesso!");

                int opcao;
                do
                {
                    // Menu interativo
                    Console.WriteLine("\n=== MENU PRINCIPAL ===");
                    Console.WriteLine("1 - Cadastrar aluno");
                    Console.WriteLine("2 - Listar todos os alunos");
                    Console.WriteLine("3 - Buscar aluno por nome");
                    Console.WriteLine("4 - Atualizar aluno");
                    Console.WriteLine("5 - Excluir aluno");
                    Console.WriteLine("6 - Exibir total de alunos");
                    Console.WriteLine("7 - Sair");
                    Console.Write("Escolha uma opção: ");
                    opcao = int.Parse(Console.ReadLine());

                    // Switch case para executar a escolha
                    switch (opcao)
                    {
                        case 1:
                            Aluno.CadastrarAluno(conexao);
                            break;

                        case 2:
                            Aluno.ListarAlunos(conexao);
                            break;

                        case 3:
                            Aluno.PesquisarAluno(conexao);
                            break;

                        case 4:
                            Aluno.AtualizarAluno(conexao);
                            break;

                        case 5:
                            Aluno.ExcluirAluno(conexao);
                            break;

                        case 6:
                            Aluno.TotalAlunos(conexao);
                            break;

                        case 7:
                            Console.WriteLine("\nEncerrando o programa...");
                            break;

                        default:
                            Console.WriteLine("Opção inválida. Tente novamente.");
                            break;
                    }

                } while (opcao != 7); // repete até o usuário escolher sair
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro na conexão: " + ex.Message);
            }
            finally
            {
                conexao.Close();
                Console.WriteLine("\nConexão encerrada.");
            }
        }
    }
}
