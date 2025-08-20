namespace Test.Logic.Builders.Cadastro.Arquivo.Documento
{
    using System;
    using System.Collections.Generic;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;

    internal class DocumentoBuilder
    {
        private int _documentoID;
        private string _descricao;
        private bool _eHAutomatico;
        private ETipoDocumentoAutomatico _tipoDocumentoAutomaticoValorID;
        private ESituacaoDocumento _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private readonly List<Metadado> _metadados = new List<Metadado>();
        private readonly List<DocumentoServico> _servicos = new List<DocumentoServico>();

        internal static DocumentoBuilder CriarUmNovoDocumento()
        {
            return new DocumentoBuilder();
        }

        internal DocumentoBuilder ComDocumentoID(int documentoID)
        {
            _documentoID = documentoID;
            return this;
        }

        internal DocumentoBuilder ComDescricao(string descricao)
        {
            _descricao = descricao;
            return this;
        }

        internal DocumentoBuilder Automatico()
        {
            _eHAutomatico = true;
            return this;
        }

        internal DocumentoBuilder ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico tipoDocumentoAutomaticoValorID)
        {
            _tipoDocumentoAutomaticoValorID = tipoDocumentoAutomaticoValorID;
            return this;
        }

        internal DocumentoBuilder ComSituacao(ESituacaoDocumento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal DocumentoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal DocumentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal DocumentoBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal DocumentoBuilder AdicionarMetadadao(Metadado metadado)
        {
            _metadados.Add(metadado);
            return this;
        }

        internal DocumentoBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal DocumentoBuilder AdicionarServico(DocumentoServico servico)
        {
            _servicos.Add(servico);
            return this;
        }

        internal Documento Criar()
        {
            return new Documento
            {
                DataAtualizacao = _dataAtualizacao,
                DataCadastro = _dataCadastro,
                Descricao = _descricao,
                EhAutomatico = _eHAutomatico,
                TipoDocumentoAutomaticoValorID = _tipoDocumentoAutomaticoValorID,
                DocumentoID = _documentoID,
                Metadados = _metadados,
                SituacaoValorID = _situacaoValorID,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                UsuarioCadastroID = _usuarioCadastroID,
                Servicos = _servicos
            };
        }
    }
}