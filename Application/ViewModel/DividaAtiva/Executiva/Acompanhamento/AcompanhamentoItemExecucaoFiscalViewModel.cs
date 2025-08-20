namespace Application.ViewModel.DividaAtiva.Executiva.Acompanhamento
{
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using System;
    using System.ComponentModel.DataAnnotations;

    public class AcompanhamentoItemExecucaoFiscalViewModel
    {
        public AcompanhamentoItemExecucaoFiscalViewModel() { }

        public AcompanhamentoItemExecucaoFiscalViewModel(ExecucaoFiscalAcompanhamentoTipoViewModel tipo)
        {
            Tipo = tipo;
            TipoMetaDadoValorID = tipo.TipoMetadadoValorID;
            ExecucaoFiscalAcompanhamentoTipoID = tipo.ExecucaoFiscalAcompanhamentoTipoID;
        }

        public int ExecucaoFiscalAcompanhamentoTipoID { get; set; }
        public ETipoMetadado TipoMetaDadoValorID { get; set; }
        public ExecucaoFiscalAcompanhamentoTipoViewModel Tipo { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!")]
        public string Texto { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? Data { get; set; }

        [Required(ErrorMessage = "Campo obrigatório!")]
        public decimal? Decimal { get; set; }
    }
}