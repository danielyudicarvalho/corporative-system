namespace Domain.Logic.Entities.Financeiro
{
    using Commons.Util;
    using Architecture;
    public class FaixaCriterioCobranca : BaseEntity
    {
        public int FaixaCriterioCobrancaID { get; set; }
        public int CriterioCobrancaID { get; set; }
        public int? NaturezaFinanceiraID { get; set; }
        public decimal Inicio { get; set; }
        public decimal? Fim { get; set; }
        public decimal Valor { get; set; }

        public virtual CriterioCobranca CriterioCobranca { get; set; }
        public virtual NaturezaFinanceira NaturezaFinanceira { get; set; }
      
        public override bool EstadoValido()
        {
            if (Inicio == 0)
            {
                AdicionarMensagem("Informe o Início!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Valor == 0)
            {
                AdicionarMensagem("Informe o Valor!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}