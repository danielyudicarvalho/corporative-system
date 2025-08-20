namespace Application.ViewModel.Administracao.Versao
{
    using Domain.Logic.ConstantTypes.Administracao;
    using System.ComponentModel.DataAnnotations;

    public class VersaoViewModel
    {
        public int VersaoID { get; set; }

        [Display(Name = "Versão:"), StringLength(50, ErrorMessage = "A versão pode conter no máximo 50 caractéres."), Required(ErrorMessage = "Informe a versão.")]
        public string NomeVersao { get; set; }

        [Display(Name = "Descrição:"), StringLength(156, ErrorMessage = "A descrição pode conter no máximo 156 caractéres."), Required(ErrorMessage = "Informe a descrição.")]
        public string Descricao { get; set; }

        [Display(Name = "Tipo da versão:"), Required(ErrorMessage = "Informe o tipo da versão.")]
        public ETipoVersao? TipoVersaoValorID { get; set; }
    }
}