using Domain.Logic.Entities.Administracao;

namespace Domain.Logic.Entities.Financeiro
{
    public class ServicoCriterioCobranca
    {
        public int ServicoCriterioCobrancaID { get; set; }
        public int ServicoID { get; set; }
        public virtual Servico Servico { get; set; }

        public int CriterioCobrancaID { get; set; }
        public virtual CriterioCobranca CriterioCobranca { get; set; }
        
        public bool PodeGerarSegundaViaBoleto { get; set; }

        public bool GerarNoDeferimento { get; set; }
    }
}