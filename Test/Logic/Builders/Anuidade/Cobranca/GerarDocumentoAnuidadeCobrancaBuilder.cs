namespace Test.Logic.Builders.Anuidade.Cobranca
{
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Anuidade.Poco.Cobranca;

    internal class GerarDocumentoAnuidadeCobrancaBuilder
    {
        private int _anuidadeCobrancaID;
        private int _areaID;
        private int _usuarioAssinaturaID;
        private ETipoAssinaturaDocumento _tipoAssinaturaDocumentoValorID;
        private string _textoDocumento;
        private ETipoDocumentoAnuidadeCobranca _tipoDocumentoValorID;

        internal static GerarDocumentoAnuidadeCobrancaBuilder GerarUmNovoDocumento()
        {
            return new GerarDocumentoAnuidadeCobrancaBuilder();
        }

        internal GerarDocumentoAnuidadeCobrancaBuilder ComAnuidadeCobrancaID(int anuidadeCobrancaID)
        {
            _anuidadeCobrancaID = anuidadeCobrancaID;
            return this;
        }

        internal GerarDocumentoAnuidadeCobrancaBuilder ComAreaID(int areaID)
        {
            _areaID = areaID;
            return this;
        }

        internal GerarDocumentoAnuidadeCobrancaBuilder ComUsuarioAssinaturaID(int usuarioAssinaturaID)
        {
            _usuarioAssinaturaID = usuarioAssinaturaID;
            return this;
        }

        internal GerarDocumentoAnuidadeCobrancaBuilder ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento tipoAssinaturaDocumentoValorID)
        {
            _tipoAssinaturaDocumentoValorID = tipoAssinaturaDocumentoValorID;
            return this;
        }

        internal GerarDocumentoAnuidadeCobrancaBuilder ComTextoDocumento(string textoDocumento)
        {
            _textoDocumento = textoDocumento;
            return this;
        }

        internal GerarDocumentoAnuidadeCobrancaBuilder ComTipoDocumento(ETipoDocumentoAnuidadeCobranca tipoDocumentoValorID)
        {
            _tipoDocumentoValorID = tipoDocumentoValorID;
            return this;
        }

        internal GerarDocumentoAnuidadeCobrancaPoco Criar()
        {
            return new GerarDocumentoAnuidadeCobrancaPoco
            {
                AnuidadeCobrancaID = _anuidadeCobrancaID,
                AreaCadastroID = _areaID,
                TextoDocumento = _textoDocumento,
                TipoDocumentoValorID = _tipoDocumentoValorID,
                TipoAssinaturaDocumentoValorID = _tipoAssinaturaDocumentoValorID,
                UsuarioAssinaturaID = _usuarioAssinaturaID
            };
        }
    }
}