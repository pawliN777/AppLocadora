namespace AppLocadora.Entidades
{
    /// <summary>
    /// Entidade pai que determina o que é um veículo.
    /// </summary>
    public abstract class Veiculo
    {
        #region Propriedades

        public Guid Id { get; }
        public string Placa { get; }
        public string Modelo { get; }
        public decimal ValorDiaria { get; private set; }
        public bool Disponivel { get; private set; }
            
        #endregion
        
        public Veiculo(string placa, string modelo, decimal valorDiaria)
        {
            if (string.IsNullOrWhiteSpace(placa))
                throw new ArgumentException("Informe a placa.");

            if (string.IsNullOrWhiteSpace(modelo))
                throw new ArgumentException("Informe o modelo.");

            Id = Guid.NewGuid();
            Placa = placa;
            Modelo = modelo;
            Disponivel = true;

            AtualizarDiaria(valorDiaria);
        }

        public void AtualizarDiaria(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("Valor inválido. O valor precisa ser um número positivo.");

            ValorDiaria = valor;
        }

        public void ValidarDias(int dias)
        {
            if (dias <= 0)
                throw new ArgumentException("Valor inválido. Os dias precisam ser um número positivo.");
        }

        public abstract decimal CalcularValorLocacao(int dias);

        public decimal Alugar(int dias)
        {
            if (!Disponivel)
                throw new InvalidOperationException("O veículo está indisponível para locação.");

            var valor = CalcularValorLocacao(dias);

            Disponivel = false;

            return valor;
        }

        public void Devolver()
        {
            if (Disponivel)
                throw new InvalidOperationException("O veículo não está alugado.");

            Disponivel = true;
        }
    }
}