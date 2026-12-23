import { esc, dataBr, cpfBr } from './util.js';
import { telaCadastro } from './cadastro.js';

export const telaClientes = () => telaCadastro({
    caminho: 'clientes', titulo: 'Clientes', novo: 'Novo cliente', nome: c => c.nome,
    aoApagar: 'Só dá para apagar quem nunca comprou nem reservou.',
    colunas: [
        ['Nome', c => `<b>${esc(c.nome)}</b><br><small>${esc(c.cidade)}</small>`],
        ['CPF', c => cpfBr(c.cpf), 'some'],
        ['Contato', c => `${esc(c.telefone)}<br><small>${esc(c.email)}</small>`],
        ['Nascimento', c => dataBr(c.nascimento), 'some'],
        ['Compras', c => c.compras, 'num some']
    ],
    campos: c => `<label>Nome<input name="nome" required maxlength="80" value="${esc(c?.nome)}"></label>
        <div class="dupla"><label>CPF<input name="cpf" required inputmode="numeric" maxlength="14" value="${c ? cpfBr(c.cpf) : ''}"></label><label>Nascimento<input name="nascimento" type="date" required value="${c?.nascimento ?? ''}"></label></div>
        <div class="dupla"><label>Telefone<input name="telefone" type="tel" required maxlength="20" value="${esc(c?.telefone)}"></label><label>Cidade<input name="cidade" required maxlength="80" value="${esc(c?.cidade)}"></label></div>
        <label>E-mail<input name="email" type="email" required maxlength="120" value="${esc(c?.email)}"></label>`,
    dados: d => d
});
