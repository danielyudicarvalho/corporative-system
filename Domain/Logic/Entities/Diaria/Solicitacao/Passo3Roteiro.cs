namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public void InformarRoteiro(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            CancelarRoteirosMarcadosParaSerCancelados(usuarioID);
            if (!EhValido) return;

            AtivarRoteirosPendentesNaoCancelados(usuarioID);
            if (!EhValido) return;

            EstadoValidoRoteiros();
            if (!EhValido) return;

            AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_3________Roteiro, null, usuarioID);
            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoDiariaSolicitacao.Passo_3________Roteiro, usuarioID);
        }

        public void AdicionarRoteiro(DiariaSolicitacaoRoteiro roteiro, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            const int numeroIncremento = 1;

            roteiro.Solicitacao = this;
            roteiro.Numero = RoteirosValidos.Count() + numeroIncremento;
            roteiro.ConfigurarCamposInsercao(usuarioID);
            roteiro.EstadoValido();
            if (roteiro.EhValido)
            {
                Roteiros.Add(roteiro);
                return;
            }

            EhValido = false;
            AdicionarMensagens(roteiro.ObterMensagens());
        }

        public void AlterarRoteiro(DiariaSolicitacaoRoteiro roteiroTela, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            var roteiro = RoteirosValidos.FirstOrDefault(r => r.Numero == roteiroTela.Numero);
            if (roteiro == null)
            {
                AdicionarQuebraDeRegra($"Não foi possível alterar o roteiro {roteiroTela.Numero}");
                return;
            }

            roteiro.CopiarDadosDaTelaDeEdicao(roteiroTela, usuarioID);
            roteiro.EstadoValido();
            if (roteiro.EhValido) return;

            EhValido = false;
            AdicionarMensagens(roteiro.ObterMensagens());
        }

        public void MarcarRoteiroParaSerCancelado(int numero, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            var roteiro = RoteirosValidos.FirstOrDefault(a => a.Numero == numero);
            if (roteiro == null)
            {
                AdicionarQuebraDeRegra($"Não foi possível obter o roteiro {numero}!");
                return;
            }

            roteiro.MarcarParaSerCancelado(usuarioID);
            if (roteiro.EhValido) return;

            EhValido = false;
            AdicionarMensagens(roteiro.ObterMensagens());
        }

        private void CancelarRoteirosMarcadosParaSerCancelados(int usuarioID)
        {
            foreach (var roteiro in Roteiros.Where(a => a.Cancelado && new[] { ESituacaoDiariaSolicitacaoRoteiro.PENDENTE, ESituacaoDiariaSolicitacaoRoteiro.ATIVO }.Contains(a.SituacaoValorID)))
            {
                roteiro.Cancelar(usuarioID);
                if (roteiro.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(roteiro.ObterMensagens());
            }
        }
        private void AtivarRoteirosPendentesNaoCancelados(int usuarioID)
        {
            foreach (var roteiro in Roteiros.Where(r => r.SituacaoValorID == ESituacaoDiariaSolicitacaoRoteiro.PENDENTE && !r.Cancelado))
            {
                roteiro.Ativar(usuarioID);
                if (roteiro.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(roteiro.ObterMensagens());
            }
        }
        private void EstadoValidoRoteiros()
        {
            if (!RoteirosAtivos.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um roteiro!");
                return;
            }

            if (RoteirosAtivos.Min(r => r.Numero) != DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
            {
                AdicionarQuebraDeRegra($"A numeração do roteiro deve iniciar em {DiariaSolicitacaoRoteiro.MenorNumeroRoteiro}!");
                return;
            }

            foreach (var roteiro in RoteirosAtivos.OrderBy(r => r.Numero))
            {
                roteiro.Solicitacao = this;
                roteiro.EstadoValido();
                if (roteiro.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(roteiro.ObterMensagens());
            }
            if (!EhValido) return;

            const int qtdRoteiroPermitidoPorNumero = 1;
            if (RoteirosAtivos.GroupBy(r => r.Numero).Any(r => r.Count() > qtdRoteiroPermitidoPorNumero))
            {
                AdicionarQuebraDeRegra($"Os roteiros {string.Join(",", RoteirosAtivos.GroupBy(r => r.Numero).Where(r => r.Count() > qtdRoteiroPermitidoPorNumero).Select(r => r.Key))} estão com a numeração duplicada!");
                return;
            }

            const int qtdRoteiroRetornoPermitido = 1;
            if (RoteirosAtivos.Count(r => r.Retorno) <= qtdRoteiroRetornoPermitido) return;

            AdicionarQuebraDeRegra("Somente um roteiro deve ser de retorno!");
        }
    }
}