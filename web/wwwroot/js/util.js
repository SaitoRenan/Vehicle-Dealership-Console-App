// Pequenas funções usadas em várias telas.

export const conta = { usuario: null };   // quem entrou; null é visitante

export const $ = seletor => document.querySelector(seletor);

// Todo texto que veio do banco passa por aqui antes de entrar no HTML.
// Sem isso, um cadastro chamado "<script>..." rodaria código na tela dos outros.
export const esc = texto => String(texto ?? '').replace(/[&<>"']/g, c => `&#${c.charCodeAt(0)};`);

export const dataBr = iso => iso.split('-').reverse().join('/');
export const reais = valor => valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
export const inteiro = n => n.toLocaleString('pt-BR');
export const cpfBr = cpf => cpf.replace(/(\d{3})(\d{3})(\d{3})(\d{2})/, '$1.$2.$3-$4');
export const hoje = () => new Date().toLocaleDateString('sv-SE');   // aaaa-mm-dd, no horário daqui
export const opcoes = (lista, atual) => lista.map(([valor, nome]) => `<option value="${esc(valor)}" ${String(valor) === String(atual ?? '') ? 'selected' : ''}>${esc(nome)}</option>`).join('');

// Só quem entrou vê os botões que mudam alguma coisa. O servidor confere de novo.
export const seEntrou = html => conta.usuario ? html : '';

let relogio;
export function avisar(texto) {
    const a = $('#aviso');
    a.textContent = texto;
    a.classList.add('mostra');
    clearTimeout(relogio);
    relogio = setTimeout(() => a.classList.remove('mostra'), 3500);
}

// Abre a janela com um formulário. "salvar" recebe os campos; se der erro, a janela continua aberta com a mensagem.
export function abrirFormulario(titulo, campos, botao, salvar) {
    const janela = $('#janela');
    janela.innerHTML = `<form><h2>${esc(titulo)}</h2>${campos}<p class="falha" role="alert"></p>
        <div class="acoes"><button>${esc(botao)}</button><button type="button" class="claro" data-fechar>Cancelar</button></div></form>`;
    janela.querySelector('[data-fechar]').onclick = () => janela.close();
    janela.querySelector('form').onsubmit = async evento => {
        evento.preventDefault();
        const enviar = janela.querySelector('button');
        enviar.disabled = true;
        try {
            await salvar(new FormData(evento.target));
            janela.close();
        } catch (erro) {
            janela.querySelector('.falha').textContent = erro.message;
        }
        enviar.disabled = false;
    };
    janela.showModal();
}

export function confirmar(titulo, texto, botao, fazer) {
    abrirFormulario(titulo, `<p>${esc(texto)}</p>`, botao, fazer);
}
