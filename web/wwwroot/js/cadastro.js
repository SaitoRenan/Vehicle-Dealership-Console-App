// Uma tela de cadastro pronta: lista, procura, cria, edita e apaga.
// Cada tela só diz quais colunas e quais campos quer. Veja um exemplo em clientes.js, professores.js ou atendentes.js.
import { ler, criar, alterar, apagar } from './api.js';
import { $, esc, seEntrou, avisar, abrirFormulario, confirmar } from './util.js';

export async function telaCadastro(c) {
    const itens = await ler(c.caminho);
    $('#tela').innerHTML = `
        <div class="cabeca"><h1>${esc(c.titulo)}</h1>${seEntrou(`<button id="novo">${esc(c.novo)}</button>`)}</div>
        <label class="procurar">Procurar<input id="procurar" type="search" placeholder="Digite uma parte do nome"></label>
        <div class="rolar"><table><thead><tr>${c.colunas.map(([t, , classe]) => `<th class="${classe ?? ''}">${esc(t)}</th>`).join('')}${seEntrou('<th></th>')}</tr></thead><tbody id="linhas"></tbody></table></div>`;

    const simples = t => String(t).normalize('NFD').replace(/\p{M}/gu, '').toLowerCase();   // "joao" acha "João"
    const mostrar = () => {
        const busca = simples($('#procurar').value), achados = itens.filter(x => simples(c.nome(x)).includes(busca));
        $('#linhas').innerHTML = achados.map(x => `<tr>${c.colunas.map(([, valor, classe]) => `<td class="${classe ?? ''}">${valor(x)}</td>`).join('')}
            ${seEntrou(`<td><div class="acoes"><button class="claro mini" data-editar="${x.id}">Editar</button><button class="perigo mini" data-apagar="${x.id}">Apagar</button></div></td>`)}</tr>`).join('')
            || `<tr><td colspan="${c.colunas.length + 1}">Nada encontrado.</td></tr>`;
    };
    const achar = id => itens.find(x => x.id == id);
    const editar = x => abrirFormulario(x ? 'Editar' : c.novo, c.campos(x), 'Salvar', async f => {
        const dados = c.dados(Object.fromEntries(f));
        if (x) await alterar(`${c.caminho}/${x.id}`, dados); else await criar(c.caminho, dados);
        avisar('Salvo.');
        telaCadastro(c);
    });
    $('#procurar').oninput = mostrar;
    $('#novo')?.addEventListener('click', () => editar());
    $('#linhas').onclick = e => {
        const { editar: e1, apagar: a1 } = e.target.dataset;
        if (e1) editar(achar(e1));
        if (a1) confirmar(`Apagar ${c.nome(achar(a1))}?`, c.aoApagar, 'Apagar', async () => { await apagar(`${c.caminho}/${a1}`); avisar('Apagado.'); telaCadastro(c); });
    };
    mostrar();
}
