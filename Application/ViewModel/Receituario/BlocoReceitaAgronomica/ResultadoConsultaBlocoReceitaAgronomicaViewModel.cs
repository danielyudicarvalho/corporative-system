namespace Application.ViewModel.Receituario.BlocoReceitaAgronomica
{
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;

    public class ResultadoConsultaBlocoReceitaAgronomicaViewModel
    {
        public int BlocoReceitaAgronomicaID { get; set; }
        public string CpfProfissional { get; set; }
        public string NomeProfissional { get; set; }
        public string NumeroRegistroVisto { get; set; }
        public string NumeroArt { get; set; }
        public int? ArtID { get; set; }
        public DateTime PeriodoEmissao { get; set; }
        public ESituacaoBlocoReceitaAgronomica SituacaoValorID { get; set; }

        public List<string> Numeros { get; set; } = new List<string>();
    }
}