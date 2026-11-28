
namespace LocadoraApi.Models;

public class Carro : Veiculo, IRastreavel
{
    public int NumeroPortas { get; set; }

    public override decimal CalcularDiaria()
    {
        return 150.00m;
    }

    public override string Descricao()
    {
        return $"Carro: {Modelo}, Placa: {Placa}, Portas: {NumeroPortas}";
    }

    public string Rastrear()
    {
        return $"Carro com placa {Placa} foi localizado.";
    }
}
