namespace Test.Logic.Builders.DividaAtiva
{
    using System;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.DividaAtiva;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    public class DividaAtivaTermoInscricaoBuilder
    {
        private int dividaAtivaTermoInscricaoID;
        private int dividaAtivaLivroID ;
        private int usuarioAssinadorID ;
        private long protocoloID ;
        private DateTime dataEmissao ;
        private int processoAdmDocumentoID ;
        private int enderecoCorrespondenciaID ;
        private  Protocolo protocolo ;
        private  DividaAtivaCobranca cobranca ;
        private  ProcessoAdmDocumento processoAdmDocumento ;
        private  DividaAtivaLivro livro ;
        private  Endereco enderecoCorrespondencia ;
        private  Usuario usuarioAssinador ;

        public static DividaAtivaTermoInscricaoBuilder CriarNovoTermo()
        {
            return new DividaAtivaTermoInscricaoBuilder();
        }

        public DividaAtivaTermoInscricaoBuilder ComDividaAtivaTermoInscricaoID(int dividaAtivaTermoInscricaoID)
        {
            this.dividaAtivaTermoInscricaoID = dividaAtivaTermoInscricaoID;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComDividaAtivaLivroID(int dividaAtivaLivroID)
        {
            this.dividaAtivaLivroID = dividaAtivaLivroID;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComDividaAtivaLivro(DividaAtivaLivro livro)
        {
            dividaAtivaLivroID = livro.DividaAtivaLivroID;
            this.livro = livro;
            return this;
        }


        public DividaAtivaTermoInscricaoBuilder ComUsuarioAssinadorID(int usuarioAssinadorID)
        {
            this.usuarioAssinadorID = usuarioAssinadorID;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComUsuarioAssinador(Usuario usuario)
        {
            usuarioAssinadorID = usuario.UsuarioID;
            usuarioAssinador = usuario;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComProtocoloID(long protocoloID)
        {
            this.protocoloID = protocoloID;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComProtocolo(Protocolo protocolo)
        {
            protocoloID = protocolo.ProtocoloID;
            this.protocolo = protocolo;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComDataEmissao(DateTime dataEmissao)
        {
            this.dataEmissao = dataEmissao;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComProcessoAdmDocumentoID(int processoAdmDocumentoID)
        {
            this.processoAdmDocumentoID = processoAdmDocumentoID;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComProcessoAdmDocumento(ProcessoAdmDocumento processoAdmDocumento)
        {
            processoAdmDocumentoID = processoAdmDocumento.ProcessoAdmDocumentoID;
            this.processoAdmDocumento = processoAdmDocumento;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComCobranca(DividaAtivaCobranca cobranca)
        {
            this.cobranca = cobranca;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComEnderecoCorrespondenciaID(int enderecoCorrespondenciaID)
        {
            this.enderecoCorrespondenciaID = enderecoCorrespondenciaID;
            return this;
        }

        public DividaAtivaTermoInscricaoBuilder ComEnderecoCorrespondencia(Endereco endereco)
        {
            enderecoCorrespondenciaID = endereco.EnderecoID;
            enderecoCorrespondencia = endereco;
            return this;
        }
        public DividaAtivaTermoInscricao Criar()
        {
            return new DividaAtivaTermoInscricao
            {
                DividaAtivaTermoInscricaoID =  dividaAtivaTermoInscricaoID,
                DividaAtivaLivroID =  dividaAtivaLivroID,
                UsuarioAssinadorID =  usuarioAssinadorID,
                ProtocoloID = protocoloID,
                DataEmissao = dataEmissao,
                ProcessoAdmDocumentoID = processoAdmDocumentoID,
                EnderecoCorrespondenciaID = enderecoCorrespondenciaID,
                Protocolo = protocolo,
                Cobranca = cobranca,
                ProcessoAdmDocumento = processoAdmDocumento,
                Livro = livro,
                EnderecoCorrespondencia = enderecoCorrespondencia,
                UsuarioAssinador = usuarioAssinador
            };
        }
    }


}
