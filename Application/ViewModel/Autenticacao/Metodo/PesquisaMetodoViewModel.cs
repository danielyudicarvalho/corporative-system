namespace Application.ViewModel.Autenticacao.Metodo
{
    using Base;
    using Domain.Logic.Entities.Autenticacao;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class PesquisaMetodoViewModel : BaseViewModel
    {
        [Display(Name = "Ação:")]
        public string Acao { get; set; }

        [Display(Name = "Nome Apresentação:")]
        public string NomeApresentacao { get; set; }

        [Display(Name = "Visivel:")]
        public bool Visivel { get; set; }

        [Display(Name = "Controle:")]
        public string Controle { get; set; }

        [Display(Name = "Módulo:")]
        public int? ModuloID { get; set; }
        public IQueryable<Modulo> Modulos { get; set; }

        [Display(Name = "Aliás:")]
        public string AliasPesquisa { get; set; }

        public IQueryable<Metodo> Metodos { get; set; }
    }
}