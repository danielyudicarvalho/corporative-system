namespace MVC.Controllers.Processo.Atendimento
{
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Atendimento.Certidao.PF;
    using Application.Interfaces.Modules.Atendimento.Processo;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.Processo.Atendimento.Manutencao;
    using Application.ViewModel.Art.Visualizar;
    using Application.ViewModel.Atendimento.MontagemProcesso;
    using Application.ViewModel.Atendimento.Solicitacao;
    using Application.ViewModel.Atendimento.Solicitacao.PF;
    using Application.ViewModel.DepartamentoAssessoriaTecnica;
    using Application.ViewModel.DepartamentoAssessoriaTecnica.Processo;
    using Application.ViewModel.DepartamentoAssessoriaTecnica.Processo.DistribuirProcesso;
    using Application.ViewModel.Processo.Atendimento;
    using Application.ViewModel.Processo.Atendimento.Manutencao;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Administracao;
    using Business.Logic.Art;
    using Business.Logic.Atendimento;
    using Business.Logic.Atendimento.Certidao.PF;
    using Business.Logic.Atendimento.PessoaJuridica;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using Business.Logic.DepartamentoAssessoriaTecnica.Processo;
    using Business.Logic.Galera;
    using Commons.Log;
    using Commons.Util;
    using Commons.Util.ConstantTypes;
    using Commons.Util.PDF;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Mvc;
    using static System.DateTime;

    public partial class ProcessoController : BaseController
    {
        private const string controller = "Processo";
        private readonly IProcessoAtendimentoApplication _processoAtendimentoApp;
        private readonly IValidaAnuidadeProfissionalApplication _validaAnuidadeProfissionalApp;
        private readonly IGeraAnuidadeEmpresaApplication _geraAnuidadeEmpresaApp;
        private readonly IGeraAnuidadeProfissionalApplication _geraAnuidadeProfissionalApp;
        private readonly IConsultaProcessoAtendimentoAguardandoAprovacaoRelatoApplication _consultaProcessoAtendimentoAguardandoRelatoApp;
        private readonly IConsultaProcessoAtendimentoAguardandoAprovacaoAdRefApplication _consultaProcessoAtendimentoAguardandoAprovacaoAdRefApp;
        private readonly IConsultaProcessoAtendimentoAguardandoValidacaoApplication consultaProcessoAtendimentoAguardandoValidacaoApp;
        private readonly IConsultaProcessoAtendimentoApplication _consultaProcessoAtendimentoApp;
        private readonly IConsultaProcessoAtendimentoInteressadoApplication _consultaProcessoAtendimentoInteressadoApp;
        private readonly IFaixaPontuacaoEmpresaEspecialApplication _faixaPontuacaoEmpresaEspecialApp;
        private readonly IEnviarEmail _enviarEmail;
        private readonly IMensagemPadraoApplication _mensagemPadraoApp;
        private readonly INotificacaoApplication _notificacaoApp;
        private readonly ITituloFinanceiroArtApplication _tituloFinanceiroArtApp;
        private readonly IArtApplication _artApp;
        private readonly ICertidaoPessoaFisicaApplication _certidaoPessoaFisicaApp;
        private readonly IConselheiroProfissionalSistemaApplication _conselheiroProfissionalSistemaApp;

        private ProcessoBusiness _business;
        private ProcessoBusiness business => _business ?? (_business = new ProcessoBusiness());

        private HistoricoRelatoBusiness _historicoRelatoBusiness;
        private HistoricoRelatoBusiness historicoRelatoBusiness => _historicoRelatoBusiness ?? (_historicoRelatoBusiness = new HistoricoRelatoBusiness());

        private AreaBusiness _areaBusiness;
        private AreaBusiness areaBusiness => _areaBusiness ?? (_areaBusiness = new AreaBusiness());

        private AreaDiligenciaBusiness _areaDiligenciaBusiness;
        private AreaDiligenciaBusiness areaDiligenciaBusiness => _areaDiligenciaBusiness ?? (_areaDiligenciaBusiness = new AreaDiligenciaBusiness());

        private PessoaAreaBusiness _pessoaAreaBusiness;
        private PessoaAreaBusiness pessoaAreaBusiness => _pessoaAreaBusiness ?? (_pessoaAreaBusiness = new PessoaAreaBusiness());

        private AnexoBusiness _anexoBusiness;
        private AnexoBusiness anexoBusiness => _anexoBusiness ?? (_anexoBusiness = new AnexoBusiness());

        private List<Anexo> AnexosSessao { get { return Session["AnexosSessao"] as List<Anexo>; } set { Session["AnexosSessao"] = value; } }

        private ArtGaleraBusiness _artGaleraBusiness;
        private ArtGaleraBusiness artGaleraBusiness => _artGaleraBusiness ?? (_artGaleraBusiness = new ArtGaleraBusiness());

        private InstituicaoCursoBusiness _instituicaoCursoBusiness;
        private InstituicaoCursoBusiness instituicaoCursoBusiness => _instituicaoCursoBusiness ?? (_instituicaoCursoBusiness = new InstituicaoCursoBusiness());

        private CertidaoPessoaFisicaBusiness _certidaoPessoaFisicaBusiness;

        private CertidaoPessoaFisicaBusiness certidaoPessoaFisicaBusiness => _certidaoPessoaFisicaBusiness ?? (_certidaoPessoaFisicaBusiness = new CertidaoPessoaFisicaBusiness());

        public ProcessoController(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp,
            IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp, IProcessoAtendimentoApplication processoAtendimentoApp,
            IConsultaProcessoAtendimentoAguardandoAprovacaoRelatoApplication consultaProcessoAtendimentoAguardandoRelatoApp,
            IConsultaProcessoAtendimentoAguardandoAprovacaoAdRefApplication consultaProcessoAtendimentoAguardandoAprovacaoAdRefApp, IConsultaProcessoAtendimentoApplication consultaProcessoAtendimentoApp,
            IConsultaProcessoAtendimentoInteressadoApplication consultaProcessoAtendimentoInteressadoApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp,
            IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, ITituloFinanceiroArtApplication tituloFinanceiroArtApp,
            IArtApplication artApp, ICertidaoPessoaFisicaApplication certidaoPessoaFisicaApp, IConsultaProcessoAtendimentoAguardandoValidacaoApplication consultaProcessoAtendimentoAguardandoValidacaoApp,
            IConselheiroProfissionalSistemaApplication conselheiroProfissionalSistemaApp)
        {
            _validaAnuidadeProfissionalApp = validaAnuidadeProfissionalApp;
            _geraAnuidadeEmpresaApp = geraAnuidadeEmpresaApp;
            _geraAnuidadeProfissionalApp = geraAnuidadeProfissionalApp;
            _processoAtendimentoApp = processoAtendimentoApp;
            _consultaProcessoAtendimentoAguardandoRelatoApp = consultaProcessoAtendimentoAguardandoRelatoApp;
            _consultaProcessoAtendimentoAguardandoAprovacaoAdRefApp = consultaProcessoAtendimentoAguardandoAprovacaoAdRefApp;
            _consultaProcessoAtendimentoApp = consultaProcessoAtendimentoApp;
            _consultaProcessoAtendimentoInteressadoApp = consultaProcessoAtendimentoInteressadoApp;
            _faixaPontuacaoEmpresaEspecialApp = faixaPontuacaoEmpresaEspecialApp;
            _enviarEmail = enviarEmail;
            _mensagemPadraoApp = mensagemPadraoApp;
            _notificacaoApp = notificacaoApp;
            _tituloFinanceiroArtApp = tituloFinanceiroArtApp;
            _artApp = artApp;
            _certidaoPessoaFisicaApp = certidaoPessoaFisicaApp;
            _conselheiroProfissionalSistemaApp = conselheiroProfissionalSistemaApp;
            this.consultaProcessoAtendimentoAguardandoValidacaoApp = consultaProcessoAtendimentoAguardandoValidacaoApp;
        }

        [PermissaoAcesso("GeraAnuidadeParaProcessoDeRegistro", controller)]
        public ActionResult GeraAnuidadeParaProcessoDeRegistro(int id, ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.GeraAnuidadeParaProcessoDeRegistro(id, _geraAnuidadeEmpresaApp, _geraAnuidadeProfissionalApp);
            EmiteMensagem(business.ObterMensagens());

            return PartialView("~/Views/Processo/Atendimento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterVisualizar(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            Session.Remove("AnexosSessao");
            var vm = CarregarProcesso(new ProcessoViewModel { ProcessoID = id });
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Visualizar/Visualizar.cshtml", vm);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarRelato(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            historicoRelatoBusiness.UsuarioLogado = UsuarioLogado;
            historicoRelatoBusiness.ObterVisualizar(id);

            if (!historicoRelatoBusiness.EhValido) return AlertErro(historicoRelatoBusiness.ObterMensagens());

            var viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
            viewModel.Relato.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_VisualizarRelato.cshtml", viewModel);
        }


        [PermissaoAcesso("GerarProcessoAdm", controller)]
        public ActionResult GerarProcessoAdm(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAtendimentoApp.GerarProcessoAdm(id, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens(), true);

            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Visualizar/_Visualizar.cshtml", CarregarProcesso(viewModel));
        }


        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarMotivoAprovacaoCamaraDiligenciaInterna(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            HistoricoRelatoViewModel viewModel;
            if (UsuarioLogado.EhFuncionarioDoCrea)
            {
                historicoRelatoBusiness.Obter(id);
                viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
            }
            else
            {
                return AlertErro(new List<Mensagem> { new Mensagem("Você não tem permissão para acessar essas informações!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });
            }

            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_VisualizarMotivoAprovacaoCamaraDiligenciaInterna.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarMotivoAdReferendumDiligencia(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            HistoricoRelatoViewModel viewModel;
            if (UsuarioLogado.EhFuncionarioDoCrea)
            {
                historicoRelatoBusiness.Obter(id);
                viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
            }
            else
            {
                return AlertErro(new List<Mensagem> { new Mensagem("Você não tem permissão para acessar essas informações!", ETipoMensagem.ERRO_DE_VALIDAÇÃO) });
            }

            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_VisualizarMotivoAdReferendumDiligencia.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarMotivoDecisaoPlenarioIndeferimento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            historicoRelatoBusiness.UsuarioLogado = UsuarioLogado;
            historicoRelatoBusiness.ObterVisualizar(id);
            if (!historicoRelatoBusiness.EhValido) return AlertErro(historicoRelatoBusiness.ObterMensagens());

            var viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_VisualizarMotivoPlenarioIndeferimento.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarRespostaDiligenciaOutrosSetores(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new HistoricoRelatoViewModel();
            historicoRelatoBusiness.Obter(id);

            if (historicoRelatoBusiness.Entidade.HistoricoRelatoAnterior.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Resposta_Diligência)
            {
                //var historico = historicoRelatoBusiness.Entidade.HistoricoRelatoAnterior;

                //if(!historico.HistoricoRelatoAnteriorID.HasValue)
                //    historico

                var ultimoRelato = historicoRelatoBusiness.ObterUltimoRelato(historicoRelatoBusiness.Entidade.AreaResponsavelProcessoID) ?? historicoRelatoBusiness.ObterUltimoRelato(historicoRelatoBusiness.Entidade.AreaResponsavelProcesso.AreaResponsavelProcessoPaiID ?? 0);
                if (ultimoRelato.Relato.SituacaoRelatoValorID == ESituacaoRelato.DILIGÊNCIA_INTERNA)
                {
                    if (UsuarioLogado.EhFuncionarioDoCrea)
                    {
                        viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
                        viewModel.DiligenciaRelato.Anexos = anexoBusiness.ObterAnexosSemArquivo(viewModel.DiligenciaRelato.DiligenciaRelatoID, typeof(DiligenciaRelato).FullName).ToList();
                    }
                }
                else
                {
                    viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
                    viewModel.DiligenciaRelato.Anexos = anexoBusiness.ObterAnexosSemArquivo(viewModel.DiligenciaRelato.DiligenciaRelatoID, typeof(DiligenciaRelato).FullName).ToList();
                }
            }

            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_VisualizarRespostaDiligenciaOutrosSetores.cshtml", viewModel);
        }

        [PermissaoAcesso("TransferirDistribuicao", controller)]
        public ActionResult TransferirDistribuicao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Obter(id);
            var viewModel = new TransferirRelatoViewModel { Relatores = business.ObterProcessoTransferencia().Select(Mapper.Map<HistoricoRelatoViewModel>).ToList() };

            if (!viewModel.Relatores.Any())
            {
                AdicionarMensagem("Não existem relatos possíveis a serem transferidos!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            viewModel.ProcessoID = id;
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Transferir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("TransferirDistribuicao", controller)]
        public ActionResult TransferirDistribuicao(TransferirRelatoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Processo { ProcessoID = viewModel.ProcessoID };
            business.TransferirDistribuicao(viewModel.AreaResponsavelProcessoID, viewModel.NovoRelatorID ?? 0);
            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("TransferirDistribuicao", new { id = viewModel.ProcessoID });
        }

        [PermissaoAcesso("TransferirDistribuicao", controller)]
        public JsonResult ObterRelatores(int camaraID, int pessoaAreaID)
        {
            var relatores = pessoaAreaBusiness.ObterRelatoresAtivos(camaraID).AsEnumerable().Select(pa => new Select2
            {
                id = pa.PessoaAreaID,
                text = $"{pa.Pessoa.CpfCnpj.FormatarCPF()} - {pa.PessoaNome} ({pa.Cargo.Nome})"
            });
            relatores = relatores.Where(rel => pessoaAreaID != (int)rel.id);
            return Json(relatores, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("TransferirDistribuicao", controller)]
        public ViewResult ObterProcessoJaRelatanto(int pessoaAreaID)
        {
            var relatos = business.ObterRelatosPessoaArea(pessoaAreaID).Select(Mapper.Map<HistoricoRelatoViewModel>).ToList();
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_ProcessosJaRelatando.cshtml", relatos);
        }

        [PermissaoAcesso("Distribuir", controller)]
        public ActionResult Distribuir(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new DistribuirProcessoViewModel();
            business.Obter(id);
            var processo = business.Entidade;
            if (!processo.PodeDistribuir())
            {
                AdicionarMensagem("Esse processo não pode ser distribuído!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index", "Processo");
            }

            if (processo.SituacaoValorID == ESituacaoProcessoAtendimento.DISTRIBUÍDO)
            {
                AdicionarMensagem("Esse processo já passou da etapa de distribuição!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index", "Processo");
            }

            viewModel.ProcessoID = processo.ProcessoID;
            foreach (var item in processo.AreasResponsaveisAtivas)
            {
                var relatorAreaViewModel = new RelatorAreaViewModel
                {
                    AreaID = item.AreaID,
                    AreaDescricao = item.Area.DescricaoComSigla,
                    Pessoas = pessoaAreaBusiness.ObterRelatoresAtivos(item.AreaID).OrderBy(x => x.Pessoa.Nome).AsEnumerable().Select(x => new SelectListItem
                    {
                        Text = $"{x.Pessoa.Nome} ({x.Cargo.Nome})",
                        Value = x.PessoaAreaID.ToString()
                    }).ToList()
                };
                viewModel.Relatores.Add(relatorAreaViewModel);
            }

            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Distribuir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Distribuir", controller)]
        public ActionResult Distribuir(DistribuirProcessoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var distribuicao = new List<DistribuirProcessoAreaRelator>();

            if (viewModel.Relatores != null)
                distribuicao.AddRange(viewModel.Relatores.Select(item => new DistribuirProcessoAreaRelator { AreaID = item.AreaID, PessoaAreaID = item.PessoaAreaID }));

            business.UsuarioLogado = UsuarioLogado;
            business.DistribuirProcesso(viewModel.ProcessoID, distribuicao, _enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();

            if (business.EhValido) return RedirectToAction("Index", "Processo");

            viewModel.Relatores?.ForEach(item =>
            {
                item.Pessoas = pessoaAreaBusiness.ObterRelatoresAtivos(item.AreaID).OrderBy(x => x.Pessoa.Nome).AsEnumerable().Select(x => new SelectListItem
                {
                    Text = $"{x.Pessoa.Nome} ({x.Cargo.Nome})",
                    Value = x.PessoaAreaID.ToString(),
                    Selected = x.PessoaAreaID == item.PessoaAreaID
                }).ToList();
            });

            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Distribuir.cshtml", viewModel);
        }

        [PermissaoAcesso("Relatar", controller)]
        public ActionResult Relatar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Obter(id);
            if (business.Entidade == null)
            {
                AdicionarMensagem("Processo não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            var viewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = id });
            viewModel.PodeRelatar = true;
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Relatar.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("Relatar", controller)]
        public ActionResult SalvarRelato(RelatoViewModel viewModel)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Processo { ProcessoID = viewModel.ProcessoID };
            business.HistoricoRelato = new HistoricoRelato
            {
                AreaResponsavelProcessoID = viewModel.AreaResponsavelProcessoID,
                RelatoID = viewModel.RelatoID,
                DiligenciaRelato = Mapper.Map<DiligenciaRelato>(viewModel.DiligenciaRelato),
                Relato = Mapper.Map<Relato>(viewModel),
                ProfissionalSistemaConselheiroRelatorID = viewModel.ProfissionalSistemaConselheiroRelatorID
            };

            business.SalvarRelato(_faixaPontuacaoEmpresaEspecialApp);
            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = viewModel.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Visualizar/_VisualizarRelatos.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Relatar", controller)]
        public ViewResult CarregarModalRelato(int areaResponsavelProcessoID, int? historicoRelatoID)
        {
            var viewModel = business.CarregarViewModelRelato(areaResponsavelProcessoID, historicoRelatoID, _faixaPontuacaoEmpresaEspecialApp);
            EmiteMensagem(viewModel.ObterMensagens());
            var tipoPessoa = viewModel.TipoPessoaRelato == ETipoPessoa.FÍSICA ? "Fisica" : "Juridica";

            if (viewModel?.Relato != null)
                viewModel.Relato.Coordenadores = _conselheiroProfissionalSistemaApp.ObterCoordenadoresDeCamara();

            return View($"~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/Pessoa{tipoPessoa}/_RelatoPessoa{tipoPessoa}.cshtml", viewModel);
        }

        [PermissaoAcesso("Relatar", controller)]
        public ViewResult MontaDiligenciaRelato(ESituacaoRelato situacao)
        {
            var viewModel = new HistoricoRelatoViewModel
            {
                Relato = new RelatoViewModel { SituacaoRelatoValorID = situacao },
                DiligenciaRelato = new DiligenciaRelatoViewModel
                {
                    Areas = areaDiligenciaBusiness.ObterTodosAtivos().AsEnumerable().Select(a => new SelectListItem
                    {
                        Text = a.Area.DescricaoComSigla,
                        Value = a.AreaDiligenciaID.ToString()
                    })
                }
            };
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_DiligenciaRelato.cshtml", viewModel);
        }

        [PermissaoAcesso("Relatar", controller)]
        public ViewResult VisualizarRespostaDiligencia(int id)
        {
            historicoRelatoBusiness.Obter(id);
            var viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
            viewModel.DiligenciaRelato.Anexos = anexoBusiness.ObterAnexosSemArquivo(viewModel.DiligenciaRelato.DiligenciaRelatoID, typeof(DiligenciaRelato).FullName).ToList();
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_RespostaDiligencia.cshtml", viewModel);
        }

        [PermissaoAcesso("Relatar", controller)]
        public JsonResult CalculaPontuacaoEmpresa(EGrauRisco grauRisco, int solicitacaoID)
        {
            var solicitacaoServicoPessoaJuridicaBusiness = new SolicitacaoServicoPessoaJuridicaBusiness();
            var pontuacao = solicitacaoServicoPessoaJuridicaBusiness.CalcularPontuacaoEmpresa(grauRisco, solicitacaoID, _faixaPontuacaoEmpresaEspecialApp);

            return Json(new { solicitacaoServicoPessoaJuridicaBusiness.EhValido, Mensagem = solicitacaoServicoPessoaJuridicaBusiness.ObterMensagensPorExtenso(), Pontuacao = pontuacao }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ResponderDiligencia", controller)]
        public JsonResult UploadAnexoRespostaDiligencia()
        {
            var novoID = 0;
            if (Request.Files == null || Request.Files.Count == 0 || Request.Files[0] == null)
                return Json(new { status = "Erro", error = "Nenhum arquivo informado!" }, JsonRequestBehavior.AllowGet);
            try
            {
                var arquivo = Request.Files[0];
                if (arquivo.ContentLength > 0)
                {
                    using (var inputStream = arquivo.InputStream)
                    {
                        var memoryStream = inputStream as MemoryStream;
                        if (memoryStream == null)
                        {
                            memoryStream = new MemoryStream();
                            inputStream.CopyTo(memoryStream);
                        }
                        var anexos = AnexosSessao;
                        anexos = anexos ?? new List<Anexo>();
                        novoID = anexos.Count + 1;
                        anexos.Add(new Anexo { AnexoID = novoID, NomeArquivo = arquivo.FileName, Arquivo = memoryStream.ToArray() });
                        AnexosSessao = anexos;
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = "Erro", error = ex.Message }, JsonRequestBehavior.AllowGet);
            }
            return Json(new { id = novoID, status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ResponderDiligencia", controller)]
        public JsonResult RemoverAnexoRespostaDiligencia(int id)
        {
            var anexos = AnexosSessao;
            anexos.Remove(anexos.FirstOrDefault(a => a.AnexoID == id));
            AnexosSessao = anexos;
            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ResponderDiligencia", controller)]
        public ViewResult CarregaModalResponderDiligencia(int historicoRelatoID)
        {
            historicoRelatoBusiness.Obter(historicoRelatoID);
            var viewModel = Mapper.Map<HistoricoRelatoViewModel>(historicoRelatoBusiness.Entidade);
            viewModel.ProcessoID = historicoRelatoBusiness.Entidade.AreaResponsavelProcesso.ProcessoID;
            viewModel.ServicoID = historicoRelatoBusiness.Entidade.AreaResponsavelProcesso.Processo.Solicitacao.ServicoID;
            Session.Remove("AnexosSessao");
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/_ModalRespostaDiligencia.cshtml", viewModel);
        }

        [ValidateInput(false), PermissaoAcesso("ResponderDiligencia", controller)]
        public ActionResult SalvarRespostaDiligencia(HistoricoRelatoViewModel viewModel)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.HistoricoRelato = Mapper.Map<HistoricoRelato>(viewModel);
            business.HistoricoRelato.DiligenciaRelato.Anexos = AnexosSessao;
            business.SalvarRespostaDiligencia(WebConfig.NomeDoBancoArquivoAtivo);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = viewModel.ProcessoID });
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/Visualizar/_VisualizarRelatos.cshtml", processoViewModel);
        }

        [PermissaoAcesso("AprovacaoAdReferendum", controller)]
        public ActionResult AprovacaoAdReferendum(int id, int areaResponsavelProcessoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            // o sistema verifica qual o relato referente que o usuário logado pode aprovar ad referendum
            // uma pessoa só pode coordenar uma area, por isso não indico qual relato será adicionado o ad referendum
            business.UsuarioLogado = UsuarioLogado;
            business.PodeAvaliarAdReferendum(id, areaResponsavelProcessoID);
            EmiteMensagem();
            if (!business.EhValido)
            {
                AdicionarMensagens(business.ObterMensagens());
                return RedirectToAction("Index", "Processo");
            }

            var viewModel = new HistoricoRelatoViewModel
            {
                AprovacaoAdReferendum = new AprovacaoAdReferendumViewModel(),
                ProcessoID = business.Entidade.ProcessoID,
                ServicoID = business.Entidade.Solicitacao.ServicoID
                //AreaResponsavelProcesso = new AreaResponsavelProcessoViewModel { ProcessoID = business.Entidade.ProcessoID },
            };

            // obtem a area que o usuário logado pode analisar Ad Referendum
            var historicoRelato = business.ObterHistoricoAnteriorEspecifico(business.HistoricoRelatoAguardandoAprovacaoAdReferendum, ESituacaoHistoricoRelato.Relatado);
            var areaID = historicoRelato.AreaResponsavelProcesso.AreaID;
            var pessoaAreaIDRelatorAnterior = historicoRelato.Relato.PessoaAreaID; // para não trazer na lista o relator anteior
            viewModel.AprovacaoAdReferendum.Pessoas = pessoaAreaBusiness.ObterRelatoresAtivos(areaID).Where(x => x.PessoaAreaID != pessoaAreaIDRelatorAnterior).OrderBy(x => x.Pessoa.Nome).AsEnumerable().Select(x => new SelectListItem
            {
                Text = $"{x.Pessoa.Nome} ({x.Cargo.Nome})",
                Value = x.PessoaAreaID.ToString()
            }).ToList();

            viewModel.AprovacaoAdReferendum.Solicitacao = business.Entidade.Solicitacao;
            viewModel.HistoricoRelatoID = historicoRelato.HistoricoRelatoID;
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/AprovacaoAdReferendum.cshtml", viewModel);
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("AprovacaoAdReferendum", controller)]
        public ActionResult AprovacaoAdReferendum(HistoricoRelatoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            // o sistema verifica qual o relato referente que o usuário logado pode aprovar ad referendum
            // uma pessoa só pode coordenar uma area, por isso não indico qual relato será adicionado o ad referendum            
            business.UsuarioLogado = UsuarioLogado;
            //business.Entidade = new Processo { ProcessoID = vm.AreaResponsavelProcesso.ProcessoID };
            business.Entidade = new Processo { ProcessoID = viewModel.ProcessoID };
            business.HistoricoRelato = Mapper.Map<HistoricoRelato>(viewModel);
            business.AprovacaoAdReferendum(_tituloFinanceiroArtApp, _geraAnuidadeEmpresaApp, _geraAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp, _enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();
            if (business.EhValido) return RedirectToAction("Index", "Processo");

            // obtem a area que o usuário logado pode analisar Ad Referendum
            var historicoRelato = business.ObterHistoricoAnteriorEspecifico(business.HistoricoRelatoAguardandoAprovacaoAdReferendum, ESituacaoHistoricoRelato.Relatado);
            var areaID = historicoRelato.AreaResponsavelProcesso.AreaID;
            var pessoaAreaIDRelatorAnterior = historicoRelato.Relato.PessoaAreaID; // para não trazer na lista o relator anteior
            viewModel.AprovacaoAdReferendum.Pessoas = pessoaAreaBusiness.ObterRelatoresAtivos(areaID).Where(x => x.PessoaAreaID != pessoaAreaIDRelatorAnterior).OrderBy(x => x.Pessoa.Nome).AsEnumerable().Select(x => new SelectListItem
            {
                Text = $"{x.Pessoa.Nome} ({x.Cargo.Nome})",
                Value = x.PessoaAreaID.ToString()
            }).ToList();

            viewModel.AprovacaoAdReferendum.Solicitacao = business.Entidade.Solicitacao;
            viewModel.HistoricoRelatoID = historicoRelato.HistoricoRelatoID;
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/AprovacaoAdReferendum.cshtml", viewModel);
        }

        [PermissaoAcesso("AprovacaoAdReferendum", controller)]
        public ActionResult AutorizarRelato(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAtendimentoApp.ObterParaAutorizarRelato(id, UsuarioLogado);

            if (viewModel.EhValido) return View("~/Views/DepartamentoAssessoriaTecnica/Processo/AutorizarRejeitarRelato.cshtml", viewModel);

            EmiteMensagem(viewModel.ObterMensagens());
            return RedirectToAction("IndexAguardandoValidacao");

        }

        [HttpPost, PermissaoAcesso("AprovacaoAdReferendum", controller)]
        public ActionResult AutorizarRelato(AutorizarRejeitarRelatoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = _processoAtendimentoApp.AutorizarRejeitarRelato(viewModel, UsuarioLogado);

            EmiteMensagem(viewModel.ObterMensagens());

            if (viewModel.EhValido) return RedirectToAction("IndexAguardandoValidacao");

            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/AutorizarRejeitarRelato.cshtml", viewModel);
        }

        [PermissaoAcesso("RespostaRelatoCamara", controller)]
        public ActionResult RespostaRelatoCamara(int id, int areaID, int historicoRelatoID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            // o sistema verifica qual o relato referente que o usuário logado pode relatar pela camara
            // uma pessoa só pode relatar por uma area, por isso não indico qual relato será adicionado
            business.UsuarioLogado = UsuarioLogado;
            business.PodeResponderRelatoCamara(id, historicoRelatoID);
            AdicionarMensagens(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index", "Processo");

            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/RespostaRelatoCamara.cshtml", new RespostaRelatoCamaraViewModel
            {
                ProcessoID = business.Entidade.ProcessoID,
                HistoricoRelatoID = historicoRelatoID,
                AreaID = areaID,
                Solicitacao = business.Entidade.Solicitacao,
                Conselheiros = areaBusiness.ObterRelatoresAtivos(areaID, new[] { ECargo.CONSELHEIRO, ECargo.CONSELHEIRO_SUPLENTE }).AsEnumerable().Select(rel => new SelectListItem
                {
                    Value = rel.PessoaAreaID.ToString(),
                    Text = $"{rel.Pessoa.CpfCnpj.FormatarCPF()} - {rel.PessoaNome} ({rel.Cargo.Nome})"
                })
            });
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("RespostaRelatoCamara", controller)]
        public ActionResult RespostaRelatoCamara(RespostaRelatoCamaraViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            // o sistema verifica qual o relato referente que o usuário logado pode responder pela camara
            // uma pessoa só pode responder por uma area, por isso não indico qual relato será adicionado
            business.UsuarioLogado = UsuarioLogado;
            var respostaRelatoCamara = Mapper.Map<RespostaRelatoCamara>(viewModel);
            business.ResponderRelatoCamara(viewModel.ProcessoID, viewModel.HistoricoRelatoID, respostaRelatoCamara, _tituloFinanceiroArtApp, _geraAnuidadeEmpresaApp, _geraAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp, _enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();
            if (business.EhValido) return RedirectToAction("Index", "Processo");

            viewModel.Solicitacao = business.Entidade.Solicitacao;
            viewModel.Conselheiros = areaBusiness.ObterRelatoresAtivos(viewModel.AreaID, new[] { ECargo.CONSELHEIRO, ECargo.CONSELHEIRO_SUPLENTE }).AsEnumerable().Select(rel => new SelectListItem
            {
                Value = rel.PessoaAreaID.ToString(),
                Text = $"{rel.Pessoa.CpfCnpj.FormatarCPF()} - {rel.PessoaNome} ({rel.Cargo.Nome})",
                Selected = rel.PessoaAreaID == viewModel.PessoaAreaID
            });
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/RespostaRelatoCamara.cshtml", viewModel);
        }

        [PermissaoAcesso("RespostaRelatoPlenario", controller)]
        public ActionResult RespostaRelatoPlenario(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PodeResponderRelatoPlenario(id);
            EmiteMensagem();
            if (!business.EhValido)
            {
                AdicionarMensagens(business.ObterMensagens());
                return RedirectToAction("Index", "Processo");
            }

            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/RespostaRelatoPlenario.cshtml", new RespostaRelatoPlenarioViewModel
            {
                ProcessoID = business.Entidade.ProcessoID,
                Solicitacao = business.Entidade.Solicitacao
            });
        }

        [HttpPost, ValidateInput(false), PermissaoAcesso("RespostaRelatoPlenario", controller)]
        public ActionResult RespostaRelatoPlenario(RespostaRelatoPlenarioViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ResponderRelatoPlenario(viewModel.ProcessoID, Mapper.Map<RespostaRelatoPlenario>(viewModel), _tituloFinanceiroArtApp, _geraAnuidadeEmpresaApp, _geraAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp, _enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();
            if (business.EhValido) return RedirectToAction("Index", "Processo");

            viewModel.Solicitacao = business.Entidade.Solicitacao;
            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/RespostaRelatoPlenario.cshtml", viewModel);
        }

        [PermissaoAcesso("Relatar", controller)]
        public JsonResult ObterSubGrupo(int grupoArtID)
        {
            var retorno = new GrupoArtBusiness().ObterSubGrupos(grupoArtID).AsEnumerable().Select(n => new Select2
            {
                text = n.Descricao.ToUpper(),
                id = n.GrupoArtID.ToString()
            });

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Relatar", controller)]
        public JsonResult ObterTipoObraServico(int grupoArtID)
        {
            var retorno = new TipoObraServicoArtBusiness().ObterTodosTiposObraServico(grupoArtID).AsEnumerable().Select(n => new Select2
            {
                text = n.Descricao.ToUpper(),
                id = n.TipoObraServicoArtID.ToString()
            });

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Relatar", controller)]
        public JsonResult ObterTipoObraServicoComplemento(int tipoObraServicoArtID)
        {
            var retorno = new TipoObraServicoArtBusiness().ObterTodosComplementos(tipoObraServicoArtID).AsEnumerable().Select(n => new Select2
            {
                text = n.Descricao.ToUpper(),
                id = n.TipoObraServicoArtID.ToString()
            });

            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Relatar", controller)]
        public ActionResult AdicionarRestricaoRelato(string restricoes, string restricao)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new RelatoViewModel();
            try
            {
                var listaRestricoes = JsonConvert.DeserializeObject<List<RestricaoRelato>>(JObject.Parse(restricoes)["Restricoes"]?.ToString() ?? string.Empty);
                var novaRestricao = JsonConvert.DeserializeObject<RestricaoRelato>(restricao);
                business.AdicionarRestricaoRelato(novaRestricao, ref listaRestricoes);
                EmiteMensagem(business.ObterMensagens(), true);
                viewModel.Restricoes = listaRestricoes;
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível adicionar a restrição!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_RestricoesRelato.cshtml", viewModel);
        }

        [PermissaoAcesso("Relatar", controller)]
        public ActionResult RemoverRestricaoRelato(string restricoes, int indice)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new RelatoViewModel();
            try
            {
                var listaRestricoes = JsonConvert.DeserializeObject<List<RestricaoRelato>>(JObject.Parse(restricoes)["Restricoes"]?.ToString() ?? string.Empty);
                business.RemoverRestricaoRelato(indice, ref listaRestricoes);
                EmiteMensagem(business.ObterMensagens(), true);
                viewModel.Restricoes = listaRestricoes;
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível remover a restrição!", ETipoMensagem.ERRO);
                new NLogLogger().Error(ex);
            }

            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_RestricoesRelato.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult AdicionarArt(AdicionarArtProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.AdicionarArt(viewModel.ProcessoID, viewModel.NumeroArtPesquisa);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_InformacoesComplementaresArts.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ExcluirArt(int id, string numero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ExcluirArt(id, numero);
            EmiteMensagem(business.ObterMensagens());

            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_InformacoesComplementaresArts.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult SubstituirArt(int id, string numero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.SubstituirArt(id, numero);
            EmiteMensagem(business.ObterMensagens());

            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_InformacoesComplementaresArts.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult SubstituirArtAposteriori(int id, string numeroArtPesquisa, string numeroSubstituicao)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.SubstituirArtAposteriori(id, numeroSubstituicao, numeroArtPesquisa);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            var vm = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            vm.PodeRelatar = true;
            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_InformacoesComplementaresArts.cshtml", vm);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult CarregarModalSubstituirTitulo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            var viewModel = Mapper.Map<ModalInformacoesComplementaresTituloViewModel>(business.ObterTituloProcessoSubstituicao(id));
            CarregarModalInformacoesComplementaresTituloViewModel(viewModel);
            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_Titulo.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult SubstituirTitulo(ModalInformacoesComplementaresTituloViewModel tituloViewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.TituloProcessoPessoaFisica = Mapper.Map<TituloProcessoPessoaFisica>(tituloViewModel);
            business.TituloProcessoPessoaFisica.InstituicaoCurso = instituicaoCursoBusiness.ObterPorInstituicaoCampusIDECursoID(tituloViewModel.InstituicaoCampusID ?? 0, tituloViewModel.CursoID ?? 0);
            business.SubstituirTitulo();

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_InformacoesComplementaresTitulos.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult ExcluirResponsavelTecnico(int id, int responsavelTecnicoProcessoPessoaJuridicaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ExcluirResponsavelTecnicoProcessoPessoaJuridica(id, responsavelTecnicoProcessoPessoaJuridicaID);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_InformacoesComplementaresResponsaveisTecnicos.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult CarregarModalResponsavelTecnicoExclusao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoPessoaJuridica = business.ObterProcessoPessoaJuridica(id);
            var pessoaJuridicaBusiness = new PessoaJuridicaBusiness { UsuarioLogado = UsuarioLogado };
            var viewModel = new ModalInformacoesComplementaresResponsavelTecnicoViewModel
            {
                ProcessoID = id,
                ResponsavelIDExcluir = processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO).Select(rt => rt.ProfissionalSistemaID.ToString()).ToArray(),
                ResponsaveisTecnicos = pessoaJuridicaBusiness.ObterResponsaveisTecnicos(processoPessoaJuridica.Solicitacao.PessoaID)
            };
            viewModel.ResponsaveisTecnicos = viewModel.ResponsaveisTecnicos.Except(viewModel.ResponsaveisTecnicos.Where(x => processoPessoaJuridica.ResponsaveisTecnicoProcessoPessoaJuridica.Where(y => y.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO).Select(y => y.ProfissionalSistemaID).Contains(x.ProfissionalPessoaID)));
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_ResponsaveisExcluir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult AdicionarResponsavelTecnicoExclusao(ModalInformacoesComplementaresResponsavelTecnicoViewModel responsavelTecnicoViewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.AdicionarResponsavelTecnicoExclusao(responsavelTecnicoViewModel.ProcessoID, responsavelTecnicoViewModel.ResponsavelIDExcluir.Select(r => Convert.ToInt32(r)).ToArray());

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = responsavelTecnicoViewModel.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_InformacoesComplementaresResponsaveisTecnicos.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult CarregarModalSubstituirResponsavelTecnico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            var responsavelTecnicoProcessoPessoaJuridica = business.ObterResponsavelTecnicoSubstituicao(_faixaPontuacaoEmpresaEspecialApp, id);
            var vm = Mapper.Map<ModalInformacoesComplementaresResponsavelTecnicoViewModel>(responsavelTecnicoProcessoPessoaJuridica);
            if (business.EhValido)
            {
                if (vm.FormaContratacaoValorID.HasValue
                && (((PessoaJuridica)responsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.Solicitacao.Pessoa).TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA ||
                    new[]
                    {
                        EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                        EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
                    }.Contains((EServicoPessoaJuridica)responsavelTecnicoProcessoPessoaJuridica.ProcessoPessoaJuridica.Solicitacao.ServicoID)))
                    vm.FormaContratacaoEmpresaEspecialValorID = (EFormaContratacaoEmpresaEspecial)vm.FormaContratacaoValorID;

                MontaListaIncluirResponsavelTecnico(vm);
            }

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_ResponsavelSubstituicao.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult SubstituirResponsavelTecnico(ModalInformacoesComplementaresResponsavelTecnicoViewModel responsavelTecnicoViewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ResponsavelTecnicoProcessoPessoaJuridica = Mapper.Map<ResponsavelTecnicoProcessoPessoaJuridica>(responsavelTecnicoViewModel);
            business.SubstituirResponsavelTecnico(_validaAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_InformacoesComplementaresResponsaveisTecnicos.cshtml", processoViewModel);
        }

        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult VincularExcepcionalidade(VincularExcepcionalidadeProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.VincularExcepcionalidade(viewModel.ProcessoID, viewModel.ResponsavelTecnicoProcessoPessoaJuridicaID, viewModel.SolicitacaoExcepcionalidadeID);
            EmiteMensagem(business.ObterMensagens());
            business.Entidade = business.Entidade ?? business.ObterProcessoPessoaJuridica(viewModel.ProcessoID);
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_InformacoesComplementaresResponsaveisTecnicos.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult CarregarModalResponsavelTecnico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Obter(id);
            var viewModel = new ModalInformacoesComplementaresResponsavelTecnicoViewModel();
            var pessoaJuridica = (PessoaJuridica)business.Entidade.Solicitacao.Pessoa;

            if (pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[]
            {
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
            }.Contains((EServicoPessoaJuridica)business.Entidade.Solicitacao.ServicoID))
                viewModel.FormaContratacaoEmpresaEspecialValorID = (EFormaContratacaoEmpresaEspecial?)viewModel.FormaContratacaoValorID;

            viewModel.ProcessoID = id;
            viewModel.PessoaID = business.Entidade.Solicitacao.PessoaID;
            viewModel.TipoEmpresaValorID = pessoaJuridica.TipoEmpresaValorID;
            viewModel.ServicoID = business.Entidade.Solicitacao.ServicoID;

            if (viewModel.ProfissionalSistemaID.HasValue)
            {
                var profissionalSistemaBusiness = new ProfissionalSistemaBusiness();
                viewModel.ProfissionalSistema = profissionalSistemaBusiness.Obter(viewModel.ProfissionalSistemaID.Value);
                //viewModel.RequerExcepcionalidade = profissionalSistemaBusiness.DeveRequererExcepcionalidade(viewModel.ProfissionalSistema, business.Entidade.Solicitacao.SolicitacaoPessoaJuridica, viewModel.CargaHorariaTrabalhoDiaria ?? 0, viewModel.SolicitacaoExcepcionalidadeID);
            }

            MontaListaIncluirResponsavelTecnico(viewModel);
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_ResponsavelTecnicoIncluir.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult AdicionarResponsavelTecnico(ModalInformacoesComplementaresResponsavelTecnicoViewModel responsavelTecnicoViewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ResponsavelTecnicoProcessoPessoaJuridica = Mapper.Map<ResponsavelTecnicoProcessoPessoaJuridica>(responsavelTecnicoViewModel);
            business.AdicionarResponsavelTecnico(_validaAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_InformacoesComplementaresResponsaveisTecnicos.cshtml", processoViewModel);
        }

        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult SalvarTituloResponsavelTecnicoExclusao(int id, int tituloProfissionalID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterResponsavelTecnico(id);
            business.AdicionarTituloProfissionalResponsavelTecnico(tituloProfissionalID);
            EmiteMensagem(business.ObterMensagens());

            var processoViewModel = CarregarProcesso(new ProcessoViewModel { ProcessoID = business.Entidade.ProcessoID });
            processoViewModel.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaJuridica/_InformacoesComplementaresResponsaveisTecnicos.cshtml", processoViewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarCamaraAnterior(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var areaResponsavelProcessoBusiness = new AreaResponsavelProcessoBusiness();
            var viewModel = Mapper.Map<AreaResponsavelProcessoViewModel>(areaResponsavelProcessoBusiness.Obter(id));
            viewModel.Usuario = UsuarioLogado;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Visualizar/_VisualizarCamaraAnterior.cshtml", viewModel);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult VisualizarCamara(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var areaResponsavelProcessoBusiness = new AreaResponsavelProcessoBusiness();
            var viewModel = Mapper.Map<AreaResponsavelProcessoViewModel>(areaResponsavelProcessoBusiness.Obter(id));
            viewModel.Usuario = UsuarioLogado;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Visualizar/_VisualizarCamara.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Arquivar", controller)]
        public ActionResult Arquivar(int id, ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Arquivar(id, _enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Processo/Atendimento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [HttpPost, PermissaoAcesso("Desarquivar", controller)]
        public ActionResult Desarquivar(int id, ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Desarquivar(id, _enviarEmail, _mensagemPadraoApp, _notificacaoApp, WebConfig.EnderecoDaAplicacao);
            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Processo/Atendimento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("GerarPdf", controller)]
        public ActionResult GerarPdf(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = _processoAtendimentoApp.ObterDocumentosParaMergeDoPDF(id);
            EmiteMensagem(viewModel.ObterMensagens());

            if (!viewModel.EhValido) return RedirectToAction("Visualizar", new { id });

            return View("~/Views/DepartamentoAssessoriaTecnica/Processo/GerarPdf.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("GerarPdf", controller)]
        public ActionResult GerarPdf(GerarPdfProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModelDocumentos = _processoAtendimentoApp.ObterDocumentosParaMergeDoPDF(viewModel.ProcessoID);
            if (!viewModelDocumentos.EhValido) return AlertErro(viewModelDocumentos.ObterMensagens());

            viewModel = GerarCapaEDocumentosComplementares(viewModel);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            var log = _processoAtendimentoApp.GerarPdf(viewModel, UsuarioLogado);
            if (!log.EhValido) return AlertErro(log.ObterMensagens());

            AdicionarPDFNaSessao(File(log.NovoPdf, "application/pdf"));

            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult FazerAlteracoesDeferimento(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Obter(id);
            var processo = business.Entidade;
            if (processo != null && processo.PodeFazerAlteracoesDeferimento())
            {
                certidaoPessoaFisicaBusiness.UsuarioLogado = UsuarioLogado;
                certidaoPessoaFisicaBusiness.FazerAlteracoesDeferimento(processo);
                EmiteMensagem(certidaoPessoaFisicaBusiness.ObterMensagens());
            }
            else
            {
                AdicionarMensagem("Não é Possível Executar a Rotina de Deferimento!", ETipoMensagem.ERRO);
                EmiteMensagem();
            }

            var vm = CarregarProcesso(new ProcessoViewModel { ProcessoID = id });
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Visualizar/_Visualizar.cshtml", vm);
        }


        [HttpPost, PermissaoAcesso("Visualizar", controller)]
        public ActionResult SubstituirArtExclusaoResponsabilidadeTecnica(ExclusaoResponsabilidadeTecnicaPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = business.SubstituirArtExclusaoResponsabilidadeTecnica(viewModel, UsuarioLogado);
            if (!viewModel.EhValido) return AlertErro(viewModel.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            var vm = CarregarProcesso(new ProcessoViewModel { ProcessoID = viewModel.SolicitacaoID });
            vm.PodeRelatar = true;
            return PartialView("~/Views/DepartamentoAssessoriaTecnica/Processo/Relato/PessoaFisica/_InformacoesComplementaresResponsabilidadesExclusao.cshtml", vm);
        }

        [PermissaoAcesso("GerarCAT", controller)]
        public ActionResult GerarCAT(int id, ConsultaProcessoAtendimentoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _certidaoPessoaFisicaApp.GerarPorProcessoAtendimento(id, UsuarioLogado);
            EmiteMensagem(_certidaoPessoaFisicaApp.Entidade.ObterMensagens());
            return PartialView("~/Views/Processo/Atendimento/Manutencao/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        private ProcessoViewModel CarregarProcesso(ProcessoViewModel viewModel)
        {
            business.Obter(viewModel.ProcessoID);
            viewModel = new ProcessoViewModel
            {
                ProcessoID = viewModel.ProcessoID,
                Processo = business.Entidade,
                ProcessoPessoaFisica = business.ObterProcessoPessoaFisica(viewModel.ProcessoID),
                ProcessoPessoaJuridica = business.ObterProcessoPessoaJuridica(viewModel.ProcessoID),
                CarteiraProfissional = Mapper.Map<VisualizarCarteiraProfissionalSistemaViewModel>(business.Entidade.CarteiraProfissionalSistema),
                Solicitacao = Mapper.Map<SolicitacaoViewModel>(business.Entidade.Solicitacao),
                EhFuncionarioCrea = UsuarioLogado != null && UsuarioLogado.EhFuncionarioDoCrea,
                Usuario = UsuarioLogado,
                UsuarioLogado = UsuarioLogado,
                AreasUsuario = areaBusiness.ObterAreasPessoaAtiva(UsuarioLogado?.PessoaID ?? 0).ToList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            CarregarAnexos(viewModel.Processo);
            CarregarAnexos(viewModel.Processo.Solicitacao);

            viewModel.DocumentosProcesso = new DocumentosProcesso
            {
                AnexosSolicitacao = viewModel.Solicitacao.Itens.Where(i => i.SituacaoValorID == ESituacao.DOCUMENTO_CONFIRMADO).Select(i => i.Anexo).ToList(),
                AnexosProcesso = viewModel.Processo.Anexos.Select(a => a.Anexo).ToList()
            };

            foreach (var area in viewModel.Processo.AreasResponsaveis.Where(a => a.SituacaoValorID != ESituacaoAreaResponsavelProcessoAtendimento.EXCLUÍDO && a.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Diligência_Respondida)))
            {
                foreach (var historico in area.Historico.Where(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Diligência_Respondida))
                {
                    viewModel.DocumentosProcesso.AnexosProcesso.AddRange(anexoBusiness.ObterAnexosSemArquivo(historico.DiligenciaRelatoID ?? 0, typeof(DiligenciaRelato).FullName));
                }
            }

            if (!(viewModel.ProcessoPessoaFisica?.Arts.Any(a => !a.ArtID.HasValue) ?? false)) return viewModel;

            foreach (var artSistemaLegado in viewModel.ProcessoPessoaFisica.Arts.Where(a => !a.ArtID.HasValue))
            {
                artSistemaLegado.ArtSistemaLegado = artGaleraBusiness.ObterPorNumero(artSistemaLegado.NumeroArt, business.Entidade.Solicitacao.Pessoa.CpfCnpj);
            }

            return viewModel;
        }
        private void CarregarModalInformacoesComplementaresTituloViewModel(ModalInformacoesComplementaresTituloViewModel viewModel)
        {
            if (viewModel.InstituicaoCursoID.HasValue)
            {
                var ic = instituicaoCursoBusiness.Obter((int)viewModel.InstituicaoCursoID);

                viewModel.InstituicoesCampus.Add(new SelectListItem
                {
                    Selected = true,
                    Value = ic.InstituicaoCampusID.ToString(),
                    Text = $"Instituição:{ic.InstituicaoCampus.Instituicao.Nome}/Campus:{ic.InstituicaoCampus.Nome} - {ic.InstituicaoCampus.Municipio.Nome}/{ic.InstituicaoCampus.Municipio.UnidadeFederativa.UF}"
                });

                viewModel.Cursos.Add(new SelectListItem
                {
                    Selected = true,
                    Value = ic.CursoID.ToString(),
                    Text = ic.Curso.Nome
                });
            }

            if (viewModel.TituloProfissionalID.HasValue)
            {
                viewModel.Titulos.Add(new SelectListItem
                {
                    Selected = true,
                    Value = viewModel.TituloProfissionalID.ToString(),
                    Text = viewModel.TituloProfissional.TituloMasculino
                });
            }
        }
        private void MontaListaIncluirResponsavelTecnico(ModalInformacoesComplementaresResponsavelTecnicoViewModel viewModel)
        {
            if (viewModel.ProfissionalSistemaID.HasValue)
            {
                viewModel.ProfissionalSistema = new ProfissionalSistemaBusiness().Obter(viewModel.ProfissionalSistemaID.Value);
                if (viewModel.ProfissionalSistema != null)
                {
                    var profissional = new List<SelectListItem>
                    {
                        new SelectListItem
                        {
                            Value = viewModel.ProfissionalSistema.PessoaID.ToString(),
                            Text = $"{viewModel.ProfissionalSistema.CpfCnpj.FormatarIeCpfCnpj()} - {viewModel.ProfissionalSistema.Nome}",
                            Selected = true
                        }
                    };
                    viewModel.ProfissionaisSistema = profissional;
                    if (viewModel.TituloProfissionalID.HasValue)
                    {
                        var tp = new TituloProfissionalBusiness().Obter(viewModel.TituloProfissionalID.Value);
                        if (tp != null)
                        {
                            var titulo = new List<SelectListItem>
                            {
                                new SelectListItem
                                {
                                    Value = tp.TituloProfissionalID.ToString(),
                                    Text = tp.ObterDescricaoTitulo(viewModel.ProfissionalSistema.TipoSexoID),
                                    Selected = true
                                }
                            };
                            viewModel.TitulosProfissional = titulo;
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(viewModel.NumeroArt))
            {
                _artApp.ObterPorNumero(viewModel.NumeroArt);
                viewModel.Art = Mapper.Map<VisualizarArtViewModel>(_artApp.Entidade);

                if (viewModel.Art == null && viewModel.ProfissionalSistemaID.HasValue)
                {
                    var art = artGaleraBusiness.ObterPorNumero(viewModel.NumeroArt, new ProfissionalSistemaBusiness().Obter(viewModel.ProfissionalSistemaID.Value).CpfCnpj);
                    if (art != null)
                        viewModel.Art = new VisualizarArtViewModel { Numero = art.NumeroArt, DataConclusao = art.DataCadastro, SituacaoValorID = ESituacaoART.ATIVA };
                }
            }
        }
        private void CarregarAnexos(Solicitacao solicitacao)
        {
            var pathToTheFile = Server.MapPath("~/Content/images/thumb_img-inexistente.png");
            var fileStream = new FileStream(pathToTheFile, FileMode.Open, FileAccess.Read);

            anexoBusiness.CarregarAnexosSolicitacao(solicitacao, new byte[fileStream.Length]);
        }
        private void CarregarAnexos(Processo processo)
        {
            var pathToTheFile = Server.MapPath("~/Content/images/thumb_img-inexistente.png");
            var fileStream = new FileStream(pathToTheFile, FileMode.Open, FileAccess.Read);

            anexoBusiness.CarregarAnexosProcesso(processo, new byte[fileStream.Length]);
        }
        private GerarPdfProcessoAtendimentoViewModel GerarCapaEDocumentosComplementares(GerarPdfProcessoAtendimentoViewModel viewModel)
        {
            try
            {
                viewModel.DiligenciasSelecionadas.ForEach(hitoricoRelatoID =>
                {
                    historicoRelatoBusiness.Obter(hitoricoRelatoID);
                    var documentoPdf = new DocumentoPdf
                    {
                        DocumentoID = hitoricoRelatoID,
                        Arquivo = new EmitirRelatorio(_processoAtendimentoApp.EmitirRelatorioDiligencia(hitoricoRelatoID)).ObtemRelatorioBinario(),
                        Data = historicoRelatoBusiness.Entidade.DataCadastro,
                        TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                        Usuario = historicoRelatoBusiness.Entidade.UsuarioCadastro.Nome
                    };
                    viewModel.DocumentosPDF.Add(documentoPdf);
                });
                viewModel.RelatosSelcionados.ForEach(historicoRelatoID =>
                {
                    historicoRelatoBusiness.Obter(historicoRelatoID);
                    var documentoPdf = new DocumentoPdf
                    {
                        DocumentoID = historicoRelatoID,
                        Arquivo = new EmitirRelatorio(_processoAtendimentoApp.EmitirRelatorioRelato(historicoRelatoID)).ObtemRelatorioBinario(),
                        Data = historicoRelatoBusiness.Entidade.DataCadastro,
                        TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                        Usuario = historicoRelatoBusiness.Entidade.UsuarioCadastro.Nome
                    };
                    viewModel.DocumentosPDF.Add(documentoPdf);
                });

                var arquivoCapa = new EmitirRelatorio(_processoAtendimentoApp.EmitirRelatorioCapaProcesso(viewModel, UsuarioLogado)).ObtemRelatorioBinario();
                if (arquivoCapa == null)
                {
                    viewModel.AdicionarQuebraDeRegra("Não foi possível gerar a capa do processo!");
                    return viewModel;
                }

                viewModel.DocumentosPDF.Add(new DocumentoPdf
                {
                    Arquivo = arquivoCapa,
                    Data = Now,
                    TipoExtensaoDocumento = ETipoExtensaoDocumentoMergePdf.PDF,
                    EhCapa = true
                });
            }
            catch
            {
                viewModel.AdicionarQuebraDeRegra("Não foi possível gerar o PDF!");
            }

            return viewModel;
        }
    }
}