using System;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Fiscalizacao.Auto
{
    public class GerarBoletoViewModel : BaseViewModel
    {
        public int AutoInfracaoID { get; set; } // vai gerar boleto

        #region CAMPOS DO FILTRO DA MANUTEÇÃO
        public string NumeroProtocolo { get; set; }
        public int? FiscalPessoaID { get; set; }
        public string CpfCnpj { get; set; }
        public string NomeAutuado { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFinal { get; set; }
        public ESituacaoAutoInfracao? SituacaoValorID { get; set; }
        public ESituacaoPostagem? SituacaoPostagemValorID { get; set; }
        #endregion
    }
}