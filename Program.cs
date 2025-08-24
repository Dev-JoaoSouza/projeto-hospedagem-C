using System.Text;
using projeto_hospedagem_C.Models;

Console.OutputEncoding = Encoding.UTF8;

// Cria os modelos de hópedes e cadastra na lista de hóspedes
List<Pessoa> hospedes = new List<Pessoa>();

Pessoa p1 = new Pessoa(nome: "Hópede 1");
Pessoa p2 = new Pessoa(nome: "Hópede 2");

hospedes.Add(p1);
hospedes.Add(p2);

// Cria a suite
Suite suite = new Suite(tipoSuite: "Premium", capacidade: 2, valorDiaria: 30);

// Cria uma nova reserva, passando a suíte e os hópedes
Reserva reserva = new Reserva(diasReservados: 15);
reserva.CadastrarSuite(suite);
reserva.CadastrarHospedes(hospedes);

// Exibe a quantidade de hóspedes e o valor da diária
Console.WriteLine($"Hópedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor diária: {reserva.CalcularValorDiaria()}");