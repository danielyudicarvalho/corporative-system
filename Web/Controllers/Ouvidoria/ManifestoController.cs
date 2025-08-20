namespace MVC.Controllers.Ouvidoria
{
    using Application.Interfaces.Modules.Manifesto;
    using Application.ViewModel.Ouvidoria.Manifesto;
    using Application.ViewModel.Ouvidoria.Manifesto.Manutencao;
    using Application.ViewModel.Ouvidoria.Manifesto.Visualizar;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Cadastro;
    using Business.Logic.Ouvidoria;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Ouvidoria;
    using Newtonsoft.Json;
    using Sessao;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ManifestoController : BaseController
    {
        private const string controller = "Manifesto";
        private readonly IConsultaManifestoApplication _consultaManifestoApp;
        private readonly IConsultaManifestoInteressadoApplication _consultaManifestoInteressadoApp;

        private ManifestoBusiness _business;
        private ManifestoBusiness business => _business ?? (_business = new ManifestoBusiness());

        private ServicoManifestoBusiness _servicoManifestoBusiness;
        private ServicoManifestoBusiness servicoManifestoBusiness => _servicoManifestoBusiness ?? (_servicoManifestoBusiness = new ServicoManifestoBusiness());

        private ServicoBusiness _servicoBusiness;
        protected ServicoBusiness servicoBusiness => _servicoBusiness ?? (_servicoBusiness = new ServicoBusiness());

        private FeriadoBusiness _feriadoBusiness;
        protected FeriadoBusiness feriadoBusiness => _feriadoBusiness ?? (_feriadoBusiness = new FeriadoBusiness());

        private int? ManifestoIDInserir
        {
            get
            {
                return (int?)TempData["CertidaoPessoaFisicaID"];
            }

            set
            {
                TempData["CertidaoPessoaFisicaID"] = value;
            }
        }

        public ManifestoController(IConsultaManifestoApplication consultaManifestoApp, IConsultaManifestoInteressadoApplication consultaManifestoInteressadoApp)
        {
            _consultaManifestoApp = consultaManifestoApp;
            _consultaManifestoInteressadoApp = consultaManifestoInteressadoApp;
        }

        [AllowAnonymous]
        public ActionResult ObterDataPrevisaoResposta(int servicoID)
        {
            DateTime? data = null;

            var id = ManifestoIDInserir;

            if (id == null || id == 0)
            {
                if (servicoID != 0)
                {
                    //servicoBusiness.Obter(servicoID);

                    //var feriados = feriadoBusiness.ObterTodasDatasRestantesDoAnoAtual();
                    //data = Funcoes.CalculaPrazo(DateTime.Now, servicoBusiness.Entidade.HoraPrevistaAtendimento, new TimeSpan(12, 00, 00), new TimeSpan(18, 00, 00), feriados);
                    data = business.ObterDataPrevisaoResposta(servicoID);
                }
            }
            else
            {
                var manifesto = business.Obter(id.Value);
                data = manifesto?.DataPrevisaoResposta; // na edicao nao vai alterar a data
            }

            var dataFormatada = data == null ? string.Empty : ((DateTime)data).ToShortDateString();
            ManifestoIDInserir = ManifestoIDInserir;
            return Content(dataFormatada);
        }

        [AllowAnonymous]
        public ActionResult ExternoInserir()
        {
            if (UsuarioEstaLogado) return RedirectToAction(UsuarioLogado.PerfilID == (int)EPerfil.Ouvidoria ? "OuvidoriaInserir" : "Inserir");

            TelefoneSessao.Sessao.Telefones = null;
            var viewModel = new ManifestoViewModel { EhDaOuvidoriaOuNaoEstaLogado = true };
            CarregarViewModelManifesto(viewModel);
            return View("~/Views/Ouvidoria/Manifesto/Inserir/ExternoInserir.cshtml", viewModel);
        }

        [AllowAnonymous, HttpPost, ValidateInput(false)]
        public ActionResult ExternoInserir(ManifestoViewModel viewModel)
        {
            if (UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.ValidarCaptcha(ValorCaptcha, viewModel.ValorCaptcha);
            if (business.EhValido)
            {
                viewModel.ManifestoID = 0;
                business.Entidade = Mapper.Map<Manifesto>(viewModel);
                business.Entidade.OrigemManifestoValorID = EOrigemManifesto.Site;
                business.Entidade.TelefonesManifestante = TelefoneSessao.Sessao.Telefones;
                business.Salvar(WebConfig.NomeDoBancoArquivoAtivo, ObterIP());
            }

            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                ManifestoIDInserir = business.Entidade.ManifestoID;

                if (string.IsNullOrEmpty(business.Entidade.Email)) return RedirectToAction("Anexo");

                if (new EnviarEmail().EnviarEmailNotificadorManifesto(business.Entidade))
                    AdicionarMensagem("E-mail de notificação sobre registro do manifesto enviado com sucesso para o e-mail informado/cadastrado!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem("Não foi possível enviar o e-mail de notificação de registro do manifesto!", ETipoMensagem.ERRO);

                return RedirectToAction("Anexo");
            }

            ManifestoIDInserir = null;
            CarregarViewModelManifesto(viewModel);
            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            viewModel.EhDaOuvidoriaOuNaoEstaLogado = true;
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            return View("~/Views/Ouvidoria/Manifesto/Inserir/ExternoInserir.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            TelefoneSessao.Sessao.Telefones = null;
            var viewModel = new ManifestoViewModel
            {
                EhDaOuvidoriaOuNaoEstaLogado = false,
                NomeManifestante = UsuarioLogado.Nome,
                CpfCnpj = UsuarioLogado.CPF.FormatarCPF(),
                Email = UsuarioLogado.Email
            };

            if (!UsuarioLogado.EhFuncionarioDoCrea &&
                UsuarioLogado.PessoaJuridicaID.HasValue)
            {
                viewModel.NomeManifestante = UsuarioLogado.GrupoAcessoNome;
                viewModel.CpfCnpj = UsuarioLogado.CNPJ;
            }

            CarregarViewModelManifesto(viewModel);
            return View("~/Views/Ouvidoria/Manifesto/Inserir/Inserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller), ValidateInput(false)]
        public ActionResult Inserir(ManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.ManifestoID = 0;
            viewModel.EhDaOuvidoriaOuNaoEstaLogado = false;
            viewModel.NomeManifestante = UsuarioLogado.Nome;
            viewModel.CpfCnpj = UsuarioLogado.CPF.FormatarCPF();
            viewModel.Email = UsuarioLogado.Email;

            if (!UsuarioLogado.EhFuncionarioDoCrea &&
               UsuarioLogado.PessoaJuridicaID.HasValue)
            {
                viewModel.NomeManifestante = UsuarioLogado.GrupoAcessoNome;
                viewModel.CpfCnpj = UsuarioLogado.CNPJ;
            }

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Manifesto>(viewModel);
            business.Entidade.OrigemManifestoValorID = EOrigemManifesto.Site;
            business.Entidade.TelefonesManifestante = TelefoneSessao.Sessao.Telefones;
            business.Salvar(WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado.Ip);
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                ManifestoIDInserir = business.Entidade.ManifestoID;

                if (string.IsNullOrEmpty(business.Entidade.Email)) return RedirectToAction("Anexo");
                if (new EnviarEmail().EnviarEmailNotificadorManifesto(business.Entidade))
                    AdicionarMensagem("E-mail de notificação sobre registro do manifesto enviado com sucesso para o e-mail informado/cadastrado!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem("Não foi possível enviar o e-mail de notificação de registro do manifesto!", ETipoMensagem.ERRO);

                return RedirectToAction("Anexo");
            }

            ManifestoIDInserir = null;
            CarregarViewModelManifesto(viewModel);
            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            return View("~/Views/Ouvidoria/Manifesto/Inserir/Inserir.cshtml", viewModel);
        }

        [PermissaoAcesso("OuvidoriaInserir", controller)]
        public ActionResult OuvidoriaInserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            ManifestoIDInserir = null;
            TelefoneSessao.Sessao.Telefones = null;
            var viewModel = new ManifestoViewModel { EhDaOuvidoriaOuNaoEstaLogado = true };
            CarregarViewModelManifesto(viewModel);
            return View("~/Views/Ouvidoria/Manifesto/Inserir/OuvidoriaInserir.cshtml", viewModel);
        }

        [PermissaoAcesso("OuvidoriaInserir", controller)]
        public ActionResult OuvidoriaEditar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var manifesto = business.Obter(id);
            if (!business.EhValido)
            {
                ManifestoIDInserir = null;
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            business.UsuarioLogado = UsuarioLogado;
            if (!business.PodeEditar(manifesto))
            {
                ManifestoIDInserir = null;
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            ManifestoIDInserir = id;
            var viewModel = Mapper.Map<ManifestoViewModel>(manifesto);
            viewModel.EhDaOuvidoriaOuNaoEstaLogado = true;
            TelefoneSessao.Sessao.Telefones = viewModel.TelefoneViewModel.Telefones;

            var tipos = servicoBusiness.ObterManifestoTiposAtivos(manifesto.ServicoIDAssunto);
            viewModel.ManifestoTipos = new SelectList(tipos, "ManifestoTipoID", "Descricao").ToList();

            CarregarViewModelManifesto(viewModel);
            return View("~/Views/Ouvidoria/Manifesto/Inserir/OuvidoriaInserir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("OuvidoriaInserir", controller)]
        public ActionResult OuvidoriaInserir(ManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.EhDaOuvidoriaOuNaoEstaLogado = true;
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Manifesto>(viewModel);
            business.Entidade.TelefonesManifestante = TelefoneSessao.Sessao.Telefones;

            var ehNovo = true;
            var id = ManifestoIDInserir;
            if (id != null && id != 0)
            {
                business.Entidade.ManifestoID = id.Value;
                ehNovo = false;
            }

            business.Salvar(WebConfig.NomeDoBancoArquivoAtivo, UsuarioLogado.Ip);
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                ManifestoIDInserir = business.Entidade.ManifestoID;

                if (!ehNovo) return RedirectToAction("Anexo");

                if (string.IsNullOrEmpty(business.Entidade.Email)) return RedirectToAction("Anexo");
                if (new EnviarEmail().EnviarEmailNotificadorManifesto(business.Entidade))
                    AdicionarMensagem("E-mail de notificação sobre registro do manifesto enviado com sucesso para o e-mail informado/cadastrado!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem("Não foi possível enviar o e-mail de notificação de registro do manifesto!", ETipoMensagem.ERRO);

                return RedirectToAction("Anexo");
            }

            ManifestoIDInserir = null;
            CarregarViewModelManifesto(viewModel);
            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            var tipos = servicoBusiness.ObterManifestoTiposAtivos(viewModel.ServicoIDAssunto);
            viewModel.ManifestoTipos = new SelectList(tipos, "ManifestoTipoID", "Descricao").ToList();
            return View("~/Views/Ouvidoria/Manifesto/Inserir/OuvidoriaInserir.cshtml", viewModel);
        }

        [PermissaoAcesso("OuvidoriaInserir", controller)]
        public ActionResult ObterManifestoTipos(int servicoID)
        {
            try
            {
                if (HttpContext.Request.IsAjaxRequest())
                {
                    var tipos = servicoBusiness.ObterManifestoTiposAtivos(servicoID);
                    return Json(new SelectList(tipos, "ManifestoTipoID", "Descricao"), JsonRequestBehavior.AllowGet);
                }
            }
            catch (JsonSerializationException ex)
            {
                AdicionarMensagem("Não foi possivel obter os tipos!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            return RedirectToAction("AcessoNegado", "Autenticacao");
        }

        [AllowAnonymous]
        public ActionResult Anexo()
        {
            var id = ManifestoIDInserir;
            if (id == null || id == 0) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(id.Value);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return UsuarioEstaLogado ?
                    RedirectToAction(ObtemLinkPermitidoNaPagina(controller).All(m => m.Acao != "IndexInteressado") ? "Index" : "IndexInteressado") :
                    RedirectToAction("Manifesto", "ConsultaPublica");
            }

            business.CarregarAnexos(business.Entidade);
            ManifestoIDInserir = ManifestoIDInserir;
            return View("~/Views/Ouvidoria/Manifesto/Inserir/Anexo.cshtml", new AnexoManifestoViewModel { UsuarioLogado = UsuarioEstaLogado, Anexos = business.Entidade.Anexos });
        }

        [HttpPost, AllowAnonymous]
        public ActionResult UploadAnexo(AnexoManifestoViewModel viewModel)
        {
            var id = ManifestoIDInserir;
            if (id == null || id == 0) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(id.Value);

            if (Request.Files?.Count > 0)
            {
                for (var i = 0; i < Request.Files.Count; i++)
                {
                    var arquivo = Request.Files[i];
                    if (arquivo == null || arquivo.ContentLength <= 0) continue;

                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }

                        var nomes = arquivo.FileName.Split('\\');
                        business.Anexos.Add(new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() });
                    }
                }
            }

            business.AdicionarAnexo(WebConfig.NomeDoBancoArquivoAtivo);
            EmiteMensagem(business.ObterMensagens());
            viewModel.Anexos = business.Entidade?.Anexos;
            ManifestoIDInserir = ManifestoIDInserir;

            return PartialView("~/Views/Ouvidoria/Manifesto/Inserir/_Anexos.cshtml", viewModel);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult RemoverAnexo(AnexoManifestoViewModel viewModel)
        {
            var id = ManifestoIDInserir;
            if (id == null || id == 0) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(id.Value);
            business.RemoverAnexo(viewModel.ArquivoID);
            EmiteMensagem(business.ObterMensagens());
            viewModel.Anexos = business.Entidade.Anexos;
            ManifestoIDInserir = ManifestoIDInserir;
            return PartialView("~/Views/Ouvidoria/Manifesto/Inserir/_Anexos.cshtml", viewModel);
        }

        [HttpPost, AllowAnonymous]
        public ActionResult Concluir(AnexoManifestoViewModel viewModel)
        {
            var id = ManifestoIDInserir;
            if (id == null || id == 0) return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(id.Value);
            business.Concluir();
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                ManifestoIDInserir = null;
                return UsuarioEstaLogado ?
                    RedirectToAction(ObtemLinkPermitidoNaPagina(controller).All(m => m.Acao != "IndexInteressado") ? "Index" : "IndexInteressado") :
                    RedirectToAction("Manifesto", "ConsultaPublica");
            }

            if (business.Entidade != null) viewModel.Anexos = business.Entidade.Anexos;

            ManifestoIDInserir = ManifestoIDInserir;
            return View("~/Views/Ouvidoria/Manifesto/Inserir/Anexo.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = business.ObterParaVisualizar(id, UsuarioLogado);
            if (business.EhValido) return View("~/Views/Ouvidoria/Manifesto/Visualizar/Visualizar.cshtml", ConfigurarViewModelVisualizar(viewModel));

            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("Index");
        }

        [PermissaoAcesso("VisualizarInteressado", controller)]
        public ActionResult VisualizarInteressado(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = business.ObterParaVisualizarInteressado(id, UsuarioLogado);
            if (business.EhValido) return View("~/Views/Ouvidoria/Manifesto/Visualizar/VisualizarInteressado.cshtml", ConfigurarViewModelVisualizar(viewModel));

            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("IndexInteressado");
        }

        [HttpPost, PermissaoAcesso("DesvincularTarefa", controller)]
        public ActionResult DesvincularTarefa(int id, int tarefaID, ConsultaManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.DesvincularTarefa(id, tarefaID);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ResultadoPesquisaMnt.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("VincularTarefa", controller)]
        public ActionResult VincularTarefa(int id, string numeroProtocoloVincularTarefa, ConsultaManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var model = new VincularTarefaManifestoViewModel
            {
                ConsultaManifestoViewModel = viewModel,
                ManifestoID = id,
                NumeroProtocolo = numeroProtocoloVincularTarefa
            };
            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ModalVincularTarefa.cshtml", model);
        }

        [HttpPost, PermissaoAcesso("VincularTarefa", controller)]
        public ActionResult VincularTarefa(VincularTarefaManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Manifesto { ManifestoID = viewModel.ManifestoID };
            business.VincularTarefa(viewModel.TarefaID ?? 0);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ResultadoPesquisaMnt.cshtml", Consulta(viewModel.ConsultaManifestoViewModel));
        }

        [PermissaoAcesso("Finalizar", controller)]
        public ActionResult Finalizar(int id, ConsultaManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var manifesto = business.Obter(id);
            if (!business.PodeFinalizar(manifesto)) return AlertErro(business.ObterMensagens());

            var model = new FinalizarManifestoViewModel
            {
                ConsultaManifestoViewModel = viewModel,
                ManifestoID = id,
                NumeroProtocolo = manifesto.ProtocoloManifesto.ProtocoloFormatado
            };
            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ModalFinalizarManifesto.cshtml", model);
        }

        [HttpPost, PermissaoAcesso("Finalizar", controller)]
        public ActionResult Finalizar(FinalizarManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            bool? solicitacaoAtendida = null;
            if (viewModel.SolicitacaoAtendida != null) solicitacaoAtendida = viewModel.SolicitacaoAtendida == EBoleano.SIM;

            business.Entidade = new Manifesto { ManifestoID = viewModel.ManifestoID, SolicitacaoAtendida = solicitacaoAtendida, RespostaOuvidoria = viewModel.RespostaOuvidoria };
            business.Finalizar();

            if (business.EhValido)
            {
                if (!string.IsNullOrEmpty(business.Entidade.Email))
                {
                    if (new EnviarEmail().EnviarEmailNotificadorManifesto(business.Entidade))
                        AdicionarMensagem("E-mail de notificação sobre finalização do manifesto enviado com sucesso para o usuário!", ETipoMensagem.SUCESSO);
                    else
                        AdicionarMensagem("Não foi possível enviar o e-mail de notificação de finalização do manifesto!", ETipoMensagem.ERRO);
                }
            }
            else
                return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ResultadoPesquisaMnt.cshtml", Consulta(viewModel.ConsultaManifestoViewModel));
        }

        [PermissaoAcesso("TipificarManifesto", controller)]
        public ActionResult TipificarManifesto(int id, ConsultaManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var manifesto = business.Obter(id);
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            if (!manifesto.TemManifestoTipoAtivoParaSetar) return AlertErro(new List<Mensagem> { new Mensagem("Não existe tipo ativo para vincular a esse manifesto!", ETipoMensagem.ERRO) });

            var model = new TipificarManifestoViewModel
            {
                ConsultaManifestoViewModel = viewModel,
                ManifestoID = id,
                ManifestoTipoID = manifesto.ManifestoTipoID,
                NumeroProtocolo = manifesto.ProtocoloManifesto.ProtocoloFormatado,
                ManifestoTipos = servicoBusiness.ObterManifestoTiposAtivos(manifesto.ServicoIDAssunto).Select(x => new SelectListItem { Text = x.Descricao, Value = x.ManifestoTipoID.ToString() }).ToList()
            };

            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ModalTipificarManifesto.cshtml", model);
        }

        [HttpPost, PermissaoAcesso("TipificarManifesto", controller)]
        public ActionResult TipificarManifesto(TipificarManifestoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Manifesto { ManifestoID = viewModel.ManifestoID, ManifestoTipoID = viewModel.ManifestoTipoID };

            business.Tipificar();
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Ouvidoria/Manifesto/Manutencao/_ResultadoPesquisaMnt.cshtml", Consulta(viewModel.ConsultaManifestoViewModel));
        }

        private void CarregarViewModelManifesto(ManifestoViewModel viewModel)
        {
            viewModel.Assuntos = servicoManifestoBusiness.ObterAssuntosAtivos().Select(x => new SelectListItem
            {
                Text = x.Descricao,
                Value = x.ServicoID.ToString()
            }).ToList();
        }
        private VisualizarManifestoViewModel ConfigurarViewModelVisualizar(VisualizarManifestoViewModel viewModel)
        {
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina = viewModel.PermissoesPagina.Union(ObtemLinkPermitidoNaPagina("Tarefa")).ToList();
            return viewModel;
        }
    }
}