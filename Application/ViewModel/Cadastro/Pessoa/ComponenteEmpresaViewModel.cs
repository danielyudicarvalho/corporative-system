namespace Application.ViewModel.Cadastro.Pessoa
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class ComponenteEmpresaViewModel
    {
        public int PessoaJuridicaID { get; set; }
        public int ComponenteEmpresaID { get; set; }
        public ETipoEmpresa TipoEmpresaValorID { get; set; }

        [Display(Name = "É Profissional Habilitado?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool EhProfissionalHabilitado { get; set; }

        [Display(Name = "É Empresa Habilitada?"), Required(ErrorMessage = "Campo Obrigatório!")]
        public bool EhEmpresaHabilitada { get; set; }

        [Display(Name = "Empresa Habilitada:"), Required(ErrorMessage = "Informe a Empresa!")]
        public int? EmpresaSistemaID { get; set; }
        public List<EmpresaSistema> Empresas { get; set; } = new List<EmpresaSistema>();

        [Display(Name = "Profissional Habilitado:"), Required(ErrorMessage = "Informe o Profissional!")]
        public int? ProfissionalSistemaID { get; set; }
        public List<ProfissionalSistema> Profissionais { get; set; } = new List<ProfissionalSistema>();

        [Display(Name = "Nome:"), Required(ErrorMessage = "Informe o Nome!")]
        public string Nome { get; set; }

        [Display(Name = "CPF/CNPJ:"), Required(ErrorMessage = "Informe o CPF!")]
        public string CpfCnpj { get; set; }

        [Display(Name = "Cargo:"), Required(ErrorMessage = "Informe o Cargo!")]
        public int? QualificacaoPJID { get; set; }
        public List<QualificacaoPJ> Qualificacoes { get; set; } = new List<QualificacaoPJ>();

        [Display(Name = "Formação:"), Required(ErrorMessage = "Informe a Formação!")]
        public string Formacao { get; set; }

        [Display(Name = "Grau de Instrução:"), Required(ErrorMessage = "Informe o Grau de Instrução!")]
        public int? GrauInstrucaoValorID { get; set; }
        public EGrauInstrucao EGrauInstrucao { get; set; }
        public string GrauInstrucaoNome { get; set; }

        [Display(Name = "Quantidade de Cotas do Componente:"), Required(ErrorMessage = "Informe a Quantidade de Cotas!"), Range(1, int.MaxValue, ErrorMessage = "A quantidade dever ser maior que zero!")]
        public int? QuantidadeCotas { get; set; }

        public List<ComponenteEmpresa> Componentes { get; set; } = new List<ComponenteEmpresa>();
    }
}