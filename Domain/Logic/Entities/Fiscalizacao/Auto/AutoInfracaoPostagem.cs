namespace Domain.Logic.Entities.Fiscalizacao.Auto
{
    using Commons.Util;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;

    public partial class AutoInfracao
    {
        public bool PodeInformarAR => EstaComASituacao(ObterSituacoesQuePermitemPostagem()) && SituacaoPostagemValorID != ESituacaoPostagem.ENVIADO_AOS_CORREIOS;
        public bool PodeReceberAR => SituacaoPostagemValorID == ESituacaoPostagem.ENVIADO_AOS_CORREIOS;


        public ESituacaoAutoInfracao[] ObterSituacoesQuePermitemPostagem() 
        {
           return new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA, ESituacaoAutoInfracao.GERAR_PROCESSO };
           
        }

        public bool PodeCancelarNumeroAR()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeCancelarNumeroAR();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void VerificaSePodeCancelarNumeroAR()
        {
           
            if (!EstaComASituacao(ObterSituacoesQuePermitemPostagem()))
            {
                AdicionarQuebraDeRegra($"Só é permitido cancelar número AR de AI com as seguintes situações: {string.Join(",", ObterSituacoesQuePermitemPostagem().Select(s => s.Descricao()))}!");
                return;
            }

            if (SituacaoPostagemValorID == ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR) return;

            AdicionarQuebraDeRegra($"Só é permitido cancelar número AR de AI com a situação de postagem {ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR.Descricao()}!");
        }

        public void CancelarNumeroAR(int usuarioID)
        {
            VerificaSePodeCancelarNumeroAR();
            if (!EhValido) return;

            ControlePostagemAutoInfracaoID = null;
            AtribuirSituacaoPostagem(ESituacaoPostagem.NÃO_POSTADO, usuarioID);
        }

        public void VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem[] situacoes)
        {
            if (situacoes.Contains(SituacaoPostagemValorID)) return;

            AdicionarQuebraDeRegra($"A situação da postagem não é {string.Join(", ",situacoes.Select(x=>x.Descricao()))}!");
        }


        public void VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem situacaoPostagemValorID)
        {
            if (SituacaoPostagemValorID == situacaoPostagemValorID) return;

            AdicionarQuebraDeRegra($"A situação da postagem não é {situacaoPostagemValorID.Descricao()}!");
        }

        public bool PodeInformarDevolucaoARRecebido()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeInformarDevolucaoARRecebido();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void VerificaSePodeInformarDevolucaoARRecebido()
        {
            VerificaSeEstaComSituacaoDePostagem(ESituacaoPostagem.RECEBIDO_AR);
        }

        public void AtribuirSituacaoPostagem(ESituacaoPostagem situacaoPostagemValorID, int usuarioID)
        {
            SituacaoPostagemValorID = situacaoPostagemValorID;
            AtribuirDataUsuarioAtualizacao(usuarioID);
        }

        public void VerificaSePodePublicarEmDiarioOficial()
        {
            VerificaSeEstaComSituacaoDePostagem(new []{ ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA, ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO });

            VerificaSeEstaComSituacao(ObterSituacoesQuePermitemPostagem());
        }

        public void VerificaSePodeInformarNumeroAR()
        {

            VerificaSeEstaComSituacao(ObterSituacoesQuePermitemPostagem());

            if (SituacaoPostagemValorID != ESituacaoPostagem.ENVIADO_AOS_CORREIOS) return;

            AdicionarQuebraDeRegra($"Não é permitido informar AR para postagens com a situação {ESituacaoPostagem.ENVIADO_AOS_CORREIOS.Descricao()}!");

        }

        public void PublicarEmDiarioOficial(int publicacaoDiarioOficialID,  int usuarioID) 
        { 
            VerificaSePodePublicarEmDiarioOficial();

            if (!EhValido) return;

            SituacaoPostagemValorID = ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL;
            PublicacaoDiarioOficialID = publicacaoDiarioOficialID;

            AdicionarHistorico(ConstantTypes.Fiscalizacao.EAcaoAutoInfracao.ATUALIZAÇÃO_DA_SITUAÇÃO_DA_POSTAGEM,usuarioID);

        }


    }
}