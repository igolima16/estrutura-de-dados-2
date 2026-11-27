using System;

namespace ProjetoTransporte
{
    public class Viagem
    {
        public Garagem Origem { get; set; }
        public Garagem Destino { get; set; }
        public Veiculo Veiculo { get; set; }
        public int Passageiros { get; set; }

        public Viagem(Garagem origem, Garagem destino, Veiculo veiculo)
        {
            Origem = origem;
            Destino = destino;
            Veiculo = veiculo;
            Passageiros = veiculo.Lotacao;
        }

        public override string ToString()
        {
            return "Origem: " + Origem.Local +
                   " -> Destino: " + Destino.Local +
                   " | Van " + Veiculo.Id + " (" + Veiculo.Placa + ")" +
                   " | Passageiros: " + Passageiros;
        }
    }
}
