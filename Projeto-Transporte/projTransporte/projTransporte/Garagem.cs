using System;
using System.Collections.Generic;

namespace projTransporte
{
    // Garagem de acesso único: os veículos entram de ré, um na frente do outro.
    // O último que estaciona fica na frente e é o primeiro a sair (pilha).
    internal class Garagem
    {
        private int id;
        private string nome;
        private Stack<Veiculo> vagas;

        public int Id { get => id; set => id = value; }
        public string Nome { get => nome; set => nome = value; }

        public Garagem(int id, string nome)
        {
            this.id = id;
            this.nome = nome;
            this.vagas = new Stack<Veiculo>();
        }

        public Garagem(int id) : this(id, "")
        { }

        public Garagem() : this(0, "")
        { }

        // Push: o veículo fica na frente dos que já estavam.
        public void estacionar(Veiculo v)
        {
            vagas.Push(v);
        }

        // Pop: sai o veículo da frente; null se a garagem estiver vazia.
        public Veiculo sair()
        {
            if (vagas.Count == 0)
                return null;
            return vagas.Pop();
        }

        public bool vazia()
        {
            return vagas.Count == 0;
        }

        public int qtdeVeiculos()
        {
            return vagas.Count;
        }

        // Soma das capacidades dos veículos que estão na garagem.
        public int potencialTransporte()
        {
            int total = 0;
            foreach (Veiculo v in vagas)
                total += v.Capacidade;
            return total;
        }

        // Do veículo da frente (topo da pilha) ao do fundo.
        public Veiculo[] listarVeiculos()
        {
            return vagas.ToArray();
        }

        // Auxiliar (usado no início da jornada, antes de redistribuir a frota).
        public void esvaziar()
        {
            vagas.Clear();
        }

        public override string ToString()
        {
            return id + " - " + nome;
        }

        public override bool Equals(object obj)
        {
            Garagem outra = obj as Garagem;
            return outra != null && this.id == outra.id;
        }

        public override int GetHashCode()
        {
            return id.GetHashCode();
        }
    }
}
