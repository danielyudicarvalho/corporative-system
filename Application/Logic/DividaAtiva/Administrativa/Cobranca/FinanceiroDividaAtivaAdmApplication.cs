namespace Application.Logic.DividaAtiva.Administrativa
{
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using ViewModel.DividaAtiva.Administrativa.Cobranca.Financeiro;

    public partial class DividaAtivaAdmApplication
    {
        public void GerarBoletoCobranca(GerarBoletoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _boletoCobrancaDividaAtivaAdmService.GerarBoletoDividaAtivaAdm(viewModel.DividaAtivaID, viewModel.DataVencimentoBoleto ?? DateTime.MinValue, usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
        }

        public void Gerar2ViaBoletoCobranca(GerarBoletoDividaAtivaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _gerar2ViaBoletoDividaAtivaAdmService.Gerar(viewModel.DividaAtivaID, viewModel.BoletoID, viewModel.DataVencimento ?? DateTime.MinValue,usuarioLogado);
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
        }

        public void CancelarPagamento(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _boletoCobrancaDividaAtivaAdmService.CancelarPagamentoDividaAtivaAdm(dividaAtivaID, usuarioLogado);
        }
    }
}