namespace Business.Logic.Financeiro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public class GuiaBusiness : BaseBusiness<Guia>
    {
        public List<Guia> Guias;
        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public Guia ConfigurarERetornarGuia(decimal valor, int exercicio, int criterioCobrancaID, NaturezaFinanceira naturezaFinanceira, DateTime dataVencimento, int numeroParcela, decimal? valorDesconto = null)
        {
            return MontarGuia(valor, exercicio, naturezaFinanceira, criterioCobrancaID, dataVencimento, numeroParcela, EFormaPagamento.Boleto_Bancário, valorDesconto);
        }

        public void GerarEAdicionarGuiasDeJurosEMultasAoTitulo(Titulo titulo, CriterioCobranca criterioCobranca, decimal valor, DateTime dataVencimento, int numeroParcela)
        {
            foreach (var acrescimoDescrescimoMulta in criterioCobranca.AcrescimosDecrescimos.Where(x => x.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Multa))
            {
                // se ta no periodo da multa já adiciona no valor
                if (acrescimoDescrescimoMulta.DataInicio > Now || Now > acrescimoDescrescimoMulta.DataFim) continue;

                var valorMulta = decimal.Round((valor * acrescimoDescrescimoMulta.Porcentagem) / 100, 2);

                var gMulta = ConfigurarERetornarGuia(valorMulta, criterioCobranca.AnoReferencia, criterioCobranca.CriterioCobrancaID, acrescimoDescrescimoMulta.NaturezaFinanceira, dataVencimento, numeroParcela);
                titulo.Guias.Add(gMulta);
                titulo.Valor += valorMulta;
                titulo.Saldo += valorMulta;
            }

            foreach (var acrescimoDescrescimoJuros in criterioCobranca.AcrescimosDecrescimos.Where(x => x.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Juros))
            {
                if (acrescimoDescrescimoJuros.DataInicio > Now || Now > acrescimoDescrescimoJuros.DataFim) continue;

                var valorJurus = decimal.Round((valor * acrescimoDescrescimoJuros.Porcentagem) / 100, 2);

                var gMulta = ConfigurarERetornarGuia(valorJurus, criterioCobranca.AnoReferencia, criterioCobranca.CriterioCobrancaID, acrescimoDescrescimoJuros.NaturezaFinanceira, dataVencimento, numeroParcela);

                titulo.Guias.Add(gMulta);
                titulo.Valor += valorJurus;
                titulo.Saldo += valorJurus;
            }
        }

        private Guia MontarGuia(decimal valor, int exercicio, NaturezaFinanceira naturezaFinanceira, int criterioCobrancaID, DateTime dataVencimento, int numeroParcela, EFormaPagamento formaPagamento, decimal? valorDesconto = null)
        {
            return new Guia
            {
                Exercicio = exercicio,
                NaturezaFinanceiraID = naturezaFinanceira.NaturezaFinanceiraID,
                CreditoPlanoContasContabilID = naturezaFinanceira.CreditoPlanoContasContabilID,
                DebitoPlanoContasContabilID =  naturezaFinanceira.DebitoPlanoContasContabilID,
                NaturezaFinanceira = naturezaFinanceira,
                NumeroParcela = numeroParcela,
                FormaPagamentoValorID = formaPagamento,
                Valor = valor,
                ValorDesconto = valorDesconto,
                SituacaoValorID = ESituacaoGuia.ATIVO,
                CriterioCobrancaID = criterioCobrancaID,
                DataVencimento = dataVencimento,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID
            };
        }
    }
}