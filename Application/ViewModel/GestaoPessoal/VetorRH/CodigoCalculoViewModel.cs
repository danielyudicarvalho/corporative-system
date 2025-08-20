namespace Application.ViewModel.GestaoPessoal.VetorRH
{
    using System;
    using Commons.Util;
    using Domain.Logic.Entities.GestaoPessoal.VetorRH;
    public class CodigoCalculoViewModel
    {
        public int NumeroEmpresaID { get; set; }
        public int CodigoCalculoID { get; set; }
        public ETipoCaluloVotorRH TipoCalculo { get; set; }
        public DateTime DataPagamento { get; set; }
        public DateTime DataCompetencia { get; set; }
        public string Descricao => $"{TipoCalculo.Descricao()} - Competência {DataCompetencia:y}";
    }
}
