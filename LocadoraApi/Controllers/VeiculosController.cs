
using Microsoft.AspNetCore.Mvc;
using LocadoraApi.Models;
using LocadoraApi.Repositories;

namespace LocadoraApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly IVeiculoRepository _repository;

    public VeiculosController(IVeiculoRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public IActionResult Listar()
    {
        var veiculos = _repository.ObterTodos();

        var resultado = veiculos.Select(v => new
        {
            id = v.Id,
            tipo = v.GetType().Name,
            placa = v.Placa,
            modelo = v.Modelo,
            anofabricacao = v.AnoFabricacao,
            descricao = v.Descricao(),
            diaria = v.CalcularDiaria()
        });

        return Ok(resultado);
    }

    [HttpPost("carro")]
    public IActionResult CadastrarCarro([FromBody] Carro carro)
    {
        if (string.IsNullOrWhiteSpace(carro.Placa))
            return BadRequest("A placa é obrigatória.");

        if (string.IsNullOrWhiteSpace(carro.Modelo))
            return BadRequest("O modelo é obrigatório.");

        if (carro.AnoFabricacao < 1900 ||
            carro.AnoFabricacao > DateTime.Today.Year + 1)
            return BadRequest("Ano de fabricação inválido.");

        if (carro.NumeroPortas < 2 || carro.NumeroPortas > 5)
            return BadRequest("O número de portas deve estar entre 2 e 5.");

        _repository.Adicionar(carro);

        return CreatedAtAction(nameof(Listar), carro);
    }

    [HttpGet("{id}/valor")]
    public IActionResult ObterValor(int id)
    {
        var veiculo = _repository.ObterPorId(id);

        if (veiculo == null)
            return NotFound("Veículo não encontrado.");

        var hoje = DateTime.Today;

        var diaria = veiculo.CalcularDiaria();

        var dataDevolucaoPrevista =
            veiculo.DataLocacao?.AddDays(Veiculo.PrazoLocacaoDias);

        int diasLocados = 0;

        if (veiculo.DataLocacao.HasValue)
        {
            diasLocados = Math.Max(
                0,
                (hoje - veiculo.DataLocacao.Value).Days
            );
        }

        decimal valorTotal = diaria * diasLocados;

        return Ok(new
        {
            id = veiculo.Id,
            placa = veiculo.Placa,
            dataLocacao = veiculo.DataLocacao,
            dataDevolucaoPrevista = dataDevolucaoPrevista,
            diaria = diaria,
            diasLocados = diasLocados,
            valorTotal = valorTotal
        });
    }
}
