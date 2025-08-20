namespace Application.ViewModel.Anuidade
{
    using Cadastro.EmpresaSistema;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using Domain.Logic.Entities.Anuidade.Poco;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using ViewModel.Base;
    public class RenegociarAnuidadeViewModel: BaseViewModel
    {
        public int PessoaID { get; set; }
        public string CpfCnpj => (ProfissionalSistema != null ? ProfissionalSistema.CpfCnpj : EmpresaSistema.CpfCnpj).FormatarIeCpfCnpj();
        public string NomeOuRazaoSocial => ProfissionalSistema != null ? ProfissionalSistema.Nome : EmpresaSistema.RazaoSocial;
        public string Situacao => ProfissionalSistema != null ? ProfissionalSistema.SituacaoProfissionalValorID.Descricao() : EmpresaSistema.SituacaoEmpresaSistemaValorID.Descricao();

        [Display(Name = "Exercício:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? Exercicio { get; set; }

        [Display(Name = "Quantidade de Parcelas:"), Required(ErrorMessage = "Campo Obrigatório!")]
        public int? QuantidadeDeParcelas { get; set; }

        public ProfissionalSistemaViewModel ProfissionalSistema { get; set; }
        public EmpresaSistemaViewModel EmpresaSistema { get; set; }

        public decimal ValorMinimoParcela { get; set; }
        public bool ParcelamentoNaoPodeUltrapassarExercicio => Dividas.Any(x => x.ParcelamentoNaoPodeUltrapassarExercicio);
        public DateTime UltimoDiaDoAno => DateTime.Today.LastDayOfYear();
        public List<Divida> Dividas { get; set; } = new List<Divida>();
        public Dictionary<int, Dictionary<int, List<ParcelaAnuidadePoco>>> Parcelas { get; set; } = new Dictionary<int, Dictionary<int, List<ParcelaAnuidadePoco>>>();
    }
}