using SistemaBancario;
using System;
using System.Collections.Generic;

List<ContaBancaria> contas = new List<ContaBancaria>();
ContaBancaria contaLogada = null;

bool logado = false;

// MENU INICIAL
while (!logado)
{
    Console.Clear();
    Console.WriteLine("\nBem vindo ao ' BANCO SADE ' \n");

    Console.WriteLine("1 - Criar conta");
    Console.WriteLine("2 - Fazer login");

    Console.Write("Escolha: ");

    if (!int.TryParse(Console.ReadLine(), out int escolha))
    {
        Console.WriteLine("Opção inválida!");
        Console.ReadLine();
        continue;
    }

    switch (escolha)
    {
        case 1:
            Console.Clear();

            ContaBancaria novaConta = new ContaBancaria();

            Console.WriteLine(" ---- BANCO SADE ---- ");
            Console.Write("Digite o nome do titular: ");
            novaConta.Titular = Console.ReadLine();

            Console.Write("Digite seu CPF: ");
            novaConta.Cpf = Console.ReadLine();

            bool cpfExiste = false;

            foreach (var c in contas)
            {
                if (c.Cpf == novaConta.Cpf)
                {
                    cpfExiste = true;
                    break;
                }
            }

            if (cpfExiste)
            {
                Console.WriteLine("Já existe uma conta com esse CPF!");
                Console.ReadLine();
                break;
            }

            Console.Write("Crie uma senha: ");
            novaConta.Senha = Console.ReadLine();

            contas.Add(novaConta);

            Console.WriteLine("\nConta criada com sucesso!");
            Console.ReadLine();
            break;

        case 2:
            Console.Clear();
            Console.WriteLine(" ---- BANCO SADE ---- ");
            Console.WriteLine(" ---- LOGIN ----\n");

            Console.Write("Digite seu CPF: ");
            string cpfLogin = Console.ReadLine();

            Console.Write("Senha: ");
            string senhaLogin = Console.ReadLine();

            foreach (var conta in contas)
            {
                if (conta.Autenticar(cpfLogin, senhaLogin))
                {
                    contaLogada = conta;
                    logado = true;

                    Console.WriteLine("\nLogin realizado com sucesso!");
                    Console.ReadLine();
                    break;
                }
            }

            if (!logado)
            {
                Console.WriteLine("Conta não encontrada ou senha incorreta!");
                Console.ReadLine();
            }

            break;

        default:
            Console.WriteLine("Opção inválida!");
            Console.ReadLine();
            break;
    }
}

// MENU BANCÁRIO
int opcao = 0;

while (opcao != 5)
{
    Console.Clear();
    contaLogada.MostrarCabecalho();
    Console.WriteLine($"Saldo: {contaLogada.Saldo:F2} reais\n");
    Console.WriteLine("=================================");
    Console.WriteLine("1 - Depositar");
    Console.WriteLine("2 - Sacar");
    Console.WriteLine("3 - Ver Saldo");
    Console.WriteLine("4 - Ver Histórico");
    Console.WriteLine("5 - Sair");

    Console.Write("Escolha: ");

    if (!int.TryParse(Console.ReadLine(), out opcao))
    {
        Console.WriteLine("Opção inválida!");
        Console.ReadLine();
        continue;
    }

    Console.Clear();

    switch (opcao)
    {
        case 1:
            Console.Write("Valor: ");
            if (double.TryParse(Console.ReadLine(), out double deposito))
            {
                contaLogada.Depositar(deposito);
            }
            else
            {
                Console.WriteLine("Valor inválido!");
            }
            break;

        case 2:
            Console.Write("Valor: ");
            if (double.TryParse(Console.ReadLine(), out double saque))
            {
                contaLogada.Sacar(saque);
            }
            else
            {
                Console.WriteLine("Valor inválido!");
            }
            break;

        case 3:
            contaLogada.VerSaldo();
            break;

        case 4:
            Console.WriteLine("Histórico:\n");
            contaLogada.VerHistorico();
            break;

        case 5:
            Console.WriteLine("Obrigado por usar o Banco SADE!");
            break;

        default:
            Console.WriteLine("Opção inválida!");
            break;
    }

    if (opcao != 5)
    {
        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadLine();
    }
}
