namespace Application.Logic.DividaAtiva.Administrativa
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva;
    using global::AutoMapper;
    using ViewModel.DividaAtiva.Administrativa.Cobranca;

    public partial class DividaAtivaAdmApplication
    {
        public void EnviarParaCADIN(int dividaAtivaID, UsuarioLogado usuarioLogado)
        {
            Entidade = _cadinDividaAtivaAdmService.Enviar(dividaAtivaID, usuarioLogado);
        }

        public AtualizarInformacoesCADINViewModel InformarDataCADIN(AtualizarInformacoesCADINViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _cadinDividaAtivaAdmService.InformarDataCADIN(viewModel.DividaAtivaID, Mapper.Map<DividaAtivaCADINHistorico>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }
    }
}