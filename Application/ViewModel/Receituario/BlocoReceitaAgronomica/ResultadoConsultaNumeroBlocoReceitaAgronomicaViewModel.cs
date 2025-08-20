namespace Application.ViewModel.Receituario.BlocoReceitaAgronomica
{
    using Domain.Logic.ConstantTypes;
    using System;

    public class ResultadoConsultaNumeroBlocoReceitaAgronomicaViewModel
    {
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVisto { get; set; }
        public string NumeroReceitaFormatado { get; set; }
        public string NumeroArt { get; set; }
        public DateTime PeriodoEmissao { get; set; }
        public ESituacaoBlocoReceitaAgronomica SituacaoValorID { get; set; }
    }
}