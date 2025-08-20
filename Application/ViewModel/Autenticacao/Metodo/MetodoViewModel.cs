namespace Application.ViewModel.Autenticacao.Metodo
{
    using Base;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class MetodoViewModel : BaseViewModel
    {
        public int MetodoID { get; set; }

        [Display(Name = "Método Pai:")]
        public int? MetodoPaiID { get; set; }
        public IQueryable<Domain.Logic.Entities.Autenticacao.Metodo> Metodos { get; set; }

        public IQueryable<Domain.Logic.Entities.Autenticacao.Modulo> Modulos { get; set; }
        [Display(Name = "Módulo:"), Required(ErrorMessage = "Informe o módulo.")]
        public int? ModuloID { get; set; }

        [Required(ErrorMessage = "Informe o nome para apresentação."), StringLength(100, ErrorMessage = "Nome apresentação deve possuir no máximo 100 caracteres!"), Display(Name = "Nome Apresentacao:")]
        public string NomeApresentacao { get; set; }

        [Required(ErrorMessage = "Informe o Action."), StringLength(500, ErrorMessage = "Action deve possuir no máximo 500 caracteres!"), Display(Name = "Ação:")]
        public string Acao { get; set; }

        [Required(ErrorMessage = "Informe o Controller."), StringLength(50, ErrorMessage = "Controller deve no máximo 50 caracteres!"), Display(Name = "Controle:")]
        public string Controle { get; set; }

        [Required(ErrorMessage = "Informe a ordem em que o método deve ser exibido. Default 0."), Display(Name = "Ordem:")]
        public int? Ordem { get; set; }

        [Display(Name = "Visivel:")]
        public bool Visivel { get; set; }

        [Display(Name = "Operação:"), Required(ErrorMessage = "Informe a operação.")]
        public EOperacao? OperacaoID { get; set; }

        [StringLength(50, ErrorMessage = "Aliás deve no máximo 50 caracteres!"), Display(Name = "Aliás:")]
        public string Alias { get; set; }
    }
}