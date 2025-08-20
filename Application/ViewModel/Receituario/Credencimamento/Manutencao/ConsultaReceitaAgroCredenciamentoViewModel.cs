namespace Application.ViewModel.Receituario.Credencimamento.Manutencao
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ConsultaReceitaAgroCredenciamentoViewModel : BaseViewModel
    {
        public ConsultaReceitaAgroCredenciamentoViewModel()
        {
            Credenciados = new List<ResultadoConsultaReceitaAgroCredenciamentoViewModel>();
        }

        public int ReceitaAgroCredenciamentoID { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nome do Interessado:")]
        public string Nome { get; set; }

        [Display(Name = "CPF do Profissional:")]
        public string CpfProfissional { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoReceitaAgroCredenciamento? SituacaoValorID { get; set; }

        public List<ResultadoConsultaReceitaAgroCredenciamentoViewModel> Credenciados { get; set; }
    }
}