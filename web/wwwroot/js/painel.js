import { ler } from './api.js';
import { $, esc, reais } from './util.js';

const barras = (itens, vazio) => {
    const maior = Math.max(...itens.map(i => i.valor));
    return itens.length ? `<div class="barras">${itens.map(i => `<div><span>${esc(i.nome)}</span><i style="width:${i.valor / maior * 100}%"></i><span>${reais(i.valor)}</span></div>`).join('')}</div>` : `<p>${vazio}</p>`;
};
const mesBr = m => new Date(m + '-15').toLocaleDateString('pt-BR', { month: 'long' });

export async function telaPainel() {
    const p = await ler('painel');
    $('#tela').innerHTML = `<h1>Como vai a loja</h1>
        <div class="numeros">
            <p><b>${p.estoque.carros}</b>carros no pátio</p><p><b>${reais(p.estoque.valor)}</b>em estoque</p>
            <p><b>${p.vendas.quantidade}</b>carros vendidos</p><p><b>${reais(p.vendas.media)}</b>preço médio de venda</p>
        </div>
        <div class="duas"><section><h2>Vendas por mês</h2>${barras(p.meses.map(m => ({ nome: mesBr(m.mes), valor: m.total })), 'Nenhuma venda nos últimos seis meses.')}</section>
        <section><h2>Estoque por marca</h2>${barras(p.marcas.map(m => ({ nome: m.marca, valor: m.valor })), 'O pátio está vazio.')}</section></div>`;
}
