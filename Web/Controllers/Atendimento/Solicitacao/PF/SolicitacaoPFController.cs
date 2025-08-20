namespace MVC.Controllers.Atendimento.Solicitacao.PF
{
    using Application.ViewModel.Cadastro.Pessoa.Fisica;
    using Application.ViewModel.Relatorios;
    using Application.Interfaces.Modules.Administracao.Notificacao;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Cadastro;
    using Application.ViewModel.Atendimento.Solicitacao;
    using Application.ViewModel.Atendimento.Solicitacao.PF;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Atendimento;
    using Business.Logic.Atendimento.PessoaFisica;
    using Business.Logic.Cadastro;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Poco.Atendimento;
    using Domain.Logic.Entities.Relatorios.Atendimento;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web.Helpers;
    using System.Web.Mvc;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Application.ViewModel.Cadastro.Pessoa;
    using Sessao;
    using Business.Logic.Autenticacao;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Logic.Cadastro;

    public partial class SolicitacaoPFController : SolicitacaoBaseController
    {
        private const string controller = "SolicitacaoPF";
        private readonly IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApp;
        private readonly IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApp;
        private readonly ConsultaSolicitacaoPessoaFisicaBusiness consultaSolicitacaoPessoaFisicaBusiness;
        private readonly SolicitacaoServicoPessoaFisicaBusiness business;
        private readonly IConsultaArtSolicitacaoApplication consultaArtSolicitacaoApp;
        private readonly IPessoaFisicaApplication pessoaFisicaApp;
        private readonly IOrgaoEmissorApplication orgaoEmissorApp;
        private readonly IMunicipioApplication municipioApp;
        private readonly IUsuarioApplication usuarioApp;
        private readonly IMensagemPadraoApplication mensagemPadraoApp;


        public SolicitacaoPFController(IValidaAnuidadeProfissionalApplication validaAnuidadeProfissionalApplication, IGeraAnuidadeProfissionalApplication geraAnuidadeProfissionalApplication,
            IEnviarEmail enviarEmail, IMensagemPadraoApplication mensagemPadraoApp, INotificacaoApplication notificacaoApp, IConsultaArtSolicitacaoApplication consultaArtSolicitacaoApp, IPessoaFisicaApplication pessoaFisicaApp, IOrgaoEmissorApplication orgaoEmissorApp, IMunicipioApplication municipioApp,
            IUsuarioApplication usuarioApp)
            : base(enviarEmail, mensagemPadraoApp, notificacaoApp)
        {
            validaAnuidadeProfissionalApp = validaAnuidadeProfissionalApplication;
            geraAnuidadeProfissionalApp = geraAnuidadeProfissionalApplication;
            this.consultaArtSolicitacaoApp = consultaArtSolicitacaoApp;
            this.pessoaFisicaApp = pessoaFisicaApp;
            this.orgaoEmissorApp = orgaoEmissorApp;
            this.municipioApp = municipioApp;
            this.usuarioApp   = usuarioApp;
            consultaSolicitacaoPessoaFisicaBusiness = new ConsultaSolicitacaoPessoaFisicaBusiness();
            business = new SolicitacaoServicoPessoaFisicaBusiness();
            this.mensagemPadraoApp = mensagemPadraoApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaSolicitacaoViewModel
            {
                NomePessoaFisica = UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO ? UsuarioLogado.Nome : null,
                Cpf = UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO ? UsuarioLogado.CPF : null,
                EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea,
                Servicos = servicoBusiness.ObterTodosUtilizadosPFPorUsuarioLogado(UsuarioLogado),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };
            return View("~/Views/Atendimento/Solicitacao/PF/Index.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult PesquisarSolicitacao(ConsultaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            Consulta(ref viewModel);
            return PartialView("~/Views/Atendimento/Solicitacao/PF/_ResultadoPesquisaMnt.cshtml", viewModel);
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult GearaBoletoFinanceiro(int id, ConsultaSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.GerarBoletoFinanceiro(id, geraAnuidadeProfissionalApp);
            EmiteMensagem(business.ObterMensagens(), true);
            Consulta(ref viewModel);
            return PartialView("~/Views/Atendimento/Solicitacao/PF/_ResultadoPesquisaMnt.cshtml", viewModel);
        }



        [PermissaoAcesso("Inserir", controller)]
        public ActionResult EditarCadastro()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = Mapper.Map<PessoaFisicaRegistroViewModel>(pessoaFisicaApp.ObterPorID(UsuarioLogado.EhFuncionarioDoCrea ? SolicitanteID : UsuarioLogado.PessoaID));

            TelefoneSessao.Sessao.Telefones = viewModel.TelefoneViewModel.Telefones;
            viewModel.OrgaoEmissores = orgaoEmissorApp.ObterTodos();

            return View("~/Views/Atendimento/Solicitacao/PF/EditarCadastro.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult EditarCadastro(PessoaFisicaRegistroViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel.TelefoneViewModel.Telefones = TelefoneSessao.Sessao.Telefones;

            var retorno = pessoaFisicaApp.Editar(Mapper.Map<PessoaFisicaViewModel>(viewModel), UsuarioLogado);
            EmiteMensagem(retorno.ObterMensagens(), false);
            if (retorno.EhValido)
            {
                TelefoneSessao.Sessao.Dispose();
                return RedirectToAction("Inserir");
            }

            viewModel.OrgaoEmissores = orgaoEmissorApp.ObterTodos();
            if (viewModel.UFNaturalidadeID.HasValue)
                viewModel.Municipios = municipioApp.ObterPorUFSelectListItens((EUF) viewModel.UFNaturalidadeID);
            TelefoneSessao.Sessao.Telefones = TelefoneSessao.Sessao.Telefones;
            return View("~/Views/Atendimento/Solicitacao/PF/EditarCadastro.cshtml", viewModel);
        }


        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Inserir()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (UsuarioLogado.GrupoAcessoID != (int)EGrupoAcesso.EXTERNO) return View("~/Views/Atendimento/Solicitacao/PF/Solicitante.cshtml");

            if (pessoaFisicaApp.VerificaSeDeveAtualizarCadastroParaSolicitarRegistro(UsuarioLogado.PessoaID))
                return RedirectToAction("EditarCadastro");

            if (business.ObterSolicitante(new PessoaFisicaBusiness().Obter(UsuarioLogado.PessoaID).CpfCnpj) == null)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            SolicitanteID = UsuarioLogado.PessoaID;
            return RedirectToAction("Servico");
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult PesquisarSolicitante(SolicitanteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            viewModel = Mapper.Map<SolicitanteViewModel>(business.ObterSolicitante(viewModel.CpfCnpj));
            EmiteMensagem(business.ObterMensagens());

            return PartialView("~/Views/Atendimento/Solicitacao/PF/_ResultadoSolicitante.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Solicitante(SolicitanteViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            SolicitanteID = viewModel.PessoaID;

            return RedirectToAction(pessoaFisicaApp.VerificaSeDeveAtualizarCadastroParaSolicitarRegistro(viewModel.PessoaID) ? "EditarCadastro" : "Servico");
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Servico()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            SolicitacaoPFViewModel viewModel;
            if (UsuarioLogado.GrupoAcessoID == (int)EGrupoAcesso.EXTERNO)
                viewModel = Mapper.Map<SolicitacaoPFViewModel>(UsuarioLogado);
            else
            {
                viewModel = Mapper.Map<SolicitacaoPFViewModel>(business.ObterSolicitante(SolicitanteID));
                SolicitanteID = viewModel.PessoaID;
            }

            viewModel.Servicos = business.ObterServicosPessoaFisica(viewModel.PessoaID, UsuarioLogado);
            return View("~/Views/Atendimento/Solicitacao/PF/Servico.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Servico(SolicitacaoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = Mapper.Map<Solicitacao>(viewModel);
            business.UsuarioLogado = UsuarioLogado;
            var pf = business.ObterSolicitante(SolicitanteID);

            CarregarNumeroRNPNaBusiness((EServicoPF)(viewModel.ServicoID ?? 0), viewModel.CpfCnpj);
            if (business.EhValido)
            {
                business.Inserir();
                AdicionarMensagens(business.ObterMensagens());
            }

            EmiteMensagem();
            if (!business.EhValido)
            {
                viewModel.Servicos = business.ObterServicosPessoaFisica(viewModel.PessoaID, UsuarioLogado);
                SolicitanteID = viewModel.PessoaID;
                if (!UsuarioLogado.EhFuncionarioDoCrea) viewModel.Servicos = viewModel.Servicos.Where(x => x.ServicoID != (int)EServicoPF.Regularização);

                viewModel.Nome = pf?.Nome;
                viewModel.Email = pf?.Email;
                return View("~/Views/Atendimento/Solicitacao/PF/Servico.cshtml", viewModel);
            }

            var url = ObterUrlRetorno((EServicoPF)business.Entidade.ServicoID);
            return RedirectToAction(url, new { id = business.Entidade.SolicitacaoID });
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult RegistroArtPosteriori(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.ValidarSePodeRegistrarArtAposteriori(id);
            if (!business.EhValido) return RedirectToAction("Index");

            var viewModel = new SolicitacaoPFRegistroAPosterioriViewModel();
            CarregaTelaArtPosteriori(ref viewModel);
            viewModel.ServicoID = business.Entidade.ServicoID;
            viewModel.SolicitacaoID = business.Entidade.SolicitacaoID;
            viewModel.ComBaixaArt = business.Entidade.ComBaixaArt ?? false;
            viewModel.ComRegistroAtestado = business.Entidade.ComRegistroAtestado != null && (bool)business.Entidade.ComRegistroAtestado;
            viewModel.ArtID = business.Entidade.Arts.FirstOrDefault()?.ArtID;
            return View("~/Views/Atendimento/Solicitacao/PF/RegistroArtPosteriori.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RegistroArtPosteriori(SolicitacaoPFRegistroAPosterioriViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.RegistrarArtAposteriori(Mapper.Map<Solicitacao>(viewModel));
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Anexo", new { id = viewModel.SolicitacaoID });

            CarregaTelaArtPosteriori(ref viewModel);
            return View("~/Views/Atendimento/Solicitacao/PF/RegistroArtPosteriori.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult Selecao(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var vm = Mapper.Map<SelecaoTituloViewModel>((PessoaFisica)business.Entidade.Pessoa);
            vm.SolicitacaoID = business.Entidade.SolicitacaoID;
            vm.ServicoID = (EServicoPF)business.Entidade.ServicoID;
            vm.Profissional = business.ObterProfissional(business.Entidade.PessoaID);
            if (business.Entidade.ServicoID == (int)EServicoPF.Revisão_de_Atribuição)
                vm.TitulosRevisaoAtribuicaoProfissional = business.Entidade.RegistrosAtivos.Select(x => new SelecaoTituloViewModel
                {
                    TituloProfissionalID = x.TituloProfissionalID,
                    ComPermissaoGeorreferenciamento = x.ComPermissaoGeorreferenciamento
                }).ToList();
            else
                vm.TitulosProfissional = business.Entidade.RegistrosAtivos.Select(x => x.TituloProfissionalID).ToList();

            return View("~/Views/Atendimento/Solicitacao/PF/Selecao.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Selecao(SelecaoTituloViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = Mapper.Map<Solicitacao>(vm);
            if (vm.ServicoID == EServicoPF.Revisão_de_Atribuição)
                business.Entidade.Registros = vm.TitulosRevisaoAtribuicaoProfissional.Select(x => new SolicitacaoItemRegistro { TituloProfissionalID = x.TituloProfissionalID, ComPermissaoGeorreferenciamento = x.ComPermissaoGeorreferenciamento }).ToList();

            business.UsuarioLogado = UsuarioLogado;
            business.SalvarSelecao(validaAnuidadeProfissionalApp);
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Anexo", new { id = business.Entidade.SolicitacaoID });

            vm.SolicitacaoID = vm.SolicitacaoID;
            vm.ServicoID = (EServicoPF)business.Entidade.ServicoID;
            vm.Profissional = business.ObterProfissional(vm.PessoaID);
            vm.Nome = vm.Profissional.Nome;
            vm.Email = vm.Profissional.Email;
            vm.CpfCnpj = vm.Profissional.CpfCnpj;
            return View("~/Views/Atendimento/Solicitacao/PF/Selecao.cshtml", vm);
        }

        [HttpGet, PermissaoAcesso("Inserir", controller)]
        public ActionResult Registro(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<RegistroSolicitacaoViewModel>((PessoaFisica)business.Entidade.Pessoa);
            viewModel.Solicitacao = business.Entidade;
            viewModel.Titulos = new TituloProfissionalBusiness().ObterTodosAtivos();
            return View("~/Views/Atendimento/Solicitacao/PF/Registro.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult InserirTitulo(RegistroSolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var item = Mapper.Map<SolicitacaoItemRegistro>(vm);
            business.UsuarioLogado = UsuarioLogado;
            business.AdicionarRegistro(item);

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PF/_ResultadoTitulo.cshtml", business.Entidade);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CancelarTitulo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.CancelarItemRegistro(id);
            EmiteMensagem(business.ObterMensagens());
            if (business.Entidade == null) return RedirectToAction("Index");

            return PartialView("~/Views/Atendimento/Solicitacao/PF/_ResultadoTitulo.cshtml", business.Entidade);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult FinalizarRegistro(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = new Solicitacao { SolicitacaoID = id };
            business.UsuarioLogado = UsuarioLogado;
            business.ValidaRegistro();

            if (business.EhValido) return RedirectToAction("Anexo", new { id });

            EmiteMensagem(business.ObterMensagens());
            var vm = Mapper.Map<RegistroSolicitacaoViewModel>((PessoaFisica)business.Entidade.Pessoa);
            vm.Solicitacao = business.Entidade;
            vm.Titulos = new TituloProfissionalBusiness().ObterTodosAtivos();

            return View("~/Views/Atendimento/Solicitacao/PF/Registro.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Anexo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            if (business.Entidade.ServicoID == (int)EServicoPF.Exclusão_de_Responsabilidade_Técnica) return RedirectToAction("AnexoExclusaoResponsabilidadeTecnica", new { id });

            if (business.Entidade.Servico.AnexosAtivos.All(sa => sa.AnexoItem)) return RedirectToAction("Finalizar", new { id });

            var viewModel = Mapper.Map<AnexoSolicitacaoViewModel>((PessoaFisica)business.Entidade.Pessoa);
            viewModel.Solicitacao = business.Entidade;
            CarregarSumarioAnexos(viewModel.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PF/Anexo.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Anexo(AnexoSolicitacaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Entidade = viewModel.Solicitacao;
            business.UsuarioLogado = UsuarioLogado;
            business.ValidarAnexos();
            if (business.EhValido) return RedirectToAction("Finalizar", new { id = business.Entidade.SolicitacaoID });

            EmiteMensagem(business.ObterMensagens());
            viewModel = Mapper.Map<AnexoSolicitacaoViewModel>((PessoaFisica)business.Entidade.Pessoa);
            viewModel.Solicitacao = business.Entidade;
            CarregarSumarioAnexos(viewModel.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PF/Anexo.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult Finalizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Atendimento/Solicitacao/PF/Finalizar/Finalizar.cshtml", PrepararViewModelParaFinalizacao(id, null));
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult Finalizar(FinalizarSolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");
            CarregarNumeroRNPNaBusiness(vm.ServicoPessoaFisicaValorID ?? 0, vm.CpfCnpj);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return View("~/Views/Atendimento/Solicitacao/PF/Finalizar/Finalizar.cshtml", PrepararViewModelParaFinalizacao(vm.Solicitacao.SolicitacaoID, vm));
            }
            business.Entidade = Mapper.Map<Solicitacao>(vm);
            business.UsuarioLogado = UsuarioLogado;
            business.Finalizar(geraAnuidadeProfissionalApp, usuarioApp, vm.Senha);
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Visualizar", new { id = business.Entidade.SolicitacaoID });

            return View("~/Views/Atendimento/Solicitacao/PF/Finalizar/Finalizar.cshtml", PrepararViewModelParaFinalizacao(vm.Solicitacao.SolicitacaoID, vm));
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.Obter(id);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<FinalizarSolicitacaoViewModel>(business.Entidade.Pessoa);
            viewModel.Solicitacao = business.Entidade;
            CarregarAnexos(viewModel.Solicitacao);
            viewModel.UsuarioLogado = UsuarioLogado;

            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina("Processo");

            return View("~/Views/Atendimento/Solicitacao/PF/Visualizar.cshtml", viewModel);
        }

        [PermissaoAcesso("Cancelar", controller)]
        public ActionResult Cancelar(int id, ConsultaSolicitacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Cancelar(id);
            EmiteMensagem(business.ObterMensagens());
            Consulta(ref vm);
            return PartialView("~/Views/Atendimento/Solicitacao/PF/_ResultadoPesquisaMnt.cshtml", vm);
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult Upload(int id, string tipoAnexo)
        {
            var idNovo = 0;
            if (Request.Files?.Count == 0)
                return Json(new { status = "Erro", error = "Nenhum arquivo informado!" }, JsonRequestBehavior.AllowGet);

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
                        SolicitacaoItemRegistroID = argumentos.Length == 3 ? int.Parse(argumentos[2]) : (int?)null,
                        Anexo = new Anexo { NomeArquivo = nomes.Last(), Arquivo = memoryStream.ToArray() }
                    };

                    business.UsuarioLogado = UsuarioLogado;
                    business.AdicionarItem(item, WebConfig.NomeDoBancoArquivoAtivo);
                    idNovo = item.SolicitacaoItemID;
                }

                if (!business.EhValido)
                    return Json(new { status = "Erro", error = string.Join("<br/>", business.ObterMensagens().Select(x => x.Texto)) }, JsonRequestBehavior.AllowGet);
            }

            return Json(new { id = idNovo, status = "OK" }, JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public virtual JsonResult RemoverAnexo(int id, string tipoAnexo)
        {
            if (!string.IsNullOrWhiteSpace(tipoAnexo))
            {
                var argumentos = tipoAnexo.Split('-');
                tipoAnexo = argumentos[1];

                var item = new SolicitacaoItem
                {
                    SolicitacaoItemID = id,
                    TipoAnexoValorID = (ETipoAnexoServico)Funcoes.InterpretarNomeEnum(typeof(ETipoAnexoServico), tipoAnexo, false),
                    SolicitacaoItemRegistroID = argumentos.Length == 3 ? int.Parse(argumentos[2]) : (int?)null
                };
                business.UsuarioLogado = UsuarioLogado;
                business.CancelarItem(item);

                if (!business.EhValido) return Json(new { status = "Erro", error = string.Join("<br/>", business.ObterMensagens().Select(x => x.Texto)) }, JsonRequestBehavior.AllowGet);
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

            var ms = new MemoryStream(anexo.Arquivo);
            if (anexo.EhPdf)
                return File(ms.ToArray(), "application/pdf");

            var wi = new WebImage(anexo.Arquivo);
            return File(wi.GetBytes(), wi.ImageFormat);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ImagemOuPdfOriginal(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("ImprimirImagemOuPdfOriginal", new { id })));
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

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult ObterMunicipios()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var municipios = business.ObterMunicipios();

            return Json(new SelectList(municipios, "MunicipioID", "Nome"), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("ReceberDocumento", controller)]
        public ActionResult ReceberDocumento(int id)
        {
            return !UsuarioEstaLogado ? RedirectToAction("UsuarioNaoEstaLogado") : RedirectToAction("ReceberDocumento", "Solicitacao", new { id });
        }

        public PartialViewResult ImprimirRP(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("GerarPdfRP", new { id })));
        }

        public ActionResult GerarPdfRP(int id)
        {
            business.EntidadeRelatorio = new SolicitacaoRelatorio { ID = id };

            return new EmitirRelatorio(business.EmitirRelatorio());
        }

        [PermissaoAcesso("Editar", controller)]
        public ActionResult Editar(int id, int servicoid)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var url = ObterUrlRetorno((EServicoPF)servicoid);
            return RedirectToAction(url, new { id });
        }

        [PermissaoAcesso("Inserir", controller)]
        public PartialViewResult ImprimirEtiqueta(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("GerarPdfEtiqueta", new { id })));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult GerarPdfEtiqueta(int id)
        {
            business.EntidadeRelatorio = new SolicitacaoRelatorio { ID = id };
            return new EmitirRelatorio(business.EmitirRelatorioEtiqueta());
        }

        [PermissaoAcesso("Inserir", controller)]
        public PartialViewResult ImprimirSIRP(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("GerarPdfSIRP", new { id })));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult GerarPdfSIRP(int id)
        {
            business.EntidadeRelatorio = new SolicitacaoRelatorio { ID = id };

            return new EmitirRelatorio(business.EmitirRelatorioSolicitacaoInterrupcao());
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult BaixaArt(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<SolicitacaoPFViewModel>(business.Entidade) ?? new SolicitacaoPFViewModel();
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return View("~/Views/Atendimento/Solicitacao/PF/BaixaArt.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult BaixaArt(SolicitacaoPFViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(vm.Solicitacao.SolicitacaoID);
            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            vm.ComRegistroAtestado = business.Entidade.ServicoID == (int)EServicoPF.Baixa_de_ART_com_Registro_de_Atestado;
            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Solicitacao>(vm);
            business.BaixarART();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Anexo", new { id = vm.Solicitacao.SolicitacaoID });

            vm.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            vm.Itens = business.Entidade.Arts.ToList();
            vm.Solicitacao = business.Entidade;
            vm.Nome = business.Entidade.Pessoa.Nome;
            vm.Email = business.Entidade.Pessoa.Email;
            vm.CpfCnpj = business.Entidade.Pessoa.CpfCnpj;
            vm.ServicoID = business.Entidade.ServicoID;
            return View("~/Views/Atendimento/Solicitacao/PF/BaixaArt.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult AdicionarArt(FormCollection form)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.AdicionarART(form["id"], form["NumeroArtPesquisa"], (EServicoPF)Convert.ToInt32(form["ServicoID"]));

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PF/_Arts.cshtml", Mapper.Map<SolicitacaoPFViewModel>(business.Entidade) ?? new SolicitacaoPFViewModel());
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult ExcluirArt(int id, string numero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ExcluirART(id, numero);
            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PF/_Arts.cshtml", Mapper.Map<SolicitacaoPFViewModel>(business.Entidade) ?? new SolicitacaoPFViewModel());
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RegistroAtestadoArt(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<SolicitacaoPFViewModel>(business.Entidade) ?? new SolicitacaoPFViewModel();
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return View("~/Views/Atendimento/Solicitacao/PF/RegistroAtestadoArt.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RegistroAtestadoArt(SolicitacaoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(viewModel.Solicitacao.SolicitacaoID);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Solicitacao>(viewModel);
            business.RegistroAtestadoART();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Anexo", new { id = viewModel.Solicitacao.SolicitacaoID });

            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            viewModel.Itens = business.Entidade.Arts.ToList();
            viewModel.Solicitacao = business.Entidade;
            viewModel.Nome = business.Entidade.Pessoa.Nome;
            viewModel.Email = business.Entidade.Pessoa.Email;
            viewModel.CpfCnpj = business.Entidade.Pessoa.CpfCnpj;
            viewModel.ServicoID = business.Entidade.ServicoID;
            return View("~/Views/Atendimento/Solicitacao/PF/RegistroAtestadoArt.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult CancelamentoArt(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<SolicitacaoPFViewModel>(business.Entidade) ?? new SolicitacaoPFViewModel();
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return View("~/Views/Atendimento/Solicitacao/PF/CancelamentoArt.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult CancelamentoArt(SolicitacaoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(viewModel.Solicitacao.SolicitacaoID);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Solicitacao>(viewModel);
            business.CancelamentoART();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Anexo", new { id = viewModel.Solicitacao.SolicitacaoID });

            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            viewModel.Solicitacao = business.Entidade;
            viewModel.ServicoID = viewModel.Solicitacao.ServicoID;
            return View("~/Views/Atendimento/Solicitacao/PF/CancelamentoArt.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public ViewResult RetornaViewInstituicao(bool ehTextBox)
        {
            return View("~/Views/Atendimento/Solicitacao/PF/_RetornaViewInstituicao.cshtml", new RegistroSolicitacaoViewModel { EhTextBox = ehTextBox });
        }

        [PermissaoAcesso("Inserir", controller)]
        public ViewResult RetornaViewCurso(bool ehTextBox)
        {
            return View("~/Views/Atendimento/Solicitacao/PF/_RetornaViewCurso.cshtml", new RegistroSolicitacaoViewModel { EhTextBox = ehTextBox });
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult RequerimentoExcepcionalidade(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(id);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            var viewModel = Mapper.Map<SolicitacaoPFViewModel>(business.Entidade) ?? new SolicitacaoPFViewModel();
            if (business.Entidade?.PessoaJuridicaExcepcionalidadeID != null)
            {
                viewModel.PessoasJuridicas = new List<SelectListItem>
                {
                    new SelectListItem
                    {
                        Text = business.Entidade.PessoaJuridicaExcepcionalidade.CpfCnpj.FormatarCNPJ() + " - " + business.Entidade.PessoaJuridicaExcepcionalidade.Nome,
                        Value = business.Entidade.PessoaJuridicaExcepcionalidadeID.ToString()
                    }
                };
            }

            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            return View("~/Views/Atendimento/Solicitacao/PF/RequerimentoExcepcionalidade.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Inserir", controller)]
        public ActionResult RequerimentoExcepcionalidade(SolicitacaoPFViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.ObterSolicitacaoPendente(viewModel.Solicitacao.SolicitacaoID);

            if (!business.EhValido)
            {
                EmiteMensagem(business.ObterMensagens());
                return RedirectToAction("Index");
            }

            business.UsuarioLogado = UsuarioLogado;
            business.Entidade = Mapper.Map<Solicitacao>(viewModel);
            business.RequerimentoExcepcionalidade();
            EmiteMensagem(business.ObterMensagens());
            if (business.EhValido) return RedirectToAction("Anexo", new { id = viewModel.Solicitacao.SolicitacaoID });

            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            viewModel.Solicitacao = business.Entidade;
            viewModel.ServicoID = viewModel.Solicitacao.ServicoID;
            return View("~/Views/Atendimento/Solicitacao/PF/RequerimentoExcepcionalidade.cshtml", viewModel);
        }

        [PermissaoAcesso("Inserir", controller)]
        public JsonResult Select2QueryPessoaJuridica(Select2Query param)
        {
            return Json(pessoaJuridicaBusiness.Select2QueryPessoaJuridica(param), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Inserir", controller)]
        public PartialViewResult ImprimirRequerimentoExcepcionalidade(int id)
        {
            return PartialView("_Imprimir", new ImpressaoViewModel(Configuracao.EnderecoDaAplicacao, Url.Action("GearPDFRequerimentoExcepcionalidade", new { id })));
        }

        [PermissaoAcesso("Inserir", controller)]
        public ActionResult GearPDFRequerimentoExcepcionalidade(int id)
        {
            business.EntidadeRelatorio = new SolicitacaoRelatorio { ID = id };

            return new EmitirRelatorio(business.EmitirRelatorioRequerimentoExcepcionalidade());
        }

        [PermissaoAcesso("ReenviarAnexo", controller)]
        public ActionResult ReenviarAnexo(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var solicitacaoBusiness = new SolicitacaoBusiness { UsuarioLogado = UsuarioLogado };
            solicitacaoBusiness.ObterSolicitacaoDocumentoNaoConfere(id);
            EmiteMensagem(solicitacaoBusiness.ObterMensagens());
            if (!solicitacaoBusiness.EhValido) return RedirectToAction("Index");

            var viewModel = new ReenviarAnexoViewModel
            {
                Solicitacao = solicitacaoBusiness.Entidade,
                Municipios = new MunicipioBusiness().ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO)
            };
            CarregarSumarioAnexos(viewModel.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PF/ReenviarAnexo.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("ReenviarAnexo", controller)]
        public ActionResult ReenviarAnexo(ReenviarAnexoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var solicitacaoBusiness = new SolicitacaoBusiness { UsuarioLogado = UsuarioLogado, Entidade = Mapper.Map<Solicitacao>(viewModel) };
            solicitacaoBusiness.ReenviarAnexo();
            EmiteMensagem(solicitacaoBusiness.ObterMensagens());

            if (solicitacaoBusiness.EhValido) return RedirectToAction("Index");

            viewModel.Municipios = new MunicipioBusiness().ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO);
            solicitacaoBusiness.Obter(viewModel.Solicitacao.SolicitacaoID);
            viewModel.Solicitacao = solicitacaoBusiness.Entidade;
            CarregarSumarioAnexos(viewModel.Solicitacao);
            return View("~/Views/Atendimento/Solicitacao/PF/ReenviarAnexo.cshtml", viewModel);
        }

        private void CarregaTelaArtPosteriori(ref SolicitacaoPFRegistroAPosterioriViewModel viewModel)
        {
            viewModel.Arts = ((ProfissionalSistema)business.Entidade.Pessoa).ObterArtAposterioriParaEfetuarSolicitacao();
            viewModel.EhFuncionarioCrea = UsuarioLogado.EhFuncionarioDoCrea;
            viewModel.CpfCnpj = business.Entidade.Pessoa.CpfCnpj;
            viewModel.Nome = business.Entidade.Pessoa.Nome;
            viewModel.Email = business.Entidade.Pessoa.Email;
        }
        private int SolicitanteID
        {
            get
            {
                var anx = TempData["SolicitanteID"];
                return (int)(anx != null ? TempData["SolicitanteID"] : 0);
            }
            set { TempData["SolicitanteID"] = value; }
        }
        //private ConsultaRnp ObterRnp(string cpf)
        //{
        //    var retorno = new ConsultaRnp();
        //    var consultaRnp = new ConsultaRnpClient();
        //    try
        //    {
        //        retorno = consultaRnp.ConsultaRNP(Configuracao.ChaveDeAcessoConfea, cpf);
        //    }
        //    catch (Exception ex)
        //    {
        //        retorno.Mensagem = "Consulta RNP indisponível no momento.";
        //        retorno.EhValido = false;
        //        new NLogLogger().Error(ex);
        //    }

        //    return retorno;
        //}
        private void Consulta(ref ConsultaSolicitacaoViewModel viewModel)
        {
            consultaSolicitacaoPessoaFisicaBusiness.UsuarioLogado = UsuarioLogado;
            consultaSolicitacaoPessoaFisicaBusiness.ConsultaSolicitacao = Mapper.Map<ConsultaSolicitacao>(viewModel);
            consultaSolicitacaoPessoaFisicaBusiness.PaginaAtual = viewModel.PaginaAtual;
            consultaSolicitacaoPessoaFisicaBusiness.ConsultarPaginacao();
            viewModel.QtdItens = consultaSolicitacaoPessoaFisicaBusiness.QtdtItens;
            viewModel.QtdPaginas = consultaSolicitacaoPessoaFisicaBusiness.QtdPaginas;
            viewModel.Solicitacoes = consultaSolicitacaoPessoaFisicaBusiness.Solicitacoes;
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("Solicitacao"));
        }
        private string ObterUrlRetorno(EServicoPF servicoID)
        {
            var url = "Anexo";
            switch (servicoID)
            {
                case EServicoPF.Registro:
                case EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                case EServicoPF.Inclusão_de_Novo_Título:
                case EServicoPF.Regularização_de_Título__________Cadastrado_em_outro_Crea:
                case EServicoPF.Recadastramento:
                case EServicoPF.Anotação_de_Curso:
                case EServicoPF.Regularização:
                case EServicoPF.Visto_Profissional_:
                    url = "Registro";
                    break;
                case EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório:
                case EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo:
                case EServicoPF.Revisão_de_Atribuição:
                    url = "Selecao";
                    break;
                case EServicoPF.Registro_de_ART_a_Posteriori:
                    url = "RegistroArtPosteriori";
                    break;
                case EServicoPF.Baixa_de_ART:
                case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                    url = "BaixaArt";
                    break;
                case EServicoPF.Registro_de_Atestado:
                    url = "RegistroAtestadoArt";
                    break;
                case EServicoPF.Cancelamento_de_ART:
                case EServicoPF.Cancelamento_de_ART_com_ressarcimento_do_valor_pago:
                    url = "CancelamentoArt";
                    break;
                case EServicoPF.Excepcionalidade:
                    url = "RequerimentoExcepcionalidade";
                    break;
                case EServicoPF.Exclusão_de_Responsabilidade_Técnica:
                    url = "ExclusaoResponsabilidadeTecnica";
                    break;
            }

            return url;
        }
        private void CarregarNumeroRNPNaBusiness(EServicoPF servico, string cpf)
        {
            var ehSolicitacaoRegistro = new[] { EServicoPF.Registro, EServicoPF.Registro_Definitivo__________Diplomados_no_exterior }.Contains(servico);
            if (EServicoPF.Visto_Profissional_ != servico && !ehSolicitacaoRegistro) return;

            var retorno = ObterRnp(cpf);
            if (ehSolicitacaoRegistro || retorno.EhValido)
                business.NumeroRnp = retorno.Rnp;
            else
            {
                AdicionarMensagem(retorno.Mensagem, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                business.EhValido = false;
            }
        }

        private FinalizarSolicitacaoViewModel PrepararViewModelParaFinalizacao(int solicitacaoID, FinalizarSolicitacaoViewModel viewModelTela)
        {
            business.Obter(solicitacaoID);

            var viewModel = Mapper.Map<FinalizarSolicitacaoViewModel>(business.Entidade.Pessoa ?? business.ObterSolicitante(business.Entidade.PessoaID));
            viewModel.Solicitacao = business.Entidade;
            viewModel.Municipios  = business.ObterMunicipios();

            viewModel.MunicipioID = viewModelTela?.MunicipioID ?? (int)EMunicipioMS.CAMPO_GRANDE;
            viewModel.TipoEntregaDocumentoValorID = viewModelTela?.TipoEntregaDocumentoValorID;
            viewModel.Motivo = viewModelTela?.Motivo;

            viewModel.MensagemPadraoID = mensagemPadraoApp.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Declaracao_Autenticidade_Documentos, new object[] { }).MensagemPadraoID;
            viewModel.MensagemPadrao   = mensagemPadraoApp.ObterMensagemPadraoAtiva(ETipoMensagemPadrao.Declaracao_Autenticidade_Documentos, new object[] {  }).MensagemFormatada;
            viewModel.UsuarioDeclaracaoID = UsuarioLogado.UsuarioID;
                
            CarregarAnexos(viewModel.Solicitacao);

            viewModel.UsuarioLogado = UsuarioLogado;
            return viewModel;
        }
    }
}