namespace Test.Logic.Builders.Diaria
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria;

    internal class DiariaMotivoBuilder
    {
        private int _diariaMotivoID;
        private string _descricao;
        private ETipoDiariaMotivo _tipoMotivoValorID;
        private ESituacaoDiariaMotivo _situacaoValorID;

        internal static DiariaMotivoBuilder CriarUmaNovaDiariaMotivo()
        {
            return new DiariaMotivoBuilder();
        }

        internal DiariaMotivoBuilder ComDiariaMotivoID(int diariaMotivoID)
        {
            _diariaMotivoID = diariaMotivoID;
            return this;
        }

        internal DiariaMotivoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal DiariaMotivoBuilder ComTipoMotivo(ETipoDiariaMotivo tipoMotivoValorID)
        {
            _tipoMotivoValorID = tipoMotivoValorID;
            return this;
        }

        internal DiariaMotivoBuilder ComSituacao(ESituacaoDiariaMotivo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DiariaMotivo Criar()
        {
            return new DiariaMotivo
            {
                Descricao = _descricao,
                DiariaMotivoID = _diariaMotivoID,
                SituacaoValorID = _situacaoValorID,
                TipoMotivoValorID = _tipoMotivoValorID
            };
        }
    }
}