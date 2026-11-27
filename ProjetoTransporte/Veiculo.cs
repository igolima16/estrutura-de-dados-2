using System;

namespace ProjetoTransporte
{
    public class Veiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; }
        public int Lotacao { get; set; }
        public int PassageirosTransportados { get; set; }

        public Veiculo(int id, string placa, int lotacao)
        {
            Id = id;
            Placa = placa;
            Lotacao = lotacao;
            PassageirosTransportados = 0;
        }

        public override string ToString()
        {
            return "Van " + Id + " | Placa: " + Placa + " | Lotacao: " + Lotacao;
        }
    }
}
