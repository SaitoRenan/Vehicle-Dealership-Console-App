# Guia de estudo: Concessionária

Este guia é para entender o projeto e conseguir explicar cada parte dele.

## 1. Como abrir

1. No Rider, abra o arquivo `Concessionaria.slnx`.
2. Escolha `Concessionaria.Web: web` ao lado do botão verde e clique nele.
3. Na primeira vez, digite a senha do MySQL na tela que aparece. O banco é criado sozinho.
4. O site fica em http://localhost:5081 enquanto o Rider estiver rodando. Para mudar os dados, entre com `admin` e `chave-na-mao`.

## 2. O caminho de um clique

```text
Tela (navegador)  →  Controller  →  Service  →  Repository  →  MySQL
   wwwroot/js         recebe o      confere     faz o SQL
                      pedido        a regra
```

A tela nunca fala com o banco. Quando não há regra, o Controller chama direto o Repository.

## 3. O que virou o quê

| No console | Na web |
| --- | --- |
| `Carro.cs`, `Cliente.cs` | `Models/` |
| `Cliente` herdando de `Pessoa` e de `Adress` | Uma tabela `clientes`, porque um cliente não *é* um endereço, ele *tem* um |
| Cinco carros escritos no `Program.cs` | Tabela `carros`, com os mesmos cinco em `02-dados.sql` |
| Preço em texto (`"R$20.762"`) | `DECIMAL(12, 2)`, para poder somar |
| `DateTime.FromOADate(2017)`, que dava uma data de 1905 | `ano INT` |
| Menu com `Console.ReadLine` | Telas em `wwwroot/` |

## 4. Por onde começar a ler

Comece pelos clientes, que são a parte mais simples:

1. `web/Banco/01-tabelas.sql`: a tabela `clientes`.
2. `web/Models/Pedidos.cs`: o `ClientePedido`, com as conferências.
3. `web/Repositories/ClienteRepository.cs`: o SQL.
4. `web/Controllers/ClientesController.cs`: os endereços da API.
5. `web/wwwroot/js/clientes.js`: a tela.

Depois leia os carros. Deixe `web/Services/VendaService.cs` por último, porque é onde está a parte mais interessante.

## 5. As regras que importam

**Vender o mesmo carro duas vezes é impossível.** A coluna `carro_id` da tabela `vendas` é `UNIQUE`. Mesmo que dois vendedores cliquem juntos, o banco aceita só um. O teste `Dois_vendedores_ao_mesmo_tempo_so_um_vende` faz oito vendas ao mesmo tempo para provar.

**A situação do carro não é uma coluna.** Ela é descoberta: se tem venda, está vendido; se tem reserva, está reservado. Guardar a mesma informação em dois lugares é pedir para um dia elas discordarem.

**Transação.** Em `VenderAsync`, gravar a venda e limpar a reserva acontecem juntos. Se uma falhar, a outra é desfeita.

**Tabela Price.** É a conta da parcela fixa: `financiado × i ÷ (1 − (1 + i)^−n)`. Exemplo: 10.000 em 12 vezes a 2% ao mês dá 945,60.

## 6. Exercícios

Faça na ordem. Cada um é um commit.

1. **Fácil:** acrescente a cor "Bege" no `estoque.js`.
2. **Médio:** crie a coluna `cambio` (Manual ou Automático) na tabela `carros` e leve até a tela. Como a tabela já existe no seu MySQL, rode também um `ALTER TABLE`.
3. **Médio:** mostre no painel qual cliente mais comprou, com `GROUP BY`.
4. **Difícil:** aceite um carro usado como parte da entrada, e coloque esse carro no estoque dentro da mesma transação.

## 7. Se perguntarem em uma entrevista

- **"Como você evita vender o mesmo carro duas vezes?"** Com uma restrição `UNIQUE` no banco, dentro de uma transação. Conferir só no código não basta, porque dois pedidos podem chegar juntos.
- **"Por que a conta do financiamento fica no servidor?"** Porque o que roda no navegador pode ser alterado. A tela só mostra o que o servidor calculou.
- **"Como você protege contra SQL Injection?"** O valor nunca é colado no texto do SQL. Ele vai como parâmetro, com `@nome`.
- **"O que você faria diferente em um sistema maior?"** Usaria migrations para mudar as tabelas, e perfis diferentes para vendedor e gerente.
