namespace Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade
{
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using Architecture;
    public interface IGerarBoletoAnuidadeService : IBaseService<Titulo>
    {
        Titulo GerarBoletoPorParcela(int tituloID, int numeroParcela, UsuarioLogado usuarioLogado);
    }
}
