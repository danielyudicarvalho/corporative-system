namespace Application.Logic.DividaAtiva.Executiva
{
    using Domain.Logic.Entities.Autenticacao;
    using ViewModel.DividaAtiva.Executiva;
    using static System.DateTime;
    public partial class DividaAtivaCobrancaExecucaoFiscalApplication
    {
        public Gerar2ViaBoletoDividaExecutivaViewModel GerarBoleto(Gerar2ViaBoletoDividaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarBoletoService.GerarBoleto(viewModel.DividaAtivaCobrancaExecucaoFiscalID,viewModel.DataVencimento ?? MinValue, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Gerar2ViaBoletoDividaExecutivaViewModel GerarBoletoHonorariosSucumbencia(Gerar2ViaBoletoDividaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerarBoletoService.GerarBoletoHonorariosSucumbencia(viewModel.DividaAtivaCobrancaExecucaoFiscalID, viewModel.DataVencimento ?? MinValue, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public Gerar2ViaBoletoDividaExecutivaViewModel Gerar2ViaBoletoCobranca(Gerar2ViaBoletoDividaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerar2ViaBoletoService.Gerar2Via(viewModel.DividaAtivaCobrancaExecucaoFiscalID, viewModel.BoletoID, viewModel.DataVencimento ?? MinValue, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}