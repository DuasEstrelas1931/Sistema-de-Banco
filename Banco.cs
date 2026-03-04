using System;

namespace Banco_RADS.Contas
{
    public class BancoRADS
    {
        private List<ContaBancaria> contas;
        public string Nome { get; private set; }
        public string CNPJ { get; private set; }
        public DateTime DataFundacao { get; private set; }

        public BancoRADS()
        {
            Nome = "RADS BANK S.A.";
            CNPJ = "12.345.678/0001-90";
            DataFundacao = new DateTime(2026, 03, 01);
            contas = new List<ContaBancaria>();

            Console.WriteLine($"🏦 BANCO {Nome.ToUpper()}");
            Console.WriteLine($"CNPJ: {CNPJ}");
            Console.WriteLine($"Desde: {DataFundacao:dd/MM/yyyy}");
            Console.WriteLine("═══════════════════════════════\n");
        }

        public void AdicionarConta(ContaBancaria conta)
        {
            contas.Add(conta);
            Console.WriteLine($"✅ Conta {conta.ObterTipoConta()} de {conta.Titular} criada com sucesso!");
        }

        public ContaBancaria BuscarConta(string numeroConta)
        {
            return contas.FirstOrDefault(c => c.NumeroConta == numeroConta);
        }

        public List<ContaBancaria> BuscarContasPorTitular(string nome)
        {
            return contas.Where(c => c.Titular.ToLower().Contains(nome.ToLower())).ToList();
        }

        public void ListarContas()
        {
            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine($"              📋 CONTAS DO {Nome.ToUpper()}");
            Console.WriteLine("═══════════════════════════════════════════════════════════");

            if (contas.Count == 0)
            {
                Console.WriteLine("📭 Nenhuma conta cadastrada.");
                return;
            }

            var contasPorTipo = contas.GroupBy(c => c.ObterTipoConta());

            foreach (var grupo in contasPorTipo)
            {
                Console.WriteLine($"\n{grupo.Key}:");
                Console.WriteLine("───────────────────────────────────────────────────────────");

                foreach (var conta in grupo)
                {
                    Console.WriteLine($"  • {conta.Titular} - Nº: {conta.NumeroConta} - Saldo: {conta.Saldo,10:C} - {(conta.Ativa ? "✅" : "❌")}");
                }
            }

            Console.WriteLine("\n═══════════════════════════════════════════════════════════");
            Console.WriteLine($"TOTAL DE CONTAS: {contas.Count}");
            Console.WriteLine($"PATRIMÔNIO TOTAL: {CalcularPatrimonioTotal():C}");
        }

        public void AplicarRendimentoEmTodasPoupancas()
        {
            var poupancas = contas.OfType<ContaPoupanca>();
            foreach (var poupanca in poupancas)
            {
                poupanca.AplicarRendimento();
            }
        }

        public decimal CalcularPatrimonioTotal()
        {
            return contas.Sum(c => c.Saldo);
        }

        public void EstatisticasBanco()
        {
            Console.Clear();
            Console.WriteLine($"📊 ESTATÍSTICAS DO {Nome.ToUpper()}");
            Console.WriteLine("═══════════════════════════════════════════════════════════");

            Console.WriteLine($"Total de contas: {contas.Count}");
            Console.WriteLine($"Patrimônio total: {CalcularPatrimonioTotal():C}");

            var contasAtivas = contas.Count(c => c.Ativa);
            Console.WriteLine($"Contas ativas: {contasAtivas} ({(contasAtivas * 100.0 / contas.Count):F1}%)");

            var mediaSaldo = contas.Count > 0 ? CalcularPatrimonioTotal() / contas.Count : 0;
            Console.WriteLine($"Média de saldo por conta: {mediaSaldo:C}");

            var correntes = contas.OfType<ContaCorrente>().Count();
            var poupancas = contas.OfType<ContaPoupanca>().Count();
            var salarios = contas.OfType<ContaSalario>().Count();

            Console.WriteLine($"\n📌 Distribuição por tipo:");
            Console.WriteLine($"   • Conta Corrente: {correntes}");
            Console.WriteLine($"   • Conta Poupança: {poupancas}");
            Console.WriteLine($"   • Conta Salário: {salarios}");

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
