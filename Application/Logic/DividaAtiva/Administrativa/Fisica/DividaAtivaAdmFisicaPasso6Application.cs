namespace Application.Logic.DividaAtiva.Administrativa.Fisica
{
    using Domain.Logic.Entities.Autenticacao;
    using global::AutoMapper;
    using System;
    using ViewModel.DividaAtiva.Administrativa;

    public partial class DividaAtivaAdmFisicaApplication
    {
        public DividaAtivaFisicaPasso6ViewModel ObterParaInformarDadosPasso6(int dividaAtivaID)
        {
            Entidade = _service.ObterParaInformarDadosDosPasso6(dividaAtivaID);

            var viewModel = Mapper.Map<DividaAtivaFisicaPasso6ViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public DividaAtivaFisicaPasso6ViewModel SalvarDadosPasso6(DividaAtivaFisicaPasso6ViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var dataEnvio = viewModel.FoiEnviadoParaProtesto ? viewModel.DataEnvio ?? DateTime.MinValue : (DateTime?)null;
            var dataProtesto = viewModel.FoiEnviadoParaProtesto ? viewModel.DataProtesto ?? DateTime.MinValue : (DateTime?)null;
            var dividaAtiva = _service.SalvarDadosPasso6(viewModel.DividaAtivaID, dataEnvio, dataProtesto,viewModel.CartorioID, usuarioLogado);

            viewModel.EhValido = dividaAtiva.EhValido;
            viewModel.AdicionarMensagens(dividaAtiva.ObterMensagens());
            return viewModel;
        }
    }
}