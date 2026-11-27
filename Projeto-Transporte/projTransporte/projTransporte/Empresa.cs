using System;
using System.Collections.Generic;

namespace projTransporte
{
    internal class Empresa
    {
        private List<Veiculo> veiculos;
        private List<Garagem> garagens;
        private List<Viagem> viagens;
        private bool jornadaIniciada;

        public bool JornadaIniciada { get => jornadaIniciada; }
        public List<Veiculo> Veiculos { get => veiculos; }
        public List<Garagem> Garagens { get => garagens; }

        public Empresa()
        {
            veiculos = new List<Veiculo>();
            garagens = new List<Garagem>();
            viagens = new List<Viagem>();
            jornadaIniciada = false;
        }

        // Só com a jornada encerrada. O número da van é sequencial (1, 2, 3...).
        public bool cadastrarVeiculo(int capacidade)
        {
            if (jornadaIniciada || capacidade <= 0)
                return false;
            veiculos.Add(new Veiculo(veiculos.Count + 1, capacidade));
            return true;
        }

        // Só com a jornada encerrada. O id da garagem é sequencial.
        public bool cadastrarGaragem(string nome)
        {
            if (jornadaIniciada || string.IsNullOrWhiteSpace(nome))
                return false;
            garagens.Add(new Garagem(garagens.Count + 1, nome.Trim()));
            return true;
        }

        // Pesquisa pelo id; null se não existir.
        public Garagem pesquisarGaragem(Garagem g)
        {
            int i = garagens.IndexOf(g);
            return i >= 0 ? garagens[i] : null;
        }

        // Esvazia as garagens e distribui os veículos alternadamente:
        // o veículo i (em ordem de número) vai para a garagem i mod nº de garagens.
        // Exige jornada encerrada, 2 ou mais garagens e 1 ou mais veículos.
        public bool iniciarJornada()
        {
            if (jornadaIniciada || garagens.Count < 2 || veiculos.Count == 0)
                return false;

            foreach (Garagem g in garagens)
                g.esvaziar();

            for (int i = 0; i < veiculos.Count; i++)
                garagens[i % garagens.Count].estacionar(veiculos[i]);

            viagens.Clear();
            jornadaIniciada = true;
            return true;
        }

        // Gera o resumo veículo a veículo, limpa as viagens e encerra a jornada.
        // Retorna null se a jornada não estava iniciada.
        public List<ResumoVeiculo> encerrarJornada()
        {
            if (!jornadaIniciada)
                return null;

            List<ResumoVeiculo> resumo = new List<ResumoVeiculo>();
            foreach (Veiculo v in veiculos)
            {
                int qtde = 0;
                int pass = 0;
                foreach (Viagem viagem in viagens)
                {
                    if (viagem.Veiculo.Equals(v))
                    {
                        qtde++;
                        pass += viagem.Passageiros;
                    }
                }
                resumo.Add(new ResumoVeiculo(v, qtde, pass));
            }

            viagens.Clear();
            jornadaIniciada = false;
            return resumo;
        }

        // A van da frente da origem sai, vai ao destino e é estacionada lá.
        // Exige jornada iniciada, origem diferente do destino e origem não vazia.
        public bool liberarViagem(Garagem origem, Garagem destino)
        {
            if (!jornadaIniciada || origem == null || destino == null ||
                origem.Equals(destino) || origem.vazia())
                return false;

            Veiculo v = origem.sair();
            destino.estacionar(v);
            viagens.Add(new Viagem(origem, destino, v));
            return true;
        }

        public List<Viagem> viagensEntre(Garagem origem, Garagem destino)
        {
            return viagens.FindAll(v => v.Origem.Equals(origem) && v.Destino.Equals(destino));
        }

        public int qtdeViagens(Garagem origem, Garagem destino)
        {
            return viagensEntre(origem, destino).Count;
        }

        public int passageirosTransportados(Garagem origem, Garagem destino)
        {
            int total = 0;
            foreach (Viagem v in viagensEntre(origem, destino))
                total += v.Passageiros;
            return total;
        }
    }
}
