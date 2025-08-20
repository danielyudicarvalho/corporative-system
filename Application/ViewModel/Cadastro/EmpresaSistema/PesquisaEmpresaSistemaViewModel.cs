using System.ComponentModel.DataAnnotations;
using System.Linq;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;

namespace Application.ViewModel.Cadastro.EmpresaSistema
{
    public class PesquisaEmpresaSistemaViewModel : BaseViewModel
    {
        [Display(Name = "Número do Registro/Visto:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "CNPJ:"), StringLength(18, ErrorMessage = "Máximo 18 caracteres!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome Fantasia:"), StringLength(200, ErrorMessage = "Máximo 200 caracteres!")]
        public string Nome { get; set; }

        [Display(Name = "Razão Social:"), StringLength(100, ErrorMessage = "Máximo 100 caracteres!")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Tipo Empresa:")]
        public ETipoEmpresa? TipoEmpresaValorID { get; set; }

        [Display(Name = "Tipo Empresa Sistema:")]
        public ETipoEmpresaSistema? TipoEmpresaSistemaValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEmpresaSistema? SituacaoEmpresaSistemaValorID { get; set; }

        public IQueryable<Domain.Logic.Entities.Cadastro.PJ.Empresa.EmpresaSistema> Empresas { get; set; }
    }
}