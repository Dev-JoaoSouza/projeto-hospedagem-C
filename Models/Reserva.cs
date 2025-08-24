using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace projeto_hospedagem_C.Models
{
    public class Reserva
    {
        public List<Pessoa> Hospedes { get; set; }
        public Suite Suite { get; set; }
        public int DiasReservados { get; set; }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            if (Suite != null && hospedes.Count() <= Suite.Capacidade)
            {
                Hospedes = hospedes;
                Console.WriteLine("Hópedes cadastrados com sucesso!");
            }
            else if (Suite == null)
            {
                throw new Exception("É necessário cadastrar uma suíte antes de cadastrar os hóspedes.");
            }
            else
            {
                throw new Exception($"A suíte escolhida não comporta o número de hóspedes. Capacidade da suíte: {Suite.Capacidade}, Número de hóspedes: {hospedes.Count()}");
            }
        }

        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return Hospedes.Count();
        }

        public decimal CalcularValorDiaria()
        {
            decimal valor = DiasReservados * Suite.ValorDiaria;

            if (DiasReservados >= 10)
            {
                decimal desconto = valor * 0.10M;
                valor -= desconto;
            }

            return valor;
        }
    }
}