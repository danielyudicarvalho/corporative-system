namespace Test.Logic.Builders.DividaAtiva
{
    using System;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Domain.Logic.Entities.Processo.Administrativo.Postagem;
    public class DividaAtivaNotificacaoInscricaoBuilder
    {

        private int dividaAtivaNotificacaoInscricaoID;
        private int? processoAdmPostagemID;
        private DateTime dataEmissao;
        private int? processoAdmDocumentoID;
        private int enderecoCorrespondenciaID;
        private long protocoloID;
        private DividaAtivaCobranca cobranca;
        private ProcessoAdmPostagem processoAdmPostagem;
        private ProcessoAdmDocumento processoAdmDocumento;
        private Endereco enderecoCorrespondencia;
        private Protocolo protocolo;


        public static DividaAtivaNotificacaoInscricaoBuilder CriarUmaNovaNotificacaoDeInscricao()
        {
            return new DividaAtivaNotificacaoInscricaoBuilder();
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComDividaAtivaNotificacaoInscricaoID(int dividaAtivaNotificacaoInscricaoID)
        {
            this.dividaAtivaNotificacaoInscricaoID = dividaAtivaNotificacaoInscricaoID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComEnderecoCorrespondenciaID(int enderecoCorrespondenciaID)
        {
            this.enderecoCorrespondenciaID = enderecoCorrespondenciaID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComEnderecoCorrespondencia(Endereco enderecoCorrespondencia)
        {
            this.enderecoCorrespondencia = enderecoCorrespondencia;
            enderecoCorrespondenciaID = enderecoCorrespondencia.EnderecoID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            this.processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            this.processoAdmDocumento = processoAdmDocumento;
            processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComProtocoloID(long protocoloID)
        {
            this.protocoloID = protocoloID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComProtocolo(Protocolo protocolo)
        {
            this.protocolo = protocolo;
            protocoloID = protocolo.ProtocoloID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComProcessoAdmPostagemID(int processoAdmPostagemID)
        {
            this.processoAdmPostagemID = processoAdmPostagemID;
            return this;
        }

        internal DividaAtivaNotificacaoInscricaoBuilder ComProcessoAdmPostagem(ProcessoAdmPostagem processoAdmPostagem)
        {
            this.processoAdmPostagem = processoAdmPostagem;
            processoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;
            return this;
        }
        internal DividaAtivaNotificacaoInscricaoBuilder ComDataEmissao(DateTime dataEmissao)
        {
            this.dataEmissao = dataEmissao;
            return this;
        }

      
        internal DividaAtivaNotificacaoInscricaoBuilder ComCobranca(DividaAtivaCobranca dividaAtivaCobranca)
        {
            cobranca = dividaAtivaCobranca;
            return this;
        }


        public DividaAtivaNotificacaoInscricao Criar()
        {
            return new DividaAtivaNotificacaoInscricao
            {
                DividaAtivaNotificacaoInscricaoID = dividaAtivaNotificacaoInscricaoID,
                ProcessoAdmDocumentoID = processoAdmDocumentoID,
                DataEmissao = dataEmissao,
                ProcessoAdmPostagemID = processoAdmPostagemID,
                EnderecoCorrespondenciaID = enderecoCorrespondenciaID,
                Cobranca = cobranca,
                ProcessoAdmDocumento = processoAdmDocumento,
                ProcessoAdmPostagem = processoAdmPostagem,
                EnderecoCorrespondencia = enderecoCorrespondencia,
                Protocolo =  protocolo,
                ProtocoloID = protocoloID
            };
        }
    }
}
