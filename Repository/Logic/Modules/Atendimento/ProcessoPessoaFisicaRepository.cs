namespace Repository.Logic.Modules.Atendimento
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using IAtendimento;
    using System.Linq;

    public class ProcessoPessoaFisicaRepository : RepositorioGenerico<ProcessoPessoaFisica, AtendimentoContext>, IProcessoPessoaFisicaRepository
    {
        public IQueryable<ProcessoPessoaFisica> ObterProcessosDeRegistroDeArtAposterioreQueTenhamExecutadoRotinaQuePossuamArtsAtivas()
        {
            return ObterSomente(x => x.Solicitacao.ServicoID == (int)EServicoPF.Registro_de_ART_a_Posteriori && x.Solicitacao.ComBaixaArt == true
                && x.Arts.Any(a => a.SituacaoValorID == ESituacaoArtProcessoPessoaFisica.ATIVA
                && a.Art != null && a.Art.SituacaoValorID == ESituacaoART.ATIVA
                && x.VotacoesProcesso.Any(v => v.ExecutouRotina == true && v.ArtID == a.ArtID)));
        }
    }
}