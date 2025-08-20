namespace MVC.Controllers.Processo.AutoInfracao
{
    using Application.ViewModel.Fiscalizacao.FichaVisita;
    using Application.ViewModel.Processo.AutoInfracao;
    using Application.ViewModel.Processo.AutoInfracao.Visualizar;
    using Architecture;
    using AutoMapper;
    using Cadastro.Componentes;
    using System.Web.Mvc;

    public partial class ProcessoAutoInfracaoController
    {
        [PermissaoAcesso("Novo", _controller)]
        public ActionResult Novo()
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var viewModel = new NovoProcessoAutoInfracaoViewModel();
            ConfigurarViewModel(ref viewModel);
            return View("~/Views/Processo/AutoInfracao/Novo/Novo.cshtml", viewModel);
        }

        [HttpPost, PermissaoAcesso("Novo", _controller)]
        public ActionResult Novo(NovoProcessoAutoInfracaoViewModel viewModel)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            _processoAutoInfracaoApp.Novo(viewModel, UsuarioLogado);
            EmiteMensagem(_processoAutoInfracaoApp.Entidade.ObterMensagens());

            if (_processoAutoInfracaoApp.Entidade.EhValido) return RedirectToAction("Visualizar", new { id = _processoAutoInfracaoApp.Entidade.ProcessoAutoInfracaoID, abaAtiva = EAbaVisualizarProcessoAutoInfracao.Histórico });

            ConfigurarViewModel(ref viewModel);
            return View("~/Views/Processo/AutoInfracao/Novo/Novo.cshtml", viewModel);
        }

        [HttpGet, PermissaoAcesso("Novo", _controller)]
        public ActionResult ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(string numero)
        {
            if (!UsuarioEstaLogado) return RedirectToAction("UsuarioNaoEstaLogado");

            var processoAdmView = _consultaProcessoAdmApp.ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(numero, UsuarioLogado);

            if (!processoAdmView.EhValido) return AlertErro(processoAdmView.ObterMensagens());

            EmiteMensagem(processoAdmView.ObterMensagens(), true);
            return PartialView("~/Views/Processo/AutoInfracao/Novo/_ProcessoAdm.cshtml", processoAdmView);
        }

        [PermissaoAcesso("Novo", _controller)]
        public PartialViewResult ObterEndereco(string cep)
        {
            var viewModel = new NovoProcessoAutoInfracaoViewModel { Endereco = Mapper.Map<EnderecoFiscalizacaoViewModel>(new EnderecoController().ObterEnderecoViewModel(cep)) };

            return PartialView("~/Views/Processo/AutoInfracao/Novo/_Endereco.cshtml", viewModel);
        }

        private void ConfigurarViewModel(ref NovoProcessoAutoInfracaoViewModel viewModel)
        {
            viewModel.Fiscais = _pessoaFisicaApp.ObterPessoasAgentesFiscaisAtivosSelectList();
            viewModel.Irregularidades = _irregularidadeFiscalizadaApp.ObterTodasAtivasSelectList();

            if (viewModel.Endereco?.UnidadeFederativaID != null)
                viewModel.Endereco.Municipios = _municipioApp.ObterPorUF(viewModel.Endereco.UnidadeFederativaID.Value);

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo) && viewModel.ProcessoAdministrativoID > 0)
                viewModel.ProcessoAdministrativo = _consultaProcessoAdmApp.ObterPorNumeroDeProtocoloParaVincularAoProcessoDeAutoDeInfracao(viewModel.NumeroProtocolo, UsuarioLogado);
        }
    }
}