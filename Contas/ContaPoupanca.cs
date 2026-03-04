using System;

namespace Banco_RADS.Contas
{
    public class ContaPoupanca : ContaBancaria
    {
        public decimal TaxaRendimentoMensal { get; private set; }
        private DateTime DataUltimoRendimento;

        public ContaPoupanca(string numeroConta, string titular, decimal depositoInicial = 0,
                            decimal taxaRendimentoMensal = 0.005m) // 0.5% ao mês
            : base(numeroConta, titular, depositoInicial)
        {
            TaxaRendimentoMensal = taxaRendimentoMensal;
            DataUltimoRendimento = DataAbertura;
        }

        public override void AplicarRendimento()
        {
            if (!Ativa)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Conta inativa. Não é possível aplicar rendimento.");
                Console.ResetColor();
                return;
            }

            if (Saldo <= 0)
            {
                Console.WriteLine("ℹ️  Saldo zerado ou negativo. Rendimento não aplicado.");
                return;
            }

            DateTime hoje = DateTime.Now;
            int diasDesdeUltimoRendimento = (hoje - DataUltimoRendimento).Days;

            if (diasDesdeUltimoRendimento >= 30)
            {
                int mesesRendimento = diasDesdeUltimoRendimento / 30;
                decimal rendimentoTotal = 0;

                for (int i = 0; i < mesesRendimento; i++)
                {
                    decimal rendimento = Saldo * TaxaRendimentoMensal;
                    Saldo += rendimento;
                    rendimentoTotal += rendimento;
                }

                DataUltimoRendimento = DataUltimoRendimento.AddMonths(mesesRendimento);

                AdicionarAoExtrato("Rendimento", rendimentoTotal,
                    $"Rendimento de {mesesRendimento} mês(es) à taxa de {TaxaRendimentoMensal:P}");

                Console.WriteLine($"💰 Rendimento de {rendimentoTotal:C} aplicado ({TaxaRendimentoMensal:P} ao mês)!");
            }
            else
            {
                int diasRestantes = 30 - diasDesdeUltimoRendimento;
                Console.WriteLine($"ℹ️  Próximo rendimento em {diasRestantes} dia(s)");
            }
        }

        public void SimularRendimento(int meses)
        {
            decimal saldoSimulado = Saldo;
            Console.WriteLine($"\n📈 SIMULAÇÃO DE RENDIMENTO PARA {meses} MESES");
            Console.WriteLine($"Taxa mensal: {TaxaRendimentoMensal:P}");
            Console.WriteLine("────────────────────────────────");

            for (int i = 1; i <= meses; i++)
            {
                decimal rendimento = saldoSimulado * TaxaRendimentoMensal;
                saldoSimulado += rendimento;
                Console.WriteLine($"Mês {i}: Saldo = {saldoSimulado:C} (Rendimento: {rendimento:C})");
            }

            Console.WriteLine($"────────────────────────────────");
            Console.WriteLine($"Saldo final após {meses} meses: {saldoSimulado:C}");
        }

        public override string ObterTipoConta() => "POUPANÇA";
    }
}
