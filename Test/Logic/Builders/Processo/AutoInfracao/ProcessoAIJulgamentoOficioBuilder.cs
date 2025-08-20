namespace Test.Logic.Builders.Processo.AutoInfracao
{
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.AutoInfracao.Julgamento;

    internal class ProcessoAIJulgamentoOficioBuilder
    {
        private int _processoAIJulgamentoOficioID;
        private int _processoAIJulgamentoID;
        private int _processoAdmDocumentoID;
        private long _protocoloID;
        private int? _usuarioDeveAssinarID;
        private int _usuarioCadastroID;
        private ETipoAssinaturaDocumento? _tipoAssinaturaValorID;
        private ProcessoAIJulgamento _processoAIJulgamento;
        private Protocolo _protocolo;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private Usuario _usuarioDeveAssinar;

        internal static ProcessoAIJulgamentoOficioBuilder CriarUmNovoProcessoAIJulgamentoOficio()
        {
            return new ProcessoAIJulgamentoOficioBuilder();
        }

        internal ProcessoAIJulgamentoOficioBuilder ComProcessoAIJulgamentoOficioID(int processoAIJulgamentoOficioID)
        {
            _processoAIJulgamentoOficioID = processoAIJulgamentoOficioID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComProcessoAIJulgamentoID(int processoAIJulgamentoID)
        {
            _processoAIJulgamentoID = processoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComProcessoAIJulgamento(ProcessoAIJulgamento processoAIJulgamento)
        {
            _processoAIJulgamento = processoAIJulgamento;
            _processoAIJulgamentoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComProtocoloID(long protocoloID)
        {
            _protocoloID = protocoloID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComProtocolo(Protocolo protocolo)
        {
            _protocolo = protocolo;
            _protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComUsuarioDeveAssinarID(int usuarioDeveAssinarID)
        {
            _usuarioDeveAssinarID = usuarioDeveAssinarID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComUsuarioDeveAssinar(Usuario usuarioDeveAssinar)
        {
            _usuarioDeveAssinar = usuarioDeveAssinar;
            _usuarioDeveAssinarID = usuarioDeveAssinar.UsuarioID;
            return this;
        }

        internal ProcessoAIJulgamentoOficioBuilder ComTipoAssinatura(ETipoAssinaturaDocumento tipoAssinaturaValorID)
        {
            _tipoAssinaturaValorID = tipoAssinaturaValorID;
            return this;
        }

        internal ProcessoAIJulgamentoOficio Criar()
        {
            return new ProcessoAIJulgamentoOficio
            {
                UsuarioDeveAssinarID = _usuarioDeveAssinarID,
                TipoAssinaturaValorID = _tipoAssinaturaValorID,
                ProcessoAIJulgamento = _processoAIJulgamento,
                ProcessoAdmDocumento = _processoAdmDocumento,
                Protocolo = _protocolo,
                ProtocoloID = _protocoloID,
                ProcessoAIJulgamentoID = _processoAIJulgamentoID,
                ProcessoAIJulgamentoOficioID = _processoAIJulgamentoOficioID,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                UsuarioDeveAssinar = _usuarioDeveAssinar,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}