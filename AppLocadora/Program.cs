using AppLocadora.Entidades;

var veiculos = new List<Veiculo>
{
    new Carro("RIO-123", "Peugeot", 100),
    new Motocicleta("RIO-456", "Honda", 80),
    new Caminhao("RIO-789", "Wolkswagen", 200)
};

var diasLocacao = 2;

foreach (var item in veiculos)
{
    Console.WriteLine
    ($"""

        Veículos

            Id               | {item.Id}
            Placa            | {item.Placa}
            Modelo           | {item.Modelo}
            Valor da diária  | {item.ValorDiaria}
            Dias de locação  | {diasLocacao}
            Valor da locação | {item.CalcularValorLocacao(diasLocacao)}

    --------------------------------------------
    """);
}

Console.ReadKey();