namespace MVC.Controllers.Fiscalizacao.Comunicado
{
    using Architecture;
    using Business.Logic.Fiscalizacao;
    using Business.Logic.Fiscalizacao.Comunicado;
    using System.Linq;
    using System.Web.Mvc;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Business.Logic.Fiscalizacao.Auto;
    using Business.Logic.Fiscalizacao.Cadastro;
    using Domain.Logic.Entities.Relatorios.Fiscalizacao;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using Application.Interfaces.Modules.Fiscalizacao.Comunicado;
    using Application.ViewModel.Fiscalizacao.Comunicado;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Entities.Cadastro.Arquivo;


    public partial class ComunicadoFiscalizacaoController : BaseController
    {
        private const string controller = "ComunicadoFiscalizacao";
        private readonly ComunicadoFiscalizacaoBusiness business;
        private readonly FichaVisitaBusiness fichavisitaBusiness;
        private readonly IrregularidadeAtividadeResponsavelFichaVisitaBusiness irregularidadeAtividadeResponsavelFichaVisitaBusiness;
        private readonly MunicipioBusiness municpioBusiness;
        private readonly EnderecoFiscalizacaoBusiness enderecoFichaVisitaBusiness;
        private readonly AnexoBusiness anexoBusiness;
        private readonly MotivoFiscalizacaoBusiness motivoFiscalizacaoBusiness;
        private readonly AcaoComunicadoFiscalizacaoBusiness AcaoComunicadoFiscalizacaoBussines;
        private readonly IDefesaComunicadoFiscalizacaoApplication defesaComunicadoFiscalizacaoApp;
        private readonly FichaVisitaBusiness fichaVisitaBusiness;
        private readonly IPessoaFisicaApplication pessoaFisicaApp;

        private RegularizaComunicadoFiscalizacaoAutomaticoBusiness _regularizaComunicadoFiscalizacao;
        protected RegularizaComunicadoFiscalizacaoAutomaticoBusiness regularizaComunicadoBusiness
        {
            get { return _regularizaComunicadoFiscalizacao ?? (_regularizaComunicadoFiscalizacao = new RegularizaComunicadoFiscalizacaoAutomaticoBusiness()); }
            set { _regularizaComunicadoFiscalizacao = value; }
        }

        public ComunicadoFiscalizacaoController(IDefesaComunicadoFiscalizacaoApplication defesaComunicadoFiscalizacaoApp, IPessoaFisicaApplication pessoaFisica)
        {
            business = new ComunicadoFiscalizacaoBusiness();
            fichavisitaBusiness = new FichaVisitaBusiness();
            irregularidadeAtividadeResponsavelFichaVisitaBusiness = new IrregularidadeAtividadeResponsavelFichaVisitaBusiness();
            municpioBusiness = new MunicipioBusiness();
            enderecoFichaVisitaBusiness = new EnderecoFiscalizacaoBusiness();
            anexoBusiness = new AnexoBusiness();
            motivoFiscalizacaoBusiness = new MotivoFiscalizacaoBusiness();
            AcaoComunicadoFiscalizacaoBussines = new AcaoComunicadoFiscalizacaoBusiness();
            fichaVisitaBusiness = new FichaVisitaBusiness();
            this.defesaComunicadoFiscalizacaoApp = defesaComunicadoFiscalizacaoApp;
            pessoaFisicaApp = pessoaFisica;
        }

        [PermissaoAcesso("Visualizar", controller)]
        public ActionResult Visualizar(string id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var vm = CarregarComunicadoParaSerVisualizado(id);

            return View("~/Views/Fiscalizacao/Comunicado/Visualizar/Visualizar.cshtml", vm);
        }

        [PermissaoAcesso("InformarDataEnvioPostagem", controller)]
        public ActionResult InformarDataEnvioPostagem(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel vm = new InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel
            {
                ComunicadoFiscalizacaoID = id,
                Comunicado = business.Obter(id)
            };

            return View("~/Views/Fiscalizacao/Comunicado/InformarDataEnvioPostagem.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("InformarDataEnvioPostagem", controller)]
        public ActionResult InformarDataEnvioPostagem(InformarDataEnvioPostagemComunicadoFiscalizacaoViewModel vm)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            vm.Comunicado = business.Obter(vm.ComunicadoFiscalizacaoID);
            business.InformarDataEnvioPostagem(Mapper.Map<InformarDataEnvioPostagemPoco>(vm), enderecoFichaVisitaBusiness);
            EmiteMensagem(business.ObterMensagens());

            if (business.EhValido)
                return RedirectToAction("Visualizar", new { id = vm.Comunicado.Numero });

            return View("~/Views/Fiscalizacao/Comunicado/InformarDataEnvioPostagem.cshtml", vm);
        }

        [PermissaoAcesso("EnviarNovoComunicadoPorEmail", controller)]
        public ActionResult EnviarNovoComunicadoPorEmail(int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            var comunicado = business.Obter(id);
            EnviarNovoComunicadoPorEmailViewModel vm = new EnviarNovoComunicadoPorEmailViewModel
            {
                ComunicadoFiscalizacaoID = id,
                Email = comunicado.Email,
                Comunicado = comunicado
            };

            return View("~/Views/Fiscalizacao/Comunicado/EnviarNovoComunicadoPorEmail.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("EnviarNovoComunicadoPorEmail", controller)]
        public ActionResult EnviarNovoComunicadoPorEmail(EnviarNovoComunicadoPorEmailViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.PodeEnviarNovoComunicadoPorEmail(viewModel.ComunicadoFiscalizacaoID, viewModel.Email);
            viewModel.Comunicado = business.Entidade;

            // nao pode enviar
            if (!business.EhValido)
            {
                AdicionarMensagens(business.ObterMensagens());
                EmiteMensagem();
                return View("~/Views/Fiscalizacao/Comunicado/EnviarNovoComunicadoPorEmail.cshtml", viewModel);
            }

            business.EnviarEmailNotificador = EnviarEmailNotificador;
            business.RegistarNovoEnvioDeComunicadoPorEmail(viewModel.ComunicadoFiscalizacaoID, viewModel.Email, Configuracao.EnderecoDaAplicacao);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();

            if (business.EhValido)
                return RedirectToAction("Visualizar", new { id = viewModel.Comunicado.Numero });

            return View("~/Views/Fiscalizacao/Comunicado/EnviarNovoComunicadoPorEmail.cshtml", viewModel);
        }

        [AllowAnonymous]
        public ActionResult VisualizarPorLink(string id)
        {
            business.RegistrarLeitura(id, true);
            if (!business.EhValido)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            var vm = CarregarComunicadoParaSerVisualizado(id);
            vm.NumeroPassadoPeloLink = id;
            return View("~/Views/Fiscalizacao/Comunicado/Visualizar/VisualizarResponsavel.cshtml", vm);
        }

        [PermissaoAcesso("VisualizarResponsavel", controller)]
        public ActionResult VisualizarResponsavel(string id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.RegistrarLeitura(id);

            if (!business.EhValido)
            {
                AdicionarMensagens(business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("IndexResponsavel", "ComunicadoFiscalizacao");
            }

            return View("~/Views/Fiscalizacao/Comunicado/Visualizar/VisualizarResponsavel.cshtml", CarregarComunicadoParaSerVisualizado(id));
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult Apontar(ApontamentoComunicadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.Apontar(viewModel.ComunicadoFiscalizacaoID, viewModel.ObservacaoJustificativaArquivamento);
            if (!business.EhValido)
                return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens(), true);

            return PartialView("~/Views/Fiscalizacao/Comunicado/Visualizar/_AbaHistorico.cshtml", business.Obter(viewModel.ComunicadoFiscalizacaoID));
        }

        [PermissaoAcesso("Imprimir", controller)]
        public ActionResult Imprimir(int id)
        {
            business.UsuarioLogado = UsuarioLogado;
            business.EntidadeRelatorio = new ComunicadoFiscalizacaoRelatorio { ID = id };

            if (!business.ExisteRelatorio())
                return AlertErro(business.ObterMensagens());

            AdicionarRelatorioNaSessao(business.EmitirRelatorio($"{Configuracao.EnderecoDaAplicacao}/ComunicadoFiscalizacao/VisualizarPorLink/{business.Entidade.Numero}", $"{Configuracao.EnderecoDaAplicacao}/ConsultaPublica/ComunicadoFiscalizacao"));
            return PartialView("_ImprimirRelatorio");
        }

        [AllowAnonymous]
        public ActionResult ImprimirResponsavel(int id, string numero)
        {
            business.Numero = numero;
            business.EntidadeRelatorio = new ComunicadoFiscalizacaoRelatorio { ID = id };

            LimparRelatorioDaSessao();

            if (!business.ExisteRelatorio())
                return AlertErro(business.ObterMensagens());

            AdicionarRelatorioNaSessao(business.EmitirRelatorio($"{Configuracao.EnderecoDaAplicacao}/ComunicadoFiscalizacao/VisualizarPorLink/{business.Entidade.Numero}", $"{Configuracao.EnderecoDaAplicacao}/ConsultaPublica/ComunicadoFiscalizacao"));
            return PartialView("_ImprimirRelatorio");
        }

        [PermissaoAcesso("Arquivar", controller)]
        public ActionResult Arquivar(int id)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            if (!business.PodeArquivar(id))
            {
                AdicionarMensagens(business.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("Index");
            }

            ArquivarViewModel vm = new ArquivarViewModel
            {
                ComunicadoFiscalizacaoID = business.Entidade.ComunicadoFiscalizacaoID,
                ComunicadoFiscalizacao = business.Entidade,
                Motivos = motivoFiscalizacaoBusiness.ObterAtivos(ETipoMotivoFiscalizacao.Comunicado________Arquivamento)
            };

            return View("~/Views/Fiscalizacao/Comunicado/Arquivar.cshtml", vm);
        }

        [HttpPost, PermissaoAcesso("Arquivar", controller)]
        public ActionResult Arquivar(ArquivarViewModel vm)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("AcessoNegado", "Autenticacao");

            business.UsuarioLogado = UsuarioLogado;
            business.EnviarEmailNotificador = EnviarEmailNotificador;
            business.Arquivar(vm.ComunicadoFiscalizacaoID, vm.ObservacaoJustificativaArquivamento, vm.MotivoFiscalizacaoArquivamentoID, Configuracao.EnderecoDaAplicacao);
            AdicionarMensagens(business.ObterMensagens());
            EmiteMensagem();
            vm.ComunicadoFiscalizacao = business.Entidade;
            if (!business.EhValido)
            {
                vm.Motivos = motivoFiscalizacaoBusiness.ObterAtivos(ETipoMotivoFiscalizacao.Comunicado________Arquivamento);
                return View("~/Views/Fiscalizacao/Comunicado/Arquivar.cshtml", vm);
            }

            return RedirectToAction("Visualizar", new { id = business.Entidade.Numero });
        }

        [PermissaoAcesso("GerarAI", controller)]
        public ActionResult GerarAI(string id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("AcessoNegado", "Autenticacao");

            var autoInfracaoBusiness = new AutoInfracaoBusiness
            {
                UsuarioLogado = UsuarioLogado
            };

            autoInfracaoBusiness.GerarAutoInfracaoApartirDoComunicado(id);
            EmiteMensagem(autoInfracaoBusiness.ObterMensagens());

            return PartialView("~/Views/Fiscalizacao/Comunicado/Visualizar/_Visualizar.cshtml", CarregarComunicadoParaSerVisualizado(id));
        }

        private VisualizarComunicadoFiscalizacaoViewModel CarregarComunicadoParaSerVisualizado(string id)
        {
            VisualizarComunicadoFiscalizacaoViewModel vm = new VisualizarComunicadoFiscalizacaoViewModel
            {
                Comunicado = business.ObterPorNumero(id),
                UsuarioLogado = UsuarioLogado,
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            foreach (var defesa in vm.Comunicado.Defesas)
            {
                defesa.DefesaRecurso.Anexos = anexoBusiness.ObterAnexosSemArquivo(defesa.DefesaRecurso.DefesaRecursoID, typeof(DefesaRecurso).FullName).ToList();
                defesa.Anexos = defesa.SituacaoDefesaValorID == ESituacaoAnalisarDefesa.INDEFERIR ? anexoBusiness.ObterAnexosSemArquivo(defesa.DefesaComunicadoFiscalizacaoID, typeof(DefesaComunicadoFiscalizacao).FullName).ToList() : new List<Anexo>();
            }
            return vm;
        }
    }
}