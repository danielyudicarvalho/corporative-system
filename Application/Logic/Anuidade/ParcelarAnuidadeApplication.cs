namespace Application.Logic.Anuidade
{
    using Architecture;
    using Domain.Logic.Entities.Anuidade.Poco;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade;
    using ViewModel.Anuidade;
    using ViewModel.Anuidade.Imprimir;
    public class ParcelarAnuidadeApplication : BaseApplication<Titulo>, IParcelarAnuidadeApplication
    {
        private readonly IParcelarAnuidadeService _service;

        public ParcelarAnuidadeApplication(IParcelarAnuidadeService service)
        {
            _service = service;
        }

        public void SalvarParcelamento(ParcelarAnuidadeViewModel parcelarAnuidadeViewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.SalvarParcelamento(Mapper.Map<ParcelaAnuidadePoco>(parcelarAnuidadeViewModel), usuarioLogado);
        }

        public ParcelarAnuidadeViewModel ValidarTituloParaParcelamentoDeAnuidadeEMontarParcelas(int tituloID, UsuarioLogado usuarioLogado)
        {
            var parcelaAnuidade = _service.ValidarTituloParaParcelamentoDeAnuidadeEMontarParcelas(tituloID, usuarioLogado);

            var parcelaAnuidadeViewModel = Mapper.Map<ParcelarAnuidadeViewModel>(parcelaAnuidade);
            parcelaAnuidadeViewModel.AdicionarMensagens(parcelaAnuidade.ObterMensagens());
            return parcelaAnuidadeViewModel;
        }

        public ImpressaoAnuidadeViewModel Gerar2ViaPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Gerar2ViaPorParcela(tituloID, numeroParcela, usuarioLogado);

            var viewModel = Mapper.Map<ImpressaoAnuidadeViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (Entidade.EhValido)
                viewModel.BoletoImpressaoID = Entidade.ObterBoletoPorParcela(numeroParcela)?.BoletoID ?? 0;

            return viewModel;
        }

        public void Gerar2ViaAnuidadeProporcional(int tituloID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Gerar2ViaAnuidadeProporcional(tituloID, usuarioLogado);
        }

        public ImpressaoAnuidadeViewModel GerarBoletoResidual(int tituloID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.GerarBoletoResidual(tituloID, usuarioLogado);

            var viewModel = Mapper.Map<ImpressaoAnuidadeViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            if (Entidade.EhValido)
                viewModel.BoletoImpressaoID = Entidade.ObterBoletoPorParcela(Entidade.TotalParcelas)?.BoletoID ?? 0;

            return viewModel;
        }
    }
}