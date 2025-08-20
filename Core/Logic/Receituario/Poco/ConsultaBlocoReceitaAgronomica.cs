namespace Core.Logic.Receituario.Poco
{
    using ConstantTypes;
    using System;

    public class ConsultaBlocoReceitaAgronomica
    {
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVisto { get; set; }
        public string NumeroArt { get; set; }
        public string NumeroReceita { get; set; }
        public DateTime? PeriodoEmissaoInicial { get; set; }
        public DateTime? PeriodoEmissaoFinal { get; set; }
        public ESituacaoBlocoReceitaAgronomica? SituacaoValorID { get; set; }
    }
}
