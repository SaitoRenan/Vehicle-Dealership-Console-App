// O pátio: cada carro com o preço escrito no para-brisa. É a tela que o visitante vê.
import { ler, criar, alterar, apagar } from './api.js';
import { $, esc, conta, seEntrou, reais, inteiro, opcoes, avisar, abrirFormulario, confirmar } from './util.js';

const CORES = { Branco: '#eceeef', Prata: '#b9bfc6', Cinza: '#777f88', Preto: '#26282c', Azul: '#2b61a8', Vermelho: '#c22a25', Vinho: '#6d1f2c', Verde: '#2f6b4a', Laranja: '#e0701c', Amarelo: '#eebf1f', Marrom: '#6b4a34' };
const SITUACOES = ['Disponível', 'Reservado', 'Vendido'];
const filtro = { busca: '', situacao: 'Disponível' };
export const placaBr = p => /^[A-Z]{3}\d{4}$/.test(p) ? p.slice(0, 3) + '-' + p.slice(3) : p;

const desenho = c => {
    const cor = CORES[c.cor] ?? '#777f88';
    return `<svg viewBox="0 0 300 190" role="img" aria-label="${esc(`${c.modelo} ${c.cor}, ${reais(c.preco)}`)}">
        <ellipse cx="150" cy="180" rx="132" ry="8" fill="#14171c" opacity=".13"/>
        <path d="M34 148h38v26q0 6-6 6H40q-6 0-6-6zM228 148h38v26q0 6-6 6h-26q-6 0-6-6z" fill="#1b1c1f"/>
        <path d="M16 82q-10 0-10-8t10-8h14v16zM284 82q10 0 10-8t-10-8h-14v16z" fill="${cor}" stroke="#14171c" stroke-width="2.5"/>
        <path d="M66 14q4-8 14-8h140q10 0 14 8l28 68H38z" fill="${cor}" stroke="#14171c" stroke-width="2.5"/>
        <path d="M76 20q2-4 7-4h134q5 0 7 4l23 58H53z" fill="#3b4650"/>
        <path d="M30 82h240q14 0 18 16l4 34q2 24-18 24H26q-20 0-18-24l4-34q4-16 18-16z" fill="${cor}" stroke="#14171c" stroke-width="2.5"/>
        <path d="M24 100h38l12 20q-24 10-52 2zM276 100h-38l-12 20q24 10 52 2z" fill="#fbf7e6" stroke="#14171c" stroke-width="2.5"/>
        <path d="M92 106h116l-8 16H100z" fill="#1b1c1f"/>
        <rect x="100" y="129" width="100" height="32" rx="4" fill="#fff" stroke="#14171c" stroke-width="2"/><path d="M100 133q0-4 4-4h92q4 0 4 4v4H100z" fill="#1c3f94"/>
        <text class="placa" x="150" y="155" text-anchor="middle">${esc(placaBr(c.placa))}</text>
        <text class="preco" x="150" y="61" text-anchor="middle">${esc(inteiro(Math.round(c.preco)))}</text></svg>`;
};

export async function telaEstoque() {
    $('#tela').innerHTML = `
        <div class="cabeca"><h1>Carros no pátio</h1>${seEntrou('<button id="novo">Novo carro</button>')}</div>
        <div class="filtros"><label>Procurar<input id="busca" type="search" placeholder="Marca, modelo ou placa" value="${esc(filtro.busca)}"></label>
            <label>Situação<select id="situacao">${opcoes([['', 'Todas'], ...SITUACOES.map(s => [s, s])], filtro.situacao)}</select></label>
            <label>Ordem<select id="ordem">${opcoes([['preco', 'Menor preço'], ['ano', 'Mais novo'], ['km', 'Menos rodado']])}</select></label></div>
        <div class="patio" id="patio"></div>`;
    let lista = [], pedido = 0;
    const ordens = { preco: (a, b) => a.preco - b.preco, ano: (a, b) => b.ano - a.ano, km: (a, b) => a.km - b.km };
    const mostrar = () => {
        $('#patio').innerHTML = lista.toSorted(ordens[$('#ordem').value]).map(c => `<article class="carro ${c.situacao}">${desenho(c)}
            <div class="linha"><h2>${esc(c.marca)} ${esc(c.modelo)}</h2>${c.situacao === 'Disponível' ? '' : `<span class="selo ${c.situacao}">${c.situacao}</span>`}</div>
            <p>${c.ano}, ${inteiro(c.km)} km, ${esc(c.cor.toLowerCase())}</p>
            ${c.reservaCliente ? `<p class="leve">Reservado para ${esc(c.reservaCliente)}</p>` : ''}
            <div class="acoes">${c.situacao === 'Vendido' ? '' : `<button class="mini ${conta.usuario ? 'claro' : ''}" data-fazer="simular" data-id="${c.id}">Simular parcelas</button>`}${seEntrou(acoes(c))}</div></article>`).join('')
            || '<div class="vazio"><p>Nenhum carro com esse filtro.</p></div>';
    };
    const buscar = async () => {
        const meu = ++pedido;   // se a pessoa digitar rápido, só a última resposta vale
        const achados = await ler('carros?' + new URLSearchParams(filtro));
        if (meu === pedido && $('#patio')) { lista = achados; mostrar(); }
    };
    $('#busca').oninput = e => { filtro.busca = e.target.value; buscar().catch(x => avisar(x.message)); };
    $('#situacao').onchange = e => { filtro.situacao = e.target.value; buscar().catch(x => avisar(x.message)); };
    $('#ordem').onchange = mostrar;
    $('#novo')?.addEventListener('click', () => editar());
    $('#patio').onclick = e => {
        const { fazer, id } = e.target.dataset;
        if (fazer) fazeres[fazer](lista.find(c => c.id == id));
    };
    await buscar();
}

const acoes = c => (c.situacao === 'Vendido' ? '' : `<button class="mini" data-fazer="vender" data-id="${c.id}">Vender</button>
    <button class="claro mini" data-fazer="${c.situacao === 'Reservado' ? 'soltar' : 'reservar'}" data-id="${c.id}">${c.situacao === 'Reservado' ? 'Soltar reserva' : 'Reservar'}</button>
    <button class="claro mini" data-fazer="editar" data-id="${c.id}">Editar</button><button class="perigo mini" data-fazer="apagar" data-id="${c.id}">Apagar</button>`);

const fazeres = { simular, vender, reservar, editar,
    soltar: c => confirmar('Soltar a reserva?', `${c.modelo} volta a ficar disponível para todos.`, 'Soltar', async () => { await apagar(`carros/${c.id}/reserva`); pronto('Reserva solta.'); }),
    apagar: c => confirmar(`Apagar ${c.modelo}?`, 'O carro sai do sistema de vez.', 'Apagar', async () => { await apagar('carros/' + c.id); pronto('Carro apagado.'); }) };
const pronto = texto => { avisar(texto); return telaEstoque(); };

function editar(c) {
    abrirFormulario(c ? `Editar ${c.modelo}` : 'Novo carro', `
        <div class="dupla"><label>Marca<input name="marca" required maxlength="40" value="${esc(c?.marca)}"></label><label>Modelo<input name="modelo" required maxlength="60" value="${esc(c?.modelo)}"></label></div>
        <div class="dupla"><label>Ano<input name="ano" type="number" min="1900" max="2100" required value="${c?.ano ?? ''}"></label><label>Cor<select name="cor">${opcoes(Object.keys(CORES).map(x => [x, x]), c?.cor)}</select></label></div>
        <div class="dupla"><label>Placa<input name="placa" required maxlength="8" autocapitalize="characters" placeholder="ABC1D23" value="${esc(c?.placa)}"></label><label>Quilometragem<input name="km" type="number" min="0" required value="${c?.km ?? ''}"></label></div>
        <label>Preço (R$)<input name="preco" type="number" min="1" step="0.01" required value="${c?.preco ?? ''}"></label>`, 'Salvar', async f => {
        const d = Object.fromEntries(f);
        const dados = { ...d, ano: +d.ano, km: +d.km, preco: +d.preco };
        if (c) await alterar('carros/' + c.id, dados); else await criar('carros', dados);
        pronto('Salvo.');
    });
}

const escolherCliente = async atual => `<label>Cliente<select name="clienteId" required>${opcoes([['', 'Escolha'], ...(await ler('clientes')).map(x => [x.id, x.nome])], atual)}</select></label>`;

async function reservar(c) {
    abrirFormulario(`Reservar ${c.modelo}`, await escolherCliente(), 'Reservar', async f => {
        await alterar(`carros/${c.id}/reserva`, { clienteId: +f.get('clienteId') });
        pronto('Carro reservado.');
    });
}

// Simular e vender usam o mesmo formulário. A conta vem sempre do servidor.
const camposPagamento = c => `
    <div class="dupla"><label>Entrada (R$)<input name="entrada" type="number" min="0" step="0.01" required value="${Math.round(c.preco * .2)}"></label>
    <label>Parcelas<select name="parcelas">${opcoes([[0, 'À vista'], ...[6, 10, 12, 24, 36, 48, 60].map(n => [n, n + ' vezes'])], 48)}</select></label></div>
    <label>Juros por mês (%)<input name="juros" type="number" min="0" max="15" step="0.01" required value="1.89"></label>
    <div class="conta" id="conta-parcela" aria-live="polite"></div>`;

function ligarConta(c) {
    const f = $('#janela form'), preco = () => f.preco ? f.preco.value : c.preco;
    const calcular = async () => {
        const vista = f.parcelas.value === '0';
        f.entrada.closest('.dupla').firstElementChild.style.opacity = vista ? .45 : 1;
        f.entrada.readOnly = f.juros.readOnly = vista;
        try {
            const r = await ler('simulacao?' + new URLSearchParams({ preco: preco(), entrada: vista ? preco() : f.entrada.value, parcelas: f.parcelas.value, juros: vista ? 0 : f.juros.value }));
            $('#conta-parcela').innerHTML = vista ? `<b>${reais(r.totalPago)}</b><span>à vista</span>`
                : `<b>${f.parcelas.value} vezes de ${reais(r.valorParcela)}</b><span>Total com a entrada: ${reais(r.totalPago)}</span><span>Só de juros: ${reais(r.totalDeJuros)}</span>`;
        } catch (erro) { $('#conta-parcela').textContent = erro.message; }
    };
    f.oninput = calcular;
    calcular();
}

function simular(c) {
    abrirFormulario(`${c.modelo}, ${reais(c.preco)}`, camposPagamento(c), 'Fechar', async () => {});
    $('#janela [data-fechar]').remove();
    ligarConta(c);
}

async function vender(c) {
    abrirFormulario(`Vender ${c.modelo}`, `${await escolherCliente(c.reservaClienteId)}<label>Preço fechado (R$)<input name="preco" type="number" min="1" step="0.01" required value="${c.preco}"></label>${camposPagamento(c)}`, 'Fechar venda', async f => {
        const vista = f.get('parcelas') === '0', preco = +f.get('preco');
        await criar('vendas', { carroId: c.id, clienteId: +f.get('clienteId'), preco, entrada: vista ? preco : +f.get('entrada'), parcelas: +f.get('parcelas'), jurosMes: vista ? 0 : +f.get('juros') });
        pronto('Venda fechada.');
    });
    ligarConta(c);
}
