namespace MVC.Controllers.Fiscalizacao.FichaVisita
{
    using Application.ViewModel.Fiscalizacao.FichaVisita.Manutencao;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Autenticacao;
    using Business.Logic.Cadastro;
    using Business.Logic.Fiscalizacao.Cadastro;
    using Business.Logic.Fiscalizacao.FichaVisita;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;

    public partial class FichaVisitaController
    {
        private ConsultaFichaVisitaBusiness _consultaBusiness;
        private ConsultaFichaVisitaBusiness consultaBusiness => _consultaBusiness ?? (_consultaBusiness = new ConsultaFichaVisitaBusiness());

        [PermissaoAcesso("Index", _controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaFichaVisitaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller),
                Municipios = new MunicipioBusiness().ObterPorUnidadeFederativaID((int)EUF.MS),
                Fiscais = new PessoaFisicaBusiness().ObterFiscaisQuePreencheramFichaDeVisita(),
                LocaisObraServicoMotivoFiscalizacao = new MotivoFiscalizacaoBusiness().ObterAtivos(ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização),
                UsuariosCadastro = new UsuarioBusiness().ObterUsuariosQueCadastraramFichaDeVisita(),
                Irregularidades = irregularidadeFiscalizadaApplication.ObterTodasAtivasSelectList()
            };

            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("AssinaturaFiscalizacao"));
            return View("~/Views/Fiscalizacao/FichaVisita/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", _controller)]
        public ActionResult ConsultaFichaVisitaPaginacao(ConsultaFichaVisitaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            consultaBusiness.UsuarioLogado = UsuarioLogado;
            consultaBusiness.Consulta = Mapper.Map<ConsultaFichaVisita>(viewModel);

            return View("~/Views/Fiscalizacao/FichaVisita/Manutencao/_ResultadoPesquisaMnt.cshtml", Pesquisar(viewModel));
        }

        private ConsultaFichaVisitaViewModel Pesquisar(ConsultaFichaVisitaViewModel viewModel)
        {
            consultaBusiness.PaginaAtual = viewModel.PaginaAtual;
            consultaBusiness.ConsultarPaginacao();
            viewModel.QtdItens = consultaBusiness.QtdtItens;
            viewModel.QtdPaginas = consultaBusiness.QtdPaginas;
            viewModel.FichasVisitas = Mapper.Map<List<ResultadoConsultaFichaVisitaViewModel>>(consultaBusiness.Fichas?.ToList());
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(_controller);
            return viewModel;
        }
    }
}