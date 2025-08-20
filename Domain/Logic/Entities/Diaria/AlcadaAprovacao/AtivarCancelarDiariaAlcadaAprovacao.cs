namespace Domain.Logic.Entities.Diaria.AlcadaAprovacao
{
    using Commons.Util;
    using ConstantTypes;
    using System.Collections.Generic;

    public partial class DiariaAlcadaAprovacao
    {
        public bool PodeSerAtivada()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());
            VerificaSePodeSerAtivada();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void Ativar(int usuarioID)
        {
            VerificaSePodeSerAtivada();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.ATIVA;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public bool PodeSerCancelada()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());
            VerificaSePodeSerCancelada();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelada();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaAlcadaAprovacao.CANCELADA;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        private void VerificaSePodeSerCancelada()
        {
            if (SituacaoValorID == ESituacaoDiariaAlcadaAprovacao.ATIVA) return;

            AdicionarQuebraDeRegra($"Não é permitido cancelar alçada de aprovação com a situação {SituacaoValorID.Descricao()}!");
        }
        private void VerificaSePodeSerAtivada()
        {
            if (SituacaoValorID == ESituacaoDiariaAlcadaAprovacao.CANCELADA) return;

            AdicionarQuebraDeRegra($"Não é permitido ativar alçada de aprovação com a situação {SituacaoValorID.Descricao()}!");
        }
    }
}