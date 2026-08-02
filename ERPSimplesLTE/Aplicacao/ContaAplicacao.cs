using ERPSimplesLTE.Aplicacao;
using ERPSimplesLTE.Models;
using ERPSimplesLTE.Repositorio;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Utilities.Collections;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace ERPSimplesLTE.Aplicacao
{
    public class ContaAplicacao
    {
        private readonly Contexto contexto;

        public ContaAplicacao()
        {
            contexto = new Contexto();
        }

        public async Task<MySqlTransaction> IniciarTransacaoAsync() => await contexto.IniciarTransacaoAsync();
        public MySqlConnection ObterConexao() => contexto.ObterConexao();

        public async Task<Usuario> ValidarLogin(string email, string senha, MySqlTransaction transacao = null)
        {
            var usuarios = new List<Usuario>();
            const string strQuery = "SELECT Email, Senha FROM Usuarios WHERE Email = @Email AND Senha = @Senha";

            var parametros = new Dictionary<string, object>
            {
                {"Email", email},
                {"Senha", senha}
            };

            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, parametros, transacao);
            if (rows == null) return null;

            foreach (var row in rows)
            {
                var tempUsuario = new Usuario
                {
                    Email = row["Email"]
                };
                usuarios.Add(tempUsuario);
            }

            return usuarios.FirstOrDefault();
        }

        public async Task<Guid> Inserir(Usuario usuario, MySqlTransaction transacao = null)
        {
            // Usamos uma subquery para gerar, gravar e retornar sem criar variáveis com '@'
            const string commandText = @"
                INSERT INTO Usuarios (Id, Nome, Email, Login, Celular, Senha, SenhaConfirmar, Supervisor, Situacao, DataCadastro, Observacao) 
                VALUES (UUID(), @Nome, @Email, @Login, @Celular, @Senha, @SenhaConfirmar, @Supervisor, @Situacao, @DataCadastro, @Observacao);
        
                SELECT Id FROM Usuarios WHERE Email = @Email ORDER BY DataCadastro DESC LIMIT 1;";

            var parameters = new Dictionary<string, object>
            {
                {"Nome", usuario.Nome},
                {"Email", usuario.Email},
                {"Login", usuario.Login},
                {"Celular", usuario.Celular},
                {"Senha", usuario.Senha},
                {"SenhaConfirmar", usuario.SenhaConfirmar},
                {"Supervisor", usuario.Supervisor},
                {"Situacao", usuario.Situacao?.Id},
                {"DataCadastro", usuario.DataCadastro},
                {"Observacao", usuario.Observacao}
            };

            var resultadoId = await contexto.ExecutaEscalarAsync(commandText, parameters, transacao);

            Guid idGerado = Guid.Empty;

            if (resultadoId != null)
            {
                if (Guid.TryParse(resultadoId.ToString(), out Guid guidConvertido))
                {
                    idGerado = guidConvertido;
                }
            }

            usuario.Id = idGerado;
            return idGerado;
        }


        public async Task<Usuario> RecuperarSenha(string email, MySqlTransaction transacao = null)
        {
            var usuarios = new List<Usuario>();
            const string strQuery = "SELECT Email, Senha, SenhaConfirmar FROM Usuarios WHERE Email = @Email";

            var parametros = new Dictionary<string, object>
            {
                {"Email", email}
            };

            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, parametros, transacao);
            if (rows == null) return null;

            foreach (var row in rows)
            {
                var tempUsuario = new Usuario
                {
                    Email = row["Email"],
                    Senha = row["Senha"],
                    SenhaConfirmar = row["SenhaConfirmar"]
                };
                usuarios.Add(tempUsuario);
            }

            return usuarios.FirstOrDefault();
        }

        public async Task<int> AlterarSenha(string email, string senha, string senhaConfirmar, MySqlTransaction transacao = null)
        {
            var commandText = " UPDATE Usuarios SET ";
            commandText += " Senha = @Senha, ";
            commandText += " SenhaConfirmar = @SenhaConfirmar ";
            commandText += " WHERE Email = @Email";

            var parameters = new Dictionary<string, object>
            {
                {"Email", email},
                {"Senha", senha},
                {"SenhaConfirmar", senhaConfirmar}
            };

            return await contexto.ExecutaComandoAsync(commandText, parameters, transacao);
        }

        public async Task<Usuario> ValidarEmail(string email, MySqlTransaction transacao = null)
        {
            var usuarios = new List<Usuario>();
            const string strQuery = "SELECT Email FROM Usuarios WHERE Email = @Email";

            var parametros = new Dictionary<string, object>
            {
                {"Email", email}
            };

            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, parametros, transacao);
            if (rows == null) return null;

            foreach (var row in rows)
            {
                var tempUsuario = new Usuario
                {
                    Email = row["Email"]
                };
                usuarios.Add(tempUsuario);
            }

            return usuarios.FirstOrDefault();
        }

        public async Task<Usuario> ConfirmarSenha(string email, string senha, string senhaconfirmar, MySqlTransaction transacao = null)
        {
            var usuarios = new List<Usuario>();
            const string strQuery = "SELECT Senha, SenhaConfirmar FROM Usuarios WHERE Email = @Email";

            var parametros = new Dictionary<string, object>
            {
                {"Email", email},
                {"Senha", senha},
                {"SenhaConfirmar", senhaconfirmar}
            };

            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, parametros, transacao);
            if (rows == null) return null;

            foreach (var row in rows)
            {
                var tempUsuario = new Usuario
                {
                    Senha = row["Senha"],
                    SenhaConfirmar = row["SenhaConfirmar"]
                };
                usuarios.Add(tempUsuario);
            }

            return usuarios.FirstOrDefault();
        }

        public async Task<List<Usuario>> ConsultaRegistros(MySqlTransaction transacao = null)
        {
            var usuarios = new List<Usuario>();
            var strQuery = "SELECT Usuarios.Id as UsId, Usuarios.Login as UsLogin, Usuarios.Senha as UsSenha, Usuarios.SenhaConfirmar as UsSenhaConfirmar, ";
            strQuery += " Usuarios.Nome as UsNome, Usuarios.Email as UsEmail, Usuarios.Celular as UsCelular, Usuarios.Supervisor as UsSupervisor, Usuarios.Situacao as UsSituacao, ";
            strQuery += " Usuarios.DataCadastro as UsDataCadastro, Usuarios.DataAlteracao as UsDataAlteracao, Usuarios.UltimoLogin as UsUltimoLogin, Usuarios.Observacao as UsObservacao, ";
            strQuery += " Situacao.Id as SiId, Situacao.Valor as SiValor, Situacao.Texto as SiTexto, Situacao.Parametro as SiParametro ";
            strQuery += " FROM Usuarios ";
            strQuery += " INNER JOIN Situacao on Situacao.Id = Usuarios.Situacao ";
            strQuery += " WHERE Usuarios.DataDeletado IS NULL ";
            strQuery += " Order by Usuarios.Nome Asc  ";

            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, null, transacao);
            if (rows == null) return usuarios;

            foreach (var row in rows)
            {
                var supervisorStr = row["UsSupervisor"];
                bool ehSupervisor = supervisorStr == "1" || string.Equals(supervisorStr, "true", StringComparison.OrdinalIgnoreCase);

                var tempUsuario = new Usuario()
                {
                    Id = Guid.Parse(!string.IsNullOrEmpty(row["UsId"]?.ToString()) ? row["UsId"].ToString() : Guid.Empty.ToString()),
                    Login = row["UsLogin"],
                    Senha = row["UsSenha"],
                    SenhaConfirmar = row["UsSenhaConfirmar"],
                    Nome = row["UsNome"],
                    Email = row["UsEmail"],
                    Celular = row["UsCelular"],
                    Supervisor = ehSupervisor,
                    Situacao =
                    {
                        Id = Guid.Parse(!string.IsNullOrEmpty(row["SiId"]?.ToString()) ? row["SiId"].ToString() : Guid.Empty.ToString()),
                        Valor = int.Parse(!string.IsNullOrEmpty(row["SiValor"]) ? row["SiValor"] : "0"),
                        Texto = row["SiTexto"],
                        Parametro = row["SiParametro"],
                    },
                    DataCadastro = DateTime.Parse(!string.IsNullOrEmpty(row["UsDataCadastro"]) ? row["UsDataCadastro"] : "1000-01-01 00:00:00"),
                    DataAlteracao = DateTime.Parse(!string.IsNullOrEmpty(row["UsDataAlteracao"]) ? row["UsDataAlteracao"] : "1000-01-01 00:00:00"),
                    UltimoLogin = DateTime.Parse(!string.IsNullOrEmpty(row["UsUltimoLogin"]) ? row["UsUltimoLogin"] : "1000-01-01 00:00:00"),
                    Observacao = row["UsObservacao"]
                };
                usuarios.Add(tempUsuario);
            }

            return usuarios;
        }

        public async Task<Usuario> ConsultaPorId(Guid? id, MySqlTransaction transacao = null)
        {
            var usuarios = new List<Usuario>();
            var strQuery = "SELECT Usuarios.Id as UsId, Usuarios.Login as UsLogin, Usuarios.Senha as UsSenha, Usuarios.SenhaConfirmar as UsSenhaConfirmar, ";
            strQuery += " Usuarios.Nome as UsNome, Usuarios.Email as UsEmail, Usuarios.Celular as UsCelular, Usuarios.Supervisor as UsSupervisor, Usuarios.Situacao as UsSituacao, ";
            strQuery += " Usuarios.DataCadastro as UsDataCadastro, Usuarios.DataAlteracao as UsDataAlteracao, Usuarios.UltimoLogin as UsUltimoLogin, Usuarios.Observacao as UsObservacao, ";
            strQuery += " Situacao.Id as SiId, Situacao.Valor as SiValor, Situacao.Texto as SiTexto, Situacao.Parametro as SiParametro ";
            strQuery += " FROM Usuarios ";
            strQuery += " INNER JOIN Situacao on Situacao.Id = Usuarios.Situacao ";
            strQuery += " WHERE Usuarios.Id = @Id AND Usuarios.DataDeletado IS NULL";

            // CORRIGIDO: Chave alterada para bater com o @Id do SQL
            var parametros = new Dictionary<string, object>
            {
                {"Id", id}
            };

            // Repassa a transação para o contexto
            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, parametros, transacao);

            if (rows == null) return null;

            foreach (var row in rows)
            {
                // CORRIGIDO: Tratamento seguro para conversão de bit/bool vindo do MySQL
                var supervisorStr = row["UsSupervisor"];
                bool ehSupervisor = supervisorStr == "1" || string.Equals(supervisorStr, "true", StringComparison.OrdinalIgnoreCase);

                var tempUsuario = new Usuario()
                {
                    Id = Guid.Parse(!string.IsNullOrEmpty(row["UsId"]?.ToString()) ? row["UsId"].ToString() : Guid.Empty.ToString()),
                    Login = row["UsLogin"],
                    Senha = row["UsSenha"],
                    SenhaConfirmar = row["UsSenhaConfirmar"],
                    Nome = row["UsNome"],
                    Email = row["UsEmail"],
                    Celular = row["UsCelular"],
                    Supervisor = ehSupervisor,
                    Situacao =
                    {
                        Id = Guid.Parse(!string.IsNullOrEmpty(row["SiId"]?.ToString()) ? row["SiId"].ToString() : Guid.Empty.ToString()),
                        Valor = int.Parse(!string.IsNullOrEmpty(row["SiValor"]) ? row["SiValor"] : "0"),
                        Texto = row["SiTexto"],
                        Parametro = row["SiParametro"]
                    },
                    DataCadastro = DateTime.Parse(!string.IsNullOrEmpty(row["UsDataCadastro"]) ? row["UsDataCadastro"] : "1000-01-01 00:00:00"),
                    DataAlteracao = DateTime.Parse(!string.IsNullOrEmpty(row["UsDataAlteracao"]) ? row["UsDataAlteracao"] : "1000-01-01 00:00:00"),
                    UltimoLogin = DateTime.Parse(!string.IsNullOrEmpty(row["UsUltimoLogin"]) ? row["UsUltimoLogin"] : "1000-01-01 00:00:00"),
                    Observacao = row["UsObservacao"]
                };
                usuarios.Add(tempUsuario);
            }

            return usuarios.FirstOrDefault();
        }
        public async Task<int> Editar(Usuario usuario, MySqlTransaction transacao = null)
        {
            var commandText = " UPDATE Usuarios SET " +
                              " Nome = @Nome, " +
                              " Email = @Email, " +
                              " Login = @Login, " +
                              " Celular = @Celular, " +
                              " Senha = @Senha, " +
                              " SenhaConfirmar = @SenhaConfirmar, " +
                              " Supervisor = @Supervisor, " +
                              " Situacao = @Situacao, " +
                              " DataAlteracao = @DataAlteracao, " +
                              " Observacao = @Observacao " +
                              " WHERE Id = @Id";

            var parameters = new Dictionary<string, object>
            {
                {"Id", usuario.Id.ToString()},
                {"Nome", usuario.Nome},
                {"Email", usuario.Email},
                {"Login", usuario.Login},
                {"Celular", usuario.Celular},
                {"Senha", usuario.Senha},
                {"SenhaConfirmar", usuario.SenhaConfirmar},
                {"Supervisor", usuario.Supervisor},
                {"Situacao", usuario.Situacao?.Id},
                {"DataAlteracao", usuario.DataAlteracao},
                {"Observacao", usuario.Observacao}
            };

            // Retorna apenas as linhas afetadas (SEM o LogsInserir aqui dentro)
            return await contexto.ExecutaComandoAsync(commandText, parameters, transacao);
        }

        public async Task Salvar(Usuario usuario, MySqlTransaction transacao = null)
        {
            // Se o ID não for nulo e for diferente de um Guid vazio, significa que o registro já existe (Editar)
            if (usuario.Id != null && usuario.Id != Guid.Empty)
            {
                await Editar(usuario, transacao);
            }
            else
            {
                // Se for nulo ou vazio, é um novo registro (Inserir)
                await Inserir(usuario, transacao);
            }
        }

        public async Task<int> Excluir(Guid? id, MySqlTransaction transacao = null)
        {
            const string strQuery = "UPDATE Usuarios SET DataDeletado = NOW() WHERE Id = @Id";
            var parametros = new Dictionary<string, object>
            {
                {"Id", id}
            };

            // Repassa a transação para o contexto
            return await contexto.ExecutaComandoAsync(strQuery, parametros, transacao);
        }

        public async Task<List<Situacao>> ConsultaSituacaoPorParametro(string parametro, MySqlTransaction transacao = null)
        {
            var situacao = new List<Situacao>();
            var strQuery = "SELECT Id, Valor, Texto From Situacao WHERE Parametro = @Parametro"; // Corrigido o case do @Parametro

            var parametros = new Dictionary<string, object>
            {
                {"Parametro", parametro}
            };

            // Repassa a transação para o método de consulta com retorno
            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, parametros, transacao);

            if (rows != null)
            {
                foreach (var row in rows)
                {
                    var tempSituacao = new Situacao
                    {
                        Id = Guid.Parse(!string.IsNullOrEmpty(row["Id"]?.ToString()) ? row["Id"].ToString() : Guid.Empty.ToString()),
                        Valor = int.Parse(!string.IsNullOrEmpty(row["Valor"]) ? row["Valor"] : "0"),
                        Texto = row["Texto"]
                    };
                    situacao.Add(tempSituacao);
                }
            }

            return situacao;
        }
        public async Task<Usuario> ConsultaPorEmail(string email, MySqlTransaction transacao = null)
        {
            var usuarios = new List<Usuario>();

            // Corrigido: Usando o parâmetro @Email no WHERE para evitar SQL Injection
            var strQuery = "SELECT Usuarios.Id as UsId, Usuarios.Login as UsLogin, Usuarios.Senha as UsSenha, Usuarios.SenhaConfirmar as UsSenhaConfirmar, ";
            strQuery += " Usuarios.Nome as UsNome, Usuarios.Email as UsEmail, Usuarios.Celular as UsCelular, Usuarios.Supervisor as UsSupervisor, Usuarios.Situacao as UsSituacao, ";
            strQuery += " Usuarios.DataCadastro as UsDataCadastro, Usuarios.DataAlteracao as UsDataAlteracao, Usuarios.UltimoLogin as UsUltimoLogin, Usuarios.Observacao as UsObservacao, ";
            strQuery += " Situacao.Id as SiId, Situacao.Valor as SiValor, Situacao.Texto as SiTexto, Situacao.Parametro as SiParametro ";
            strQuery += " FROM Usuarios ";
            strQuery += " INNER JOIN Situacao on Situacao.Id = Usuarios.Situacao ";
            strQuery += " WHERE Usuarios.Email = @Email AND Usuarios.DataDeletado IS NULL";

            // Corrigido: A chave do dicionário deve ser apenas o nome do parâmetro sem o prefixo da tabela
            var parametros = new Dictionary<string, object>
            {
                {"Email", email}
            };

            var rows = await contexto.ExecutaComandoComRetornoAsync(strQuery, parametros, transacao);

            if (rows == null) return null;

            foreach (var row in rows)
            {
                // Tratamento para o campo booleano do MySQL (geralmente retorna "1" ou "True")
                var supervisorStr = row["UsSupervisor"];
                bool ehSupervisor = supervisorStr == "1" || string.Equals(supervisorStr, "true", StringComparison.OrdinalIgnoreCase);

                var tempUsuario = new Usuario()
                {
                    Id = Guid.Parse(!string.IsNullOrEmpty(row["UsId"]?.ToString()) ? row["UsId"].ToString() : Guid.Empty.ToString()),
                    Login = row["UsLogin"],
                    Senha = row["UsSenha"],
                    SenhaConfirmar = row["UsSenhaConfirmar"],
                    Nome = row["UsNome"],
                    Email = row["UsEmail"],
                    Celular = row["UsCelular"],
                    Supervisor = ehSupervisor,
                    Situacao =
                    {
                        Id = Guid.Parse(!string.IsNullOrEmpty(row["SiId"]?.ToString()) ? row["SiId"].ToString() : Guid.Empty.ToString()),
                        Valor = int.Parse(!string.IsNullOrEmpty(row["SiValor"]) ? row["SiValor"] : "0"),
                        Texto = row["SiTexto"],
                        Parametro = row["SiParametro"]
                    },
                    DataCadastro = DateTime.Parse(!string.IsNullOrEmpty(row["UsDataCadastro"]) ? row["UsDataCadastro"] : "1000-01-01 00:00:00"),
                    DataAlteracao = DateTime.Parse(!string.IsNullOrEmpty(row["UsDataAlteracao"]) ? row["UsDataAlteracao"] : "1000-01-01 00:00:00"),
                    UltimoLogin = DateTime.Parse(!string.IsNullOrEmpty(row["UsUltimoLogin"]) ? row["UsUltimoLogin"] : "1000-01-01 00:00:00"),
                    Observacao = row["UsObservacao"]
                };
                usuarios.Add(tempUsuario);
            }

            return usuarios.FirstOrDefault();
        }

        public async Task<int> UltimoAcesso(string email, string ultimologin, MySqlTransaction transacao = null)
        {
            // Corrigido: Substituído strings diretas por parâmetros @UltimoLogin e @Email
            var commandText = " UPDATE Usuarios SET ";
            commandText += " UltimoLogin = @UltimoLogin ";
            commandText += " WHERE Email = @Email";

            var parameters = new Dictionary<string, object>
            {
                {"Email", email},
                {"UltimoLogin", ultimologin}
            };

            return await contexto.ExecutaComandoAsync(commandText, parameters, transacao);
        }


        public async Task<int> LogsInserir(Logs logs, MySqlTransaction transacao = null)
        {
            const string commandText = " INSERT INTO Logs (Data, Operacao, Usuario) VALUES (@Data, @Operacao, @Usuario) ";

            var parameters = new Dictionary<string, object>
            {
                {"Data", logs.Data},
                {"Operacao", logs.Operacao},
                {"Usuario", logs.Usuario}
            };

            return await contexto.ExecutaComandoAsync(commandText, parameters, transacao);
        }
    }
}