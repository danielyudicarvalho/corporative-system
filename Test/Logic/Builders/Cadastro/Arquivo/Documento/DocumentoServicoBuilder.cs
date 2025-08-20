namespace Test.Logic.Builders.Cadastro.Arquivo.Documento
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;

    internal class DocumentoServicoBuilder
    {
        private int _documentoServicoID;
        private int _documentoID;
        private int _servicoID;
        private ESituacao _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private Documento _documento;
        private Servico _servico;

        internal static DocumentoServicoBuilder CriarUmNovoMetadado()
        {
            return new DocumentoServicoBuilder();
        }

        internal DocumentoServicoBuilder ComDocumentoServicoID(int metadadoID)
        {
            _documentoServicoID = metadadoID;
            return this;
        }

        internal DocumentoServicoBuilder ComDocumentoID(int documentoID)
        {
            _documentoID = documentoID;
            return this;
        }

        internal DocumentoServicoBuilder ComDocumento(Documento documento)
        {
            _documento = documento;
            _documentoID = documento.DocumentoID;
            return this;
        }

        internal DocumentoServicoBuilder ComServico(Servico servico)
        {
            _servico = servico;
            _servicoID = servico.ServicoID;
            return this;
        }

        internal DocumentoServicoBuilder ComServicoID(int servicoID)
        {
            _servicoID = servicoID;
            return this;
        }

        internal DocumentoServicoBuilder ComSituacao(ESituacao situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DocumentoServicoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DocumentoServicoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DocumentoServicoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DocumentoServicoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DocumentoServico Criar()
        {
            return new DocumentoServico
            {
                Documento = _documento,
                DocumentoID = _documentoID,
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                DocumentoServicoID = _documentoServicoID,
                ServicoID = _servicoID,
                Servico = _servico,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID
            };
        }
    }
}