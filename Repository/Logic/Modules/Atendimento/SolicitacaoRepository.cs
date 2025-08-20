namespace Repository.Logic.Modules.Atendimento
{
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Atendimento;
    using IAtendimento;
    using System.Linq;

    public class SolicitacaoRepository : RepositorioGenerico<Solicitacao, AtendimentoContext>, ISolicitacaoRepository
    {
        public bool InserirTitulo(Solicitacao solicitacao, int tituloID)
        {
            solicitacao.Titulos.Add(context.Titulo.First(x => x.TituloID == tituloID));
            return Atualizar(solicitacao);
        }
    }
}