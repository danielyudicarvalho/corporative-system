namespace Application.ViewModel.DividaAtiva.Livro
{
    using System;
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using Visualizar;
    using System.Xml.Schema;

    public class VisualizarDividaAtivaLivroViewModel : BaseViewModel
    {
        public int DividaAtivaLivroID { get; set; }
        public int ProcessoAdministrativoID { get; set; }

        [Display(Name = "Exercício:")]
        public int Exercicio { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoDividaAtivaLivro SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public int? UsuarioFinalizacaoID { get; set; }
        public DateTime? DataFinalizacao { get; set; }

        [Display(Name = "Número do Processo:")]
        public string NumeroProtocolo { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public string UsuarioFinalizacao { get; set; }


        [Display(Name = "Quantidade de Termos:")]
        public int TotalDeTermos { get; set; }
        public List<VisualizarDividaAtivaTermoInscricaoViewModel> Termos { get; set; } = new List<VisualizarDividaAtivaTermoInscricaoViewModel>();
    }
}
