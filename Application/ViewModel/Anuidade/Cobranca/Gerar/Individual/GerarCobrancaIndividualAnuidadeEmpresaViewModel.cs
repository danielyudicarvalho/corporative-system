namespace Application.ViewModel.Anuidade.Cobranca.Gerar.Individual
{
    using Domain.Logic.ConstantTypes.Financeiro;
    using System;
    using System.Collections.Generic;

    public class GerarCobrancaIndividualAnuidadeEmpresaViewModel
    {
        public int Ano { get; set; }
        public int TituloID { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int TotalParcelas { get; set; }
        public int? TotalParcelasPagas { get; set; }
        public ETipoAnuidade TipoAnuidadeValorID { get; set; }
        public string Origem { get; set; }

        public List<GerarCobrancaIndividualAnuidadeParcelaEmpresaViewModel> ParcelasAtivas { get; set; } = new List<GerarCobrancaIndividualAnuidadeParcelaEmpresaViewModel>();
    }
}