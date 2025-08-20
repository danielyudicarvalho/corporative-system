namespace Repository.Logic.Modules.Art
{
    using Architecture;
    using Commons.Util;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Art;
    using IArt;
    using System.Linq;

    public class ArtRepository : RepositorioGenerico<Art, CadastroContext>, IArtRepository
    {
        public Art ObterArtPelaSubstituida(string numero, int profissionalID)
        {
            return ObterUltimo(x => x.ProfissionalID == profissionalID && new[] { ESituacaoART.ATIVA, ESituacaoART.SUBSTITUÍDA }.Contains(x.SituacaoValorID) && (x.NumeroArtSubstituida == numero || x.ArtSubstituida.Numero == numero));
        }

        public Art ObterArtSubstituta(int id)
        {
          return  Obter(a => a.ArtSubstituidaID == id && !a.Excluido && a.SituacaoValorID != ESituacaoART.INDEFERIDO);
        }

        public Art ObterUltimaArtSubstituta(int artID)
        {
            var art = ObterArtSubstituta(artID);
            if (art == null || art.SituacaoValorID == ESituacaoART.ATIVA) return art;

            return ObterUltimaArtSubstituta(art.ArtID);
        }

        public Art ObterArtValida(int artID)
        {
            var art = Obter(x => x.ArtID == artID);

            if (art.SituacaoValorID != ESituacaoART.SUBSTITUÍDA) return art;

            art = ObterArtSubstituta(art.ArtID);
            return ObterArtValida(art.ArtID);
        }

        public Art ObterPorNumero(string numero)
        {
            return string.IsNullOrWhiteSpace(numero.RemoveMascara()) ? null : ObterUltimo(x => x.Numero == numero);
        }
    }
}