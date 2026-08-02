using ERPSimplesLTE.Aplicacao;
using ERPSimplesLTE.Models;
using ERPSimplesLTE.Repositorio;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;

namespace ERPSimplesLTE.Controllers
{
    public class ContaController : Controller
    {
        private readonly ContaAplicacao contaAplicacao;
        public ContaController()
        {
            contaAplicacao = new ContaAplicacao();
        }
        public ActionResult Index()
        {
            return RedirectToAction("Login","Conta");
        }

        public async Task<ActionResult> Login(string email, string senha)
        {
            TempData["LoginInvalido"] = "";
            if (email != null && senha != null)
            {
                var objveremail= await contaAplicacao.ValidarEmail(email);
                if (objveremail != null)
                {
                    var objusuario = await contaAplicacao.ValidarLogin(email, senha);
                    if (objusuario != null)
                    {
                        var objsituacao = await contaAplicacao.ConsultaPorEmail(email, null);

                        // CORRIGIDO: Verifica se o usuário foi encontrado para evitar o erro de referência nula
                        if (objsituacao != null)
                        {
                            // CORRIGIDO: Removido o .Value das propriedades Id
                            bool verificasituacao = objsituacao.Situacao.Texto == "Pedente" || objsituacao.Situacao.Texto == "Liberado";

                            if (verificasituacao)
                            {
                                DateTime ultimologin = DateTime.Now;
                                string sdtultimologin = ultimologin.ToString("yyyy-MM-dd HH:mm:ss");

                                await contaAplicacao.UltimoAcesso(email, sdtultimologin, null);
                                return RedirectToAction("Inicio", "Home");
                            }
                            else
                            {
                                TempData["LoginInvalido"] = "O Acesso não está liberado, favor verificar o motivo";
                            }
                        }
                        else
                        {
                            // Caso o e-mail passe na primeira validação mas não retorne dados no JOIN da consulta
                            TempData["LoginInvalido"] = "Erro ao carregar dados do perfil. Verifique seu cadastro.";
                        }
                    }
                    else
                    {
                        TempData["LoginInvalido"] = "A Senha digitada está incorreta";
                    }
                }
                else
                {
                    TempData["LoginInvalido"] = "Email não cadastrado";
                }
            }
            return View();
        }

        public async Task<ActionResult> Registrar(string nome, string email, string senha, string senhaconfirmar, Guid? situacao)
        {

            if (ModelState.IsValid)
            {
                Usuario usuario = new Usuario();
                usuario.Nome = nome;
                usuario.Email = email;
                usuario.Senha = senha;
                usuario.SenhaConfirmar = senhaconfirmar;
                usuario.Situacao.Id = situacao;

                string Msg = "";
                try { if (string.IsNullOrWhiteSpace(usuario.Nome))  Msg += "Nome invalido"; }  catch (Exception) { usuario.Nome = ""; }
                try { if (string.IsNullOrWhiteSpace(usuario.Email)) Msg += "Email invalido"; } catch (Exception) { usuario.Email = ""; }
                try { if (string.IsNullOrWhiteSpace(usuario.Senha)) Msg += "Senha invalida"; } catch (Exception) { usuario.Senha = ""; }
                try { if (string.IsNullOrWhiteSpace(usuario.SenhaConfirmar)) Msg += "Senha Confirmar invalida"; } catch (Exception) { usuario.SenhaConfirmar = ""; }
                try { if (!usuario.Situacao.Id.HasValue || usuario.Situacao.Id.Value == Guid.Empty) Msg += "Situação invalida"; } catch (Exception) { usuario.Situacao.Id = Guid.Empty; }

                if (Msg == "") 
                {
                    string existemail = await EmailJaExiste(usuario.Email);

                    if (!string.IsNullOrWhiteSpace(existemail) && (existemail != null) && (existemail != "")) { ViewBag.RetornoEmailJaCadastrado = existemail; } else { }

                    string comparasenha = await ComparaSenhas(usuario.Email, usuario.Senha, usuario.SenhaConfirmar);

                    if (!string.IsNullOrWhiteSpace(comparasenha) && (comparasenha != null) && (comparasenha != "")) { ViewBag.RetornoComparaSenha = comparasenha; } else { }

                    if (existemail == "" && comparasenha == "")
                    {
                        await contaAplicacao.Inserir(usuario);
                        return RedirectToAction("Inicio", "Home");
                    }
                }
            }
            return View();
        }

        public async Task<ActionResult> RecuperarSenha(Usuario usuario)
        {
            TempData["cEmailInvalido"] = "";
            if (usuario.Email != null )
            {
                var objusuario = await contaAplicacao.ValidarEmail(usuario.Email);
                if (objusuario == null)
                {
                    TempData["cEmailInvalido"] = "Email não cadastrado";
                }
                else
                {
                    System.Web.HttpContext.Current.Session["cEmail"] = objusuario.Email;
                    return RedirectToAction("InformarSenha", "Conta");
                }
            }
            return View();
        }

        public async Task<ActionResult> InformarSenha(string senha, string senhaconfirmar)
        {

            string sEmail = System.Web.HttpContext.Current.Session["cEmail"].ToString();
            string Msg = "";
            TempData["cSenha"] = "";
            var objusuario = await contaAplicacao.RecuperarSenha(sEmail);
            if (objusuario != null)
            {
                try { if (string.IsNullOrWhiteSpace(senha)) Msg += "Senha invalida"; } catch (Exception) { Msg = ""; }
                try { if (string.IsNullOrWhiteSpace(senhaconfirmar)) Msg += "Senha Confirmar invalida"; } catch (Exception) { Msg = ""; }
                if (Msg == "")
                {

                    if (senha == senhaconfirmar)
                    {
                        await contaAplicacao.AlterarSenha(sEmail, senha, senhaconfirmar);
                        return RedirectToAction("Login", "Conta");
                    }
                    else
                    {
                        TempData["cSenha"] = "Senhas são diferentes!\n Digite Novamente.";
                    }
                }
            }
            return View();
        }

        [HttpPost] // Garante que a Action aceita apenas requisições POST do Fetch
        public async Task<string> EmailNaoCadastrado(string email, MySqlTransaction transacao = null)
        {
            string Msg = "";

            if (email != null)
            {
                // Chama a nossa validação assíncrona criada anteriormente
                var stringemail = await contaAplicacao.ValidarEmail(email, transacao);

                if (stringemail == null)
                {
                    Msg = "Email não Cadastrado";
                }
            }
            return Msg;
        }

        public async Task<string> EmailJaExiste(string email)
        {
            string Msg = "";
            if (email != null)
            {
                try { if (!string.IsNullOrWhiteSpace(email)) Msg += "Email ja cadastrado"; } catch (Exception) { email = ""; }

                var stringemail = await contaAplicacao.ValidarEmail(email);
                if (stringemail == null)
                    return "";
            }
            return Msg;
        }

        public async Task<string> ComparaSenhas(string email, string senha, string senhaconfirmar)
        {
            string Msg = "";
            if (senha != null && senhaconfirmar != null)
            {
                if (senha == senhaconfirmar )
                {
                    var stringsenha = await contaAplicacao.ConfirmarSenha(email, senha, senhaconfirmar);
                    if (stringsenha == null)
                        return "";
                }
                else
                {
                   Msg += "Senhas são diferentes!\n Digite Novamente.";
                }
            }
            return Msg;
        }

        public async Task<ActionResult> Busca()
        {
            var lista = await contaAplicacao.ConsultaRegistros();
            
            return View(lista);
        }

        public async Task<ActionResult> Formulario(Guid? id)
        {
            var carregarSituacao = await ConsultaSituacao("SituacaoPagamento");

            Usuario classeinserir = new Usuario();
            classeinserir.Situacao.Situacoes = carregarSituacao;

            Usuario classealterar = new Usuario();

            if (id.HasValue && id.Value != Guid.Empty)
            {
                var usuario = await contaAplicacao.ConsultaPorId(id);
                classealterar = usuario;
                classealterar.Situacao.Situacoes = carregarSituacao;

                var selectedItem = usuario.Situacao.Situacoes.Find(p => p.Value == classealterar.Situacao.Id.ToString());
                if (selectedItem != null)
                {
                    selectedItem.Selected = true;
                }

                if (usuario == null)
                {
                    return HttpNotFound();
                }
            }
            else
            {
                return View("Formulario", classeinserir);
            }
            return View((id.HasValue && id.Value != Guid.Empty) ? classealterar : classeinserir);
        }

        [HttpPost]
        public async Task<ActionResult> Formulario(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                string Msg = "";
                if (string.IsNullOrWhiteSpace(usuario?.Nome)) Msg += "Nome inválido. ";
                if (string.IsNullOrWhiteSpace(usuario?.Senha)) Msg += "Senha inválida. ";

                if (string.IsNullOrEmpty(Msg))
                {
                    string comparasenha = await ComparaSenhas(usuario.Email, usuario.Senha, usuario.SenhaConfirmar);
                    if (!string.IsNullOrWhiteSpace(comparasenha))
                    {
                        ViewBag.RetornoComparaSenha = comparasenha;
                        return View(usuario);
                    }

                    // Define se é uma operação de Inserir ou Editar para o texto do Log
                    bool ehEdicao = (usuario.Id != null && usuario.Id != Guid.Empty);

                    usuario.DataAlteracao = DateTime.Now;
                    if (!ehEdicao) usuario.DataCadastro = DateTime.Now;

                    using (MySqlTransaction transacao = await contaAplicacao.IniciarTransacaoAsync())
                    {
                        try
                        {
                            // 1. O método Salvar decide sozinho se vai rodar o Inserir() ou o Editar()
                            // Se for Inserir, ele atualiza a propriedade usuario.Id internamente com o UUID do banco
                            await contaAplicacao.Salvar(usuario, transacao);

                            // 2. Cria o log com o ID correto (seja o ID antigo do Editar ou o novo ID gerado no Inserir)
                            Logs logs = new Logs
                            {
                                Data = DateTime.Now,
                                Operacao = ehEdicao ? "Editar" : "Inserir",
                                Usuario = usuario.Id // O usuario.Id estará preenchido perfeitamente aqui
                            };

                            // 3. Grava o log na mesma transação
                            await contaAplicacao.LogsInserir(logs, transacao);

                            // 4. Confirma tudo no banco
                            transacao.Commit();

                            return RedirectToAction("Busca", "Conta");
                        }
                        catch (Exception ex)
                        {
                            transacao.Rollback();
                            ModelState.AddModelError("", "Erro ao persistir dados: " + ex.Message);
                            return View(usuario);
                        }
                        finally
                        {
                            if (transacao.Connection != null && transacao.Connection.State == System.Data.ConnectionState.Open)
                            {
                                await transacao.Connection.CloseAsync();
                            }
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("", Msg);
                    return View(usuario);
                }
            }
            return View(usuario);
        }

        public async Task<string> Excluir(Guid? id)
        {
            string Msg = "";

            if (id.HasValue && id.Value != Guid.Empty)
            {
                // 1. Usa o método nativo do seu repositório para iniciar a transação na conexão correta
                using (MySqlTransaction transacao = await contaAplicacao.IniciarTransacaoAsync())
                {
                    try
                    {
                        // 2. Consulta se o registro existe antes de prosseguir
                        var usuario = await contaAplicacao.ConsultaPorId(id);
                        if (usuario == null)
                        {
                            return "Registro não encontrado";
                        }

                        // 3. Monta o objeto de Log
                        Logs logs = new Logs
                        {
                            Data = DateTime.Now,
                            Operacao = "Excluir",
                            Usuario = id.Value
                        };

                        // 4. Executa os comandos repassando a transação unificada do contexto
                        await contaAplicacao.LogsInserir(logs, transacao);
                        await contaAplicacao.Excluir(id, transacao);

                        // 5. Confirma as alterações no banco de dados
                        transacao.Commit();
                        Msg = "Excluido com sucesso";
                    }
                    catch (Exception ex)
                    {
                        // 6. Desfaz as alterações em caso de erro interno
                        transacao.Rollback();
                        Msg = "Erro ao excluir item: " + ex.Message;
                    }
                    finally
                    {
                        // 7. Garante o fechamento seguro da conexão vinculada a esta transação
                        if (transacao.Connection != null && transacao.Connection.State == System.Data.ConnectionState.Open)
                        {
                            await transacao.Connection.CloseAsync();
                        }
                    }
                }
            }
            else
            {
                Msg = "ID inválido fornecido.";
            }

            return Msg;
        }

        public async Task<List<SelectListItem>> ConsultaSituacao(string parametro)
        {
            string Msg = "";
            List<SelectListItem> tempSituacao = new List<SelectListItem>();

            if (parametro != null)
            {
                var objsituacao = await contaAplicacao.ConsultaSituacaoPorParametro(parametro);
                if (objsituacao == null) { Msg = "Situação não encontradao"; } else { Msg = ""; }

                foreach (var item in objsituacao)
                {
                    var items = objsituacao.Select(x => new SelectListItem 
                    {
                        Text = x.Texto,
                        Value = x.Id.ToString(),
                    });

                    tempSituacao.AddRange(items);
                    break; 
                }
            }
            return tempSituacao;
        }
    }
}