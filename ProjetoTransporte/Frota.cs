using System;
using System.Collections.Generic;

namespace ProjetoTransporte
{
    public class Frota
    {
        public List<Veiculo> Veiculos { get; set; }
        public List<Garagem> Garagens { get; set; }
        public List<Viagem> Viagens { get; set; }
        public bool JornadaAtiva { get; set; }

        public Frota()
        {
            Veiculos = new List<Veiculo>();
            Garagens = new List<Garagem>();
            Viagens = new List<Viagem>();
            JornadaAtiva = false;
        }

        public Garagem BuscarGaragem(int id)
        {
            foreach (Garagem g in Garagens)
            {
                if (g.Id == id)
                    return g;
            }
            return null;
        }

        public void CadastrarVeiculo(Veiculo v)
        {
            Veiculos.Add(v);
        }

        public void CadastrarGaragem(Garagem g)
        {
            Garagens.Add(g);
        }

        public void IniciarJornada()
        {
            foreach (Garagem g in Garagens)
            {
                g.Veiculos.Clear();
            }

            // Distribuicao alternada dos veiculos entre as garagens
            for (int i = 0; i < Veiculos.Count; i++)
            {
                Veiculos[i].PassageirosTransportados = 0;
                Garagem destino = Garagens[i % Garagens.Count];
                destino.Estacionar(Veiculos[i]);
            }

            JornadaAtiva = true;
        }

        public void EncerrarJornada()
        {
            Console.WriteLine("--- PASSAGEIROS TRANSPORTADOS POR VEICULO ---");
            foreach (Veiculo v in Veiculos)
            {
                Console.WriteLine("Van " + v.Id + " (" + v.Placa + "): " + v.PassageirosTransportados + " passageiros");
                v.PassageirosTransportados = 0;
            }

            // Limpa ocorrencias das viagens anteriores e pilhas das garagens
            Viagens.Clear();
            foreach (Garagem g in Garagens)
            {
                g.Veiculos.Clear();
            }

            JornadaAtiva = false;
        }

        public bool LiberarViagem(int idOrigem, int idDestino)
        {
            Garagem origem = BuscarGaragem(idOrigem);
            Garagem destino = BuscarGaragem(idDestino);

            if (origem == null || destino == null || idOrigem == idDestino)
            {
                Console.WriteLine("Origem ou destino invalidos.");
                return false;
            }

            if (origem.QtdeVeiculos() == 0)
            {
                Console.WriteLine("Garagem de origem vazia! Aguarde um veiculo retornar.");
                return false;
            }

            Veiculo v = origem.Sair();
            v.PassageirosTransportados += v.Lotacao;
            destino.Estacionar(v);

            Viagem novaViagem = new Viagem(origem, destino, v);
            Viagens.Add(novaViagem);

            Console.WriteLine("Viagem realizada: " + novaViagem);
            return true;
        }
    }
}
