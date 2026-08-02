using System;
using System.Data;
using System.Configuration;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using System.Threading.Tasks;

namespace ERPSimplesLTE.Repositorio
{
    public class Contexto : IDisposable
    {
        private MySqlConnection conexao;

        private static string GetMySQLDbConnectionString()
        {
            return ConfigurationManager.AppSettings.Get("MYSQL_CONNECTION_STRING") ??
                   ConfigurationManager.ConnectionStrings["Conexao"].ConnectionString;
        }

        public Contexto()
        {
            var conexaoString = GetMySQLDbConnectionString();
            conexao = new MySqlConnection(conexaoString);
        }

        public MySqlConnection ObterConexao() => conexao;

        /// <summary>
        /// Inicia uma transação de forma totalmente assíncrona.
        /// </summary>
        public async Task<MySqlTransaction> IniciarTransacaoAsync()
        {
            await AbrirConexaoAsync();
            return await conexao.BeginTransactionAsync();
        }

        public async Task<int> ExecutaComandoAsync(string comandoSQL, Dictionary<string, object> parametros, MySqlTransaction transacao = null)
        {
            var resultado = 0;
            if (String.IsNullOrEmpty(comandoSQL)) throw new ArgumentException("O comandoSQL não pode ser nulo ou vazio");

            // Mantemos uma referência para a conexão que será usada
            MySqlConnection conexaoAtual;

            try
            {
                if (transacao == null)
                {
                    await AbrirConexaoAsync();
                    conexaoAtual = ObterConexao(); // Pega a conexão padrão aberta
                }
                else
                {
                    // Pega a conexão da transação. Se ela for nula, usa a conexão atual do contexto
                    conexaoAtual = transacao.Connection ?? ObterConexao();

                    // CORREÇÃO CRÍTICA: Se a conexão foi fechada por outro método (ex: ConsultaPorId), reabre ela
                    if (conexaoAtual.State != System.Data.ConnectionState.Open)
                    {
                        await conexaoAtual.OpenAsync();
                    }
                }

                // Criamos o comando explicitamente associado à conexão correta e aberta
                using (var cmdComando = new MySqlCommand(comandoSQL, conexaoAtual))
                {
                    if (transacao != null)
                    {
                        cmdComando.Transaction = transacao;
                    }

                    // Adiciona os parâmetros ao comando de forma segura
                    if (parametros != null)
                    {
                        foreach (var param in parametros)
                        {
                            cmdComando.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    resultado = await cmdComando.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao executar comando MySQL: " + ex.Message, ex);
            }
            finally
            {
                // SÓ fecha a conexão se NÃO houver transação ativa
                if (transacao == null)
                {
                    FecharConexao();
                }
            }

            return resultado;
        }

        public async Task<object> ExecutaEscalarAsync(string comandoSQL, Dictionary<string, object> parametros, MySqlTransaction transacao = null)
        {
            if (String.IsNullOrEmpty(comandoSQL)) throw new ArgumentException("O comandoSQL não pode ser nulo ou vazio");

            MySqlConnection conexaoAtual;
            try
            {
                if (transacao == null)
                {
                    await AbrirConexaoAsync();
                    conexaoAtual = ObterConexao();
                }
                else
                {
                    conexaoAtual = transacao.Connection ?? ObterConexao();
                    if (conexaoAtual.State != System.Data.ConnectionState.Open)
                    {
                        await conexaoAtual.OpenAsync();
                    }
                }

                using (var cmdComando = new MySqlCommand(comandoSQL, conexaoAtual))
                {
                    if (transacao != null) cmdComando.Transaction = transacao;

                    if (parametros != null)
                    {
                        foreach (var param in parametros)
                        {
                            cmdComando.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    // Retorna a primeira coluna da primeira linha (o ID gerado)
                    return await cmdComando.ExecuteScalarAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao executar comando escalar MySQL: " + ex.Message, ex);
            }
            finally
            {
                if (transacao == null) FecharConexao();
            }
        }

        public async Task<object> ExecutaComandoComSimplesRetornoAsync(string comandoSQL, Dictionary<string, object> parametros, MySqlTransaction transacao = null)
        {
            object resultado = null;
            if (String.IsNullOrEmpty(comandoSQL)) throw new ArgumentException("O comandoSQL não pode ser nulo ou vazio");

            try
            {
                if (transacao == null) await AbrirConexaoAsync();

                var cmdComando = CriarComando(comandoSQL, parametros);

                if (transacao != null)
                {
                    cmdComando.Connection = transacao.Connection;
                    cmdComando.Transaction = transacao;
                }

                resultado = await cmdComando.ExecuteScalarAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao executar comando escalar MySQL: " + ex.Message, ex);
            }
            finally
            {
                if (transacao == null) FecharConexao();
            }

            return resultado;
        }

        public async Task<List<Dictionary<string, string>>> ExecutaComandoComRetornoAsync(string comandoSQL, Dictionary<string, object> parametros, MySqlTransaction transacao = null)
        {
            List<Dictionary<string, string>> linhas = null;
            if (String.IsNullOrEmpty(comandoSQL)) throw new ArgumentException("O comandoSQL não pode ser nulo ou vazio");

            try
            {
                if (transacao == null) await AbrirConexaoAsync();

                var cmdComando = CriarComando(comandoSQL, parametros);

                if (transacao != null)
                {
                    cmdComando.Connection = transacao.Connection;
                    cmdComando.Transaction = transacao;
                }

                using (var reader = await cmdComando.ExecuteReaderAsync())
                {
                    linhas = new List<Dictionary<string, string>>();
                    while (await reader.ReadAsync())
                    {
                        var linha = new Dictionary<string, string>();
                        for (var i = 0; i < reader.FieldCount; i++)
                        {
                            var nomeDaColuna = reader.GetName(i);
                            var valorDaColuna = await reader.IsDBNullAsync(i) ? null : reader.GetValue(i).ToString();
                            linha.Add(nomeDaColuna, valorDaColuna);
                        }
                        linhas.Add(linha);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao ler dados do MySQL: " + ex.Message, ex);
            }
            finally
            {
                if (transacao == null) FecharConexao();
            }

            return linhas;
        }

        private MySqlCommand CriarComando(string comandoSQL, Dictionary<string, object> parametros)
        {
            var cmdComando = conexao.CreateCommand();
            cmdComando.CommandText = comandoSQL;
            AdicionarParamatros(cmdComando, parametros);
            return cmdComando;
        }

        private static void AdicionarParamatros(MySqlCommand cmdComando, Dictionary<string, object> parametros)
        {
            if (parametros == null) return;
            foreach (var item in parametros)
            {
                var parametro = cmdComando.CreateParameter();
                parametro.ParameterName = item.Key;
                parametro.Value = item.Value ?? DBNull.Value;
                cmdComando.Parameters.Add(parametro);
            }
        }

        private async Task AbrirConexaoAsync()
        {
            var tentativas = 3;
            if (conexao.State == ConnectionState.Open) return;

            while (tentativas > 0 && conexao.State != ConnectionState.Open)
            {
                try
                {
                    await conexao.OpenAsync();
                }
                catch
                {
                    tentativas--;
                    if (tentativas == 0) throw;
                    await Task.Delay(30);
                }
            }
        }

        private void FecharConexao()
        {
            if (conexao.State == ConnectionState.Open) conexao.Close();
        }

        public void Dispose()
        {
            if (conexao == null) return;
            if (conexao.State == ConnectionState.Open) conexao.Close();
            conexao.Dispose();
            conexao = null;
        }
    }
}