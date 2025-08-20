namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using System;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System.Linq;
    using Administracao;
    using System.Collections.Generic;
    public partial class DiariaSolicitacao
    {
        public void InformarDemonstrativoDespesa(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacao.PENDENTE);
            if (!EhValido) return;

            OrdemAprovadorAtual = AlcadaAprovacao?.AprovadoresAtivos?.Any() ?? false ? AlcadaAprovacao.AprovadoresAtivos.Min(a => a.Ordem) : (int?)null;
            DataConclusao = DateTime.Now;

            EstadoValido();
            if (!EhValido) return;

            InformarUltimaAcaoEUsuarioDataAtualizacao(EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa, usuarioID);
            AtualizarSituacaoEUsuarioDataAtualizacao(ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO, usuarioID);
            AdicionarHistorico(EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa, null, usuarioID);
        }

        public decimal ObterQuantidadeTotalDeDiarias()
        {
           return  RoteirosAtivos.Sum(x => x.CalculosAtivosPorEspeciePagamento(EEspeciePagamento.Diária).Sum(c => c.Quantidade));
        }


        public decimal ObterValorTotalPagar()
        {
            return ValorTotalDiariaEventoExterno.HasValue
                ? RoteirosAtivos.Sum(r =>
                      r.CalculosAtivos.Where(t => t.EspeciePagamento.EspecieValorID != EEspeciePagamento.Diária)
                          .Sum(v => v.ValorTotal)) + ValorTotalDiariaEventoExterno.Value
                : RoteirosAtivos.Sum(r =>
                    r.CalculosAtivos.Sum(v => v.ValorTotal));
        }

        internal List<DiariaSolicitacaoRoteiroCalculo> ObterCalculosAtivosParaPagamentoDaDiaria()
        {
            var lista = new List<DiariaSolicitacaoRoteiroCalculo>();
            foreach (var roteiro in RoteirosAtivos)
            {
                lista.AddRange(roteiro.CalculosAtivosPorEspeciePagamento(EEspeciePagamento.Diária));
            }
            return lista;
        }

        internal void GerarMemoriaCalculoParaEventoExterno(ConfiguracaoModulo configuracao)
        {
            if((TipoBeneficiarioValorID != ETipoBeneficiario.Conselheiro && TipoBeneficiarioValorID != ETipoBeneficiario.Convidado) || TipoParticipacaoValorID != ETipoParticipacao.Evento || ObterQuantidadeTotalDeDiarias() <= (configuracao?.Decimal ?? 0)) return;

            ValorTotalDiariaEventoExterno = 0;
            var qtdTotalDeDiaria = ObterQuantidadeTotalDeDiarias();
            var diarias = ObterCalculosAtivosParaPagamentoDaDiaria();

            if (TipoBeneficiarioValorID == ETipoBeneficiario.Conselheiro)
                MemoriaCalculoEventoExterno = "<p><b>Memória de Cálculo (Decisão Plenária PL/MS n. 485/2022):</b></p>";

            if(TipoBeneficiarioValorID == ETipoBeneficiario.Convidado)
                MemoriaCalculoEventoExterno = "<p><b>Memória de Cálculo (PORTARIA n. 035/2023):</b></p>";

            MemoriaCalculoEventoExterno += $"<p><b>Total de diárias: {qtdTotalDeDiaria}</b></p>";

            foreach (var grupo in diarias.GroupBy(x=>x.EspeciePagamento))
            {
                var qtd = diarias.Where(x => x.DiariaEspeciePagamentoID == grupo.Key.DiariaEspeciePagamentoID)
                    .Sum(c => c.Quantidade);

                var porcentagem = decimal.Round(qtd * 100 / qtdTotalDeDiaria, 2);

                var qtdCorrespondente = porcentagem * configuracao.Decimal.Value / 100;

                var valorUnitario = diarias.First(x => x.DiariaEspeciePagamentoID == grupo.Key.DiariaEspeciePagamentoID)
                    .ValorUnitario;

                var valor = decimal.Round(qtdCorrespondente * valorUnitario,2);

                ValorTotalDiariaEventoExterno += valor;

                MemoriaCalculoEventoExterno += $"<p> {grupo.Key.ObterDescricaoUFParaMemoriaDeCalculo()}: {qtd} |  Proporção do total: {porcentagem}%</p>";
                MemoriaCalculoEventoExterno += $"<p> Proporção calculada sob o teto de {configuracao.Decimal.Value} diárias</p>";
                MemoriaCalculoEventoExterno += $"<p> {grupo.Key.ObterDescricaoUFParaMemoriaDeCalculo()}: {qtdCorrespondente} * {valorUnitario:C} (valor da diária) = {valor:C}</p>";
            }

            MemoriaCalculoEventoExterno += $"<p><b>Valor total de diárias: {ValorTotalDiariaEventoExterno:C}</b></p>";

        }

        private void EstadoValidoDemonstrativoDespesa()
        {
            if (Protocolo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o protocolo!");

            if (DataConclusao == null || DataConclusao == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data da conclusão!");

            if (!OrdemAprovadorAtual.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar a primeira ordem de aprovação!");
            else if (OrdemAprovadorAtual != (AlcadaAprovacao?.AprovadoresAtivos?.Any() ?? false ? AlcadaAprovacao.AprovadoresAtivos.Min(a => a.Ordem) : 0))
                AdicionarQuebraDeRegra("A primeira ordem de aprovação deve corresponder a menor ordem da alçada de aprovação!");

            foreach (var roteiro in RoteirosAtivos.OrderBy(r => r.Numero))
            {
                roteiro.LimparMensagem();
                roteiro.EstadoValidoCalculo(roteiro.ObterTotalDiasEntrePeriodo(RoteirosAtivos.FirstOrDefault(r => r.Numero > roteiro.Numero)));
                if (roteiro.EhValido) continue;

                EhValido = false;
                AdicionarMensagens(roteiro.ObterMensagens());
            }
        }
    }
}