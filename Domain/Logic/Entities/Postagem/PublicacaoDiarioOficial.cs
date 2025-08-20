namespace Domain.Logic.Entities.Postagem
{
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Postagem;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class PublicacaoDiarioOficial : BaseEntity
    {
        public PublicacaoDiarioOficial() { }

        public PublicacaoDiarioOficial(PublicacaoDiarioOficial publicacaoDiarioOficial, int usuarioID)
        {

            TipoPublicacaoDiarioOficialValorID = publicacaoDiarioOficial.TipoPublicacaoDiarioOficialValorID;
            TipoDocumentoValorID = publicacaoDiarioOficial.TipoDocumentoValorID;
            DataPublicacao = publicacaoDiarioOficial.DataPublicacao;
            Edicao = publicacaoDiarioOficial.Edicao;
            Secao = publicacaoDiarioOficial.Secao;
            Pagina = publicacaoDiarioOficial.Pagina;
            Link = publicacaoDiarioOficial.Link;

            SituacaoValorID = ESituacaoPublicacaoDiarioOficial.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;

        }

        public int PublicacaoDiarioOficialID { get; set; }
        public ETipoPublicacaoDiarioOficial TipoPublicacaoDiarioOficialValorID { get; set; }
        public ETipoDocumentoDiarioOficial TipoDocumentoValorID { get; set; }
        public DateTime DataPublicacao { get; set; }
        public int Edicao { get; set; }
        public int Secao { get; set; }
        public int Pagina { get; set; }
        public string Link { get; set; }
        public ESituacaoPublicacaoDiarioOficial SituacaoValorID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual ICollection<AutoInfracao> AutosDeInfracao { get; set; } = new List<AutoInfracao>();



        public void VerificaSeEstaComSituacao(ESituacaoPublicacaoDiarioOficial situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação não é {situacao.Descricao()}");
        }


        public void VerificaSeTipoDeDocumentoEh(ETipoDocumentoDiarioOficial tipoDocumento)
        {
            if (TipoDocumentoValorID == tipoDocumento) return;

            AdicionarQuebraDeRegra($"O Tipo de documento não é {tipoDocumento.Descricao()}!");
        }

        public void VerificaSePodeVincularAutoDeInfracao()
        {
            VerificaSeTipoDeDocumentoEh(ETipoDocumentoDiarioOficial.Auto_de_Infração);

            VerificaSeEstaComSituacao(ESituacaoPublicacaoDiarioOficial.ATIVO);
        }

        public void VerificaSePodeAdicionarAutoDeInfracao(AutoInfracao autoInfracao)
        {
            if (AutosDeInfracao.Any(x => x.AutoInfracaoID == autoInfracao.AutoInfracaoID))
            {
                AdicionarQuebraDeRegra($"O AI {autoInfracao.Protocolo.ProtocoloFormatado} já foi adicionado!");
                return;
            }

            VerificaSePodeVincularAutoDeInfracao();

            autoInfracao.VerificaSePodePublicarEmDiarioOficial();
            if (!autoInfracao.EhValido)
                AdicionarQuebrasDeRegra(autoInfracao.ObterMensagens());
        }


        public void AdicionarAutoDeInfracao(AutoInfracao autoInfracao, int usuarioID)
        {
            VerificaSePodeAdicionarAutoDeInfracao(autoInfracao);

            if (!EhValido) return;

            AutosDeInfracao.Add(autoInfracao);
            autoInfracao.PublicarEmDiarioOficial(PublicacaoDiarioOficialID, usuarioID);

            if (autoInfracao.EhValido) return;

            AdicionarQuebrasDeRegra(autoInfracao.ObterMensagens());

        }

        public override bool EstadoValido()
        {
            if (TipoPublicacaoDiarioOficialValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo de publicação!");

            if (TipoDocumentoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o tipo de documento!");

            if (Edicao <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a ediçao!");

            if (Secao <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a seção!");

            if (Pagina <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a página!");

            if (string.IsNullOrWhiteSpace(Link))
                AdicionarQuebraDeRegra("Obrigatório informar o link!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }
    }
}
