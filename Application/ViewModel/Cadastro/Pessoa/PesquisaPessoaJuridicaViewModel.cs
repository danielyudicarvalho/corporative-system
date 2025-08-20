namespace Application.ViewModel.Cadastro.Pessoa
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;

    public class PesquisaPessoaJuridicaViewModel : BaseViewModel
    {
        [Display(Name = "CNPJ:"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome Fantasia:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Tipo Empresa:")]
        public int? TipoEmpresaValorID { get; set; }
        public ETipoEmpresa ETipoEmpresa { get; set; }

        [Display(Name = "Situação:")]
        public int? SituacaoValorID { get; set; }
        public ESituacaoPesquisaPessoaJuridica ESituacao { get; set; }

        [Display(Name = "E-mail")]
        public string Email { get; set; }

        public IQueryable<PessoaJuridica> Pessoas { get; set; }
    }
}