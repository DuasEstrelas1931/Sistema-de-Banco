using System;


namespace Banco_RADS.Contas
{
    class Program
    {
        static BancoRADS banco;
        static ContaBancaria contaLogada = null;

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Inicializa o banco RADS
            banco = new BancoRADS();

            bool executando = true;
            while (executando)
            {
                executando = MenuPrincipal();
            }
        }

        static bool MenuPrincipal()
        {
            Console.Clear();           
            Console.WriteLine($"🏦 {banco.Nome}");
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("         MENU PRINCIPAL        ");
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("1. 📝 Criar nova conta");
            Console.WriteLine("2. 🔑 Acessar conta");
            Console.WriteLine("3. 📋 Listar todas as contas");
            Console.WriteLine("4. 📊 Estatísticas do banco");
            Console.WriteLine("5. 💰 Aplicar rendimento (todas poupanças)");
            Console.WriteLine("6. ❌ Sair");
            Console.WriteLine("═══════════════════════════════");
            Console.Write("Escolha uma opção: ");

            string opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    CriarConta();
                    return true;
                case "2":
                    AcessarConta();
                    return true;
                case "3":
                    banco.ListarContas();
                    Pausar();
                    return true;
                case "4":
                    banco.EstatisticasBanco();
                    return true;
                case "5":
                    banco.AplicarRendimentoEmTodasPoupancas();
                    Pausar();
                    return true;
                case "6":
                    Console.WriteLine("\n👋 Obrigado por escolher o Banco RADS! Até logo!");
                    return false;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n❌ Opção inválida!");
                    Console.ResetColor();
                    Pausar();
                    return true;
            }
        }

        static void CriarConta()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("       📝 CRIAR NOVA CONTA     ");
            Console.WriteLine("═══════════════════════════════\n");

            Console.WriteLine("Tipos de conta disponíveis:");
            Console.WriteLine("1. Conta Corrente (com cheque especial)");
            Console.WriteLine("2. Conta Poupança (com rendimento)");
            Console.WriteLine("3. Conta Salário (para funcionários)");
            Console.Write("\nEscolha o tipo de conta (1-3): ");

            string tipo = Console.ReadLine();

            string numeroConta;
            do
            {
                Console.Write("Número da conta (apenas números): ");
                numeroConta = Console.ReadLine();

                if (banco.BuscarConta(numeroConta) != null)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Este número de conta já existe! Tente outro.\n");
                    Console.ResetColor();
                }
            } while (banco.BuscarConta(numeroConta) != null);

            Console.Write("Nome do titular: ");
            string titular = Console.ReadLine();

            Console.Write("Deseja fazer um depósito inicial? (S/N): ");
            bool temDeposito = Console.ReadLine().ToUpper() == "S";

            decimal depositoInicial = 0;
            if (temDeposito)
            {
                Console.Write("Valor do depósito inicial: R$ ");
                decimal.TryParse(Console.ReadLine(), out depositoInicial);
            }

            ContaBancaria novaConta = null;

            switch (tipo)
            {
                case "1": // Conta Corrente
                    Console.Write("Limite do cheque especial (padrão R$ 500,00): R$ ");
                    if (!decimal.TryParse(Console.ReadLine(), out decimal limite))
                        limite = 500;

                    novaConta = new ContaCorrente(numeroConta, titular, depositoInicial, limite);
                    break;

                case "2": // Conta Poupança
                    Console.Write("Taxa de rendimento mensal (% - padrão 0.5%): ");
                    string taxaInput = Console.ReadLine();
                    decimal taxa = string.IsNullOrEmpty(taxaInput) ? 0.005m : decimal.Parse(taxaInput) / 100;

                    novaConta = new ContaPoupanca(numeroConta, titular, depositoInicial, taxa);
                    break;

                case "3": // Conta Salário
                    Console.Write("Nome do empregador: ");
                    string empregador = Console.ReadLine();

                    Console.Write("Salário mensal: R$ ");
                    decimal salario = decimal.Parse(Console.ReadLine());

                    novaConta = new ContaSalario(numeroConta, titular, empregador, salario, depositoInicial);
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Tipo de conta inválido!");
                    Console.ResetColor();
                    Pausar();
                    return;
            }

            banco.AdicionarConta(novaConta);

            Console.WriteLine("\n✅ Conta criada com sucesso!");
            Console.Write("\nDeseja acessar a conta agora? (S/N): ");

            if (Console.ReadLine().ToUpper() == "S")
            {
                contaLogada = novaConta;
                MenuConta();
            }
        }

        static void AcessarConta()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("         🔑 ACESSAR CONTA      ");
            Console.WriteLine("═══════════════════════════════\n");

            banco.ListarContas();

            Console.Write("\nDigite o número da conta que deseja acessar: ");
            string numeroConta = Console.ReadLine();

            contaLogada = banco.BuscarConta(numeroConta);

            if (contaLogada != null)
            {
                Console.WriteLine($"\n✅ Bem-vindo(a), {contaLogada.Titular}!");
                Console.WriteLine($"Tipo de conta: {contaLogada.ObterTipoConta()}");
                Pausar();
                MenuConta();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n❌ Conta não encontrada!");
                Console.ResetColor();
                Pausar();
            }
        }

        static void MenuConta()
        {
            bool voltar = false;

            while (!voltar)
            {
                Console.Clear();
                Console.WriteLine($"🏦 BANCO RADS");
                Console.WriteLine($"👤 {contaLogada.Titular} - Conta {contaLogada.ObterTipoConta()}");
                Console.WriteLine($"💰 SALDO: {contaLogada.Saldo:C}");
                Console.WriteLine("═══════════════════════════════");
                Console.WriteLine("       📋 MENU DA CONTA        ");
                Console.WriteLine("═══════════════════════════════");
                Console.WriteLine("1. 💰 Depositar");
                Console.WriteLine("2. 💸 Sacar");
                Console.WriteLine("3. 🔄 Transferir");
                Console.WriteLine("4. 📊 Ver saldo");
                Console.WriteLine("5. 📋 Ver dados da conta");
                Console.WriteLine("6. 📜 Extrato");

                // Opções específicas por tipo de conta
                if (contaLogada is ContaPoupanca poupanca)
                {
                    Console.WriteLine("7. 💰 Aplicar rendimento");
                    Console.WriteLine("8. 📈 Simular rendimento");
                }
                else if (contaLogada is ContaCorrente corrente)
                {
                    Console.WriteLine("7. 💰 Cobrar taxa de manutenção");
                }
                else if (contaLogada is ContaSalario salario)
                {
                    Console.WriteLine("7. 💰 Receber salário");
                }

                Console.WriteLine("0. 🚪 Sair da conta");
                Console.WriteLine("═══════════════════════════════");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        Depositar();
                        break;
                    case "2":
                        Sacar();
                        break;
                    case "3":
                        Transferir();
                        break;
                    case "4":
                        contaLogada.ExibirSaldo();
                        Pausar();
                        break;
                    case "5":
                        contaLogada.ExibirDadosConta();
                        Pausar();
                        break;
                    case "6":
                        contaLogada.ExibirExtrato();
                        Pausar();
                        break;
                    case "7":
                        if (contaLogada is ContaPoupanca poupanca1)
                            poupanca1.AplicarRendimento();
                        else if (contaLogada is ContaCorrente corrente1)
                            corrente1.CobrarTaxaManutencao();
                        else if (contaLogada is ContaSalario salario1)
                            salario1.ReceberSalario();
                        else
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("❌ Opção inválida!");
                            Console.ResetColor();
                        Pausar();
                        break;
                    case "8":
                        if (contaLogada is ContaPoupanca poupanca2)
                        {
                            Console.Write("Quantos meses deseja simular? ");
                            if (int.TryParse(Console.ReadLine(), out int meses))
                                poupanca2.SimularRendimento(meses);
                        }
                        else 
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("❌ Opção inválida!");
                            Console.ResetColor();
                        Pausar();
                        break;
                    case "0":
                        voltar = true;
                        contaLogada = null;
                        Console.WriteLine("👋 Você saiu da conta!");
                        Pausar();
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("❌ Opção inválida!");
                        Console.ResetColor();
                        Pausar();
                        break;
                }
            }
        }

        static void Depositar()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("         💰 DEPOSITAR          ");
            Console.WriteLine("═══════════════════════════════\n");

            contaLogada.ExibirSaldo();

            Console.Write("\nDigite o valor para depósito: R$ ");
            if (decimal.TryParse(Console.ReadLine(), out decimal valor))
            {
                contaLogada.Depositar(valor);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Valor inválido!");
                Console.ResetColor();
            }

            Pausar();
        }

        static void Sacar()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("          💸 SACAR            ");
            Console.WriteLine("═══════════════════════════════\n");

            contaLogada.ExibirSaldo();

            Console.Write("\nDigite o valor para saque: R$ ");
            if (decimal.TryParse(Console.ReadLine(), out decimal valor))
            {
                contaLogada.Sacar(valor);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Valor inválido!");
                Console.ResetColor();
            }

            Pausar();
        }

        static void Transferir()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════");
            Console.WriteLine("         🔄 TRANSFERIR        ");
            Console.WriteLine("═══════════════════════════════\n");

            contaLogada.ExibirSaldo();

            Console.WriteLine("\n📋 Contas disponíveis:");
            banco.ListarContas();

            Console.Write("\nDigite o número da conta destino: ");
            string numeroDestino = Console.ReadLine();

            ContaBancaria contaDestino = banco.BuscarConta(numeroDestino);

            if (contaDestino == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Conta destino não encontrada!");
                Console.ResetColor();
                Pausar();
                return;
            }

            if (contaDestino == contaLogada)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Não é possível transferir para a mesma conta!");
                Console.ResetColor();
                Pausar();
                return;
            }

            Console.Write("Digite o valor da transferência: R$ ");
            if (decimal.TryParse(Console.ReadLine(), out decimal valor))
            {
                contaLogada.Transferir(contaDestino, valor);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ Valor inválido!");
                Console.ResetColor();
            }

            Pausar();
        }

        static void Pausar()
        {
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }
}
