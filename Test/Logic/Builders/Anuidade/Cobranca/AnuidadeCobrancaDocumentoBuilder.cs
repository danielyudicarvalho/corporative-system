namespace Test.Logic.Builders.Anuidade.Cobranca
{
    using Domain.Logic.ConstantTypes.Anuidade.Cobranca;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Anuidade.Cobranca;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;

    internal class AnuidadeCobrancaDocumentoBuilder
    {
        private int _anuidadeCobrancaDocumentoID;
        private int _anuidadeCobrancaID;
        private long? _protocoloID;
        private ETipoDocumentoAnuidadeCobranca _tipoDocumentoValorID;
        private ETipoAssinaturaDocumento _tipoAssinaturaDocumentoValorID;
        private int _usuarioAssinaturaID;
        private int _processoAdmDocumentoID;
        private int? processoAdmPostagemID;
        private AnuidadeCobranca _anuidadeCobranca;
        private Protocolo _protocolo;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private ProcessoAdmPostagem postagem;
        private Usuario _usuarioAssinatura;

        internal static AnuidadeCobrancaDocumentoBuilder CriarUmaNovaAnuidadeCobrancaDocumento()
        {
            return new AnuidadeCobrancaDocumentoBuilder();
        }

        internal AnuidadeCobrancaDocumentoBuilder ComAnuidadeCobrancaDocumentoID(int anuidadeCobrancaDocumentoID)
        {
            _anuidadeCobrancaDocumentoID = anuidadeCobrancaDocumentoID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComAnuidadeCobrancaID(int anuidadeCobrancaID)
        {
            _anuidadeCobrancaID = anuidadeCobrancaID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComAnuidadeCobranca(AnuidadeCobranca anuidadeCobranca)
        {
            _anuidadeCobranca = anuidadeCobranca;
            _anuidadeCobrancaID = anuidadeCobranca.AnuidadeCobrancaID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComTipoDocumento(ETipoDocumentoAnuidadeCobranca tipoDocumentoValorID)
        {
            _tipoDocumentoValorID = tipoDocumentoValorID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento tipoAssinaturaDocumentoValorID)
        {
            _tipoAssinaturaDocumentoValorID = tipoAssinaturaDocumentoValorID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComUsuarioAssinaturaID(int usuarioAssinaturaID)
        {
            _usuarioAssinaturaID = usuarioAssinaturaID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComUsuarioAssinatura(Usuario usuarioAssinatura)
        {
            _usuarioAssinatura = usuarioAssinatura;
            _usuarioAssinaturaID = usuarioAssinatura.UsuarioID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal AnuidadeCobrancaDocumentoBuilder ComProcessoAdmPostagem(ProcessoAdmPostagem processoAdmPostagem)
        {
            postagem = processoAdmPostagem;
            processoAdmPostagemID = postagem.ProcessoAdmPostagemID;
            return this;
        }

        internal AnuidadeCobrancaDocumento Criar()
        {
            return new AnuidadeCobrancaDocumento
            {
                AnuidadeCobranca = _anuidadeCobranca,
                ProcessoAdmDocumento = _processoAdmDocumento,
                Postagem =  postagem,
                ProcessoAdmPostagemID = processoAdmPostagemID,
                AnuidadeCobrancaDocumentoID = _anuidadeCobrancaDocumentoID,
                AnuidadeCobrancaID = _anuidadeCobrancaID,
                TipoDocumentoValorID = _tipoDocumentoValorID,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                TipoAssinaturaDocumentoValorID = _tipoAssinaturaDocumentoValorID,
                UsuarioAssinatura = _usuarioAssinatura,
                UsuarioAssinaturaID = _usuarioAssinaturaID
            };
        }
    }
}