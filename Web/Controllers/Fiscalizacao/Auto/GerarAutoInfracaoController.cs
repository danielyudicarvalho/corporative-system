namespace MVC.Controllers.Fiscalizacao.Auto
{
    using Application.ViewModel.Fiscalizacao.Auto;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Fiscalizacao.Auto;
    using Controllers.Cadastro.Componentes;
    using Domain.Logic.Entities.Fiscalizacao.Poco;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class AutoInfracaoController
    {
        [PermissaoAcesso("SelecionarFichaVisita", controller)]
        public ActionResult SelecionarFichaVisita()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new GerarAutoInfracaoViewModel
            {
                Fiscais = _pessoaFisicaApp.ObterPessoasAgentesFiscaisAtivosSelectList(),
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller)
            };

            viewModel.SelecionarFiscalDefault(UsuarioLogado);
            if (viewModel.FiscalID.HasValue) viewModel.Fichas = _fichaVisitaApp.ObterFichasDeVisitaConcluidasQuePodemGerarAutoInfracao(viewModel.FiscalID);

            return View("~/Views/Fiscalizacao/Auto/Gerar/SelecionarFichaVisita.cshtml", viewModel);
        }

        [PermissaoAcesso("SelecionarFichaVisita", controller), HttpPost]
        public ActionResult PesquisarFichasDeVisitas(GerarAutoInfracaoViewModel viewModel)
        {
            viewModel = viewModel ?? new GerarAutoInfracaoViewModel();
            viewModel.Fichas = _fichaVisitaApp.ObterFichasDeVisitaConcluidasQuePodemGerarAutoInfracao(viewModel.FiscalID);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return View("~/Views/Fiscalizacao/Auto/Gerar/_FichasDeVisitas.cshtml", viewModel);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult Gerar(int id)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _fichaVisitaBusiness.VerificaSePodeGerarAutoDeInfracao(id);
            if (!_fichaVisitaBusiness.EhValido)
            {
                AdicionarMensagens(_fichaVisitaBusiness.ObterMensagens());
                EmiteMensagem();
                return RedirectToAction("SelecionarFichaVisita");
            }

            return View("~/Views/Fiscalizacao/Auto/Gerar/Gerar.cshtml", new GerarAutoInfracaoViewModel
            {
                FichaVisitaID = id,
                Irregularidades = _irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterTodasQuePodemGerarAutoInfracaoPorFichaDeVisita(id).ToList()
            });
        }

        [HttpPost, PermissaoAcesso("Gerar", controller)]
        public ActionResult Gerar(GerarAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _fichaVisitaBusiness.VerificaSePodeGerarAutoDeInfracao(viewModel.FichaVisitaID);
            if (!_fichaVisitaBusiness.EhValido) return AlertErro(_fichaVisitaBusiness.ObterMensagens());

            var responsaveisComEnderecoInformado = viewModel.EnderecosAuto.Where(e => e.EnderecoAuto != null).Select(x => x.ResponsavelFichaVisitaID);
            var atividadeResponsavel = viewModel.Irregularidades != null ? viewModel.Irregularidades.Where(x => x.Selecionado).Select(x => x.AtividadeResponsavelFichaVisitaID) : new List<int>();

            viewModel.Irregularidades = _irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterTodasQuePodemGerarAutoInfracaoPorFichaDeVisita(viewModel.FichaVisitaID).ToList();
            viewModel.Irregularidades = viewModel.Irregularidades.Where(i => responsaveisComEnderecoInformado.Contains(i.AtividadeResponsavelFichaVisita.ResponsavelFichaVisitaID) && atividadeResponsavel.Contains(i.AtividadeResponsavelFichaVisitaID)).ToList();
            _business.ValidarGeracaoAutoPorFicha(Mapper.Map<GerarComunicadoAutoPoco>(viewModel));

            if (!_business.EhValido) return AlertErro(_business.ObterMensagens());

            foreach (var irregularidade in viewModel.Irregularidades)
            {
                var enderecoAuto = viewModel.EnderecosAuto.First(x => x.ResponsavelFichaVisitaID == irregularidade.AtividadeResponsavelFichaVisita.ResponsavelFichaVisita.ResponsavelFichaVisitaID);
                var autoInfracaoBusiness = new AutoInfracaoBusiness { UsuarioLogado = UsuarioLogado };

                autoInfracaoBusiness.Gerar(irregularidade, enderecoAuto.EnderecoAuto);
                AdicionarMensagens(autoInfracaoBusiness.ObterMensagens());
            }

            return Json(string.Join("<br/>", ObterMensagens().Select(x => x.Texto)), JsonRequestBehavior.AllowGet);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult ObterEnderecoResponsavel(string cep, int indice)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoAutoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            endereco.Indice = indice;
            return View("~/Views/Fiscalizacao/Auto/Gerar/Endereco/_EnderecoResponsavelModal.cshtml", endereco);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult AdicionarEnderecoResponsavel(EnderecoAutoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            if (viewModel.MunicipioID.HasValue) viewModel.Municipio = _municipioBusiness.Obter(viewModel.MunicipioID.Value);

            return View("~/Views/Fiscalizacao/Auto/Gerar/Endereco/_EnderecoResponsavel.cshtml", viewModel);
        }

        [PermissaoAcesso("Gerar", controller)]
        public ActionResult AdicionarCaixaPostalResponsavel(int indice, string cep, string caixaPostal)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var endereco = Mapper.Map<EnderecoAutoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep));
            endereco.Indice = indice;
            endereco.CaixaPostal = caixaPostal;

            return View("~/Views/Fiscalizacao/Auto/Gerar/Endereco/_EnderecoCaixaPostalResponsavel.cshtml", endereco);
        }

        [PermissaoAcesso("Gerar", controller)]
        public JsonResult RedirecionarAuto(int id)
        {
            return Json(_irregularidadeAtividadeResponsavelFichaVisitaBusiness.ObterTodasQuePodemGerarAutoInfracaoPorFichaDeVisita(id).Any() ? $"Gerar/{id}" : "Index#search", JsonRequestBehavior.AllowGet);
        }
    }
}