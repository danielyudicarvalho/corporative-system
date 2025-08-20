namespace Repository.Logic.Modules.IAtendimento
{
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Interfaces.Repository.Architecture;

    public interface ISolicitacaoRepository : IBaseRepositorio<Solicitacao>
    {
        bool InserirTitulo(Solicitacao solicitacao, int tituloID);
    }
}