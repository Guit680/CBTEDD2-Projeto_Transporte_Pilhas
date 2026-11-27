using System;
using System.Collections.Generic;

namespace projTransporte
{
    internal class Program
    {
        // Capacidade assumida para as vans da frota inicial (o enunciado não informa).
        const int CAPACIDADE_PADRAO = 15;

        static Empresa empresa = new Empresa();

        static void Main(string[] args)
        {
            carregaFrotaInicial();

            int op;
            do
            {
                Console.WriteLine();
                Console.WriteLine("===== TRANSPORTE - FRETAMENTO =====");
                Console.WriteLine("Jornada: {0}", empresa.JornadaIniciada ? "INICIADA" : "ENCERRADA");
                Console.WriteLine("0. Finalizar");
                Console.WriteLine("1. Cadastrar veículo");
                Console.WriteLine("2. Cadastrar garagem");
                Console.WriteLine("3. Iniciar jornada");
                Console.WriteLine("4. Encerrar jornada");
                Console.WriteLine("5. Liberar viagem (origem -> destino)");
                Console.WriteLine("6. Listar veículos de uma garagem");
                Console.WriteLine("7. Quantidade de viagens (origem -> destino)");
                Console.WriteLine("8. Listar viagens (origem -> destino)");
                Console.WriteLine("9. Passageiros transportados (origem -> destino)");
                op = lerInt("Opção: ");

                switch (op)
                {
                    case 0: Console.WriteLine("Encerrando..."); break;
                    case 1: cadastrarVeiculo(); break;
                    case 2: cadastrarGaragem(); break;
                    case 3: iniciarJornada(); break;
                    case 4: encerrarJornada(); break;
                    case 5: liberarViagem(); break;
                    case 6: listarVeiculos(); break;
                    case 7: qtdeViagens(); break;
                    case 8: listarViagens(); break;
                    case 9: passageiros(); break;
                    default: Console.WriteLine("Opção inválida!"); break;
                }
            } while (op != 0);
        }

        // A empresa já opera Congonhas <-> Guarulhos com 8 vans (numeradas de 1 a 8).
        static void carregaFrotaInicial()
        {
            empresa.cadastrarGaragem("Congonhas");
            empresa.cadastrarGaragem("Guarulhos");
            for (int i = 0; i < 8; i++)
                empresa.cadastrarVeiculo(CAPACIDADE_PADRAO);
        }

        static void cadastrarVeiculo()
        {
            if (empresa.JornadaIniciada)
            {
                Console.WriteLine("Cadastros só são permitidos com a jornada encerrada!");
                return;
            }
            int cap = lerInt("Capacidade (passageiros) da van: ");
            if (empresa.cadastrarVeiculo(cap))
                Console.WriteLine("Cadastrado: {0}", empresa.Veiculos[empresa.Veiculos.Count - 1]);
            else
                Console.WriteLine("Capacidade inválida (deve ser maior que zero)!");
        }

        static void cadastrarGaragem()
        {
            if (empresa.JornadaIniciada)
            {
                Console.WriteLine("Cadastros só são permitidos com a jornada encerrada!");
                return;
            }
            Console.Write("Nome da garagem (aeroporto): ");
            if (empresa.cadastrarGaragem(Console.ReadLine()))
                Console.WriteLine("Cadastrada: {0}", empresa.Garagens[empresa.Garagens.Count - 1]);
            else
                Console.WriteLine("Nome inválido!");
        }

        static void iniciarJornada()
        {
            if (empresa.JornadaIniciada)
            {
                Console.WriteLine("A jornada já está iniciada!");
                return;
            }
            if (empresa.Garagens.Count < 2)
            {
                Console.WriteLine("São necessárias pelo menos 2 garagens!");
                return;
            }
            if (empresa.Veiculos.Count == 0)
            {
                Console.WriteLine("Não há veículos cadastrados!");
                return;
            }
            empresa.iniciarJornada();
            Console.WriteLine("Jornada iniciada. Veículos distribuídos entre as garagens:");
            foreach (Garagem g in empresa.Garagens)
                Console.WriteLine("  {0}: {1} veículo(s)", g, g.qtdeVeiculos());
        }

        static void encerrarJornada()
        {
            List<ResumoVeiculo> resumo = empresa.encerrarJornada();
            if (resumo == null)
            {
                Console.WriteLine("A jornada não está iniciada!");
                return;
            }
            Console.WriteLine("=== Resumo da jornada ===");
            int totalViagens = 0, totalPass = 0;
            foreach (ResumoVeiculo r in resumo)
            {
                Console.WriteLine(r);
                totalViagens += r.QtdeViagens;
                totalPass += r.Passageiros;
            }
            Console.WriteLine("Total: {0} viagem(ns), {1} passageiros", totalViagens, totalPass);
            Console.WriteLine("Jornada encerrada.");
        }

        static void liberarViagem()
        {
            if (!empresa.JornadaIniciada)
            {
                Console.WriteLine("A jornada não foi iniciada: nenhuma viagem pode ser liberada!");
                return;
            }
            Garagem origem = pedirGaragem("Origem");
            if (origem == null) return;
            Garagem destino = pedirGaragem("Destino");
            if (destino == null) return;

            if (origem.Equals(destino))
            {
                Console.WriteLine("Origem e destino devem ser diferentes!");
                return;
            }
            if (origem.vazia())
            {
                Console.WriteLine("A garagem {0} está vazia: aguarde o retorno de um veículo.", origem.Nome);
                return;
            }

            Veiculo saindo = origem.listarVeiculos()[0];
            empresa.liberarViagem(origem, destino);
            Console.WriteLine("Viagem liberada: Van {0} saiu de {1} para {2} com {3} passageiros.",
                saindo.Numero, origem.Nome, destino.Nome, saindo.Capacidade);
        }

        static void listarVeiculos()
        {
            Garagem g = pedirGaragem("Garagem");
            if (g == null) return;

            Console.WriteLine("=== {0} ===", g);
            Console.WriteLine("Veículos: {0} | Potencial de transporte: {1} passageiros",
                g.qtdeVeiculos(), g.potencialTransporte());
            Veiculo[] lista = g.listarVeiculos();
            if (lista.Length == 0)
                Console.WriteLine("  (garagem vazia)");
            for (int i = 0; i < lista.Length; i++)
                Console.WriteLine("  {0}{1}", lista[i], i == 0 ? "  <- próximo a sair" : "");
        }

        static void qtdeViagens()
        {
            Garagem origem, destino;
            if (!pedirRota(out origem, out destino)) return;
            Console.WriteLine("Viagens de {0} para {1}: {2}",
                origem.Nome, destino.Nome, empresa.qtdeViagens(origem, destino));
        }

        static void listarViagens()
        {
            Garagem origem, destino;
            if (!pedirRota(out origem, out destino)) return;

            List<Viagem> lista = empresa.viagensEntre(origem, destino);
            Console.WriteLine("=== Viagens de {0} para {1}: {2} ===", origem.Nome, destino.Nome, lista.Count);
            foreach (Viagem v in lista)
                Console.WriteLine("  " + v);
        }

        static void passageiros()
        {
            Garagem origem, destino;
            if (!pedirRota(out origem, out destino)) return;
            Console.WriteLine("Passageiros transportados de {0} para {1}: {2}",
                origem.Nome, destino.Nome, empresa.passageirosTransportados(origem, destino));
        }

        // ---------- auxiliares ----------
        static bool pedirRota(out Garagem origem, out Garagem destino)
        {
            destino = null;
            origem = pedirGaragem("Origem");
            if (origem == null) return false;
            destino = pedirGaragem("Destino");
            return destino != null;
        }

        static Garagem pedirGaragem(string rotulo)
        {
            Console.WriteLine("Garagens:");
            foreach (Garagem g in empresa.Garagens)
                Console.WriteLine("  " + g);
            int id = lerInt(rotulo + " (id da garagem): ");
            Garagem achada = empresa.pesquisarGaragem(new Garagem(id));
            if (achada == null)
                Console.WriteLine("Garagem não encontrada!");
            return achada;
        }

        static int lerInt(string msg)
        {
            int v;
            Console.Write(msg);
            while (!int.TryParse(Console.ReadLine(), out v))
            {
                Console.Write("Valor inválido. " + msg);
            }
            return v;
        }
    }
}
