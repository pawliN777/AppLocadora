namespace AppLocadora.Entidades
{
    /// <summary>
    /// Modelo de entidade que representa um caminhão.
    /// </summary>
    public class Caminhao(string placa, string modelo, decimal valorDiaria) : Veiculo(placa, modelo, valorDiaria)
    {
        public override decimal CalcularValorLocacao(int dias)
        {
            ValidarDias(dias);

            return (ValorDiaria * dias) + 150m;
        }
    }
}