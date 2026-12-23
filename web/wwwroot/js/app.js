// Começo de tudo: descobre quem entrou e mostra a tela do endereço (a parte depois do #).
import { ler, criar } from './api.js';
import { $, esc, conta, avisar, abrirFormulario } from './util.js';
import { telaEstoque } from './estoque.js';
import { telaVendas } from './vendas.js';
import { telaClientes } from './clientes.js';
import { telaPainel } from './painel.js';

const telas = { estoque: telaEstoque, vendas: telaVendas, clientes: telaClientes, painel: telaPainel };

async function mostrarTela() {
    const [nome, ...partes] = decodeURIComponent(location.hash.slice(1)).split('/');
    const tela = telas[nome] ? nome : 'estoque';
    for (const a of document.querySelectorAll('.topo nav a')) a.hash === '#' + (telas[tela].menu ?? tela) ? a.setAttribute('aria-current', 'page') : a.removeAttribute('aria-current');

    try {
        await telas[tela](...partes);
    } catch (erro) {
        $('#tela').innerHTML = `<div class="vazio"><p>${esc(erro.message)}</p><a class="botao" href="#estoque">Voltar ao começo</a></div>`;
    }
}

function mostrarConta() {
    for (const a of document.querySelectorAll('[data-entrou]')) a.hidden = !conta.usuario;
    $('#conta').innerHTML = conta.usuario ? `<span>${esc(conta.usuario)}</span><button class="botao claro mini">Sair</button>` : '<button class="botao claro mini">Entrar</button>';
    $('#conta button').onclick = conta.usuario ? sair : entrar;
}

function entrar() {
    abrirFormulario('Entrar', `
        <label>Usuário<input name="usuario" required autocomplete="username" autocapitalize="none"></label>
        <label>Senha<input name="senha" type="password" required autocomplete="current-password"></label>`, 'Entrar', async f => {
        conta.usuario = (await criar('entrar', Object.fromEntries(f))).usuario;
        mostrarConta();
        mostrarTela();
    });
}

async function sair() {
    try { await criar('sair'); } catch (erro) { return avisar(erro.message); }
    conta.usuario = null;
    mostrarConta();
    mostrarTela();
}

addEventListener('hashchange', mostrarTela);
conta.usuario = (await ler('eu').catch(() => ({}))).usuario ?? null;
mostrarConta();
mostrarTela();
