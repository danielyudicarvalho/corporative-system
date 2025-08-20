namespace MVC.Controllers.Atendimento.Solicitacao.PF
{
    using Application.Interfaces.Modules.Atendimento.Processo;
    using Application.ViewModel.Atendimento.Solicitacao.PF.CarteiraProfissional;
    using Architecture;
    using AutoMapper;
    using Business.Logic.Atendimento.PessoaFisica;
    using Business.Logic.Cadastro;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Atendimento;
    using System.Linq;
    using System.Web.Mvc;

    public class CarteiraProfissionalSistemaController : BaseController
    {
        private const string controller = "CarteiraProfissionalSistema";
        private readonly IConsultaCarteiraProfissionalSistemaApplication _consultaCarteiraProfissionalSistemaApp;

        private CarteiraProfissionalSistemaBusiness _business;
        private CarteiraProfissionalSistemaBusiness business => _business ?? (_business = new CarteiraProfissionalSistemaBusiness());

        private MunicipioBusiness _municipioBusiness;
        private MunicipioBusiness municipioBusiness => _municipioBusiness ?? (_municipioBusiness = new MunicipioBusiness());

        public CarteiraProfissionalSistemaController(IConsultaCarteiraProfissionalSistemaApplication consultaCarteiraProfissionalSistemaApp)
        {
            _consultaCarteiraProfissionalSistemaApp = consultaCarteiraProfissionalSistemaApp;
        }

        [PermissaoAcesso("Index", controller)]
        public ActionResult Index()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            return View("~/Views/Atendimento/Solicitacao/PF/CarteiraProfissionalSistema/Index.cshtml", new ConsultaCarteiraProfissionalSistemaViewModel
            {
                PermissoesPagina = ObtemLinkPermitidoNaPagina(controller),
                Municipios = municipioBusiness.ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO).AsEnumerable().Select(m => new SelectListItem
                {
                    Text = m.Nome,
                    Value = m.MunicipioID.ToString()
                })
            });
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult ConsultaCarteiraProfissionalSistemaPaginacao(ConsultaCarteiraProfissionalSistemaViewModel viewModel)
        {
            return PartialView("~/Views/Atendimento/Solicitacao/PF/CarteiraProfissionalSistema/_ResultadoPaginacao.cshtml", Consulta(viewModel));
        }

        [PermissaoAcesso("Index", controller), HttpPost]
        public ActionResult CarregarModalCarteira(int id, ETipoCarteiraProfissional tipoCarteira)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processo = business.ObterProcesso(id);
            var viewModel = Mapper.Map<CarteiraProfissionalSistemaViewModel>(processo.CarteiraProfissionalSistema);
            viewModel = viewModel ?? new CarteiraProfissionalSistemaViewModel { ProcessoID = id };
            viewModel.TipoCarteira = tipoCarteira;
            viewModel.MunicipioInspetoriaID = processo.Solicitacao.MunicipioID ?? (int)EMunicipioMS.CAMPO_GRANDE;
            viewModel.Municipios = municipioBusiness.ObterPorAreaPai((int)EArea.DEPARTAMENTO_DE_ATENDIMENTO_E_REGISTRO).AsEnumerable().Select(m => new SelectListItem
            {
                Selected = m.MunicipioID == viewModel.MunicipioInspetoriaID,
                Text = m.Nome,
                Value = m.MunicipioID.ToString()
            });
            return PartialView("~/Views/Atendimento/Solicitacao/PF/CarteiraProfissionalSistema/_CarteiraProfissional.cshtml", viewModel);
        }

        [PermissaoAcesso("SalvarInformacoesCarteira", controller), HttpPost]
        public ActionResult SalvarInformacoesCarteira(CarteiraProfissionalSistemaViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            business.UsuarioLogado = UsuarioLogado;
            business.CarteiraProfissionalSistema = Mapper.Map<CarteiraProfissionalSistema>(viewModel);
            switch (viewModel.TipoCarteira)
            {
                //Salvar Data da Confecção da Carteira
                case ETipoCarteiraProfissional.Confecção:
                    business.SalvarConfeccao();
                    break;
                //Salvar Data da Entrega da Carteira
                case ETipoCarteiraProfissional.Entrega:
                    business.SalvarEntrega();
                    break;
                //Salvar Data de Envio e Inspetoria da Carteira
                case ETipoCarteiraProfissional.EnvioInspetoria:
                    business.SalvarEnvio();
                    break;
                //Salvar Data da Devolução da Carteira
                case ETipoCarteiraProfissional.Devolução:
                    business.SalvarDevolucao();
                    break;
            }

            if (!business.EhValido) return AlertErro(business.ObterMensagens());

            EmiteMensagem(business.ObterMensagens());
            return PartialView("~/Views/Atendimento/Solicitacao/PF/CarteiraProfissionalSistema/_ResultadoPaginacao.cshtml", Consulta(new ConsultaCarteiraProfissionalSistemaViewModel()));
        }

        private ConsultaCarteiraProfissionalSistemaViewModel Consulta(ConsultaCarteiraProfissionalSistemaViewModel viewModel)
        {
            viewModel.UsuarioLogado = UsuarioLogado;
            viewModel = _consultaCarteiraProfissionalSistemaApp.ConsultarPaginacao(viewModel, UsuarioLogado);
            viewModel.PermissoesPagina = ObtemLinkPermitidoNaPagina(controller);
            return viewModel;
        }
    }
}