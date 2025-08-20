namespace Repository.Logic.Modules.IAdministracao
{
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using System.Linq;

    public interface IServicoRepository : IBaseRepositorio<Servico>
    {
        bool InserirServico(Servico entidade);
        bool AtualizarPermissoes(Servico entidade);
        IQueryable<Servico> ObterServicosNaSolicitacaoAtendimento();
        IQueryable<Servico> ObterServicosNaSolicitacaoAtendimentoPF();
        IQueryable<Servico> ObterServicosNaSolicitacaoAtendimentoPJ();
        IQueryable<Servico> ObterServicosNaSolicitacaoAtendimentoPorSolicitante(int pessoaID);
    }
}