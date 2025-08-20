namespace MVC.Controllers.Fiscalizacao.Comunicado
{
    using Application.ViewModel.Fiscalizacao.Comunicado;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Cadastro;
    using Business.Logic.Fiscalizacao.Cadastro;
    using Business.Logic.Fiscalizacao.Comunicado;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.Comunicado;
    using System.Linq;
    using System.Web.Mvc;

    public partial class ComunicadoFiscalizacaoController
    {
        private ConsultaComunicadoFiscalizacaoBusiness _consultaBusiness;
        private ConsultaComunicadoFiscalizacaoBusiness consultaBusiness => _consultaBusiness ?? (_consultaBusiness = new ConsultaComunicadoFiscalizacaoBusiness());

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new ConsultaComunicadoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Municipios = new MunicipioBusiness().ObterPorUnidadeFederativaID((int)EUF.MS),
                Fiscais = new PessoaFisicaBusiness().ObterFiscaisQuePreencheramFichaDeVisita(),
                LocaisObraServicoMotivoFiscalizacao = new MotivoFiscalizacaoBusiness().ObterAtivos(ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização)
            };

            return View("~/Views/Fiscalizacao/Comunicado/Index.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Index", controller)]
        public ActionResult Filtrar(ConsultaComunicadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            consultaBusiness.UsuarioLogado = UsuarioLogado;
            consultaBusiness.Consulta = Mapper.Map<ConsultaComunicadoFiscalizacao>(viewModel);
            Pesquisar(ref viewModel);
            CarregaConstantes(ref viewModel);
            return View("~/Views/Fiscalizacao/Comunicado/_Filtrar.cshtml", viewModel);
        }

        [PermissaoAcesso("IndexResponsavel", controller)]
        public ActionResult IndexResponsavel()
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            var cpfCnpjResponsavel = string.Empty;
            var nomeResponsavel = string.Empty;
            if (UsuarioLogado.EhEmpresaSistema)
            {
                cpfCnpjResponsavel = UsuarioLogado.CNPJ;
                nomeResponsavel = UsuarioLogado.GrupoAcessoNome;
            }
            else
            {
                cpfCnpjResponsavel = UsuarioLogado.CPF;
                nomeResponsavel = UsuarioLogado.Nome;
            }

            var viewModel = new ConsultaComunicadoViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Municipios = new MunicipioBusiness().ObterPorUnidadeFederativaID((int)EUF.MS),
                CpfCnpjResponsavel = cpfCnpjResponsavel.FormatarIeCpfCnpj(),
                NomeResponsavel = nomeResponsavel,
                LocaisObraServicoMotivoFiscalizacao = new MotivoFiscalizacaoBusiness().ObterAtivos(ETipoMotivoFiscalizacao.Local_Obra_Serviço_Fiscalização)
            };

            return View("~/Views/Fiscalizacao/Comunicado/IndexResponsavel.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("IndexResponsavel", controller)]
        public ActionResult FiltrarResponsavel(ConsultaComunicadoViewModel viewModel)
        {
            if (!UsuarioEstaLogado)
                return RedirectToAction("UsuarioNaoEstaLogado");

            consultaBusiness.UsuarioLogado = UsuarioLogado;
            consultaBusiness.Consulta = Mapper.Map<ConsultaComunicadoFiscalizacao>(viewModel);
            consultaBusiness.Consulta.NomeResponsavel = null;
            consultaBusiness.Consulta.FiscalPessoaID = null;
            consultaBusiness.Consulta.SituacaoEnvioValorID = null;
            consultaBusiness.Consulta.FichaVisitaID = null;

            Pesquisar(ref viewModel);
            return View("~/Views/Fiscalizacao/Comunicado/_FiltrarResponsavel.cshtml", viewModel);
        }

        private void Pesquisar(ref ConsultaComunicadoViewModel viewModel)
        {
            consultaBusiness.PaginaAtual = viewModel.PaginaAtual;
            consultaBusiness.ConsultarPaginacao();
            viewModel.QtdItens = consultaBusiness.QtdtItens;
            viewModel.QtdPaginas = consultaBusiness.QtdPaginas;
            viewModel.Comunicados = consultaBusiness.Comunicados?.ToList();
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
        }

        private void CarregaConstantes(ref ConsultaComunicadoViewModel viewModel)
        {
            var acaoEnviadoPorEmail = AcaoComunicadoFiscalizacaoBussines.Obter(EAcaoComunicadoFiscalizacao.Enviado_por_e___mail);
            if (acaoEnviadoPorEmail != null)
                viewModel.AcaoEnviadoPorEmailPrazoNovaAcao = acaoEnviadoPorEmail.PrazoNovaAcao;

            var acaoPostadoPelosCorreios = AcaoComunicadoFiscalizacaoBussines.Obter(EAcaoComunicadoFiscalizacao.Postado_pelos_correios);
            if (acaoPostadoPelosCorreios != null)
                viewModel.AcaoPostadoPelosCorreiosPrazoNovaAcao = acaoPostadoPelosCorreios.PrazoNovaAcao;
        }
    }
}