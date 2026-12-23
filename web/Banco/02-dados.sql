-- Dados de exemplo. Só entram se o banco estiver vazio. As pessoas e os CPFs são inventados.

INSERT INTO clientes (id, nome, cpf, nascimento, telefone, email, cidade) VALUES
    (1, 'Marina Duarte', '00000000191', '1990-04-12', '(69) 90000-0001', 'marina.duarte@exemplo.com', 'Ji-Paraná'),
    (2, 'Otávio Ramos', '00000000272', '1984-11-03', '(69) 90000-0002', 'otavio.ramos@exemplo.com', 'Ji-Paraná'),
    (3, 'Cíntia Bastos', '00000000353', '1997-07-25', '(69) 90000-0003', 'cintia.bastos@exemplo.com', 'Cacoal'),
    (4, 'Joel Nogueira', '00000000434', '1979-02-18', '(69) 90000-0004', 'joel.nogueira@exemplo.com', 'Ouro Preto do Oeste'),
    (5, 'Paula Teixeira', '00000000515', '2001-09-30', '(69) 90000-0005', 'paula.teixeira@exemplo.com', 'Ji-Paraná'),
    (6, 'Renato Sales', '00000000604', '1993-06-07', '(69) 90000-0006', 'renato.sales@exemplo.com', 'Presidente Médici');

-- Os cinco primeiros são os carros do Program.cs da versão de console.
-- As placas de lá tinham 5 números e duas eram iguais, então foram arrumadas para o formato real.
INSERT INTO carros (id, marca, modelo, ano, cor, placa, km, preco, reserva_cliente_id) VALUES
    (1, 'Chevrolet', 'Monza', 2010, 'Vinho', 'KTG1234', 148200, 20762.00, NULL),
    (2, 'Fiat', 'Uno', 1993, 'Branco', 'LMP1234', 201500, 10762.00, NULL),
    (3, 'Chevrolet', 'Celta', 2007, 'Prata', 'KGB1234', 119800, 30762.00, NULL),
    (4, 'Renault', 'Kwid', 2017, 'Laranja', 'KTG2B34', 61300, 80762.00, 5),
    (5, 'Edição única', 'Pâmela', 2018, 'Vermelho', 'PMP1234', 38900, 110762.00, NULL),
    (6, 'Volkswagen', 'Gol', 2015, 'Azul', 'NBR4F21', 87400, 42900.00, NULL),
    (7, 'Toyota', 'Corolla', 2020, 'Preto', 'QRA7C55', 52100, 109900.00, NULL),
    (8, 'Fiat', 'Strada', 2022, 'Branco', 'RSU3D08', 34700, 89900.00, NULL),
    (9, 'Honda', 'Fit', 2016, 'Cinza', 'OHT5G17', 78600, 63500.00, NULL),
    (10, 'Hyundai', 'HB20', 2019, 'Prata', 'QTB9A62', 49800, 61900.00, NULL),
    (11, 'Volkswagen', 'Saveiro', 2014, 'Verde', 'NEH2E74', 132000, 47800.00, NULL),
    (12, 'Chevrolet', 'Onix', 2021, 'Azul', 'RHJ6B30', 41200, 74500.00, NULL);

-- As datas são contadas a partir de hoje, para o painel sempre ter movimento.
INSERT INTO vendas (carro_id, cliente_id, data, preco, entrada, parcelas, juros_mes, valor_parcela) VALUES
    (9, 1, DATE_SUB(CURDATE(), INTERVAL 95 DAY), 63500.00, 63500.00, 0, 0, 0),
    (10, 2, DATE_SUB(CURDATE(), INTERVAL 62 DAY), 61900.00, 61900.00, 0, 0, 0),
    (11, 4, DATE_SUB(CURDATE(), INTERVAL 33 DAY), 47000.00, 47000.00, 0, 0, 0),
    (12, 3, DATE_SUB(CURDATE(), INTERVAL 4 DAY), 74500.00, 24500.00, 10, 0, 5000.00);
