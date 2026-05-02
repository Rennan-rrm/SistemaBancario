using SistemaBancario;

ContaBancaria conta = new ContaBancaria();

Console.WriteLine("\nBem vindo ao ' BANCO SADE ' \n");
Console.Write("Digite o nome do titular: ");
conta.Titular = Console.ReadLine();
Console.Clear();

int opcao = 0;

while (opcao != 5)
{
    Console.WriteLine("\n ---- Banco SADE ---- \n");
    Console.WriteLine($"Usuario: {conta.Titular} \n");
    Console.WriteLine("1 - Depositar");
    Console.WriteLine("2 - Sacar");
    Console.WriteLine("3 - Ver Saldo");
    Console.WriteLine("4 - Ver Histórico");
    Console.WriteLine("5 - Sair");

    Console.Write("Escolha: ");
    opcao = int.Parse(Console.ReadLine());
    Console.Clear();
    switch (opcao)
    {
        case 1:
            Console.WriteLine("\n ---- Banco SADE ----\n");
            Console.WriteLine($"Usuario: {conta.Titular} \n");
            Console.WriteLine("Qual valor deseja depositar:");
            Console.Write("Valor: ");
            double deposito = double.Parse(Console.ReadLine());
            conta.Depositar(deposito);
            Console.WriteLine("\nPressione 'Enter' para voltar");
            Console.ReadLine();
            Console.Clear();
            break;

        case 2:
            Console.WriteLine("\n ---- Banco SADE ----\n");
            Console.WriteLine($"Usuario: {conta.Titular} \n");
            Console.WriteLine("Qual valor deseja sacar:");
            Console.Write("Valor: ");
            double saque = double.Parse(Console.ReadLine());
            conta.Sacar(saque);
            Console.WriteLine("\nPressione 'Enter' para voltar");
            Console.ReadLine();
            Console.Clear();
            break;

        case 3:
            Console.WriteLine("\n ---- Banco SADE ----\n");
            Console.WriteLine($"Usuario: {conta.Titular} \n");       
            conta.VerSaldo();
            Console.WriteLine("\nPressione 'Enter' para voltar");
            Console.ReadLine();
            Console.Clear();
            break;

        case 4:
            Console.WriteLine("\n ---- Banco SADE ----\n");
            Console.WriteLine($"Usuario: {conta.Titular} \n");
            Console.WriteLine("Historico de movimetação bancaria:\n");
            conta.VerHistorico();
            Console.WriteLine("\nPressione 'Enter' para voltar");
            Console.ReadLine();
            Console.Clear();
            break;
    }
}