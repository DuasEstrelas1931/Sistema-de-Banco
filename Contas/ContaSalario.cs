using System;

namespace Banco_RADS.Contas
{
    public class ContaSalario : ContaBancaria
    {
        public string Empregador { get; private set; }
        public decimal SalarioMensal { get; private set; }
        private int SaquesGratuitos = 2;
        private int SaquesRealizados = 0;

        public ContaSalario(string numeroConta, string titular, string empregador = "",
                            decimal salarioMensal = 0, decimal depositoInicial = 0)
            : base(numeroConta, titular, depositoInicial, 0, 0) // Sem cheque especial e sem taxa
        {
            Empregador = empregador;
            SalarioMensal = salarioMensal;
        }

        public void ReceberSalario()
        {
            Depositar(SalarioMensal);
            SaquesRealizados = 0; // Reseta contador de saques
            AdicionarAoExtrato("Salário", SalarioMensal, $"Pagamento de {Empregador}");
            Console.WriteLine($"✅ Salário de {SalarioMensal:C} creditado!");
        }

        public override bool Sacar(decimal valor)
        {
            SaquesRealizados++;

            if (SaquesRealizados > SaquesGratuitos)
            {
                decimal taxaSaque = 5.00m; // Taxa de R$ 5,00 por saque extra
                if (Saldo >= valor + taxaSaque)
                {
                    Saldo -= taxaSaque;
                    AdicionarAoExtrato("Taxa de saque", taxaSaque, "Saque extra");
                    Console.WriteLine($"ℹ️  Taxa de saque de {taxaSaque:C} cobrada (saques gratuitos restantes: 0)");
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Saldo insuficiente para saque + taxa!");
                    Console.ResetColor();
                    return false;
                }
            }
            else
            {
                Console.WriteLine($"ℹ️  Saque gratuito! (Saques gratuitos restantes: {SaquesGratuitos - SaquesRealizados})");
            }

            return base.Sacar(valor);
        }

        public override void AplicarRendimento()
        {
            Console.WriteLine("ℹ️  Conta corrente não possui rendimento.");
        }

        public override string ObterTipoConta() => "SALÁRIO";
    }
}
