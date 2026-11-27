using System;
using System.Collections.Generic;

namespace ProjetoTransporte
{
    public class Garagem
    {
        public int Id { get; set; }
        public string Local { get; set; }
        public Stack<Veiculo> Veiculos { get; set; }

        public Garagem(int id, string local)
        {
            Id = id;
            Local = local;
            Veiculos = new Stack<Veiculo>();
        }

        public void Estacionar(Veiculo v)
        {
            Veiculos.Push(v);
        }

        public Veiculo Sair()
        {
            if (Veiculos.Count > 0)
                return Veiculos.Pop();
            return null;
        }

        public int QtdeVeiculos()
        {
            return Veiculos.Count;
        }

        public int PotencialTransporte()
        {
            int total = 0;
            foreach (Veiculo v in Veiculos)
            {
                total += v.Lotacao;
            }
            return total;
        }

        public override string ToString()
        {
            return Id + " - " + Local;
        }
    }
}
