using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Application.ViewModel.Base;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.Cadastro.InstituicaoCampus
{
    public class PesquisaInstituicaoCampusViewModel : BaseViewModel
    {
        public PesquisaInstituicaoCampusViewModel()
        {
            InstituicoesCampus = new List<InstituicaoCampusViewModel>();
        }

        [Display(Name = "Nome Fantasia:")]
        public string Nome { get; set; }

        [Display(Name = "CNPJ:")]
        public string Cnpj { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Situação:")]
        public ESituacao? SituacaoValorID { get; set; }

        public List<InstituicaoCampusViewModel> InstituicoesCampus { get; set; }
    }
}
