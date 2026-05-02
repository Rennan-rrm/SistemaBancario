using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SistemaBancario
{
    public class ContaBancaria
    {
        public string Titular;
        public double Saldo = 0;
        public List<string> Historico = new List<string>();


        public void Depositar(double valor)
        {
            if (valor > 0)
            {
                Saldo += valor;
                Historico.Add($"Deposito de $ {valor}");
                Console.WriteLine("Deposito realizado");
            }
            else
            {
                Console.WriteLine("Valor inválido");
            }
        }
        public void Sacar(double valor)
        {
            if (valor < Saldo)
            {
                Saldo -= valor;
                Historico.Add($"Saque de $ {valor}");
                Console.WriteLine("Saque realizado!");
            }
            else
            {
                Console.WriteLine("Saldo insuficiente!");
            }
        }
        public void VerSaldo()
        {
            Console.WriteLine($"Saldo atual: ${Saldo} Reais");
        }
        public void VerHistorico()
        {
            foreach(var item  in Historico)
            {
                Console.WriteLine($"{item} Reais");
            }
        }
    } 
}
