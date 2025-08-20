namespace Domain.Logic.Entities.Diaria.Cotacao
{
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using EspeciePagamento;
    using System.Linq;

    public partial class DiariaCotacao
    {
        public bool PodeAnalisarPassagem()
        {
            return SituacaoValorID == ESituacaoDiariaCotacao.AGUARDANDO_ANÁLISE_DA_PASSAGEM;
        }

        public void AnalisarPassagem(DiariaCotacao analise, DiariaEspeciePagamento especiePagamento, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaCotacao.AGUARDANDO_ANÁLISE_DA_PASSAGEM);
            if (!EhValido) return;

            analise.Passagens.ToList().ForEach(passagem =>
            {
                var roteiro = Solicitacao.RoteirosPassagensAtivos.FirstOrDefault(r => r.DiariaSolicitacaoRoteiroID == passagem.DiariaSolicitacaoRoteiroID);
                Passagens.Add(new DiariaCotacaoPassagem(roteiro, passagem.DataPassagem, passagem.ValorPassagem, usuarioID));
            });

            EstadoValidoAnalisarPassagens(especiePagamento);
            if (!EhValido) return;

            var situacao = PassagensAtivas.Any(p => p.Roteiro.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo }) && p.ValorPassagem > especiePagamento.Valor) ? ESituacaoDiariaCotacao.AGUARDANDO_AUTORIZAÇÃO : ESituacaoDiariaCotacao.PASSAGEM_ANALISADA;
            AtualizarSituacaoGerandoHistorico(situacao, EAcaoDiariaCotacao.Passagem_Analisada, usuarioID);
        }

        private void EstadoValidoAnalisarPassagens(DiariaEspeciePagamento especiePagamento)
        {
            if (!PassagensAtivas.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar as passagens!");
                return;
            }

            foreach (var roteiro in Solicitacao.RoteirosPassagensAtivos)
            {
                if (PassagensAtivas.Any(p => p.DiariaSolicitacaoRoteiroID == roteiro.DiariaSolicitacaoRoteiroID)) continue;

                AdicionarQuebraDeRegra($"A passagem do roteiro {roteiro} não foi informada!");
            }
            if (!EhValido) return;

            foreach (var passagem in Passagens)
            {
                passagem.EstadoValido();
                if (passagem.EhValido) continue;

                AdicionarQuebrasDeRegra(passagem.ObterMensagens());
            }

            if (PassagensAtivas.All(passagem => !passagem.Roteiro.EhMeioDeTransporte(new[] { EMeioTransporte.Aéreo }))) return;

            if (especiePagamento == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a espécie de pagamento para passagem aérea!");
                return;
            }

            especiePagamento.VerificaSeEstaComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO);
            if (especiePagamento.EhValido) return;

            AdicionarQuebrasDeRegra(especiePagamento.ObterMensagens());
        }
    }
}