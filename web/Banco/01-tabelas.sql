-- Tabelas do sistema. Rodam sozinhas quando o programa liga; se já existem, nada muda.
-- COLLATE utf8mb4_unicode_ci: na busca, "joao" acha "João".

CREATE TABLE IF NOT EXISTS clientes (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    nome       VARCHAR(80)  NOT NULL,
    cpf        CHAR(11)     NOT NULL UNIQUE,
    nascimento DATE         NOT NULL,
    telefone   VARCHAR(20)  NOT NULL,
    email      VARCHAR(120) NOT NULL,
    cidade     VARCHAR(80)  NOT NULL
) COLLATE utf8mb4_unicode_ci;

-- A situação do carro não é uma coluna. Ela é descoberta na consulta:
--   tem venda -> Vendido;  tem cliente na reserva -> Reservado;  senão -> Disponível.
-- Assim é impossível o carro estar "Disponível" e vendido ao mesmo tempo.
CREATE TABLE IF NOT EXISTS carros (
    id                 INT AUTO_INCREMENT PRIMARY KEY,
    marca              VARCHAR(40)    NOT NULL,
    modelo             VARCHAR(60)    NOT NULL,
    ano                INT            NOT NULL,
    cor                VARCHAR(20)    NOT NULL,
    placa              CHAR(7)        NOT NULL UNIQUE,
    km                 INT            NOT NULL,
    preco              DECIMAL(12, 2) NOT NULL,
    reserva_cliente_id INT            NULL,
    CONSTRAINT fk_carro_reserva FOREIGN KEY (reserva_cliente_id) REFERENCES clientes (id)
) COLLATE utf8mb4_unicode_ci;

-- UNIQUE em carro_id: o próprio banco recusa vender o mesmo carro duas vezes.
-- O preço é copiado para a venda: se o preço do carro mudar depois, a venda antiga não muda.
CREATE TABLE IF NOT EXISTS vendas (
    id            INT AUTO_INCREMENT PRIMARY KEY,
    carro_id      INT            NOT NULL UNIQUE,
    cliente_id    INT            NOT NULL,
    data          DATE           NOT NULL,
    preco         DECIMAL(12, 2) NOT NULL,
    entrada       DECIMAL(12, 2) NOT NULL,
    parcelas      INT            NOT NULL, -- 0 é à vista
    juros_mes     DECIMAL(5, 2)  NOT NULL, -- em %, por exemplo 1.89
    valor_parcela DECIMAL(12, 2) NOT NULL,
    CONSTRAINT fk_venda_carro FOREIGN KEY (carro_id) REFERENCES carros (id),
    CONSTRAINT fk_venda_cliente FOREIGN KEY (cliente_id) REFERENCES clientes (id)
) COLLATE utf8mb4_unicode_ci;

CREATE TABLE IF NOT EXISTS usuarios (
    id         INT AUTO_INCREMENT PRIMARY KEY,
    usuario    VARCHAR(40)  NOT NULL UNIQUE,
    senha_hash VARCHAR(200) NOT NULL
) COLLATE utf8mb4_unicode_ci;
