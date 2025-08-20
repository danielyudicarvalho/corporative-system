namespace Domain.Logic.Interfaces.Repository.Modules.Diaria
{
    using System.Linq;
    using Architecture;
    using ConstantTypes.Diaria;
    using Entities.Diaria.AlcadaAprovacao;

    public interface IDiariaAlcadaAprovacaoRepository : IBaseRepositorio<DiariaAlcadaAprovacao>
    {
        bool ExisteAlcada(int areaID, ETipoParticipacao tipoParticipacao, int diariaAlcadaAprovacaoID);

        IQueryable<DiariaAlcadaAprovacao> ObterAtivasPorTipoParcipacaoEPessoaID(ETipoParticipacao tipoParticipacao, int pessoaID);
    }
}