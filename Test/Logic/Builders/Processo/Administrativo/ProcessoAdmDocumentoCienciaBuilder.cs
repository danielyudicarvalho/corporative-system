namespace Test.Logic.Builders.Processo.Administrativo
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Autenticacao;

    internal class ProcessoAdmDocumentoCienciaBuilder
    {
        private int _processoAdmDocumentoCienciaID;
        private int _processoAdmDocumentoID;
        private int _areaCadastroID;
        private int? _areaNotificadaID;
        private int? _usuarioVistoID;
        private DateTime? _dataVisto;
        private int? _usuarioNotificadoID;
        private ESituacaoProcessoAdmDocumentoCiencia _situacaoValorID;
        private ProcessoAdmDocumento _processoAdmDocumento;
        private Area _areaNotificada;
        private Area _areaCadastro;
        private Usuario _usuarioVisto;
        private Usuario _usuarioNotificado;

        internal static ProcessoAdmDocumentoCienciaBuilder CriarUmaNovoProcessoAdmDocumentoCiencia()
        {
            return new ProcessoAdmDocumentoCienciaBuilder();
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComProcessoAdmDocumentoCienciaID(int processoAdmDocumentoCienciaID)
        {
            _processoAdmDocumentoCienciaID = processoAdmDocumentoCienciaID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            _processoAdmDocumento = processoAdmDocumento;
            _processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComAreaNotificadaID(int areaNotificadaID)
        {
            _areaNotificadaID = areaNotificadaID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComAreaNotificada(Area areaNotificada)
        {
            _areaNotificada = areaNotificada;
            _areaNotificadaID = areaNotificada.AreaID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComUsuarioVistoID(int usuarioVistoID)
        {
            _usuarioVistoID = usuarioVistoID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComUsuarioVisto(Usuario usuarioVisto)
        {
            _usuarioVisto = usuarioVisto;
            _usuarioVistoID = usuarioVisto.UsuarioID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComDataVisto(DateTime dataVisto)
        {
            _dataVisto = dataVisto;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComUsuarioNotificadoID(int usuarioNotificadoID)
        {
            _usuarioNotificadoID = usuarioNotificadoID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComUsuarioNotificado(Usuario usuarioNotificado)
        {
            _usuarioNotificado = usuarioNotificado;
            _usuarioNotificadoID = usuarioNotificado.UsuarioID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComSituacao(ESituacaoProcessoAdmDocumentoCiencia situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComAreaCadastroID(int areaCadastroID)
        {
            _areaCadastroID = areaCadastroID;
            return this;
        }

        internal ProcessoAdmDocumentoCienciaBuilder ComAreaCadastro(Area areaCadastro)
        {
            _areaCadastro = areaCadastro;
            _areaCadastroID = areaCadastro.AreaID;
            return this;
        }

        internal ProcessoAdmDocumentoCiencia Criar()
        {
            return new ProcessoAdmDocumentoCiencia
            {
                ProcessoAdmDocumentoCienciaID = _processoAdmDocumentoCienciaID,
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                ProcessoAdmDocumento = _processoAdmDocumento,
                AreaCadastroID = _areaCadastroID,
                AreaCadastro = _areaCadastro,
                AreaNotificadaID = _areaNotificadaID,
                AreaNotificada = _areaNotificada,
                UsuarioVistoID = _usuarioVistoID,
                UsuarioVisto = _usuarioVisto,
                DataVisto = _dataVisto,
                UsuarioNotificadoID = _usuarioNotificadoID,
                UsuarioNotificado = _usuarioNotificado,
                SituacaoValorID = _situacaoValorID
            };
        }
    }
}