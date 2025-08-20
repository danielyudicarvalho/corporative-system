namespace Application.Interfaces.Modules.DividaAtiva.Interessado
{
    using Architecture;
    using Application.ViewModel.DividaAtiva.Visualizar.Interessado;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Autenticacao;
    public interface IConsultaDividaAtivaInsteressadoApplication : IBaseApplication<DividaAtiva>
    {
        VisualizarDividaAtivaInteressadoViewModel ObterDividasEmAbertoPorPessoaID(int pessoaID, UsuarioLogado usuarioLogado);
    }
}
