namespace Test.Logic.Builders.Processo.Administrativo
{
    using Castle.Components.DictionaryAdapter;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;

    internal class ProcessoAdmDocumentoBuilder
    {
        private int _processoAdmDocumentoID;
        private int processoAdministrativoOrigemID;
        private int _processoAdministrativoID;
        private int? _documentoID;
        private int? _sumarioAnexoID;
        private string _titulo;
        private string _texto;
        private int _areaCadastroID;
        private ESituacaoProcessoAdmDocumento _situacaoValorID;
        private int _usuarioCadastroID;
        private DateTime _dataCadastro;
        private DateTime? _dataAssinatura;
        private int? _usuarioAtualizacaoID;
        private DateTime? _dataAtualizacao;
        private int? processoAdmVolumeID;

        private Anexo _anexo;
        private Documento _documento;
        private Area _areaCadastro;
        private SumarioAnexo _sumarioAnexo;
        private ProcessoAdministrativo _processoAdministrativo;
        private readonly List<ProcessoAdmDocumentoMetadado> _metadados = new EditableList<ProcessoAdmDocumentoMetadado>();
        private readonly List<ProcessoAdmControleAssinatura> _assinaturas = new List<ProcessoAdmControleAssinatura>();
        private readonly List<ProcessoAdmDocumentoCiencia> _ciencias = new List<ProcessoAdmDocumentoCiencia>();

        internal static ProcessoAdmDocumentoBuilder CriarUmNovoProcessoAdmDocumento()
        {
            return new ProcessoAdmDocumentoBuilder();
        }

        internal ProcessoAdmDocumentoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            _processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComProcessoAdministrativoID(int processoAdministrativoID)
        {
            _processoAdministrativoID = processoAdministrativoID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComProcessoAdministrativo(ProcessoAdministrativo processoAdministrativo)
        {
            _processoAdministrativo = processoAdministrativo;
            _processoAdministrativoID = processoAdministrativo.ProcessoAdministrativoID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComDocumentoID(int? documentoID)
        {
            _documentoID = documentoID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComDocumento(Documento documento)
        {
            _documentoID = documento.DocumentoID;
            _documento = documento;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComSumarioAnexoID(int? sumarioAnexoID)
        {
            _sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComProcessoAdmVolumeID(int processoAdmVolumeID)
        {
            this.processoAdmVolumeID = processoAdmVolumeID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComSumarioAnexo(SumarioAnexo sumarioAnexo)
        {
            _sumarioAnexo = sumarioAnexo;
            _sumarioAnexoID = sumarioAnexo.SumarioAnexoID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComAnexo(Anexo anexo)
        {
            _anexo = anexo;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComTitulo(string titulo)
        {
            _titulo = titulo;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComTexto(string texto)
        {
            _texto = texto;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComSituacao(ESituacaoProcessoAdmDocumento situacaoValorID)
        {
            _situacaoValorID = situacaoValorID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            _usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComDataCadastro(DateTime dataCadastro)
        {
            _dataCadastro = dataCadastro;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComDataAtualizacao(DateTime? dataAtualizacao)
        {
            _dataAtualizacao = dataAtualizacao;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComUsuarioAtualizacaoID(int? usuarioAtualizacaoID)
        {
            _usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder AdicionarMetadado(ProcessoAdmDocumentoMetadado metadado)
        {
            _metadados.Add(metadado);
            return this;
        }

        internal ProcessoAdmDocumentoBuilder AdicionarControleAssinatura(ProcessoAdmControleAssinatura controleAssinatura)
        {
            _assinaturas.Add(controleAssinatura);
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComAreaCadastroID(int areaCadastroID)
        {
            _areaCadastroID = areaCadastroID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComAreaCadastro(Area areaCadastro)
        {
            _areaCadastro = areaCadastro;
            _areaCadastroID = areaCadastro.AreaID;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComDataAssinatura(DateTime dataAssinatura)
        {
            _dataAssinatura = dataAssinatura;
            return this;
        }

        internal ProcessoAdmDocumentoBuilder AdicionarCiencia(ProcessoAdmDocumentoCiencia processoAdmDocumentoCiencia)
        {
            _ciencias.Add(processoAdmDocumentoCiencia);
            return this;
        }

        internal ProcessoAdmDocumentoBuilder ComProcessoAdministrativoOrigemID(int processoAdministrativoOrigemID)
        {
            this.processoAdministrativoOrigemID = processoAdministrativoOrigemID;
            return this;
        }


        internal ProcessoAdmDocumento Criar()
        {
            return new ProcessoAdmDocumento
            {
                ProcessoAdmDocumentoID = _processoAdmDocumentoID,
                ProcessoAdministrativoID = _processoAdministrativoID,
                Processo = _processoAdministrativo,
                DataAssinatura = _dataAssinatura,
                DocumentoID = _documentoID,
                SumarioAnexoID = _sumarioAnexoID,
                SumarioAnexo = _sumarioAnexo,
                Titulo = _titulo,
                Texto = _texto,
                SituacaoValorID = _situacaoValorID,
                UsuarioCadastroID = _usuarioCadastroID,
                DataCadastro = _dataCadastro,
                DataAtualizacao = _dataAtualizacao,
                UsuarioAtualizacaoID = _usuarioAtualizacaoID,
                Anexo = _anexo,
                Documento = _documento,
                Metadados = _metadados,
                AreaCadastroID = _areaCadastroID,
                AreaCadastro = _areaCadastro,
                Assinaturas = _assinaturas,
                Ciencias = _ciencias,
                ProcessoAdministrativoOrigemID = processoAdministrativoOrigemID,
                ProcessoAdmVolumeID = processoAdmVolumeID
            };
        }
    }
}