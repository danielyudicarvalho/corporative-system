namespace MVC.Controllers.Fiscalizacao.Auto
{
    using Application.ViewModel.Fiscalizacao.Auto;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Fiscalizacao.Auto;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System.Linq;
    using System.Web.Mvc;

    public partial class AutoInfracaoController
    {
        private ConsultaAutoInfracaoBusiness _consultaBusiness;
        private ConsultaAutoInfracaoBusiness consultaBusiness => _consultaBusiness ?? (_consultaBusiness = new ConsultaAutoInfracaoBusiness());

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaAutoInfracaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Fiscais = _pessoaFisicaApp.ObterFiscaisQuePreencheramFichaDeVisitaSelectList(),
                LocaisObraServicoMotivoFiscalizacao = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização).ToList(),
                Motivos = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Auto_Infração________Arquivamento).ToList(),
                Irregularidades = irregularidadeFiscalizadaApp.ObterTodasAtivasSelectList()
            };
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("AssinaturaFiscalizacao"));
            return View("~/Views/Fiscalizacao/Auto/Manutencao/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult ConsultaAutoInfracaoPaginacao(ConsultaAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            consultaBusiness.Consulta = Mapper.Map<ConsultaAutoInfracao>(viewModel);
            return PartialView("~/Views/Fiscalizacao/Auto/Manutencao/_ResultadoPesquisaMnt.cshtml", Pesquisar(viewModel));
        }

        [PermissaoAcesso("IndexResponsavel", controller)]
        public ActionResult IndexResponsavel()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var cpfCnpjResponsavel = string.Empty;
            var nomeAutuado = string.Empty;
            if (UsuarioLogado.EhEmpresaSistema)
            {
                cpfCnpjResponsavel = UsuarioLogado.CNPJ;
                nomeAutuado = UsuarioLogado.GrupoAcessoNome;
            }
            else
            {
                cpfCnpjResponsavel = UsuarioLogado.CPF;
                nomeAutuado = UsuarioLogado.Nome;
            }

            return View("~/Views/Fiscalizacao/Auto/Manutencao/Responsavel/Index.cshtml", new ConsultaAutoInfracaoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                CpfCnpj = cpfCnpjResponsavel.FormatarIeCpfCnpj(),
                NomeAutuado = nomeAutuado,
                LocaisObraServicoMotivoFiscalizacao = _motivoFiscalizacaoApp.ObterSelectListItemsAtivosPorTipo(ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização).ToList()
            });
        }

        [HttpPost, PermissaoAcesso("IndexResponsavel", controller)]
        public ActionResult ConsultaAutoInfracaoResponsavelPaginacao(ConsultaAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            consultaBusiness.UsuarioLogado = UsuarioLogado;
            consultaBusiness.Consulta = Mapper.Map<ConsultaAutoInfracao>(viewModel);
            consultaBusiness.Consulta.NomeAutuado = null;
            consultaBusiness.Consulta.FiscalPessoaID = null;
            consultaBusiness.Consulta.SituacaoPostagemValorID = null;
            return PartialView("~/Views/Fiscalizacao/Auto/Manutencao/Responsavel/_ResultadoPesquisaMnt.cshtml", Pesquisar(viewModel));
        }

        private ConsultaAutoInfracaoViewModel Pesquisar(ConsultaAutoInfracaoViewModel viewModel)
        {
            consultaBusiness.UsuarioLogado = UsuarioLogado;
            consultaBusiness.PaginaAtual = viewModel.PaginaAtual;
            consultaBusiness.ConsultarPaginacao();
            viewModel.QtdItens = consultaBusiness.QtdtItens;
            viewModel.QtdPaginas = consultaBusiness.QtdPaginas;
            viewModel.Autos = consultaBusiness.Autos?.ToList();
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            viewModel.PermissoesPagina.AddRange(ObtemLinkPermitidoNaPagina("AssinaturaFiscalizacao"));
            return viewModel;
        }
    }
}