CREATE DATABASE IF NOT EXISTS Adminlte;
USE Adminlte;

-- 1. Criação da tabela situação
CREATE TABLE IF NOT EXISTS situacao (
  Id char(36) NOT NULL DEFAULT (UUID()),
  Valor int DEFAULT '0',
  Texto varchar(1000) DEFAULT NULL,
  Parametro varchar(50) DEFAULT NULL,
  Observacao varchar(200) DEFAULT NULL,
  PRIMARY KEY (Id)
);

-- Inserções das situações
INSERT INTO situacao (Valor, Texto, Parametro, Observacao) VALUES 
(1, 'Liberado', 'SituacaoPagamento', NULL),
(2, 'Pendente', 'SituacaoPagamento', NULL),
(3, 'Bloqueado', 'SituacaoPagamento', NULL);

-- Captura o ID da situação 'Liberado' em uma variável
SELECT Id INTO @situacao_liberado FROM situacao WHERE Texto = 'Liberado' LIMIT 1;

-- 2. Criação da tabela usuários
CREATE TABLE IF NOT EXISTS usuarios (
  Id char(36) NOT NULL DEFAULT (UUID()),
  Nome varchar(80) DEFAULT NULL,
  Email varchar(120) DEFAULT NULL,
  Login varchar(100) DEFAULT NULL,
  Celular varchar(15) DEFAULT NULL,
  Senha varchar(20) DEFAULT NULL,
  SenhaConfirmar varchar(20) DEFAULT NULL,
  Supervisor tinyint(1) DEFAULT '0',
  Situacao char(36) DEFAULT NULL,
  DataCadastro datetime DEFAULT NULL,
  DataAlteracao datetime DEFAULT NULL,
  DataDeletado datetime DEFAULT NULL,
  UltimoLogin datetime DEFAULT NULL,
  Observacao text,
  PRIMARY KEY (Id),
  KEY FK_IdSituacao_idx (Situacao),
  CONSTRAINT FK_Usuarios_Situacao_Id FOREIGN KEY (Situacao) REFERENCES situacao (Id)
);

-- Inserção do usuário Admin utilizando a variável da situação e salvando o ID gerado
INSERT INTO usuarios (Id, Nome, Email, Login, Celular, Senha, SenhaConfirmar, Supervisor, Situacao, DataCadastro, DataAlteracao, DataDeletado, UltimoLogin, Observacao) 
VALUES (
  UUID(), 'Administrador', 'admin@admin.com', 'admin', '(17) 99999-9999', '123456', '123456', 1, @situacao_liberado, NOW(), NOW(), NULL, NOW(), 'Usuário administrador inicial'
);

-- Captura o ID do usuário recém-inserido
SELECT Id INTO @usuario_admin FROM usuarios WHERE Login = 'admin' LIMIT 1;

-- 3. Criação da tabela logs
CREATE TABLE IF NOT EXISTS logs (
  Id char(36) NOT NULL DEFAULT (UUID()),
  Data datetime DEFAULT NULL,
  Operacao varchar(20) DEFAULT NULL,
  Usuario varchar(36) DEFAULT NULL,
  PRIMARY KEY (Id),
  KEY FK_IdUsuario_idx (Usuario),
  CONSTRAINT FK_Logs_Usuarios_Id FOREIGN KEY (Usuario) REFERENCES usuarios (Id)
);

-- Inserção do log referente à criação do usuário admin
INSERT INTO logs (Id, Data, Operacao, Usuario) 
VALUES (UUID(), NOW(), 'Inserir', @usuario_admin);