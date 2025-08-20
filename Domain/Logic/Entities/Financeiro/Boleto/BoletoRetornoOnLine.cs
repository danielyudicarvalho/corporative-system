namespace Domain.Logic.Entities.Financeiro.Boleto
{
    using System;
    using System.Linq;
    using ConstantTypes;
    public partial class Boleto
    {
        public bool PodeCancelarBaixaPorRetornoOnLine()
        {
            return SituacaoValorID == ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE && GuiasAtivas.Any()
                && GuiasAtivas.Any(x => x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE));
        }

        public void VerificaSePodeCancelarBaixaPorRetornoOnLine()
        {
            VerificaSeEstaComSituacao(ESituacaoBoleto.BAIXADO_POR_RETORNO_ONLINE);

            if (GuiasAtivas.Any(x => x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
                AdicionarQuebraDeRegra("O boleto já possui baixa automática!");

            var data = GuiasAtivas.LastOrDefault()?.Movimentos
                .LastOrDefault(t => t.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE)
                ?.DataCadastro;

            if (data == null)
            {
                AdicionarQuebraDeRegra("Não foi encontrada baixa por retorno on-line!");
                return;
            }

            if (data.Value.AddDays(1).Date >= DateTime.Today)
                AdicionarQuebraDeRegra("O prazo da baixa ainda não venceu!");
        }

        public void CancelarBaixaPorRetornoOnLine(int usuarioID)
        {
            VerificaSePodeCancelarBaixaPorRetornoOnLine();
            
            if (!EhValido) return;

            foreach (var guia in GuiasAtivas)
            {
                var movimento = guia.Movimentos.LastOrDefault(x =>
                    x.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_POR_RETORNO_ONLINE);
                if(movimento == null) continue;

                    var movimentoEstorno = movimento.ClonarParaEstorno(usuarioID);
                    movimentoEstorno.EstadoValidoEstorno();

                    if (movimentoEstorno.EhValido)
                    {
                        guia.Titulo.Movimentos.Add(movimentoEstorno);
                        guia.Titulo.AdicionarSaldo(movimento.Valor, usuarioID);
                        continue;
                    }
                    AdicionarQuebrasDeRegra(movimentoEstorno.ObterMensagens());
                    return;
                
            }
            AtribuirSituacao(ESituacaoBoleto.PENDENTE, usuarioID);

            if(DataVencimento >= DateTime.Today)
                ExecutouRotinaAposBaixa = false;
        }
    }
}
