namespace Application.ViewModel.Cadastro.ProfissionalSistema.Confea
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    public class ProfissionalTransmissaoConfeaViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        public EUF UFRegistroID { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "Cpf:")]
        public string Cpf { get; set; }

        [Display(Name = "RNP (Registro Nacional do Profissional):")]
        public string RegistroNacionalProfissional { get; set; }
        public ESituacaoProfissionalSistemaCONFEA SituacaoProfissionalConfeaID { get; set; }

        public DateTime? DataUltimoMovimentoProfissional { get; set; }
    }
}
