namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Autenticacao;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public void Aprovar(UsuarioLogado usuarioLogado)
        {
            VerificaSePodeSerRealizarAprovacao(usuarioLogado);
            if (!EhValido) return;

            var aprovador = AlcadaAprovacao.AprovadoresAtivos.FirstOrDefault(ap => ap.Ordem == OrdemAprovadorAtual);
            AdicionarAprovacao(new DiariaSolicitacaoAprovacao(aprovador, ESituacaoDiariaSolicitacaoAprovacao.DEFERIDA, usuarioLogado.UsuarioID));
            if (!EhValido) return;

            if (AlcadaAprovacao.AprovadoresAtivos.Any(a => a.Ordem > OrdemAprovadorAtual))
            {
                OrdemAprovadorAtual = AlcadaAprovacao.AprovadoresAtivos.First(a => a.Ordem > OrdemAprovadorAtual).Ordem;
                return;
            }

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioLogado.UsuarioID);
        }

        public void Rejeitar(DiariaSolicitacaoAprovacao rejeicao, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeSerRealizarAprovacao(usuarioLogado);
            if (!EhValido) return;

            var aprovador = AlcadaAprovacao.AprovadoresAtivos.FirstOrDefault(ap => ap.Ordem == OrdemAprovadorAtual);
            AdicionarAprovacao(new DiariaSolicitacaoAprovacao(aprovador, ESituacaoDiariaSolicitacaoAprovacao.REJEITADA, rejeicao.MotivoRejeicao, rejeicao.JustificativaRejeicaoCorrecao, usuarioLogado.UsuarioID));
            if (!EhValido) return;

            Motivo = rejeicao.MotivoRejeicao;
            DiariaMotivoID = rejeicao.MotivoRejeicao.DiariaMotivoID;
            JustificativaRejeicaoCorrecao = rejeicao.JustificativaRejeicaoCorrecao;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.REJEITADA, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioLogado.UsuarioID);
        }

        public void SolicitarCorrecao(DiariaSolicitacaoAprovacao correcao, UsuarioLogado usuarioLogado)
        {
            VerificaSePodeSerRealizarAprovacao(usuarioLogado);
            if (!EhValido) return;

            var aprovador = AlcadaAprovacao.AprovadoresAtivos.FirstOrDefault(ap => ap.Ordem == OrdemAprovadorAtual);
            AdicionarAprovacao(new DiariaSolicitacaoAprovacao(aprovador, ESituacaoDiariaSolicitacaoAprovacao.AGUARDANDO_CORREÇÃO, correcao.JustificativaRejeicaoCorrecao, usuarioLogado.UsuarioID));
            if (!EhValido) return;

            JustificativaRejeicaoCorrecao = correcao.JustificativaRejeicaoCorrecao;

            AtualizarSituacaoGerandoHistorico(ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO, EAcaoDiariaSolicitacao.Atualizar_Situação, usuarioLogado.UsuarioID);
        }

        private void AdicionarAprovacao(DiariaSolicitacaoAprovacao aprovacao)
        {
            aprovacao.EstadoValido();
            if (aprovacao.EhValido)
            {
                Aprovacoes.Add(aprovacao);
                return;
            }

            EhValido = false;
            AdicionarMensagens(aprovacao.ObterMensagens());
        }
        private void VerificaSePodeSerRealizarAprovacao(UsuarioLogado usuarioLogado)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO);
            if (!EhValido) return;

            var aprovador = AlcadaAprovacao.AprovadoresAtivos.FirstOrDefault(ap => ap.Ordem == OrdemAprovadorAtual);
            if (aprovador == null)
            {
                AdicionarQuebraDeRegra($"A solicitação de diária {Protocolo.ProtocoloFormatado} não possui aprovador para a ordem {OrdemAprovadorAtual}!");
                return;
            }

            if (usuarioLogado.PessoaAreas.Any(pa => pa.AreaID == aprovador.AreaID && pa.CargoID == aprovador.CargoID)) return;

            AdicionarQuebraDeRegra($"O usuário {usuarioLogado.Nome} não pode aprovar a solicitação de diária {Protocolo.ProtocoloFormatado}!");
        }
    }
}