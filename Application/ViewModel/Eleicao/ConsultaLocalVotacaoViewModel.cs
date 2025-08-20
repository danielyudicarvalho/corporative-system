namespace Application.ViewModel.Eleicao
{
    using System.ComponentModel.DataAnnotations;
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Eleicao;

    public class ConsultaLocalVotacaoViewModel : BaseViewModel
    {
        [Display(Name = "Verificação de segurança:")]
        [Required(ErrorMessage = "Informe o número da figura acima!")]
        public string ValorCaptcha { get; set; }

        [Display(Name = "RNP (Nº Registro Nacional do Profissional):")]
        public string Rnp { get; set; }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "UF do Registro:")]
        public EUF? UfRegistro { get; set; }

        [Display(Name = "Nº Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Município do endereço do Profissional:")]
        public string MunicipioEndereco { get; set; }

        [Display(Name = "Município do local de votação do Profissional:")]
        public string MunicipioVotacao { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Local de votação:")]
        public string Inspetoria { get; set; }

        [Display(Name = "Mesa de votação:")]
        public string Urna { get; set; }

        [Display(Name = "Ano:")]
        public int Ano { get; set; }

        [Display(Name = "Processo Eleitoral:")]
        public ETipodoProcessoEleitoral TipoVotacaoValorID { get; set; }

    }
}
