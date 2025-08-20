namespace Test.Logic.Builders.Cadastro.Arquivo.Documento
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;

    internal class MetadadoBuilder
    {
        private int _metadadoID;
        private int _documentoID;
        private string _descricao;
        private ETipoMetadado _tipoMetaDadoValorID;
        private bool _ehObrigatorio;
        private Documento _documento;

        internal static MetadadoBuilder CriarUmNovoMetadado()
        {
            return new MetadadoBuilder();
        }

        internal MetadadoBuilder ComMetadadoID(int metadadoID)
        {
            _metadadoID = metadadoID;
            return this;
        }

        internal MetadadoBuilder ComDocumento(Documento documento)
        {
            _documento = documento;
            _documentoID = documento.DocumentoID;
            return this;
        }

        internal MetadadoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal MetadadoBuilder ComTipoMetaDado(ETipoMetadado tipoMetadadoValorID)
        {
            _tipoMetaDadoValorID = tipoMetadadoValorID;
            return this;
        }

        internal MetadadoBuilder EhObrigatorio()
        {
            _ehObrigatorio = true;
            return this;
        }

        internal Metadado Criar()
        {
            return new Metadado
            {
                Descricao = _descricao,
                Documento = _documento,
                DocumentoID = _documentoID,
                EhObrigatorio = _ehObrigatorio,
                MetadadoID = _metadadoID,
                TipoMetaDadoValorID = _tipoMetaDadoValorID
            };
        }
    }
}