namespace Test.Logic.Builders.Processo.Administrativo
{
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using System;

    internal class ProcessoAdmDocumentoMetadadoBuilder
    {
        private int processoAdmDocumentoMetadadoID;
        private int processoAdmDocumentoID;
        private int metadadoID;
        private string texto;
        private DateTime? data;
        private bool? logico;
        private int? inteiro;
        private decimal? decimal_;
        private ProcessoAdmDocumento documento;
        private Metadado metadado;
        internal static ProcessoAdmDocumentoMetadadoBuilder CriarUmNovoProcessoAdmDocumentoMetadadoBuilder()
        {
            return new ProcessoAdmDocumentoMetadadoBuilder();
        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            this.processoAdmDocumentoID = processoAdmDocumentoID;
            return this;

        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComProcessoAdmDocumentoMetadadoID(int processoAdmDocumentoMetadadoID)
        {
            this.processoAdmDocumentoMetadadoID = processoAdmDocumentoMetadadoID;
            return this;

        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComMetadadoID(int metadadoID)
        {
            this.metadadoID = metadadoID;
            return this;
        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComTexto(string texto)
        {
            this.texto = texto;
            return this;
        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComData(DateTime data)
        {
            this.data = data;
            return this;

        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComLogico(bool logico)
        {
            this.logico = logico;
            return this;
        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComDecimal(decimal decimal_)
        {
            this.decimal_ = decimal_;
            return this;

        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComInteiro(int inteiro)
        {
            this.inteiro = inteiro;
            return this;
        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComDocumento(ProcessoAdmDocumento documento)
        {

            this.documento = documento;
            processoAdmDocumentoID = documento.ProcessoAdmDocumentoID;
            return this;

        }

        internal ProcessoAdmDocumentoMetadadoBuilder ComMetadado(Metadado metadado)
        {
            this.metadado = metadado;
            metadadoID = metadado.MetadadoID;
            return this;
        }

        internal ProcessoAdmDocumentoMetadado Criar()
        {

            return new ProcessoAdmDocumentoMetadado
            {
                ProcessoAdmDocumentoID = processoAdmDocumentoID,
                ProcessoAdmDocumentoMetadadoID = processoAdmDocumentoMetadadoID,
                MetadadoID = metadadoID,
                Texto = texto,
                Data = data,
                Logico = logico,
                Inteiro = inteiro,
                Decimal = decimal_,
                Documento = documento,
                Metadado = metadado
            };
        }
    }
}