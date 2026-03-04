using System;

namespace Banco_RADS.Contas
{
    public abstract class ContaBancaria
    {
        public string NumeroConta { get; private set; }
        public string Titular { get; set; }
        public decimal Saldo { get; protected set; }
        public DateTime DataAbertura { get; private set; }
        public bool Ativa { get; private set; }
        protected List<string> Extrato;

        public ContaBancaria(string numeroConta, string titular, decimal depositoInicial = 0, int v = 0, int v1 = 0)
        {
            NumeroConta = numeroConta;
            Titular = titular;
            Saldo = depositoInicial;
            DataAbertura = DateTime.Now;
            Ativa = true;
            Extrato = new List<string>();

            if (depositoInicial > 0)
                AdicionarAoExtrato("Abertura", depositoInicial, "Depósito inicial");
        }

        public virtual void Depositar(decimal valor)
        {
            if (!Ativa)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Conta inativa. Operação não permitida.");
                Console.ResetColor();
                return;
            }

            if (valor > 0)
            {
                Saldo += valor;
                AdicionarAoExtrato("Depósito", valor, "Depósito em conta");
                Console.WriteLine($"✅ Depósito de {valor:C} realizado com sucesso!");
            }
            else
            { 
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Valor de depósito inválido!");
                Console.ResetColor();
            }
        }

        public virtual bool Sacar(decimal valor)
        {
            if (!Ativa)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Conta inativa. Operação não permitida.");
                Console.ResetColor();
                return false;
            }

            if (valor <= 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Valor de depósito inválido!");
                Console.ResetColor();
                return false;
            }

            if (valor <= Saldo)
            {
                Saldo -= valor;
                AdicionarAoExtrato("Saque", valor, "Saque em conta");
                Console.WriteLine($"✅ Saque de {valor:C} realizado com sucesso!");
                return true;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Saldo insuficiente para saque!");
                Console.ResetColor();
                return false;
            }
        }

        public bool Transferir(ContaBancaria contaDestino, decimal valor)
        {
            if (!Ativa || !contaDestino.Ativa)
            {
                Console.WriteLine("❌ Uma das contas está inativa. Transferência não permitida.");
                return false;
            }

            if (Sacar(valor))
            {
                contaDestino.Depositar(valor);
                AdicionarAoExtrato("Transferência enviada", valor, $"Para conta {contaDestino.NumeroConta}");
                contaDestino.AdicionarAoExtrato("Transferência recebida", valor, $"Da conta {NumeroConta}");
                Console.WriteLine($"✅ Transferência de {valor:C} para {contaDestino.Titular} realizada!");
                return true;
            }

            return false;
        }

        public void ExibirSaldo()
        {
            Console.WriteLine($"\n💰 Saldo atual da conta de {Titular}: {Saldo:C}");
        }

        protected void AdicionarAoExtrato(string operacao, decimal valor, string descricao)
        {
            string linha = $"{DateTime.Now:dd/MM/yyyy HH:mm:ss} | {operacao,-20} | {valor,10:C} | {descricao} | Saldo: {Saldo:C}";
            Extrato.Add(linha);
        }

        public void ExibirExtrato()
        {
            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine($"                EXTRATO DA CONTA DE {Titular.ToUpper()}");
            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine("Data/Hora            | Operação            | Valor     | Descrição");
            Console.WriteLine("───────────────────────────────────────────────────────────");

            foreach (var item in Extrato)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("═══════════════════════════════════════════════════════════");
            Console.WriteLine($"SALDO ATUAL: {Saldo:C}");
        }

        public void ExibirDadosConta()
        {
            Console.WriteLine("\n═══════════════════════════════");
            Console.WriteLine($"     📋 DADOS DA CONTA {ObterTipoConta()}");
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine($"Titular: {Titular}");
            Console.WriteLine($"Número da conta: {NumeroConta}");
            Console.WriteLine($"Data de abertura: {DataAbertura:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Saldo: {Saldo:C}");
            Console.WriteLine($"Status: {(Ativa ? "✅ Ativa" : "❌ Inativa")}");
            Console.WriteLine("═══════════════════════════════");
        }

        public abstract string ObterTipoConta();
        public abstract void AplicarRendimento();
    }

}
