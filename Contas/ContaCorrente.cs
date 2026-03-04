using System;

namespace Banco_RADS.Contas
{
    public class ContaCorrente : ContaBancaria
    {
        public decimal LimiteChequeEspecial { get; private set; }
        public decimal TaxaManutencao { get; private set; }

        public ContaCorrente(string numeroConta, string titular, decimal depositoInicial = 0,
                            decimal limiteChequeEspecial = 500, decimal taxaManutencao = 15)
            : base(numeroConta, titular, depositoInicial)
        {
            LimiteChequeEspecial = limiteChequeEspecial;
            TaxaManutencao = taxaManutencao;
        }

        public override bool Sacar(decimal valor)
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
                Console.WriteLine("❌ Valor de saque inválido!");
                Console.ResetColor();
                return false;
            }

            decimal saldoDisponivel = Saldo + LimiteChequeEspecial;

            if (valor <= saldoDisponivel)
            {
                if (valor > Saldo)
                {
                    decimal usandoChequeEspecial = valor - Saldo;
                    Console.WriteLine($"⚠️  Usando R$ {usandoChequeEspecial:F2} do cheque especial");
                }

                Saldo -= valor;
                AdicionarAoExtrato("Saque", valor, "Saque em conta corrente");
                Console.WriteLine($"✅ Saque de {valor:C} realizado com sucesso!");
                return true;
            }
            else
            {   
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"❌ Saldo insuficiente! Saldo disponível (com cheque especial): {saldoDisponivel:C}");
                return false;
            }
        }

        public override void AplicarRendimento()
        {
            Console.WriteLine("ℹ️  Conta corrente não possui rendimento.");
        }

        public void CobrarTaxaManutencao()
        {
            if (Saldo >= TaxaManutencao)
            {
                Saldo -= TaxaManutencao;
                AdicionarAoExtrato("Taxa", TaxaManutencao, "Taxa de manutenção");
                Console.WriteLine($"💰 Taxa de manutenção de {TaxaManutencao:C} cobrada.");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Saldo insuficiente para cobrar taxa de manutenção!");
                Console.ResetColor();
            }
        }

        public override string ObterTipoConta() => "CORRENTE";
    }
}
