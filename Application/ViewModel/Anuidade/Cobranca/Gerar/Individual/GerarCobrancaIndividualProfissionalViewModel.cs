namespace Application.ViewModel.Anuidade.Cobranca.Gerar.Individual
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class GerarCobrancaIndividualProfissionalViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }

        [Display(Name = "UF Registro:")]
        public EUF UFRegistroID { get; set; }

        public List<GerarCobrancaIndividualAnuidadeProfissionalViewModel> AnuidadesEmAberto { get; set; } = new List<GerarCobrancaIndividualAnuidadeProfissionalViewModel>();
    }
}