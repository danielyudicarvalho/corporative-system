namespace MVC.Controllers.Atendimento.Solicitacao.PJ
{
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.ViewModel.Art;
    using Application.ViewModel.Art.Visualizar;
    using Application.ViewModel.Atendimento.Solicitacao;
    using Application.ViewModel.Atendimento.Solicitacao.PJ;
    using Application.ViewModel.Relatorios;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Atendimento;
    using Business.Logic.Atendimento.PessoaJuridica;
    using Business.Logic.Cadastro;
    using Business.Logic.Cadastro.EmpresaSistema;
    using Business.Logic.Cadastro.ProfissionalSistema;
    using Business.Logic.Galera;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Poco.Atendimento;
    using Domain.Logic.Entities.Relatorios.Atendimento;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;

    public partial class SolicitacaoPJController : SolicitacaoBaseController
    {
        private const string controller = "SolicitacaoPJ";
        private readonly IProfissionalSistemaApplication _profissionalSistemaApp;

        private ConsultaSolicitacaoPessoaJuridicaBusiness _consultaSolicitacaoPessoaJuridicaBusiness;
        private ConsultaSolicitacaoPessoaJuridicaBusiness consultaSolicitacaoPessoaJuridicaBusiness => _consultaSolicitacaoPessoaJuridicaBusiness ?? (_consultaSolicitacaoPessoaJuridicaBusiness = new ConsultaSolicitacaoPessoaJuridicaBusiness());

        private readonly SolicitacaoServicoPessoaJuridicaBusiness business;

        private EmpresaSistemaBusiness _empresaSistemaBusiness;
        private EmpresaSistemaBusiness empresaSistemaBusiness => _empresaSistemaBusiness ?? (_empresaSistemaBusiness = new EmpresaSistemaBusiness());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private int SolicitanteID
        {
            get
            {
                var anx = Session["SolicitanteID"];
                return (int)(anx != null ? Session["SolicitanteID"] : 0);
            }
            set { Session["SolicitanteID"] = value; }
        }

        private readonly IValidaAnuidadeProfissionalApplication _validaAnuidadeProfissionalApp;
        private readonly IValidaAnuidadeEmpresaApplication _validaAnuidadeEmpresaApp;
        private readonly IGeraAnuidadeEmpresaApplication _geraAnuidadeEmpresaApp;
        private readonly IFaixaPontuacaoEmpresaEspecialApplication _faixaPontuacaoEmpresaEspecialApp;
        private readonly IArtApplication _artApp;
        private readonly IPessoaFisicaApplication _pessoaFisicaApp;
        private readonly IUsuarioApplication usuarioApp;
        private readonly IMensagemPadraoApplication mensagemPadraoApp;

        public SolicitacaoPJController(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp, IValidaAnuidadeEmpresaApplication validaAnuidadeEmpresaApp,
            IGeraAnuidadeEmpresaApplication geraAnuidadeEmpresaApp, IFaixaPontuacaoEmpresaEspecialApplication faixaPontuacaoEmpresaEspecialApp,
            IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, IArtApplication artApp, IPessoaFisicaApplication pessoaFisicaApp,
            IProfissionalSistemaApplication profissionalSistemaApp, IUsuarioApplication usuarioApp)
            : base(enviarEmail, mensagemPadraoApp, notificacaoApp)
        {
            _validaAnuidadeProfissionalApp = validaAnuidadeProfissionalApp;
            _validaAnuidadeEmpresaApp = validaAnuidadeEmpresaApp;
            _geraAnuidadeEmpresaApp = geraAnuidadeEmpresaApp;
            _faixaPontuacaoEmpresaEspecialApp = faixaPontuacaoEmpresaEspecialApp;
            _artApp = artApp;
            _pessoaFisicaApp = pessoaFisicaApp;
            _profissionalSistemaApp = profissionalSistemaApp;
            this.mensagemPadraoApp = mensagemPadraoApp;
            this.usuarioApp = usuarioApp;

            business = new SolicitacaoServicoPessoaJuridicaBusiness();
            this.usuarioApp = usuarioApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaSolicitacaoViewModel
            {
                EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea,
                Servicos = servicoBusiness.ObterTodosUtilizadosPJPorUsuarioLogado(UsuarioLogado),
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            if (viewModel.EhFuncionarioCrea) return View("~/Views/Atendimento/Solicitacao/PJ/Index.cshtml", viewModel);

            viewModel.Cnpj = UsuarioLogado.PessoaJuridicaID.HasValue ? UsuarioLogado.CNPJ.FormatarCNPJ() : UsuarioLogado.CPF.FormatarCPF();
            viewModel.NomePessoaJuridica = UsuarioLogado.PessoaJuridicaID.HasValue ? UsuarioLogado.GrupoAcessoNome : UsuarioLogado.Nome;
            return View("~/Views/Atendimento/Solicitacao/PJ/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(ConsultaSolicitacaoViewModel vm)
        {
            Consulta(ref vm);
            return View("~/Views/Atendimento/Solicitacao/PJ/_Filtrar.cshtml", vm);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult GearaBoletoFinanceiro(int id, ConsultaSolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.GerarBoletoFinanceiro(id, _geraAnuidadeEmpresaApp);
            EmiteMensagem(business.ObterMensagens(), true);
            Consulta(ref vm);
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/_Filtrar.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                SolicitanteID = UsuarioLogado.PessoaJuridicaID ?? 0;
                ValidarEmpresaJuridica(pessoaJuridicaBusiness.Obter(UsuarioLogado.PessoaJuridicaID ?? 0).CpfCnpj);
                EmiteMensagem(pessoaJuridicaBusiness.ObterMensagens());

                if (!pessoaJuridicaBusiness.EhValido)
                {
                    if (pessoaJuridicaBusiness.Entidade != null && pessoaJuridicaBusiness.Entidade.PodeSerEditadoPeloUsuarioExterno())
                        return RedirectToAction("DadosEmpresa", "PessoaJuridica");

                    return RedirectToAction("Index");
                }

                return RedirectToAction("Servico");
            }

            return View("~/Views/Atendimento/Solicitacao/PJ/Solicitante.cshtml");
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult PesquisarSolicitante(SolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var pj = business.ObterSolicitante(vm.Cnpj.RemoveMascara());
            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/_ResultadoSolicitante.cshtml", Mapper.Map<SolicitantePJViewModel>(pj));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Solicitante(SolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            SolicitanteID = vm.PessoaID;
            return RedirectToAction("Servico");
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Servico(int? id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new SolicitacaoServicoPJViewModel();
            if (id.HasValue && id != 0)
            {
                business.UsuarioLogado = UsuarioLogado;
                business.PermiteAlteracaoSolicitacao(id.Value);

                if (!business.EhValido)
                {
                    EmiteMensagem(business.ObterMensagens());
                    return RedirectToAction("Index");
                }

                SolicitanteID = business.Entidade.PessoaID;
                return RedirectToAction(ObterUrlRetorno((EServicoPessoaJuridica)business.Entidade.ServicoID, business.Entidade.Pessoa as EmpresaSistema), new { id = id.Value });
            }

            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(pessoaJuridicaBusiness.Obter(SolicitanteID));
            MontaListaViewModel(vm);

            return View("~/Views/Atendimento/Solicitacao/PJ/Servico.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Servico(SolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(vm.SolicitacaoID);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            MontaListaViewModel(vm);
            business.UsuarioLogado = UsuarioLogado;
            vm.PessoaID = SolicitanteID;
            business.Entidade = Mapper.Map<Solicitacao>(vm);
            business.Inserir(_validaAnuidadeEmpresaApp);
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido)
            {
                if (business.Entidade.ConversaoVistoParaRegistro && !business.Entidade.VincularResponsaveisSolicitacao.HasValue)
                {
                    vm.ConversaoVistoParaRegistro = business.Entidade.ConversaoVistoParaRegistro;
                    vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(pessoaJuridicaBusiness.Obter(SolicitanteID));
                    return View("~/Views/Atendimento/Solicitacao/PJ/Servico.cshtml", vm);
                }

                Session.Remove("SolicitanteID");

                var empresa = business.Entidade.Pessoa as EmpresaSistema ?? empresaSistemaBusiness.Obter(business.Entidade.PessoaID);
                return RedirectToAction(ObterUrlRetorno((EServicoPessoaJuridica)business.Entidade.ServicoID, empresa), new { id = business.Entidade.SolicitacaoID });
            }

            vm.ConversaoVistoParaRegistro = business.Entidade.ConversaoVistoParaRegistro;
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(pessoaJuridicaBusiness.Obter(SolicitanteID));
            return View("~/Views/Atendimento/Solicitacao/PJ/Servico.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Anexo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var vm = Mapper.Map<AnexoSolicitacaoViewModel>(business.Entidade.Pessoa);
            switch ((EServicoPessoaJuridica)business.Entidade.ServicoID)
            {
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    vm.ActionRetorno = "ExclusaoResponsavelTecnico";
                    break;
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    vm.ActionRetorno = "ResponsaveisTecnico";
                    break;
                case EServicoPessoaJuridica.Regularização:
                    vm.ActionRetorno = "ResponsaveisTecnicoRegularizacao";
                    break;
                default:
                    vm.ActionRetorno = "Servico";
                    break;
            }

            if (business.Entidade.Servico.AnexosAtivos.All(sa => sa.AnexoItem))
                return RedirectToAction("Finalizar", new { id = business.Entidade.SolicitacaoID });

            vm.Solicitacao = business.Entidade;
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa);
            SolicitanteID = business.Entidade.PessoaID;
            CarregarSumarioAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/Anexo.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Anexo(AnexoSolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(vm.SolicitacaoID);
            EmiteMensagem(business.ObterMensagens());
            if (!business.EhValido) return RedirectToAction("Index");

            business.ValidarAnexos(business.Entidade);
            if (business.EhValido) return RedirectToAction("Finalizar", new { id = business.Entidade.SolicitacaoID });

            EmiteMensagem(business.ObterMensagens());
            vm = Mapper.Map<AnexoSolicitacaoViewModel>(business.Entidade.Pessoa);
            vm.Solicitacao = business.Entidade;
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa);
            CarregarSumarioAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/Anexo.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var vm = Mapper.Map<SolicitacaoServicoPJViewModel>(business.Entidade);
            vm.Solicitacao = business.Entidade;
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa);
            vm.Municipios = business.ObterMunicipios();
            vm.MunicipioID = (int)EMunicipioMS.CAMPO_GRANDE;
            SolicitanteID = business.Entidade.PessoaID;

            vm.MensagemPadraoID = mensagemPadraoApp.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Declaracao_Autenticidade_Documentos, new object[] { }).MensagemPadraoID;
            vm.MensagemPadrao = mensagemPadraoApp.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Declaracao_Autenticidade_Documentos, new object[] { }).MensagemFormatada;
            vm.UsuarioDeclaracaoID = UsuarioLogado.UsuarioID;

            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/Finalizar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Finalizar(SolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(vm.SolicitacaoID);
            EmiteMensagem(business.ObterMensagens());
            if (!business.EhValido) return RedirectToAction("Index");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Solicitacao>(vm);
            business.Finalizar(_validaAnuidadeEmpresaApp, _validaAnuidadeProfissionalApp, _geraAnuidadeEmpresaApp, _faixaPontuacaoEmpresaEspecialApp, usuarioApp, vm.Senha);
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Visualizar", new { id = vm.SolicitacaoID });

            vm.Solicitacao = business.Obter(vm.SolicitacaoID);
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(vm.Solicitacao.Pessoa);
            vm.Municipios = business.ObterMunicipios();

            vm.MensagemPadraoID = mensagemPadraoApp.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Declaracao_Autenticidade_Documentos, new object[] { }).MensagemPadraoID;
            vm.MensagemPadrao = mensagemPadraoApp.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Declaracao_Autenticidade_Documentos, new object[] { }).MensagemFormatada;
            vm.UsuarioDeclaracaoID = UsuarioLogado.UsuarioID;

            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/Finalizar.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RegistroEmpresaEspecial(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");

            var vm = Mapper.Map<SolicitacaoServicoPJViewModel>(business.Entidade.SolicitacaoPessoaJuridica);
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa);
            SolicitanteID = business.Entidade.PessoaID;
            vm.ServicoID = business.Entidade.ServicoID;
            return View("~/Views/Atendimento/Solicitacao/PJ/RegistroEmpresaEspecial/RegistroEmpresaEspecial.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RegistroEmpresaEspecial(SolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(vm.SolicitacaoID);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");

            business.UsuarioLogado = UsuarioLogado;
            business.SolicitacaoPessoaJuridica = Mapper.Map<SolicitacaoPessoaJuridica>(vm);
            business.RegistroEmpresaEspecial();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("ResponsaveisTecnico", new { id = vm.SolicitacaoID, actionRetorno = "RegistroEmpresaEspecial" });

            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.SolicitacaoPessoaJuridica.Solicitacao.Pessoa);
            vm.ServicoID = business.SolicitacaoPessoaJuridica.Solicitacao.ServicoID;
            return View("~/Views/Atendimento/Solicitacao/PJ/RegistroEmpresaEspecial/RegistroEmpresaEspecial.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ExclusaoResponsavelTecnico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");

            var vm = new ProfissionalSolicitacaoServicoPJViewModel
            {
                SolicitacaoID = id,
                ResponsavelIDExcluir = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.AsEnumerable().Select(rt => rt.ProfissionalSistemaID.ToString()).ToArray(),
                Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa)
            };
            pessoaJuridicaBusiness.UsuarioLogado = UsuarioLogado;
            vm.ResponsaveisTecnicos = pessoaJuridicaBusiness.ObterResponsaveisTecnicos(business.Entidade.PessoaID);
            if (!vm.ResponsaveisTecnicos.Any())
            {
                AdicionarMensagem($"Empresa {UsuarioLogado.GrupoAcessoNome} não possui Responsável Técnico cadastrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem(true);
                return RedirectToAction("Index");
            }

            return View("~/Views/Atendimento/Solicitacao/PJ/ExclusaoResponsavelTecnico/ExclusaoResponsavelTecnico.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExclusaoResponsavelTecnico(ProfissionalSolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(vm.SolicitacaoID);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Solicitacao { SolicitacaoID = vm.SolicitacaoID };
            vm.ResponsavelIDExcluir = vm.ResponsavelIDExcluir ?? new string[0];
            business.SolicitacaoExclusaoResponsavelTecnico(vm.ResponsavelIDExcluir.Select(r => Convert.ToInt32(r)).ToArray());
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido) return RedirectToAction("Anexo", new { id = vm.SolicitacaoID });

            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa);
            pessoaJuridicaBusiness.UsuarioLogado = UsuarioLogado;
            vm.ResponsaveisTecnicos = pessoaJuridicaBusiness.ObterResponsaveisTecnicos(business.Entidade.PessoaID);
            return View("~/Views/Atendimento/Solicitacao/PJ/ExclusaoResponsavelTecnico/ExclusaoResponsavelTecnico.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ResponsaveisTecnico(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");

            var vm = new ProfissionalSolicitacaoServicoPJViewModel
            {
                SolicitacaoID = business.Entidade.SolicitacaoID,
                Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa),
                ServicoID = business.Entidade.ServicoID
            };

            switch ((EServicoPessoaJuridica)business.Entidade.ServicoID)
            {
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    vm.ActionRetorno = "Servico";
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    vm.ActionRetorno = "RegistroEmpresaEspecial";
                    break;
            }

            CarregarAnexos(business.Entidade);
            vm.ResponsaveisTecnicosSolicitacao = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos;
            SolicitanteID = business.Entidade.PessoaID;
            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Atendimento/Solicitacao/PJ/ResponsaveisTecnico.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ResponsaveisTecnico(FormCollection form)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            int id;
            var vm = new ProfissionalSolicitacaoServicoPJViewModel();
            if (!string.IsNullOrWhiteSpace(form["SolicitacaoID"]) && int.TryParse(form["SolicitacaoID"], out id))
            {
                business.UsuarioLogado = UsuarioLogado;
                business.ValidarResponsavelTecnicos(business.Obter(id), _validaAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp);
                EmiteMensagem(business.ObterMensagens());

                if (business.EhValido) return RedirectToAction("Anexo", new { id });

                var solicitacao = business.Obter(id);
                vm.ActionRetorno = form["ActionRetorno"];
                vm.SolicitacaoID = id;
                vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(solicitacao.Pessoa);
                vm.ServicoID = solicitacao.ServicoID;
                CarregarAnexos(solicitacao);
                vm.ResponsaveisTecnicosSolicitacao = solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos;
            }

            return View("~/Views/Atendimento/Solicitacao/PJ/ResponsaveisTecnico.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult IncluirResponsavelTecnico(int id, int? solicitacaoPessoaJuridicaItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");

            var pessoaJuridica = (PessoaJuridica)business.Entidade.Pessoa;
            var viewModel = new ProfissionalSolicitacaoServicoPJViewModel();
            if (solicitacaoPessoaJuridicaItemID.HasValue)
            {
                business.ObterSolicitacaoPessoaJuridicaItem(solicitacaoPessoaJuridicaItemID.Value);
                //business.SolicitacaoProfissionalSistema.RequerExcepcionalidade = profissionalSistemaBusiness.DeveRequererExcepcionalidade(business.SolicitacaoProfissionalSistema.ResponsavelTecnico, business.Entidade.SolicitacaoPessoaJuridica, business.SolicitacaoProfissionalSistema.CargaHorariaTrabalhoDiaria ?? 0, business.SolicitacaoProfissionalSistema.SolicitacaoExcepcionalidadeID);
                viewModel = Mapper.Map<ProfissionalSolicitacaoServicoPJViewModel>(business.SolicitacaoProfissionalSistema);

                if (pessoaJuridica.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[] { EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial, EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial }.Contains((EServicoPessoaJuridica)business.Entidade.ServicoID))
                    viewModel.FormaContratacaoEmpresaEspecialValorID = (EFormaContratacaoEmpresaEspecial)business.SolicitacaoProfissionalSistema.FormaContratacaoValorID;
            }

            viewModel.TipoEmpresaValorID = pessoaJuridica.TipoEmpresaValorID;
            viewModel.SolicitacaoID = business.Entidade.SolicitacaoID;
            viewModel.ServicoID = business.Entidade.ServicoID;
            viewModel.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa);
            viewModel.EmpresaEhForaMS = business.Entidade.Pessoa.EnderecosValidos.Any(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA && x.Municipio.UnidadeFederativaID != (int)EUF.MS);
            SolicitanteID = business.Entidade.PessoaID;
            MontaListaIncluirResponsavelTecnico(viewModel);
            return View("~/Views/Atendimento/Solicitacao/PJ/IncluirResponsavelTecnico.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult IncluirResponsavelTecnico(ProfissionalSolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(vm.SolicitacaoID);
            EmiteMensagem(business.ObterMensagens());

            if (!business.EhValido) return RedirectToAction("Index");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Solicitacao { SolicitacaoID = vm.SolicitacaoID };
            business.SolicitacaoProfissionalSistema = Mapper.Map<SolicitacaoPessoaJuridicaItem>(vm);
            business.SalvarResponsavelTecnico(_validaAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp, vm.VincularSolicitacaoExcepcionalidade);
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
            {
                //Tarefa nº 42897
                //if (business.Entidade.ServicoID == (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica && business.SolicitacaoProfissionalSistema.FormaContratacaoValorID == EFormaContratacao.SÓCIO)
                //    return RedirectToAction("ResponsaveisTecnico", new { id = vm.SolicitacaoID });

                return RedirectToAction("AnexoProfissional", new { solicitacaoID = vm.SolicitacaoID, solicitacaoPessoaJuridicaItemID = business.SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridicaItemID });
            }

            EmiteMensagem(true);
            vm.RequerExcepcionalidade = business.SolicitacaoProfissionalSistema.RequerExcepcionalidade;
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa);
            vm.EmpresaEhForaMS = business.Entidade.Pessoa.EnderecosValidos.Any(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA && x.Municipio.UnidadeFederativaID != (int)EUF.MS);
            MontaListaIncluirResponsavelTecnico(vm);
            return View("~/Views/Atendimento/Solicitacao/PJ/IncluirResponsavelTecnico.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult AnexoProfissional(int solicitacaoID, int solicitacaoPessoaJuridicaItemID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.ObterSolicitacaoPessoaJuridicaItem(solicitacaoPessoaJuridicaItemID);
            if (business.SolicitacaoProfissionalSistema == null)
            {
                AdicionarMensagem("Profissional não informado!", ETipoMensagem.ERRO);
                EmiteMensagem();
                return RedirectToAction("ResponsaveisTecnico", new { id = solicitacaoID });
            }

            var vm = new AnexoSolicitacaoViewModel
            {
                SolicitacaoID = solicitacaoID,
                SolicitacaoPessoaJuridicaItemID = solicitacaoPessoaJuridicaItemID,
                Solicitacao = business.SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao,
                Solicitante = Mapper.Map<SolicitantePJViewModel>(business.SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.Pessoa),
                SolicitacaoPessoaJuridicaItem = business.SolicitacaoProfissionalSistema
            };
            SolicitanteID = business.SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.PessoaID;
            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/AnexoProfissional.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AnexoProfissional(AnexoSolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = new Solicitacao { SolicitacaoID = vm.SolicitacaoID };
            business.UsuarioLogado = UsuarioLogado;
            business.ValidarAnexosProfissional(vm.SolicitacaoPessoaJuridicaItemID);

            if (business.EhValido) return RedirectToAction("ResponsaveisTecnico", new { id = vm.SolicitacaoID });

            EmiteMensagem(business.ObterMensagens());
            vm.Solicitacao = business.SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao;
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(business.SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.Pessoa);
            vm.SolicitacaoPessoaJuridicaItem = business.SolicitacaoProfissionalSistema;
            SolicitanteID = business.SolicitacaoProfissionalSistema.SolicitacaoPessoaJuridica.Solicitacao.PessoaID;
            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/AnexoProfissional.cshtml", vm);
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExcluirResponsavelTecnico(int solicitacaoID, int solicitacaoProfissionalSistemaID)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ExcluirResponsavelTecnico(solicitacaoID, solicitacaoProfissionalSistemaID);
            EmiteMensagem(business.ObterMensagens());
            return RedirectToAction("ResponsaveisTecnico", new { id = solicitacaoID });
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult Select2QueryEmpresas(Select2Query param)
        {
            return Json(pessoaJuridicaBusiness.Select2QueryPessoaJuridica(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult Select2QueryProfissionalSistema(Select2Query param)
        {
            return Json(_profissionalSistemaApp.Select2QueryProfissionaisSistema(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult Select2QueryProfissionalSistemaEmpresaEspecial(Select2Query param)
        {
            return Json(profissionalSistemaBusiness.Select2QueryProfissionalSistemaEmpresaEspecial(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ViewResult PesquisaArtCargoFuncao(PesquisaArtViewModel viewModel)
        {
            viewModel.ContratanteID = SolicitanteID;
            viewModel = _artApp.ObterArtsCargoFuncaoInclusaoResponsavelTecnico(viewModel);

            foreach (var art in viewModel.Arts) viewModel.AdicionarMensagens(art.ObterMensagens());

            EmiteMensagem(viewModel.ObterMensagens());
            return View("~/Views/Atendimento/Solicitacao/PJ/_ResultadoPesquisaArt.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult TitulosProfissional(int profissionalID, int? tituloProfissionalID)
        {
            var retorno = Enumerable.Empty<Select2>();
            retorno = new ProfissionalTituloBusiness().ObterTitulosPorProfissional(profissionalID).AsEnumerable().Select(t => new Select2
            {
                text = t.DescricaoTitulo,
                id = t.TituloProfissionalID
            });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult TitulosProfissionalEmpresaEspecial(int profissionalID, int? tituloProfissionalID)
        {
            var retorno = Enumerable.Empty<Select2>();
            retorno = new ProfissionalTituloBusiness().ObterTitulosPorProfissionalEmpresaEspecial(profissionalID).AsEnumerable().Select(t => new Select2
            {
                text = t.DescricaoTitulo,
                id = t.TituloProfissionalID
            });
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult CalcularRemuneracao(int tituloProfissional, EFormaContratacao formaContratacao, int qtdHorasDiarias)
        {
            var remuneracao = profissionalSistemaBusiness.CalcularRemuneracao(tituloProfissional, formaContratacao, qtdHorasDiarias);
            return Json(new { Remuneracao = remuneracao, profissionalSistemaBusiness.EhValido, Mensagem = profissionalSistemaBusiness.ObterMensagensPorExtenso() }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult Upload(int id, string tipoAnexo)
        {
            if (Request.Files?.Count == 0)
                return Json(new { status = "Erro", error = "Nenhum arquivo informado!" }, JsonRequestBehavior.AllowGet);

            var idnovo = 0;
            var arquivo = Request.Files[0];
            if (!string.IsNullOrWhiteSpace(tipoAnexo) && arquivo != null && arquivo.ContentLength > 0)
            {
                var argumentos = tipoAnexo.Split('-');
                tipoAnexo = argumentos[1];

                using (var inputStream = arquivo.InputStream)
                {
                    var memoryStream = inputStream as MemoryStream;
                    if (memoryStream == null)
                    {
                        memoryStream = new MemoryStream();
                        inputStream.CopyTo(memoryStream);
                    }

                    var nomes = arquivo.FileName.Split('\\');
                    var item = new SolicitacaoItem
                    {
                        SolicitacaoID = id,
                        TipoAnexoValorID = (ETipoAnexoServico)Funcoes.InterpretarNomeEnum(typeof(ETipoAnexoServico), tipoAnexo, false),
                        SolicitacaoPessoaJuridicaItemID = argumentos.Length == 3 ? int.Parse(argumentos[2]) : (int?)null,
                        Anexo = new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() }
                    };

                    business.UsuarioLogado = UsuarioLogado;
                    business.AdicionarItem(item, WebConfig.NomeDoBancoArquivoAtivo);
                    idnovo = item.SolicitacaoItemID;
                }

                if (!business.EhValido)
                    return Json(new { status = "Erro", error = string.Join("<br/>", business.ObterMensagens().Select(x => x.Texto)) }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { id = idnovo, status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult RemoverAnexo(int id, string tipoAnexo)
        {
            if (!string.IsNullOrWhiteSpace(tipoAnexo))
            {
                var argumentos = tipoAnexo.Split('-');
                tipoAnexo = argumentos[1];

                var item = new SolicitacaoItem
                {
                    SolicitacaoItemID = id,
                    TipoAnexoValorID = (ETipoAnexoServico)Funcoes.InterpretarNomeEnum(typeof(ETipoAnexoServico), tipoAnexo, false),
                    SolicitacaoPessoaJuridicaItemID = argumentos.Length == 3 ? int.Parse(argumentos[2]) : (int?)null
                };
                business.UsuarioLogado = UsuarioLogado;
                business.CancelarItem(item);

                if (!business.EhValido)
                    return Json(new { status = "Erro", error = string.Join("<br/>", business.ObterMensagens().Select(x => x.Texto)) }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ImagemOuPdf(int id)
        {
            if (id == 0)
                return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            var anexo = business.ObterAnexo(id);
            if (anexo?.Arquivo == null)
                return File("~/Content/images/thumb_img-inexistente.png", "image/png");

            if (anexo.EhPdf)
            {
                var ms = new MemoryStream(anexo.Arquivo);
                return File(ms.ToArray(), "application/pdf");
            }

            var wi = new WebImage(anexo.Arquivo);
            return File(wi.GetBytes(), wi.ImageFormat);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ImagemOuPdfOriginal(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirImagemOuPdfOriginal", new { id = id })));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ImprimirImagemOuPdfOriginal(int id)
        {
            var anexo = business.ObterAnexo(id);

            if (!UsuarioEstaLogado || id == 0 || anexo?.Arquivo == null)
                return ObterImagemInexistente();

            if (anexo.EhPdf)
            {
                var ms = new MemoryStream(anexo.Arquivo);
                return File(ms.ToArray(), "application/pdf");
            }

            var wi = new WebImage(anexo.Arquivo);
            return File(wi.GetBytes(), wi.ImageFormat);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = new SolicitacaoServicoPJViewModel { Solicitacao = business.Obter(id) };
            vm.Solicitante = Mapper.Map<SolicitantePJViewModel>(vm.Solicitacao.Pessoa);
            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/Visualizar.cshtml", vm);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaSolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens());

            Consulta(ref vm);
            return View("~/Views/Atendimento/Solicitacao/PJ/_Filtrar.cshtml", vm);
        }

        [PermissaoAcesso("Visualizar", controller)]
        public PartialViewResult ImprimirEtiqueta(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("GerarPdfEtiqueta", new { id })));
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult GerarPdfEtiqueta(int id)
        {
            business.EntidadeRelatorio = new SolicitacaoRelatorio { ID = id };
            return new EmitirRelatorio(business.EmitirRelatorioEtiqueta());
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ValidarEmpresa(string cnpj)
        {
            ValidarEmpresaJuridica(cnpj);
            return Json(new { pessoaJuridicaBusiness.EhValido, Mensagens = pessoaJuridicaBusiness.ObterMensagens() }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult ObterServicosPessoaJuridica(string cnpj)
        {
            var retorno = Enumerable.Empty<Select2>();
            if (!string.IsNullOrWhiteSpace(cnpj))
            {
                servicoBusiness.UsuarioLogado = UsuarioLogado;
                retorno = servicoBusiness.ObterServicosPessoaJuridica(empresaSistemaBusiness.Obter(cnpj)?.PessoaID ?? 0).AsEnumerable().Select(s => new Select2
                {
                    id = (int)s,
                    text = s.Descricao()
                });
            }
            return Json(retorno, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ObterEnderecoProfissional(int id)
        {
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/_EnderecoProfissional.cshtml", _pessoaFisicaApp.ObterParaVisualizar(id)?.Enderecos);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ViewResult ObterSolicitacaoesExcepcionalidade(int profissionalID, int empresaID, int? selecionada)
        {
            var vm = new PesquisaSolicitacaoesExcepcionalidadeViewModel
            {
                ExcepcionalidadeSelecionadaID = selecionada,
                Excepcionalidades = solicitacaoBusiness.ObterSolicitacaoExcepcionalidade(profissionalID, empresaID)
            };
            return View("~/Views/Atendimento/Solicitacao/PJ/_SolicitacaoesExcepcionalidade.cshtml", vm);
        }

        [PermissaoAcesso("ReenviarAnexo", controller)]
        public ActionResult ReenviarAnexo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var solicitacaoBusiness = new SolicitacaoBusiness { UsuarioLogado = UsuarioLogado };
            solicitacaoBusiness.ObterSolicitacaoDocumentoNaoConfere(id);
            EmiteMensagem(solicitacaoBusiness.ObterMensagens());
            if (!solicitacaoBusiness.EhValido)
                return RedirectToAction("Index");

            var vm = new ReenviarAnexoViewModel
            {
                Solicitacao = solicitacaoBusiness.Entidade,
                Municipios = new MunicipioBusiness().ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO)
            };
            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/ReenviarAnexo.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("ReenviarAnexo", controller)]
        public ActionResult ReenviarAnexo(ReenviarAnexoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var solicitacaoBusiness = new SolicitacaoBusiness { UsuarioLogado = UsuarioLogado, Entidade = Mapper.Map<Solicitacao>(vm) };
            solicitacaoBusiness.ReenviarAnexo();
            EmiteMensagem(solicitacaoBusiness.ObterMensagens());

            if (solicitacaoBusiness.EhValido)
                return RedirectToAction("Index");

            vm.Municipios = new MunicipioBusiness().ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO);
            solicitacaoBusiness.Obter(vm.Solicitacao.SolicitacaoID);
            vm.Solicitacao = solicitacaoBusiness.Entidade;
            CarregarAnexos(vm.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PJ/ReenviarAnexo.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ResponsaveisTecnicoRegularizacao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.PermiteAlteracaoSolicitacao(id);
            EmiteMensagem(business.ObterMensagens());
            if (!business.EhValido)
                return RedirectToAction("Index");

            CarregarAnexos(business.Entidade);
            var vm = new ProfissionalSolicitacaoServicoPJViewModel
            {
                SolicitacaoID = business.Entidade.SolicitacaoID,
                ServicoID = business.Entidade.ServicoID,
                Solicitante = Mapper.Map<SolicitantePJViewModel>(business.Entidade.Pessoa),
                ActionRetorno = "Servico",
                ResponsaveisTecnicosSolicitacao = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos
            };

            SolicitanteID = business.Entidade.PessoaID;
            EmiteMensagem(business.ObterMensagens());
            return View("~/Views/Atendimento/Solicitacao/PJ/Regularizacao/ResponsaveisTecnicos.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalAdicionarResponsavelTecnicoExclusao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(id);
            var vm = new ProfissionalSolicitacaoServicoPJViewModel
            {
                SolicitacaoID = id,
                ResponsavelIDExcluir = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Where(x => x.ProfissionalParaExclusao).AsEnumerable().Select(rt => rt.ProfissionalSistemaID.ToString()).ToArray(),
                EmpresaSistema = business.Entidade.Pessoa as EmpresaSistema,
            };
            if (vm.EmpresaSistema.ProfissionaisQuadroTecnico.All(pqt => pqt.SituacaoValorID != ESituacao.ATIVO))
            {
                AdicionarMensagem($"Empresa {vm.EmpresaSistema.Nome} não possui Responsável Técnico cadastrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EmiteMensagem(true);
            }

            return PartialView("~/Views/Atendimento/Solicitacao/PJ/Regularizacao/_ModalResponsaveisTecnicosExclusao.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CarregarModalAdicionarResponsavelTecnico(ProfissionalSolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = business.Obter(vm.SolicitacaoID);

            if (vm.SolicitacaoPessoaJuridicaItemID != 0)
            {
                business.ObterSolicitacaoPessoaJuridicaItem(vm.SolicitacaoPessoaJuridicaItemID);
                vm = Mapper.Map<ProfissionalSolicitacaoServicoPJViewModel>(business.SolicitacaoProfissionalSistema);
                vm.SolicitacaoID = business.Entidade.SolicitacaoID;
            }

            vm.EmpresaSistema = business.Entidade.Pessoa as EmpresaSistema;
            if (vm.FormaContratacaoValorID.HasValue && (vm.EmpresaSistema.TipoEmpresaValorID == ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA || new[]
            {
                EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial,
                EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
            }.Contains((EServicoPessoaJuridica)business.Entidade.ServicoID)))
                vm.FormaContratacaoEmpresaEspecialValorID = (EFormaContratacaoEmpresaEspecial)vm.FormaContratacaoValorID;

            vm.TipoEmpresaValorID = vm.EmpresaSistema.TipoEmpresaValorID;
            vm.ServicoID = business.Entidade.ServicoID;
            vm.EmpresaEhForaMS = business.Entidade.Pessoa.EnderecosValidos.Any(x => x.TipoEnderecoValorID == ETipoEndereco.CORRESPONDÊNCIA && x.Municipio.UnidadeFederativaID != (int)EUF.MS);

            MontaListaIncluirResponsavelTecnico(vm);
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/Regularizacao/_ModalResponsavelTecnico.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarResponsavelTecnicoRegularizacao(ProfissionalSolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Solicitacao { SolicitacaoID = vm.SolicitacaoID };
            business.SolicitacaoProfissionalSistema = Mapper.Map<SolicitacaoPessoaJuridicaItem>(vm);
            business.SalvarResponsavelTecnico(_validaAnuidadeProfissionalApp, _faixaPontuacaoEmpresaEspecialApp, vm.VincularSolicitacaoExcepcionalidade);
            if (!business.EhValido)
                return Json(new { Mensagem = string.Join(string.Empty, business.ObterMensagens().Select(x => $"<li>{x.Texto}</li>")) }, JsonRequestBehavior.AllowGet);

            EmiteMensagem(business.ObterMensagens());
            vm.ResponsaveisTecnicosSolicitacao = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos;
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/Regularizacao/_ResponsaveisTecnicos.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarResponsavelTecnicoExclusaoRegularizacao(ProfissionalSolicitacaoServicoPJViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = new Solicitacao { SolicitacaoID = vm.SolicitacaoID };
            vm.ResponsavelIDExcluir = vm.ResponsavelIDExcluir ?? new string[0];
            business.SolicitacaoExclusaoResponsavelTecnico(vm.ResponsavelIDExcluir.Select(r => Convert.ToInt32(r)).ToArray());

            if (!business.EhValido)
                return Json(new { Mensagem = string.Join(string.Empty, business.ObterMensagens().Select(x => $"<li>{x.Texto}</li>")) }, JsonRequestBehavior.AllowGet);

            EmiteMensagem(business.ObterMensagens());
            vm.EmpresaSistema = business.Entidade.Pessoa as EmpresaSistema;
            vm.ResponsaveisTecnicosSolicitacao = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos;
            return PartialView("~/Views/Atendimento/Solicitacao/PJ/Regularizacao/_ResponsaveisTecnicosExclusao.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExcluirResponsavelTecnicoRegularizacao(int id, int solicitacaoPessoaJuridicaItemID, string view)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ExcluirResponsavelTecnico(id, solicitacaoPessoaJuridicaItemID);
            EmiteMensagem(business.ObterMensagens());
            var vm = new ProfissionalSolicitacaoServicoPJViewModel
            {
                SolicitacaoID = id,
                ResponsavelIDExcluir = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos.Where(x => x.ProfissionalParaExclusao).AsEnumerable().Select(rt => rt.ProfissionalSistemaID.ToString()).ToArray(),
                EmpresaSistema = business.Entidade.Pessoa as EmpresaSistema,
                ResponsaveisTecnicosSolicitacao = business.Entidade.SolicitacaoPessoaJuridica.ResponsaveisTecnicos
            };
            return PartialView($"~/Views/Atendimento/Solicitacao/PJ/Regularizacao/{view}.cshtml", vm);
        }

        /// <summary>
        /// Monta lista de serviços para pessoa jurídica e carrega a empresa se for informado o id
        /// </summary>
        /// <param name="vm"></param>
        private void MontaListaViewModel(SolicitacaoServicoPJViewModel vm)
        {
            var servicoID = vm.ServicoID;
            servicoBusiness.UsuarioLogado = UsuarioLogado;

            var ser = servicoBusiness.ObterServicosPessoaJuridica(SolicitanteID);
            if (!UsuarioLogado.EhFuncionarioDoCrea)
                ser = ser.Where(x => x != EServicoPessoaJuridica.Regularização).ToList();

            vm.ServicosPJ = ser.Select(s => new SelectListItem
            {
                Value = ((int)s).ToString(),
                Text = s.Descricao(),
                Selected = (int)s == servicoID
            });
        }
        private void MontaListaIncluirResponsavelTecnico(ProfissionalSolicitacaoServicoPJViewModel vm)
        {
            if (vm.ProfissionalSistemaID.HasValue)
            {
                vm.ProfissionalSistema = profissionalSistemaBusiness.Obter(vm.ProfissionalSistemaID.Value);
                if (vm.ProfissionalSistema != null)
                {
                    var profissional = new List<SelectListItem>
                    {
                        new SelectListItem
                        {
                            Value = vm.ProfissionalSistema.PessoaID.ToString(),
                            Text = $"{vm.ProfissionalSistema.CpfCnpj.FormatarIeCpfCnpj()} - {vm.ProfissionalSistema.Nome}",
                            Selected = true
                        }
                    };
                    vm.ProfissionaisSistema = profissional;
                    if (vm.TituloProfissionalID.HasValue)
                    {
                        var tp = new TituloProfissionalBusiness().Obter(vm.TituloProfissionalID.Value);
                        if (tp != null)
                        {
                            var titulo = new List<SelectListItem>
                            {
                                new SelectListItem
                                {
                                    Value = tp.TituloProfissionalID.ToString(),
                                    Text = tp.ObterDescricaoTitulo(vm.ProfissionalSistema.TipoSexoID),
                                    Selected = true
                                }
                            };
                            vm.TitulosProfissional = titulo;
                        }
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(vm.NumeroArt))
            {
                _artApp.ObterPorNumero(vm.NumeroArt);
                vm.Art = Mapper.Map<VisualizarArtViewModel>(_artApp.Entidade);

                if (vm.Art == null && vm.ProfissionalSistemaID.HasValue)
                {
                    var art = new ArtGaleraBusiness().ObterPorNumero(vm.NumeroArt, new ProfissionalSistemaBusiness().Obter(vm.ProfissionalSistemaID.Value).CpfCnpj);
                    if (art != null)
                        vm.Art = new VisualizarArtViewModel { Numero = art.NumeroArt, DataConclusao = art.DataCadastro, SituacaoValorID = ESituacaoART.ATIVA };
                }
            }
        }
        /// <summary>
        /// Válida se a Empresa possui todas as informações básicas cadastradas
        /// </summary>
        /// <param name="cnpj"></param>
        private void ValidarEmpresaJuridica(string cnpj)
        {
            pessoaJuridicaBusiness.UsuarioLogado = UsuarioLogado;
            pessoaJuridicaBusiness.Entidade = pessoaJuridicaBusiness.ObterPorCNPJ(cnpj);
            pessoaJuridicaBusiness.validarPasso1 = true;
            pessoaJuridicaBusiness.validarPasso2 = true;
            pessoaJuridicaBusiness.ValidarPessoaJuridica();
        }
        private void Consulta(ref ConsultaSolicitacaoViewModel vm)
        {
            consultaSolicitacaoPessoaJuridicaBusiness.UsuarioLogado = UsuarioLogado;
            consultaSolicitacaoPessoaJuridicaBusiness.ConsultaSolicitacao = Mapper.Map<ConsultaSolicitacao>(vm);
            consultaSolicitacaoPessoaJuridicaBusiness.PaginaAtual = vm.PaginaAtual;
            consultaSolicitacaoPessoaJuridicaBusiness.ConsultarPaginacao();
            vm.QtdItens = consultaSolicitacaoPessoaJuridicaBusiness.QtdtItens;
            vm.QtdPaginas = consultaSolicitacaoPessoaJuridicaBusiness.QtdPaginas;
            vm.Solicitacoes = consultaSolicitacaoPessoaJuridicaBusiness.Solicitacoes;
            vm.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            vm.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Solicitacao"));
            vm.UsuarioLogado = UsuarioLogado;
        }
        private string ObterUrlRetorno(EServicoPessoaJuridica servicoID, EmpresaSistema empresaSistema)
        {
            var url = "Anexo";
            switch (servicoID)
            {
                case EServicoPessoaJuridica.Exclusão_de_Responsável_Técnico:
                    url = "ExclusaoResponsavelTecnico";
                    break;
                case EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica:
                case EServicoPessoaJuridica.Inclusão_de_Responsável_Técnico:
                case EServicoPessoaJuridica.Visto_para_Execução_de_Obras_ou_Serviços:
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_Consórcio:
                    url = "ResponsaveisTecnico";
                    break;
                case EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial:
                case EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial:
                    url = "RegistroEmpresaEspecial";
                    break;
                case EServicoPessoaJuridica.Regularização:
                    url = !empresaSistema.Solicitacoes.Any(s => new[] { ESituacaoSolicitacao.CANCELADO, ESituacaoSolicitacao.PENDENTE }.Contains(s.SituacaoValorID) && new[] { EServicoPessoaJuridica.Registro_de_Entidade_de_Classe, EServicoPessoaJuridica.Registro_de_Instituição_de_Ensino }.Contains((EServicoPessoaJuridica)s.ServicoID)) ? "ResponsaveisTecnicoRegularizacao" : "Anexo";
                    break;

                case EServicoPessoaJuridica.Certidão_de_Acervo_Operacional___CAO:
                    url = "AcervoOperacional";
                    break;

            }

            return url;
        }
    }
}