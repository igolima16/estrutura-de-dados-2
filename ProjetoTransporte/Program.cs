using System;

namespace ProjetoTransporte
{
    class Program
    {
        static void Main(string[] args)
        {
            Frota frota = new Frota();

            // Frota inicial: 2 garagens (Congonhas e Guarulhos) e 8 vans (1 a 8)
            frota.CadastrarGaragem(new Garagem(1, "Congonhas"));
            frota.CadastrarGaragem(new Garagem(2, "Guarulhos"));

            for (int i = 1; i <= 8; i++)
            {
                frota.CadastrarVeiculo(new Veiculo(i, "VAN-000" + i, 15));
            }

            int opcao = -1;
            while (opcao != 0)
            {
                Console.WriteLine("\n================ MENU ================");
                Console.WriteLine("0. Finalizar");
                Console.WriteLine("1. Cadastrar veiculo");
                Console.WriteLine("2. Cadastrar garagem");
                Console.WriteLine("3. Iniciar jornada");
                Console.WriteLine("4. Encerrar jornada");
                Console.WriteLine("5. Liberar viagem de origem para destino");
                Console.WriteLine("6. Listar veiculos em determinada garagem");
                Console.WriteLine("7. Informar quantidade de viagens de origem para destino");
                Console.WriteLine("8. Listar viagens efetuadas de origem para destino");
                Console.WriteLine("9. Informar quantidade de passageiros de origem para destino");
                Console.Write("Opcao: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                {
                    opcao = -1;
                }
                Console.WriteLine();

                switch (opcao)
                {
                    case 0:
                        Console.WriteLine("Encerrando programa...");
                        break;

                    case 1:
                        if (frota.JornadaAtiva)
                        {
                            Console.WriteLine("Erro: Encerre a jornada antes de cadastrar veiculos.");
                            break;
                        }
                        Console.Write("ID do veiculo: ");
                        int idV = int.Parse(Console.ReadLine());
                        Console.Write("Placa: ");
                        string placa = Console.ReadLine();
                        Console.Write("Lotacao: ");
                        int lotacao = int.Parse(Console.ReadLine());
                        frota.CadastrarVeiculo(new Veiculo(idV, placa, lotacao));
                        Console.WriteLine("Veiculo cadastrado!");
                        break;

                    case 2:
                        if (frota.JornadaAtiva)
                        {
                            Console.WriteLine("Erro: Encerre a jornada antes de cadastrar garagens.");
                            break;
                        }
                        Console.Write("ID da garagem: ");
                        int idG = int.Parse(Console.ReadLine());
                        Console.Write("Nome/Aeroporto: ");
                        string local = Console.ReadLine();
                        frota.CadastrarGaragem(new Garagem(idG, local));
                        Console.WriteLine("Garagem cadastrada!");
                        break;

                    case 3:
                        if (frota.JornadaAtiva)
                        {
                            Console.WriteLine("A jornada ja esta iniciada.");
                        }
                        else
                        {
                            frota.IniciarJornada();
                            Console.WriteLine("Jornada iniciada! Veiculos distribuidos alternadamente.");
                        }
                        break;

                    case 4:
                        if (!frota.JornadaAtiva)
                        {
                            Console.WriteLine("A jornada nao foi iniciada.");
                        }
                        else
                        {
                            frota.EncerrarJornada();
                            Console.WriteLine("Jornada encerrada!");
                        }
                        break;

                    case 5:
                        if (!frota.JornadaAtiva)
                        {
                            Console.WriteLine("Erro: Inicie a jornada antes de liberar viagens.");
                            break;
                        }
                        MostrarGaragens(frota);
                        Console.Write("ID da garagem de Origem: ");
                        int orig5 = int.Parse(Console.ReadLine());
                        Console.Write("ID da garagem de Destino: ");
                        int dest5 = int.Parse(Console.ReadLine());
                        frota.LiberarViagem(orig5, dest5);
                        break;

                    case 6:
                        MostrarGaragens(frota);
                        Console.Write("ID da garagem: ");
                        int idGar = int.Parse(Console.ReadLine());
                        Garagem g = frota.BuscarGaragem(idGar);
                        if (g == null)
                        {
                            Console.WriteLine("Garagem nao encontrada.");
                        }
                        else
                        {
                            Console.WriteLine("Garagem: " + g.Local);
                            Console.WriteLine("Quantidade de veiculos: " + g.QtdeVeiculos());
                            Console.WriteLine("Potencial de transporte: " + g.PotencialTransporte() + " passageiros");
                            foreach (Veiculo v in g.Veiculos)
                            {
                                Console.WriteLine("  -> " + v);
                            }
                        }
                        break;

                    case 7:
                        MostrarGaragens(frota);
                        Console.Write("ID da garagem de Origem: ");
                        int orig7 = int.Parse(Console.ReadLine());
                        Console.Write("ID da garagem de Destino: ");
                        int dest7 = int.Parse(Console.ReadLine());
                        int contViagens = 0;
                        foreach (Viagem vi in frota.Viagens)
                        {
                            if (vi.Origem.Id == orig7 && vi.Destino.Id == dest7)
                                contViagens++;
                        }
                        Console.WriteLine("Quantidade de viagens efetuadas: " + contViagens);
                        break;

                    case 8:
                        MostrarGaragens(frota);
                        Console.Write("ID da garagem de Origem: ");
                        int orig8 = int.Parse(Console.ReadLine());
                        Console.Write("ID da garagem de Destino: ");
                        int dest8 = int.Parse(Console.ReadLine());
                        Console.WriteLine("--- Viagens Efetuadas ---");
                        foreach (Viagem vi in frota.Viagens)
                        {
                            if (vi.Origem.Id == orig8 && vi.Destino.Id == dest8)
                                Console.WriteLine(vi);
                        }
                        break;

                    case 9:
                        MostrarGaragens(frota);
                        Console.Write("ID da garagem de Origem: ");
                        int orig9 = int.Parse(Console.ReadLine());
                        Console.Write("ID da garagem de Destino: ");
                        int dest9 = int.Parse(Console.ReadLine());
                        int totalPass = 0;
                        foreach (Viagem vi in frota.Viagens)
                        {
                            if (vi.Origem.Id == orig9 && vi.Destino.Id == dest9)
                                totalPass += vi.Passageiros;
                        }
                        Console.WriteLine("Total de passageiros transportados: " + totalPass);
                        break;

                    default:
                        Console.WriteLine("Opcao invalida!");
                        break;
                }
            }
        }

        static void MostrarGaragens(Frota frota)
        {
            Console.WriteLine("Garagens disponiveis:");
            foreach (Garagem g in frota.Garagens)
            {
                Console.WriteLine("  " + g);
            }
        }
    }
}
