using System;

namespace Application.ViewModel.Cadastro.EmpresaSistema.Visualizar.Home
{
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    public class VisualizarEmpresaSistemaHomeViewModel
    {
        public int PessoaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacao SituacaoValorID { get; set; }

        [Display(Name = "Nome Fantasia:")]
        public string Nome { get; set; }

        [Display(Name = "CNPJ:")]
        public string CpfCnpj { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Razão Social:")]
        public string RazaoSocial { get; set; }

        [Display(Name = "Número do Registro:")]
        public string NumeroRegistro { get; set; }

        [Display(Name = "Número do Visto:")]
        public string NumeroVisto { get; set; }

        [Display(Name = "Data Validade Visto:")]
        public DateTime? DataValidadeVisto { get; set; }

        [Display(Name = "Tipo Empresa Sistema:")]
        public ETipoEmpresaSistema? TipoEmpresaSistemaValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoEmpresaSistema SituacaoEmpresaSistemaValorID { get; set; }

        [Display(Name = "Motivo Situação:")]
        public EMotivoSituacaoEmpresaSistema? MotivoSituacaoValorID { get; set; }

    }
}
