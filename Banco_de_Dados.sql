-- ============================================================
-- TechStock - Banco de Dados (MySQL 8.0.16 ou superior)
-- ============================================================

CREATE DATABASE IF NOT EXISTS banco_produtos
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE banco_produtos;

CREATE TABLE IF NOT EXISTS produtos (
  id                 INT           NOT NULL AUTO_INCREMENT,
  codigo             VARCHAR(30)   NOT NULL,
  nome               VARCHAR(150)  NOT NULL,
  descricao          TEXT          NULL,
  categoria          VARCHAR(80)   NOT NULL,
  unidade            VARCHAR(10)   NOT NULL,
  preco_custo        DECIMAL(10,2) NOT NULL,
  preco_venda        DECIMAL(10,2) NOT NULL,
  quantidade_estoque INT           NOT NULL,
  estoque_minimo     INT           NOT NULL DEFAULT 5,

  CONSTRAINT pk_produtos        PRIMARY KEY (id),
  CONSTRAINT uq_produtos_codigo UNIQUE (codigo),

  CONSTRAINT ck_codigo          CHECK (TRIM(codigo) <> ''),
  CONSTRAINT ck_nome            CHECK (TRIM(nome) <> ''),
  CONSTRAINT ck_categoria       CHECK (TRIM(categoria) <> ''),
  CONSTRAINT ck_unidade         CHECK (TRIM(unidade) <> ''),

  CONSTRAINT ck_preco_venda     CHECK (preco_venda > 0),
  CONSTRAINT ck_preco_custo     CHECK (preco_custo >= 0),
  CONSTRAINT ck_estoque         CHECK (quantidade_estoque >= 0),
  CONSTRAINT ck_estoque_minimo  CHECK (estoque_minimo >= 0),

  INDEX idx_produtos_nome (nome)
);

INSERT IGNORE INTO produtos
  (codigo, nome, descricao, categoria, unidade, preco_custo, preco_venda, quantidade_estoque, estoque_minimo)
VALUES
  ('001', 'Notebook Dell',   'Notebook 15 polegadas', 'Informática', 'UN', 2800.00, 3499.00,  8, 3),
  ('002', 'Notebook Lenovo', 'Notebook 14 polegadas', 'Informática', 'UN', 2500.00, 3199.00,  2, 3),
  ('003', 'Mouse sem fio',   'Mouse óptico USB',      'Periféricos', 'UN',   35.00,   59.90, 40, 10),
  ('004', 'Teclado USB',     NULL,                    'Periféricos', 'UN',   45.00,   79.90,  5, 5);
