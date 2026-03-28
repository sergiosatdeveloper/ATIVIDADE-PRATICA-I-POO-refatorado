using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static Dictionary<int, (string nome, string grupo, double carga, int repeticoes)> exercicios
        = new Dictionary<int, (string, string, double, int)>();

    static int proximoId = 1;

    static void Main()
    {
        int opcao;

        do
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1 - Adicionar exercício");
            Console.WriteLine("2 - Listar exercícios");
            Console.WriteLine("3 - Buscar exercício por nome");
            Console.WriteLine("4 - Filtrar por grupo muscular");
            Console.WriteLine("5 - Calcular carga total do treino");
            Console.WriteLine("6 - Exibir exercício mais pesado");
            Console.WriteLine("7 - Remover exercício");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Entrada inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1: Adicionar(); break;
                case 2: Listar(); break;
                case 3: Buscar(); break;
                case 4: Filtrar(); break;
                case 5: CalcularCarga(); break;
                case 6: MaisPesado(); break;
                case 7: Remover(); break;
                case 0: Console.WriteLine("Saindo..."); break;
                default: Console.WriteLine("Opção inválida!"); break;
            }

        } while (opcao != 0);
    }

    static void Adicionar()
    {
        Console.Write("Nome do exercício: ");
        string nome = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("Nome inválido!");
            return;
        }

        Console.Write("Grupo muscular: ");
        string grupo = Console.ReadLine();

        double carga;
        Console.Write("Carga (kg): ");
        if (!double.TryParse(Console.ReadLine(), out carga) || carga < 0)
        {
            Console.WriteLine("Carga inválida!");
            return;
        }

        int repeticoes;
        Console.Write("Repetições: ");
        if (!int.TryParse(Console.ReadLine(), out repeticoes) || repeticoes < 1)
        {
            Console.WriteLine("Repetições inválidas!");
            return;
        }

        exercicios[proximoId] = (nome, grupo, carga, repeticoes);
        proximoId++;

        Console.WriteLine("Exercício adicionado com sucesso!");
    }

    static void Listar()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.WriteLine("\n--- Lista de Exercícios ---");

        foreach (var ex in exercicios)
        {
            Console.WriteLine($"{ex.Value.nome} - {ex.Value.grupo} - {ex.Value.carga} kg - {ex.Value.repeticoes} reps");
        }
    }

    static void Buscar()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o nome do exercício: ");
        string nome = Console.ReadLine();

        var resultado = exercicios
            .Where(e => e.Value.nome.Equals(nome, StringComparison.OrdinalIgnoreCase));

        if (!resultado.Any())
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        foreach (var ex in resultado)
        {
            Console.WriteLine($"{ex.Value.nome} - {ex.Value.grupo} - {ex.Value.carga} kg - {ex.Value.repeticoes} reps");
        }
    }

    static void Filtrar()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o grupo muscular: ");
        string grupoBusca = Console.ReadLine();

        var resultado = exercicios
            .Where(e => e.Value.grupo.Equals(grupoBusca, StringComparison.OrdinalIgnoreCase));

        if (!resultado.Any())
        {
            Console.WriteLine("Nenhum exercício encontrado.");
            return;
        }

        Console.WriteLine("\nExercícios encontrados:");

        foreach (var ex in resultado)
        {
            Console.WriteLine(ex.Value.nome);
        }
    }

    static void CalcularCarga()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        double total = exercicios.Sum(e => e.Value.carga);

        Console.WriteLine($"Carga total do treino: {total} kg");
    }

    static void MaisPesado()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        var maisPesado = exercicios
            .OrderByDescending(e => e.Value.carga)
            .First();

        Console.WriteLine($"Exercício mais pesado: {maisPesado.Value.nome} - {maisPesado.Value.carga} kg");
    }

    static void Remover()
    {
        if (exercicios.Count == 0)
        {
            Console.WriteLine("Lista vazia.");
            return;
        }

        Console.Write("Digite o nome do exercício para remover: ");
        string nome = Console.ReadLine();

        var item = exercicios
            .FirstOrDefault(e => e.Value.nome.Equals(nome, StringComparison.OrdinalIgnoreCase));

        if (item.Equals(default(KeyValuePair<int, (string, string, double, int)>)))
        {
            Console.WriteLine("Exercício não encontrado.");
            return;
        }

        exercicios.Remove(item.Key);

        Console.WriteLine("Exercício removido com sucesso!");
    }
}