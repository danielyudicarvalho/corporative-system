namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using System;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Collections.Generic;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public bool PodeSerSubstituidaParaCorrecao()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO);
            if (EhValido) return true;

            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            EhValido = true;
            return false;
        }

        public DiariaSolicitacao SubstituirParaCorrigir(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO);
            if (!EhValido) return null;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.SUBSTITUÍDA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioID);
            if (!EhValido) return null;

            var solicitacao = Copiar(usuarioID);

            solicitacao.DiariaSolicitacaoOrigemCopiaID = null;
            solicitacao.SolicitacaoOrigemCopia = null;
            solicitacao.Id = Guid.NewGuid();

            solicitacao.DiariaSolicitacaoPaiID = DiariaSolicitacaoID;
            solicitacao.SolicitacaoPai = this;
            solicitacao.Anexos = AnexosAtivos.Where(a => a.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Anexo).Select(a => a.Clonar()).ToList();

            foreach (var anexo in solicitacao.Anexos)
                anexo.ConfigurarCamposInsercao(ESituacaoDiariaSolicitacaoSumarioAnexo.PENDENTE, usuarioID);

            return solicitacao;
        }
    }
}