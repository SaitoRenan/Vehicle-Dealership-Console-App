using Concessionaria.Models;
using Concessionaria.Repositories;
using Concessionaria.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Concessionaria.Controllers;

// GET lê, POST cria, PUT altera e DELETE apaga. Ver o estoque é livre; mudar exige entrar ([Authorize]).
[ApiController, Route("api/carros")]
public class CarrosController(CarroRepository carros, VendaService vendas) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Listar(string? busca, string? situacao)
    {
        var lista = (await carros.ListarAsync(busca, situacao)).ToList();
        // Visitante vê que o carro está reservado, mas não vê para quem.
        if (User.Identity?.IsAuthenticated != true)
            foreach (var c in lista) (c.ReservaCliente, c.ReservaClienteId) = (null, null);
        return Ok(lista);
    }

    [HttpPost, Authorize]
    public async Task<IActionResult> Criar(CarroPedido pedido)
    {
        var id = await carros.CriarAsync(pedido);
        return Created($"/api/carros/{id}", new { id });
    }

    [HttpPut("{id:int}"), Authorize]
    public async Task<IActionResult> Alterar(int id, CarroPedido pedido) =>
        await carros.AlterarAsync(id, pedido) ? NoContent() : throw RegraException.NaoEncontrado("Carro");

    [HttpDelete("{id:int}"), Authorize]
    public async Task<IActionResult> Apagar(int id) =>
        await carros.ApagarAsync(id) ? NoContent() : throw RegraException.NaoEncontrado("Carro");

    [HttpPut("{id:int}/reserva"), Authorize]
    public async Task<IActionResult> Reservar(int id, ReservaPedido pedido)
    {
        await vendas.ReservarAsync(id, pedido.ClienteId);
        return NoContent();
    }

    [HttpDelete("{id:int}/reserva"), Authorize]
    public async Task<IActionResult> SoltarReserva(int id)
    {
        await vendas.ReservarAsync(id, null);
        return NoContent();
    }
}
