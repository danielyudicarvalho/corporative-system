using System.Web.Mvc;

namespace Application.ViewModel.RecuperacaoCredito.Passo1
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.ComponentModel.DataAnnotations;
    using System.Collections.Generic;
    using Anuidade.Empresa;
    using Anuidade.Profissional;
    public class RecuperacaoCreditoPasso1ViewModel : BaseViewModel
    {
        public int RecuperacaoCreditoID { get; set; }

        [Display(Name = "Tipo da Dívida:")]
        [Required(ErrorMessage = "Selecione o Tipo da Dívida!")]
        public ETipoDividaRecuperacaoCredito? TipoDividaRecuperacaoCreditoValorID { get; set; }
        public string Nome { get; set; }
        public string RazaoSocial { get; set; }
        public string CpfCnpj { get; set; }
        public bool EhEmpresaOuProfissionalDoSistemaConfeaCrea { get; protected set; }

        [Display(Name = "Devedor:")]
        [Required(ErrorMessage = "Selecione o Devedor!")]
        public int? PessoaID { get; set; }
        public int? AnuidadeID { get; set; }
        public IEnumerable<SelectListItem> Devedores { get; set; }
        public IEnumerable<AnuidadeEmpresaViewModel> AnuidadesEmpresaValidas { get; set; } = new List<AnuidadeEmpresaViewModel>();
        public IEnumerable<AnuidadeProfissionalViewModel> AnuidadesProfissionalValidas { get; set; } = new List<AnuidadeProfissionalViewModel>();

    }
}