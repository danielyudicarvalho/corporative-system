namespace Application.ViewModel.Atendimento.MontagemProcesso
{
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class MontagemPessoaFisicaViewModel
    {
        public int ServicoID { get; set; }

        [Display(Name = "UF Registro:")]
        public EUFForaMS? UFRegistroID { get; set; }

        [Display(Name = "Número do Registro:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "RNP:"), StringLength(20, ErrorMessage = "Máximo 20 caracteres!")]
        public string RegistroNacionalProfissional { get; set; }

        [Display(Name = "A solicitação pertence ao SECAIE?")]
        public bool EhSecai { get; set; }

        public List<TituloProcessoPessoaFisicaViewModel> Titulos { get; set; } = new List<TituloProcessoPessoaFisicaViewModel>();
        public List<ArtProcessoPessoaFisicaViewModel> Arts { get; set; } = new List<ArtProcessoPessoaFisicaViewModel>();
        public List<ProcessoPFExclusaoResponsabilidadeViewModel> ResponsabilidadesTecnicasExclusao { get; set; } = new List<ProcessoPFExclusaoResponsabilidadeViewModel>();
    }
}