using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace sistemaEstacionamento.Models
{
    public class estacionamento
    {
        private decimal precoInicial = 0;
        private decimal precoHoras = 0;
        List<string> veiculos = new List<string>();

        public estacionamento(decimal precoInicial, decimal precohoras)
        {
            this.precoInicial = precoInicial;
            this.precoHoras = precohoras;
        }

        public void adiconarVeiculos()
        {
            Console.WriteLine("Digite a placa do veiculo a ser adicionado");
            string placa = Console.ReadLine();
            veiculos.Add(placa);
        }

        public void removerVeiculos()
        {
            Console.WriteLine("Digite a placa do veiculo a ser removido");
            string placa = Console.ReadLine();
            if (veiculos.Any(x => x.ToUpper() == placa.ToUpper()))
            {
                Console.WriteLine("Digite as horas que o veiculo permaneceu estacionado");
                string entradaHoras = Console.ReadLine();
                decimal horas = Convert.ToDecimal(entradaHoras);
                decimal precoTotal = precoInicial + precoHoras * horas;

                veiculos.Remove(placa);
                Console.WriteLine($"A placa {placa} foi removida! o preço a ser pago: {precoTotal}");
            }
            else {
                Console.WriteLine("A placa não é valida");
            }
        }
        public void listarVeiculos() {
            if (veiculos.Any())
            {
                Console.WriteLine("Os veiculos estacionados sãos:");
                foreach (var x in veiculos)
                {
                    Console.WriteLine(x);
                }
            }
            else {
                Console.WriteLine("Não há nenhum veiculo estacionado");
            }
        }
    }
}