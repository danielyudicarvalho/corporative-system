namespace Application.ViewModel.GestaoPessoal.Colaborador.Visualizar
{
    using Administracao.PessoaArea;
    using Base;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.GestaoPessoal;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    public class VisualizarColaboradorViewModel : BaseViewModel
    {
        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }
        public int ColaboradorID { get; set; }
        public int PessoaFisicaID { get; set; }
        public int ColaboradorEnquadramentoFuncionalID { get; set; }
        public bool EnquadramentoFuncionalExigeInfoConselho { get; set; }

        [Display(Name = "Matrícula:")]
        public int? Matricula { get; set; }

        [Display(Name = "Enquadramento:")]
        public int CargoID { get; set; }
        public string Cargo { get; set; }

        [Display(Name = "Data de Início:")]
        public DateTime DataInicioEnquadramento { get; set; }

        [Display(Name = "Tipo Conselho:")]
        public ETipoConselho? TipoConselhoValorID { get; set; }

        [Display(Name = "Número do Conselho:")]
        public string NumeroConselho { get; set; }

        [Display(Name = "Efetivo?")]
        public bool Efetivo { get; set; }

        [Display(Name = "Data de Validade:")]
        public DateTime? DataValidade { get; set; }


        [Display(Name = "Situação:")]
        public ESituacaoColaborador SituacaoValorID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao{ get; set; }

        public bool PodeEditar { get; internal set; }
        public bool PodeAtivar { get; internal set; }
        public bool PodeInativar { get; internal set; }

        public IList<VisualizarColaboradorHistoricoViewModel> Historicos { get; set; } = new List<VisualizarColaboradorHistoricoViewModel>();
        public IList<VisualizarPessoaAreaViewModel> PessoasAreas { get; set; } = new List<VisualizarPessoaAreaViewModel>();
        public IList<VisualizarColaboradorEnquadramentoFuncionalViewModel> Enquadramentos { get; set; } = new List<VisualizarColaboradorEnquadramentoFuncionalViewModel>();
        public IList<VisualizarColaboradorAfastamentoViewModel> Afastamentos { get; set; } = new List<VisualizarColaboradorAfastamentoViewModel>();
        public IList<VisualizarColaboradorAcessoForaExpedienteViewModel> AcessosForaExpediente { get; set; } = new List<VisualizarColaboradorAcessoForaExpedienteViewModel>();

    }
}
