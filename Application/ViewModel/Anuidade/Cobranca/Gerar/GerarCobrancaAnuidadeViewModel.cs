namespace Application.ViewModel.Anuidade.Cobranca.Gerar
{
    using Base;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes.Financeiro;
    using System.Web.Mvc;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using static System.DateTime;
    public class GerarCobrancaAnuidadeViewModel : BaseViewModel
    {
        private readonly int maiorExercicio = Today.AddYears(-1).Year;  //Today.Month < EMes.ABRIL.ToInt16() ? Today.AddYears(-2).Year : Today.AddYears(-1).Year;
        private readonly int menorExercicio = Today.Month < EMes.ABRIL.ToInt16() ? Today.AddYears(-5).Year : Today.AddYears(-4).Year;


        [Required(ErrorMessage = "Campo obrigatório!"), Display(Name = "Tipo Pessoa:")]
        public ETipoPessoa? TipoPessoa { get; set; }

        [Display(Name = "CPF/CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Nível:")]
        public ETipoCriterioCobrancaAnuidadeProfissional? TipoCriterioCobrancaID { get; set; }

        [Display(Name = "Exercício:")]
        public int? Exercicio { get; set; }


        [Display(Name = "Situação:")]
        public ESituacaoProfissionalSistema? SituacaoValorID { get; set; }

        public List<SelectListItem> Exercicios { get; set; } = new List<SelectListItem>();

        public List<int> PessoaIDs { get; set; } = new List<int>();
        public List<string> CpfCnpjs { get; set; } = new List<string>();
        public List<ResultadoConsultaEmpresaViewModel> Empresas { get; set; } = new List<ResultadoConsultaEmpresaViewModel>();
        public List<ResultadoConsultaProfissionalViewModel> Profissionais { get; set; } = new List<ResultadoConsultaProfissionalViewModel>();


        public void ConfigurarExercico()
        {
            for (int i = menorExercicio; i <= maiorExercicio; i++)
            {
                Exercicios.Add(new SelectListItem {Value = i.ToString(), Text = i.ToString()});
            }
        }
    }
}