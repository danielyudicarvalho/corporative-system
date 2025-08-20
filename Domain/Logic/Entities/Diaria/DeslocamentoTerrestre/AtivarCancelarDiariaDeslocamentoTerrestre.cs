namespace Domain.Logic.Entities.Diaria.DeslocamentoTerrestre
{
    using Commons.Util;
    using ConstantTypes;
    using System.Collections.Generic;

    public partial class DiariaDeslocamentoTerrestre
    {
        public bool PodeSerAtivado()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());
            VerificaSePodeSerAtivado();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void Ativar(int usuarioID)
        {
            VerificaSePodeSerAtivado();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.ATIVO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public bool PodeSerCancelado()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());
            VerificaSePodeSerCancelado();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaDeslocamentoTerrestre.CANCELADO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        private void VerificaSePodeSerCancelado()
        {
            if (SituacaoValorID == ESituacaoDiariaDeslocamentoTerrestre.ATIVO) return;

            AdicionarQuebraDeRegra($"Não é permitido cancelar deslocamento terrestre com a situação {SituacaoValorID.Descricao()}!");
        }
        private void VerificaSePodeSerAtivado()
        {
            if (SituacaoValorID == ESituacaoDiariaDeslocamentoTerrestre.CANCELADO) return;

            AdicionarQuebraDeRegra($"Não é permitido ativar deslocamento terrestre com a situação {SituacaoValorID.Descricao()}!");
        }
    }
}