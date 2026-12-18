namespace AppLocadora.Entidades
{
    /// <summary>
    /// Modelo de entidade que representa uma motocicleta.
    /// </summary>
    public class Motocicleta(string placa, string modelo, decimal valorDiaria) : Veiculo(placa, modelo, valorDiaria)
    {
        public override decimal CalcularValorLocacao(int dias)
        {
            ValidarDias(dias);

            return (ValorDiaria * dias) + 20m;
        }
    }
}