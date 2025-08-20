namespace Test.Logic.Builders.Fiscalizacao
{
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;

    internal class ArtRrtDefesaRecursoBuilder
    {
        private int _artRrtDefesaRecursoID;
        private string _numero;
        private ETipoArt? _tipoArtValorID;
        private int? _artID;
        private int _defesaRecursoID;
        private DefesaRecurso _defesaRecurso;
        private Art _art;

        internal static ArtRrtDefesaRecursoBuilder CriarUmaNovaArtRrtDefesaRecurso()
        {
            return new ArtRrtDefesaRecursoBuilder();
        }

        internal ArtRrtDefesaRecursoBuilder ComArtRrtDefesaRecursoID(int artRrtDefesaRecursoID)
        {
            _artRrtDefesaRecursoID = artRrtDefesaRecursoID;
            return this;
        }

        internal ArtRrtDefesaRecursoBuilder ComNumero(string numero)
        {
            _numero = numero;
            return this;
        }

        internal ArtRrtDefesaRecursoBuilder ComTipoArt(ETipoArt tipoArtValorID)
        {
            _tipoArtValorID = tipoArtValorID;
            return this;
        }

        internal ArtRrtDefesaRecursoBuilder ComArtID(int artID)
        {
            _artID = artID;
            return this;
        }

        internal ArtRrtDefesaRecursoBuilder ComArt(Art art)
        {
            _art = art;
            _artID = art.ArtID;
            return this;
        }

        internal ArtRrtDefesaRecursoBuilder ComDefesaRecursoID(int defesaRecursoID)
        {
            _defesaRecursoID = defesaRecursoID;
            return this;
        }

        internal ArtRrtDefesaRecursoBuilder ComDefesaRecurso(DefesaRecurso defesaRecurso)
        {
            _defesaRecurso = defesaRecurso;
            _defesaRecursoID = defesaRecurso.DefesaRecursoID;
            return this;
        }

        internal ArtRrtDefesaRecurso Criar()
        {
            return new ArtRrtDefesaRecurso
            {
                Art = _art,
                ArtID = _artID,
                ArtRrtDefesaRecursoID = _artRrtDefesaRecursoID,
                DefesaRecurso = _defesaRecurso,
                DefesaRecursoID = _defesaRecursoID,
                Numero = _numero,
                TipoArtValorID = _tipoArtValorID
            };
        }
    }
}