namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Linq;

    public partial class DiariaSolicitacao
    {
        public  ESituacaoDiariaSolicitacao[] ObterSituacoesDeBloqueio() 
        {
            return new[]{ 
                            ESituacaoDiariaSolicitacao.AGUARDANDO_PRESTAÇÃO_DE_CONTAS,
                            ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA_COM_DEVOLUÇÃO_DE_VALORES,
                            ESituacaoDiariaSolicitacao.PRESTAÇÃO_DE_CONTAS_REJEITADA
                        };
        }

        public bool PossuiBloqueioAtivo()
        {
            return BloqueiosAtivos.Any();
        }

        public bool PossuiBloqueioAtivo(EMotivoBloqueioSolicitacaoDiaria motivoBloqueio)
        {
            return BloqueiosAtivos.Any(x => x.MotivoBloqueioValorID == motivoBloqueio);
        }

        internal bool DeveAdicionarBloqueio()
        {
            return ObterSituacoesDeBloqueio().Contains(SituacaoValorID)
                && !Bloqueios.Any(b => b.SituacaoValorID == ESituacaoDiariaSolicitacaoBloqueio.ATIVO && b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_prestação_de_contas);
        }

        public void AdicionarBloqueio(EMotivoBloqueioSolicitacaoDiaria motivo, int usuarioID)
        {
            var bloqueio = new DiariaSolicitacaoBloqueio(motivo, usuarioID);
            bloqueio.EstadoValido();
            if (bloqueio.EhValido)
            {
                Bloqueios.Add(bloqueio);
                return;
            }

            EhValido = false;
            AdicionarMensagens(bloqueio.ObterMensagens());
        }

        public void BloquearBeneficiarioPorDevolucaoValor(int usuarioID)
        {
            VerificaSePodeBloquearBeneficiarioPorDevolucaoValor();
            if (!EhValido) return;

            AdicionarBloqueio(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores, usuarioID);
        }

        public void FinalizarBloqueioPorMotivo(EMotivoBloqueioSolicitacaoDiaria motivoBloqueio, int usuarioID)
        {
            var bloqueio = BloqueiosAtivos.LastOrDefault(x => x.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores);

            if (bloqueio == null)
            {
                AdicionarQuebraDeRegra($"Não foi encontrado bloqueio ativo pelo motivo {motivoBloqueio.Descricao()}!");
                return;
            }

            bloqueio.Finalizar(usuarioID);

            if (bloqueio.EhValido) return;

            AdicionarQuebrasDeRegra(bloqueio.ObterMensagens());
        }

        public bool PodeDesbloquearBeneficiarioPorDevolucaoValor()
        {
            return PossuiBloqueioAtivo(EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores);
        }

        public void DesbloquearBeneficiarioPorDevolucaoValor(int usuarioID)
        {
            VerificaSePodeDesbloquearBeneficiarioPorDevolucaoValor();

            foreach (var bloqueio in BloqueiosAtivos.Where(b => b.MotivoBloqueioValorID == EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores))
            {
                bloqueio.Cancelar(usuarioID);
                if (bloqueio.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(bloqueio.ObterMensagens());
                return;
            }
        }

        private void VerificaSePodeBloquearBeneficiarioPorDevolucaoValor()
        {
            var situacoesValidas = new[] { ESituacaoDiariaDevolucaoValor.PENDENTE, ESituacaoDiariaDevolucaoValor.REJEITADA };
            if (DevolucaoValorValida != null && situacoesValidas.Contains(DevolucaoValorValida.SituacaoValorID) && BloqueiosAtivos.All(b => b.MotivoBloqueioValorID != EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores)) return;

            if (DevolucaoValorValida == null)
            {
                AdicionarQuebraDeRegra($"A solicitação de diária nº {Protocolo?.ProtocoloFormatado} não possui solicitação de devolução de valores!");
                return;
            }

            if (!situacoesValidas.Contains(DevolucaoValorValida.SituacaoValorID))
            {
                AdicionarQuebraDeRegra($"A situação da devolução de valor da solicitação de diária nº {Protocolo?.ProtocoloFormatado} não é {ESituacaoDiariaDevolucaoValor.PENDENTE.Descricao()} ou {ESituacaoDiariaDevolucaoValor.REJEITADA.Descricao()}!");
                return;
            }

            AdicionarQuebraDeRegra($"A solicitação de diária nº {Protocolo?.ProtocoloFormatado} já possui bloqueio ativo com o motivo {EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores.Descricao()}!");
        }
        private void VerificaSePodeDesbloquearBeneficiarioPorDevolucaoValor()
        {
            if (PodeDesbloquearBeneficiarioPorDevolucaoValor()) return;

            AdicionarQuebraDeRegra($"A solicitação de diária nº {Protocolo?.ProtocoloFormatado} não possui bloqueio ativo com o motivo {EMotivoBloqueioSolicitacaoDiaria.Bloqueio_por_não_realizar_devolução_de_valores.Descricao()}!");
        }
    }
}