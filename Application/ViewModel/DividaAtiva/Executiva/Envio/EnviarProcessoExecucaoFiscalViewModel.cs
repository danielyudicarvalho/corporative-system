namespace Application.ViewModel.DividaAtiva.Executiva.Envio
{
    using Base;
    using Cadastro.Pessoa;
    using System.Collections.Generic;

    public class EnviarProcessoExecucaoFiscalViewModel : BaseViewModel
    {
        public PessoaViewModel Executado { get; set; }
        public List<ResultadoConsultaDividaAtivaCDAGeradaViewModel> Processos { get; set; } = new List<ResultadoConsultaDividaAtivaCDAGeradaViewModel>();
    }
}