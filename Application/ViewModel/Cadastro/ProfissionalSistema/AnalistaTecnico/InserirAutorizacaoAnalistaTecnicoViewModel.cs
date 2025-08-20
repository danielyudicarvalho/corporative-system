namespace Application.ViewModel.Cadastro.ProfissionalSistema.AnalistaTecnico
{
    using Base;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class InserirAutorizacaoAnalistaTecnicoViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Tipo Autorização:")]
        [Required(ErrorMessage = "Informe o Tipo de Autorização?")]
        public ETipoAutorizacaoAnalistaTecnico? TipoAutorizacaoValorID { get; set; }
    }
}
