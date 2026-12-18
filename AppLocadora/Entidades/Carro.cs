namespace AppLocadora.Entidades
{
    /// <summary>
    /// Modelo de entidade que representa um carro.
    /// </summary>
    public class Carro(string placa, string modelo, decimal valorDiaria) : Veiculo(placa, modelo, valorDiaria)
    {
        public override decimal CalcularValorLocacao(int dias)
        {
            ValidarDias(dias);

            return (ValorDiaria * dias) + 50m;
        }
    }
}