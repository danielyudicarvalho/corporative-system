namespace Test.Logic.Builders.Cadastro
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;

    internal class MotivoBuilder
    {
        private int _motivoID;
        private string _descricao;
        private ETipoMotivo _tipoMotivoValorID;
        private int? _valorID;
        private ESituacaoMotivo _situacaoValorID;
        private Valor _valor;

        internal static MotivoBuilder CriarUmNovoMotivo()
        {
            return new MotivoBuilder();
        }

        internal MotivoBuilder ComMotivoID(int motivoID)
        {
            _motivoID = motivoID;
            return this;
        }

        internal MotivoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal MotivoBuilder ComTipoMotivo(ETipoMotivo tipoMotivoValorID)
        {
            _tipoMotivoValorID = tipoMotivoValorID;
            return this;
        }

        internal MotivoBuilder ComSituacao(ESituacaoMotivo situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal MotivoBuilder ComValorID(int valorID)
        {
            _valorID = valorID;
            return this;
        }

        internal MotivoBuilder ComValor(Valor valor)
        {
            _valor = valor;
            _valorID = valor.ValorID;
            return this;
        }

        internal Motivo Criar()
        {
            return new Motivo
            {
                Descricao = _descricao,
                MotivoID = _motivoID,
                SituacaoValorID = _situacaoValorID,
                TipoMotivoValorID = _tipoMotivoValorID,
                Valor = _valor,
                ValorID = _valorID
            };
        }
    }
}