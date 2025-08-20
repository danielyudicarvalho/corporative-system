namespace Domain.Logic.Entities.Reuniao.Votacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Reuniao;
    using System.Collections.Generic;
    using System.Linq;
    public partial class Reuniao
    {
        public bool PodeVotar()
        {
            return SituacaoValorID == ESituacaoReuniao.EM_ANDAMENTO && Votacoes.Any(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO);
        }

        public bool PodePresidenteVotar()
        {
            return SituacaoValorID == ESituacaoReuniao.EM_ANDAMENTO && Votacoes.Any(v => v.RequerDesenpateDoPresidente());
        }

        public bool PossuiVotacaoEmAndamento()
        {
            return Votacoes.Any(x => x.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO
                || x.SituacaoValorID == ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO
                || x.SituacaoValorID == ESituacaoReuniaoVotacao.ENCERRADA && x.ResultadoVotacaoValorID == EResultadoVotacao.Empate && !x.ResultadoFinalVotacaoValorID.HasValue);
        }

        public bool PodeIniciarVotacao()
        {
            return SituacaoValorID == ESituacaoReuniao.EM_ANDAMENTO
                && !Votacoes.Any(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO)
                && Votacoes.Any(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO && (!v.EhVotacaoPorOpcao() || v.OpcoesAtivas.Count() > 1));
        }

        public bool PodeColocarItensEmVotacao()
        {
            return SituacaoValorID == ESituacaoReuniao.EM_ANDAMENTO && !PossuiVotacaoEmAndamento();
        }

        public ReuniaoVotacao ObterVotacaoPorID(int reuniaoVotacaoID)
        {
            return Votacoes.LastOrDefault(x => x.ReuniaoVotacaoID == reuniaoVotacaoID);
        }

        internal ReuniaoVotacao ObterUltimaVotacaoComSituacao(ESituacaoReuniaoVotacao situacao)
        {
            return Votacoes.LastOrDefault(x => x.SituacaoValorID == situacao);
        }

        internal void IniciarVotacao(int usuarioID)
        {
            VerificaSePodeIniciarVotacao();
            if (!EhValido) return;

            var votacao = ObterUltimaVotacaoComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO);
            votacao.IniciarVotacao(usuarioID);
            if (votacao.EhValido) return;

            AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void ColocarEmVotacao(ETipoVotacaoReuniao tipoVotacao, List<int> itens, int usuarioID)
        {
            VerificaSePodeColocarEmVotacao();
            if (!EhValido) return;

            var votacao = new ReuniaoVotacao(tipoVotacao, ObterItensPorIDs(itens), usuarioID);

            if (votacao.EstadoValido())
            {
                Votacoes.Add(votacao);
                InformarUsuarioDataAtualizacao(usuarioID);
            }
            else
                AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void EncerrarVotacao(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);
            if (!EhValido) return;

            var votacao = ObterUltimaVotacaoComSituacao(ESituacaoReuniaoVotacao.EM_VOTAÇÃO);
            if (votacao == null)
            {
                AdicionarQuebraDeRegra("Não foi encontrada nenhuma votação em andamento!");
                return;
            }

            votacao.EncerrarVotacao(usuarioID);
            if (!votacao.EhValido)
            {
                AdicionarQuebrasDeRegra(votacao.ObterMensagens());
                return;
            }

            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void CancelarVotacao(int reuniaoVotacaoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);

            var votacao = Votacoes.LastOrDefault(x => x.ReuniaoVotacaoID == reuniaoVotacaoID);
            if (votacao == null)
                AdicionarQuebraDeRegra("Votação não encontrada!");

            if (!EhValido) return;

            votacao.Cancelar(usuarioID);

            if (votacao.EhValido)
                InformarUsuarioDataAtualizacao(usuarioID);
            else
                AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void CancelarItemVotacao(int reuniaoVotacaoItemID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);

            var votacao = ObterUltimaVotacaoComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO);

            if (votacao == null)
                AdicionarQuebraDeRegra("Votação não encontrada!");

            if (!EhValido) return;

            votacao.CancelarItem(reuniaoVotacaoItemID, usuarioID);

            if (votacao.EhValido)
                InformarUsuarioDataAtualizacao(usuarioID);
            else
                AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void VerificaSePodeVotar(int usuarioID)
        {
            VerificaSePodeVotar();
            if (!EhValido) return;

            var votacao = Votacoes.Last(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO);
            votacao.VerificaSeParticipantePodeVotar(usuarioID, EAcaoParticipanteReuniao.Vota);
            if (votacao.EhValido) return;

            AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void VerificaSePresidentePodeVotar(int usuarioID)
        {
            VerifiaSePresidentePodeVotar();
            if (!EhValido) return;

            var votacao = Votacoes.Last(v => v.RequerDesenpateDoPresidente());
            votacao.VerificaSeParticipantePodeVotar(usuarioID, EAcaoParticipanteReuniao.Preside);
            if (votacao.EhValido) return;

            AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void Votar(ETipoOpcaoVotoReuniao? votoValorID, int? reuniaoVotacaoOpcaoID, string senha, int usuarioID)
        {
            VerificaSePodeVotar(usuarioID);
            if (!EhValido) return;

            var votacao = Votacoes.Last(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO);

            if (votacao.EhVotacaoPorOpcao())
                votacao.VotarPorOpcao(reuniaoVotacaoOpcaoID ?? 0, senha, EAcaoParticipanteReuniao.Vota, usuarioID);
            else
                votacao.Votar(votoValorID ?? 0, senha, EAcaoParticipanteReuniao.Vota, usuarioID);

            if (votacao.EhValido) return;

            AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void VotarPresidente(ETipoOpcaoVotoReuniao? votoValorID, int? reuniaoVotacaoOpcaoID, string senha, int usuarioID)
        {
            VerifiaSePresidentePodeVotar();

            if (!EhValido) return;

            var votacao = Votacoes.Last(v => v.RequerDesenpateDoPresidente());

            if (votacao.EhVotacaoPorOpcao())
                votacao.VotarPorOpcao(reuniaoVotacaoOpcaoID ?? 0, senha, EAcaoParticipanteReuniao.Preside, usuarioID); 
            else
                votacao.Votar(votoValorID ?? 0, senha, EAcaoParticipanteReuniao.Preside, usuarioID);

            if (votacao.EhValido)
                InformarUsuarioDataAtualizacao(usuarioID);
            else
                AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void VerificaSePodeColocarEmVotacao()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);
            if (!EhValido) return;

            if (PossuiVotacaoEmAndamento())
                AdicionarQuebraDeRegra("Existe uma votação em andamento!");
        }

        internal void VerificaSeExisteVotacaoEmpatadaParaVotoDoPresidente()
        {
            if (Votacoes.Any(x => x.RequerDesenpateDoPresidente())) return;

            AdicionarQuebraDeRegra("Não foi encontrada reunião empatada para voto de desenpate do presidente!");
        }

        internal void AdicionarOpcaoVotacao(string descricao, int usuarioID)
        {
            VerificaSePodeIniciarVotacaoOuAdicionarCancelarOpcaoVotacao();
            if (!EhValido) return;

            var votacao = ObterUltimaVotacaoComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO);
            votacao.AdicionarOpcao(descricao, usuarioID);
            if (votacao.EhValido) return;

            AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        internal void CancelarOpcaoVotacao(int reuniaoVotacaoOpcaoID, int usuarioID)
        {
            VerificaSePodeIniciarVotacaoOuAdicionarCancelarOpcaoVotacao();
            if (!EhValido) return;

            var votacao = ObterUltimaVotacaoComSituacao(ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO);
            votacao.CancelarOpcaoVotacao(reuniaoVotacaoOpcaoID, usuarioID);
            if (votacao.EhValido) return;

            AdicionarQuebrasDeRegra(votacao.ObterMensagens());
        }

        private void VerificaSePodeIniciarVotacao()
        {
            VerificaSePodeIniciarVotacaoOuAdicionarCancelarOpcaoVotacao();
            if (!EhValido) return;

            if (Votacoes.Any(x => x.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO))
            {
                AdicionarQuebraDeRegra("Já existe uma votação com a situação em votação!");
                return;
            }

            var votacao = Votacoes.Last(v => v.SituacaoValorID == ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO);
            if (votacao.EhVotacaoPorOpcao() && votacao.OpcoesAtivas.Count() < 2)
            {
                AdicionarQuebraDeRegra($"Para iniciar votação do tipo {votacao.TipoVotacaoValorID.Descricao()}, deve haver duas ou mais opções de voto ativas!");
                return;
            }

            if (votacao.PossuiQtdAptosParaVotar()) return;

            AdicionarQuebraDeRegra($"A votação não possui a quantidade de aptos a votar pelo tipo de votação {votacao.TipoVotacaoValorID.Descricao()}!");
        }
        private void VerificaSePodeIniciarVotacaoOuAdicionarCancelarOpcaoVotacao()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);
            if (!EhValido) return;

            if (Votacoes.Any(x => x.SituacaoValorID == ESituacaoReuniaoVotacao.AGUARDANDO_VOTAÇÃO)) return;

            AdicionarQuebraDeRegra("Não existe votação com a situação aguardando votação!");
        }
        private void VerificaSePodeVotar()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);

            if (!Votacoes.Any(x => x.SituacaoValorID == ESituacaoReuniaoVotacao.EM_VOTAÇÃO))
                AdicionarQuebraDeRegra("Não existe votação com a situação em votação!");

        }
        private void VerifiaSePresidentePodeVotar()
        {
            VerificaSeEstaComSituacao(ESituacaoReuniao.EM_ANDAMENTO);

            VerificaSeExisteVotacaoEmpatadaParaVotoDoPresidente();
        }
    }
}