namespace Application.ViewModel.Receituario.Externa.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaReceitaAgroExternaViewModel : BaseViewModel
    {
        public ConsultaReceitaAgroExternaViewModel()
        {
            Receitas = new List<ResultadoConsultaReceitaAgroExternaViewModel>();
        }

        [Display(Name = "Número Receita:")]
        public string NumeroReceita { get; set; }

        [Display(Name = "CPF/CNPJ do Interessado:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReceitaAgroExterna? SituacaoValorID { get; set; }

        public List<ResultadoConsultaReceitaAgroExternaViewModel> Receitas { get; set; }
    }
}