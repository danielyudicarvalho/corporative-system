namespace Application.ViewModel.Reuniao.Pauta.Configurador
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Reuniao;
    using System.ComponentModel.DataAnnotations;

    public class InserirOuEditarReuniaoConfiguradorPautaViewModel : BaseViewModel
    {
        public int ReuniaoConfiguradorPautaID { get; set; }
        public int? ReuniaoConfiguradorPautaPaiID { get; set; }
        public string TituloModal { get; set; }

        [Display(Name = "Finalidade:"), Required(ErrorMessage = "Campo obrigatório!")]
        public EFinalidadeReuniao? FinalidadeValorID { get; set; }

        [Display(Name = "Descrição:"), Required(ErrorMessage = "Campo obrigatório!"), StringLength(200, ErrorMessage = "A {0} deve possuir no máximo {1} caracteres!")]
        public string Descricao { get; set; }

        [Display(Name = "Sequência:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? Sequencia { get; set; }

        [Display(Name = "Deve haver Votação?"), Required(ErrorMessage = "Campo obrigatório!")]
        public EBoleano? DeveHaverVotacao { get; set; }

        [Display(Name = "Tipo Votação:")]
        public ETipoVotacaoReuniao? TipoVotacaoValorID { get; set; }
    }
}