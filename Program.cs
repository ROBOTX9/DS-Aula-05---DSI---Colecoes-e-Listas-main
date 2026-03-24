using System;
using System.Collections.Generic;
using System.Linq;
using Aula04Colecoes.Models;
using Aula04Colecoes.Models.Enuns;

namespace Aula04Colecoes
{
    internal class Program
    {
        static List<Funcionario> lista = new List<Funcionario>();

        static void Main(string[] args)
        {
            CriaLista();

            int opcao = -1;
            while (opcao != 0)
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1 - Buscar funcionário por ID");
                Console.WriteLine("2 - Buscar funcionário por Nome");
                Console.WriteLine("3 - Funcionários recentes (Id >= 4, por salário decrescente)");
                Console.WriteLine("4 - Estatísticas (quantidade e soma salários)");
                Console.WriteLine("5 - Buscar funcionário por Tipo");
                Console.WriteLine("6 - Exibir lista completa");
                Console.WriteLine("7 - Adicionar novo funcionário");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    Console.WriteLine("Opção inválida!");
                    continue;
                }

                switch (opcao)
                {
                    case 1:
                        Console.Write("Digite o ID do funcionário: ");
                        int id = int.Parse(Console.ReadLine());
                        ObterPorID(id);
                        break;

                    case 2:
                        Console.Write("Digite o Nome do funcionário: ");
                        string nome = Console.ReadLine();
                        ObterPorNome(nome);
                        break;

                    case 3:
                        ObterFuncionariosRecentes();
                        break;

                    case 4:
                        ObterEstatisticas();
                        break;

                    case 5:
                        Console.WriteLine("Digite o tipo do funcionário (1 = CLT, 2 = Aprendiz): ");
                        int tipo = int.Parse(Console.ReadLine());
                        ObterPorTipo(tipo);
                        break;

                    case 6:
                        ExibirLista();
                        break;

                    case 7:
                        AdicionarFuncionario();
                        break;

                    case 0:
                        Console.WriteLine("Saindo...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }
            }
        }

        // ===== MÉTODOS =====

        public static void ObterPorID(int id)
        {
            Funcionario f = null;
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Id == id)
                {
                    f = lista[i];
                    break;
                }
            }

            if (f != null)
                Console.WriteLine($"Encontrado: {f.Nome} - Salário: {f.Salario:C2}");
            else
                Console.WriteLine("Funcionário não encontrado.");
        }

        public static void ObterPorNome(string nome)
        {
            Funcionario f = null;
            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Nome.ToLower() == nome.ToLower())
                {
                    f = lista[i];
                    break;
                }
            }

            if (f != null)
                Console.WriteLine($"Encontrado: {f.Nome} - Salário: {f.Salario:C2}");
            else
                Console.WriteLine("Funcionário não encontrado.");
        }

        public static void ObterFuncionariosRecentes()
        {
            List<Funcionario> filtrados = new List<Funcionario>();

            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].Id >= 4)
                    filtrados.Add(lista[i]);
            }

            // Ordena por salário decrescente
            for (int i = 0; i < filtrados.Count - 1; i++)
            {
                for (int j = i + 1; j < filtrados.Count; j++)
                {
                    if (filtrados[i].Salario < filtrados[j].Salario)
                    {
                        var temp = filtrados[i];
                        filtrados[i] = filtrados[j];
                        filtrados[j] = temp;
                    }
                }
            }

            if (filtrados.Count == 0)
            {
                Console.WriteLine("Nenhum funcionário recente encontrado.");
                return;
            }

            Console.WriteLine("\n=== Funcionários Recentes ===");
            for (int i = 0; i < filtrados.Count; i++)
            {
                Console.WriteLine($"{filtrados[i].Nome} - Id: {filtrados[i].Id} - Salário: {filtrados[i].Salario:C2}");
            }
        }

        public static void ObterEstatisticas()
        {
            decimal soma = 0;
            for (int i = 0; i < lista.Count; i++)
                soma += lista[i].Salario;

            Console.WriteLine($"\nQuantidade de funcionários: {lista.Count}");
            Console.WriteLine($"Somatório dos salários: {soma:C2}");
        }

        public static void ObterPorTipo(int tipo)
        {
            TipoFuncionarioEnum tipoEnum = (TipoFuncionarioEnum)tipo;
            List<Funcionario> filtrados = new List<Funcionario>();

            for (int i = 0; i < lista.Count; i++)
            {
                if (lista[i].TipoFuncionario == tipoEnum)
                    filtrados.Add(lista[i]);
            }

            if (filtrados.Count == 0)
            {
                Console.WriteLine("Nenhum funcionário encontrado para este tipo.");
                return;
            }

            Console.WriteLine($"\n=== Funcionários do tipo {tipoEnum} ===");
            for (int i = 0; i < filtrados.Count; i++)
            {
                Console.WriteLine($"{filtrados[i].Nome} - Salário: {filtrados[i].Salario:C2}");
            }
        }

        public static void ExibirLista()
        {
            Console.WriteLine("\n=== Lista de Funcionários ===");
            for (int i = 0; i < lista.Count; i++)
            {
                Console.WriteLine("------------------------------");
                Console.WriteLine($"Id: {lista[i].Id}");
                Console.WriteLine($"Nome: {lista[i].Nome}");
                Console.WriteLine($"CPF: {lista[i].Cpf}");
                Console.WriteLine($"Data Admissão: {lista[i].DataAdmissao:dd/MM/yyyy}");
                Console.WriteLine($"Salário: {lista[i].Salario:C2}");
                Console.WriteLine($"Tipo: {lista[i].TipoFuncionario}");
                Console.WriteLine("------------------------------");
            }
        }

        public static bool ValidarNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome) || nome.Length < 2)
            {
                Console.WriteLine("Erro: nome deve ter pelo menos 2 caracteres.");
                return false;
            }
            return true;
        }

        public static bool ValidarSalarioAdmissao(Funcionario f)
        {
            if (f.Salario <= 0)
            {
                Console.WriteLine("Erro: salário não pode ser 0 ou negativo.");
                return false;
            }

            if (f.DataAdmissao < DateTime.Now.Date)
            {
                Console.WriteLine("Erro: data de admissão não pode ser anterior à data atual.");
                return false;
            }

            return true;
        }

        public static void AdicionarFuncionario()
        {
            Funcionario f = new Funcionario();

            Console.Write("Digite o ID: ");
            f.Id = int.Parse(Console.ReadLine());

            do
            {
                Console.Write("Digite o Nome: ");
                f.Nome = Console.ReadLine();
            } while (!ValidarNome(f.Nome));

            Console.Write("Digite o CPF: ");
            f.Cpf = Console.ReadLine();

            Console.Write("Digite o Salário: ");
            f.Salario = decimal.Parse(Console.ReadLine());

            Console.Write("Digite a data de admissão (dd/MM/yyyy): ");
            f.DataAdmissao = DateTime.Parse(Console.ReadLine());

            Console.WriteLine("Tipo (1 = CLT, 2 = Aprendiz): ");
            f.TipoFuncionario = (TipoFuncionarioEnum)int.Parse(Console.ReadLine());

            if (ValidarSalarioAdmissao(f))
            {
                lista.Add(f);
                Console.WriteLine("Funcionário adicionado com sucesso!");
            }
            else
            {
                Console.WriteLine("Funcionário não foi adicionado devido a dados inválidos.");
            }
        }

        public static void CriaLista()
        {
            lista.Add(new Funcionario { Id = 1, Nome = "Neymar", Cpf = "12345678910", DataAdmissao = DateTime.Now, Salario = 100000M, TipoFuncionario = TipoFuncionarioEnum.CLT });
            lista.Add(new Funcionario { Id = 2, Nome = "Cristiano Ronaldo", Cpf = "22345678910", DataAdmissao = DateTime.Now, Salario = 200000M, TipoFuncionario = TipoFuncionarioEnum.CLT });
            lista.Add(new Funcionario { Id = 3, Nome = "Messi", Cpf = "32345678910", DataAdmissao = DateTime.Now, Salario = 300000M, TipoFuncionario = TipoFuncionarioEnum.CLT });
            lista.Add(new Funcionario { Id = 4, Nome = "Mbappe", Cpf = "42345678910", DataAdmissao = DateTime.Now, Salario = 400000M, TipoFuncionario = TipoFuncionarioEnum.Aprendiz });
            lista.Add(new Funcionario { Id = 5, Nome = "Lewa", Cpf = "52345678910", DataAdmissao = DateTime.Now, Salario = 500000M, TipoFuncionario = TipoFuncionarioEnum.Aprendiz });
            lista.Add(new Funcionario { Id = 6, Nome = "Mephis", Cpf = "62345678910", DataAdmissao = DateTime.Now, Salario = 600000M, TipoFuncionario = TipoFuncionarioEnum.CLT });
        }
    }
}