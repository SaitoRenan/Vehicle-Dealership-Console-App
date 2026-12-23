using System.ComponentModel.DataAnnotations;
using Concessionaria.Models;
using Concessionaria.Repositories;
using Concessionaria.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Concessionaria.Controllers;

[ApiController, Route("api")]
public class VendasController(VendaRepository vendas, VendaService servico) : ControllerBase
{
    [HttpGet("vendas"), Authorize]
    public async Task<IActionResult> Listar() => Ok(await vendas.ListarAsync());

    [HttpPost("vendas"), Authorize]
    public async Task<IActionResult> Vender(VendaPedido pedido)
    {
        var id = await servico.VenderAsync(pedido);
        return Created($"/api/vendas/{id}", new { id });
    }

    [HttpDelete("vendas/{id:int}"), Authorize]
    public async Task<IActionResult> Cancelar(int id) =>
        await vendas.CancelarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Venda");

    // A conta fica só no servidor. A tela pergunta aqui, então o valor mostrado é sempre o valor gravado.
    [HttpGet("simulacao")]
    public IActionResult Simular([Range(1, 50_000_000)] decimal preco, [Range(0, 50_000_000)] decimal entrada, [Range(0, 72)] int parcelas, [Range(0, 15)] decimal juros) =>
        Ok(VendaService.Simular(preco, entrada, parcelas, juros));

    [HttpGet("painel"), Authorize]
    public async Task<IActionResult> Painel() => Ok(await vendas.PainelAsync());
}
