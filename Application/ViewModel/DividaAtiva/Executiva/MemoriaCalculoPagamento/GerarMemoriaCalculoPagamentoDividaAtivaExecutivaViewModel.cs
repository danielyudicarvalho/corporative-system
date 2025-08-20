namespace Application.ViewModel.DividaAtiva.Executiva.MemoriaCalculoPagamento
{
    using Base;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;
    using Visualizar;

    public class GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel : BaseViewModel
    {
        public int DividaAtivaCobrancaExecucaoFiscalID { get; set; }
        public decimal MemoriaCalculoValorAtualizadoAcao { get; set; }

        [Display(Name = "Valor Original:")]
        public decimal MemoriaCalculoValorOriginalFinal { get; set; }

        [Display(Name = "Data:")]
        public DateTime MemoriaCalculoDataFinal { get; set; }

        [Display(Name = "Valor Atualizado:")]
        public decimal MemoriaCalculoValorAtualizadoFinal { get; set; }

        [Display(Name = "Cálculo:")]
        public string MemoriaCalculoCalculoFinal { get; set; }

        [Display(Name = "Percentual do Honorário de Sucumbência:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? PercentualHonorarioSucumbencia { get; set; }
        public List<SelectListItem> Percentuais { get; set; } = new List<SelectListItem>();
        public bool DeveInformarHonorario { get; set; }

        public List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel> Acompanhamentos { get; set; } = new List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel>();
        public List<DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel> Descontos { get; set; } = new List<DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel>();

        public void AdicionarDesconto(DescontoGerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel desconto)
        {
            if (string.IsNullOrWhiteSpace(desconto.DescricaoMotivo))
            {
                AdicionarQuebraDeRegra("Não foi possível localizar o motivo informado!");
                return;
            }

            desconto.TipoDividaAtivaCobrancaExecFiscMemoriaPagItemValorID = ETipoDividaAtivaCobrancaExecFiscMemoriaPagItem.Desconto;
            Descontos.Add(desconto);
            AdicionarMensagem("Desconto adicionado com sucesso!", ETipoMensagem.SUCESSO);
        }

        public void RemoverDesconto(Guid codigo)
        {
            var desconto = Descontos.FirstOrDefault(d => d.Codigo == codigo);
            if (desconto == null)
            {
                AdicionarMensagem("Não foi possível remover o desconto!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            Descontos.Remove(desconto);
            AdicionarMensagem("Desconto adicionado com sucesso!", ETipoMensagem.SUCESSO);
        }
    }
}