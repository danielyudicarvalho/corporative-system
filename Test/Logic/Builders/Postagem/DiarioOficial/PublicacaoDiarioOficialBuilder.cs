using Domain.Logic.ConstantTypes.Postagem;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using Domain.Logic.ConstantTypes;
using Domain.Logic.Entities.Fiscalizacao.Auto;
using System;
using System.Collections.Generic;
using Domain.Logic.Entities.Postagem;

namespace Test.Logic.Builders.Postagem.DiarioOficial
{
    public class PublicacaoDiarioOficialBuilder
    {
        private int publicacaoDiarioOficialID;
        private ETipoPublicacaoDiarioOficial tipoPublicacaoDiarioOficialValorID;
        private ETipoDocumentoDiarioOficial tipoDocumentoValorID;
        private DateTime dataPublicacao;
        private int edicao;
        private int secao;
        private int pagina;
        private string link;
        private ESituacaoPublicacaoDiarioOficial situacaoValorID;
        private int? sumarioAnexoID;
        private DateTime dataCadastro;
        private int usuarioCadastroID;
        private DateTime? dataAtualizacao;
        private int? usuarioAtualizacaoID;
        //private SumarioAnexo sumarioAnexo;
        //private Usuario usuarioCadastro;
        //private Usuario usuarioAtualizacao;
        private readonly IList<AutoInfracao> autosDeInfracao = new List<AutoInfracao>();


        public static PublicacaoDiarioOficialBuilder CriarUmaNovaPublicacaoEmDiarioOficial() 
        {
            return new PublicacaoDiarioOficialBuilder();
        }

        public PublicacaoDiarioOficialBuilder ComPublicacaoDiarioOficialID(int publicacaoDiarioOficialID) 
        {
            this.publicacaoDiarioOficialID = publicacaoDiarioOficialID;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComTipoPublicacaoDiarioOficialValorID(ETipoPublicacaoDiarioOficial tipoPublicacaoDiarioOficialValorID)
        {
            this.tipoPublicacaoDiarioOficialValorID = tipoPublicacaoDiarioOficialValorID;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComTipoDocumentoValorID(ETipoDocumentoDiarioOficial tipoDocumentoValorID)
        {
            this.tipoDocumentoValorID = tipoDocumentoValorID;
            return this;
        }


        public PublicacaoDiarioOficialBuilder ComDataPublicacao(DateTime dataPublicacao)
        {
            this.dataPublicacao = dataPublicacao;
            return this;
        }


        public PublicacaoDiarioOficialBuilder ComEdicao(int edicao)
        {
            this.edicao = edicao;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComSecao(int secao)
        {
            this.secao = secao;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComPagina(int pagina)
        {
            this.pagina = pagina;
            return this;
        }
        public PublicacaoDiarioOficialBuilder ComLink(string link)
        {
            this.link = link;
            return this;
        }
        public PublicacaoDiarioOficialBuilder ComSituacaoValorID(ESituacaoPublicacaoDiarioOficial situacaoValorID)
        {
            this.situacaoValorID = situacaoValorID;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComSumarioAnexoID(int sumarioAnexoID)
        {
            this.sumarioAnexoID = sumarioAnexoID;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComDataCadastro(DateTime dataCadastro)
        {
            this.dataCadastro = dataCadastro;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComUsuarioCadastroID(int usuarioCadastroID)
        {
            this.usuarioCadastroID = usuarioCadastroID;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComDataAtualizacao(DateTime dataAtualizacao)
        {
            this.dataAtualizacao = dataAtualizacao;
            return this;
        }

        public PublicacaoDiarioOficialBuilder ComUsuarioAtualizacaoID(int usuarioAtualizacaoID)
        {
            this.usuarioAtualizacaoID = usuarioAtualizacaoID;
            return this;
        }

        public PublicacaoDiarioOficialBuilder AicionarAutoInfracao(AutoInfracao autoInfracao)
        {
            autosDeInfracao.Add(autoInfracao);
            return this;
        }

        public PublicacaoDiarioOficial Criar() 
        {
            return new PublicacaoDiarioOficial
            {
                PublicacaoDiarioOficialID = publicacaoDiarioOficialID,
                TipoPublicacaoDiarioOficialValorID = tipoPublicacaoDiarioOficialValorID,
                TipoDocumentoValorID =tipoDocumentoValorID,
                DataPublicacao = dataPublicacao,
                Edicao = edicao,
                Secao = secao,
                Pagina = pagina,
                Link = link,
                SituacaoValorID = situacaoValorID,
                SumarioAnexoID = sumarioAnexoID,
                DataCadastro = dataCadastro,
                UsuarioCadastroID  =    usuarioCadastroID,
                DataAtualizacao = dataAtualizacao,
                UsuarioAtualizacaoID  = usuarioAtualizacaoID,
                AutosDeInfracao = autosDeInfracao,
            };
        }
    }
}
