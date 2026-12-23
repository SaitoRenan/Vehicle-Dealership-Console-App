import { ler, apagar } from './api.js';
import { $, esc, dataBr, reais, avisar, confirmar } from './util.js';
import { placaBr } from './estoque.js';

export async function telaVendas() {
    const vendas = await ler('vendas');
    $('#tela').innerHTML = `<div class="cabeca"><h1>Vendas</h1><a class="botao" href="#estoque">Vender um carro</a></div>
        ${vendas.length ? `<div class="rolar"><table><thead><tr><th>Carro</th><th>Cliente</th><th class="some">Data</th><th class="some">Pagamento</th><th class="num">Preço</th><th></th></tr></thead><tbody>
        ${vendas.map(v => `<tr><td><b>${esc(v.carro)}</b><br><small>${esc(placaBr(v.placa))}</small></td><td>${esc(v.cliente)}</td><td class="some">${dataBr(v.data)}</td>
            <td class="some">${v.parcelas ? `${v.parcelas} vezes de ${reais(v.valorParcela)}<br><small>Entrada de ${reais(v.entrada)}</small>` : 'À vista'}</td><td class="num">${reais(v.preco)}</td>
            <td><div class="acoes"><button class="perigo mini" data-id="${v.id}">Cancelar</button></div></td></tr>`).join('')}</tbody></table></div>`
        : '<div class="vazio"><p>Nenhuma venda ainda.</p></div>'}`;
    $('#tela').onclick = e => {
        const v = vendas.find(x => x.id == e.target.dataset?.id);
        if (v) confirmar('Cancelar a venda?', `${v.carro} volta para o estoque.`, 'Cancelar a venda', async () => { await apagar('vendas/' + v.id); avisar('Venda cancelada.'); telaVendas(); });
    };
}
