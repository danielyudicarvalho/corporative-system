namespace Domain.Logic.Entities.Diaria.AlcadaAprovacao
{
    using Commons.Util;
    using ConstantTypes;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class DiariaAlcadaAprovacao
    {
        public bool PodeSerEditada()
        {
            if (!EhValido) return false;

            var mensagensAnteriores = new List<Mensagem>(ObterMensagens());

            VerificaSePodeSerEditada();
            if (EhValido) return true;

            EhValido = true;
            LimparMensagem();
            AdicionarMensagens(mensagensAnteriores);
            return false;
        }

        public void CopiarInformacoesDaTelaDeEdicao(DiariaAlcadaAprovacao alcadaAprovacaoTela, int usuarioID)
        {
            VerificaSePodeSerEditada();
            if (!EhValido) return;

            Area = alcadaAprovacaoTela.Area;
            AreaID = alcadaAprovacaoTela.AreaID;
            TipoParticipacaoValorID = alcadaAprovacaoTela.TipoParticipacaoValorID;

            AdicionarCancelarAprovadores(alcadaAprovacaoTela, usuarioID);
            if (!EhValido) return;

            EstadoValido();
            if (!EhValido) return;

            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public void VerificaSePodeSerEditada()
        {
            if (SituacaoValorID == ESituacaoDiariaAlcadaAprovacao.ATIVA) return;

            AdicionarQuebraDeRegra($"Não é permitido editar alçadas com a situação {SituacaoValorID.Descricao()}!");
        }

        private void AdicionarCancelarAprovadores(DiariaAlcadaAprovacao alcadaAprovacaoTela, int usuarioID)
        {
            foreach (var aprovador in AprovadoresAtivos.Where(ap => !alcadaAprovacaoTela.Aprovadores.Any(a => a.AreaID == ap.AreaID && a.CargoID == ap.CargoID && a.Ordem == ap.Ordem)))
            {
                aprovador.Cancelar(usuarioID);
                if (aprovador.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(aprovador.ObterMensagens());
            }

            foreach (var aprovador in alcadaAprovacaoTela.Aprovadores.Where(ap => !AprovadoresAtivos.Any(a => a.AreaID == ap.AreaID && a.CargoID == ap.CargoID && a.Ordem == ap.Ordem)))
            {
                AdicionarAprovador(aprovador, usuarioID);
            }
        }
        private void AdicionarAprovador(DiariaAlcadaAprovacaoAprovador aprovador, int usuarioID)
        {
            aprovador.ConfigurarCamposInsercao(usuarioID);
            aprovador.EstadoValido();
            if (aprovador.EhValido)
            {
                Aprovadores.Add(aprovador);
                return;
            }

            EhValido = false;
            AdicionarMensagens(aprovador.ObterMensagens());
        }
    }
}