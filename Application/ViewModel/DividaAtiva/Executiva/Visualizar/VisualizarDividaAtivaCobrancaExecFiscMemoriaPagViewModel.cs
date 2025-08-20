namespace Application.ViewModel.DividaAtiva.Executiva.Visualizar
{
    using System;
    using System.Collections.Generic;

    public class VisualizarDividaAtivaCobrancaExecFiscMemoriaPagViewModel
    {
        public DateTime DataCadastro { get; set; }
        public string UsuarioCadastro { get; set; }
        public decimal? ValorDesconto { get; set; }
        public decimal ValorAtualizadoSemDesconto { get; set; }
        public decimal MemoriaCalculoValorAtualizadoAcao { get; set; }
        public decimal ValorHonorarioSucumbencia { get; set; }
        public int PercentualHonorarioSucumbencia { get; set; }
        public int MemoriaCalculoFinalID { get; set; }
        public decimal MemoriaCalculoValorOriginalFinal { get; set; }
        public decimal MemoriaCalculoValorAtualizadoFinal { get; set; }
        public string MemoriaCalculoCalculoFinal { get; set; }

        public string ObterDescricaoValorHonorairioSucumbencia()
        {
            return $"{ValorHonorarioSucumbencia.ToString("C")} ({PercentualHonorarioSucumbencia}% sobre o valor atualizada da ação {MemoriaCalculoValorAtualizadoAcao.ToString("C")})"; 
        }

        public List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel> Descontos { get; set; } = new List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel>();
        public List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel> Acompanhamentos { get; set; } = new List<VisualizarDividaAtivaCobrancaExecFiscMemoriaPagItemViewModel>();
    }
}