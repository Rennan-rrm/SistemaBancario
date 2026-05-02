using System;
using System.Collections.Generic;

namespace SistemaBancario
{
    public class ContaBancaria
    {
        public string Titular;
        public string Cpf;
        public string Senha;
        public double Saldo = 0;
        public List<string> Historico = new List<string>();

        public bool Autenticar(string cpf, string senha)
        {
            return Cpf == cpf && Senha == senha;
        }

        public void MostrarCabecalho()
        {
            Console.WriteLine("\n ---- BANCO SADE ----\n");
            Console.WriteLine($"Usuário: {Titular}\n");
        }

        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Historico.Add($"Depósito de R$ {valor:F2}");
                Console.WriteLine("Depósito realizado!");
            }
            else
            {
                Console.WriteLine("Valor inválido!");
            }
        }

        public void Sacar(double valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= valor;
                Historico.Add($"Saque de R$ {valor:F2}");
                Console.WriteLine("Saque realizado!");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente ou valor inválido!");
            }
        }

        public void VerSaldo()
        {
            Console.WriteLine($"Saldo atual: R$ {Saldo:F2}");
        }

        public void VerHistorico()
        {
            if (Historico.Count == 0)
            {
                Console.WriteLine("Nenhuma movimentação.");
                return;
            }

            foreach (var item in Historico)
            {
                Console.WriteLine(item);
            }
        }
    }
}
