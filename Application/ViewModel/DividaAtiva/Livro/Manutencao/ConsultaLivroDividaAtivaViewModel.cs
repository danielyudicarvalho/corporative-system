namespace Application.ViewModel.DividaAtiva.Livro.Manutencao
{
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes;
    public class ConsultaLivroDividaAtivaViewModel : BaseViewModel
    {
        [Display(Name = "Protocolo:")]
        public string NumeroProtocolo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaLivro? SituacaoValorID { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }

        public IList<ResultadoConsultaDividaAtivaLivroViewModel> Livros { get; set; } = new List<ResultadoConsultaDividaAtivaLivroViewModel>();
        
    }
}