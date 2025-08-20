namespace Application.ViewModel.GestaoPessoal.Colaborador
{
    using Administracao;
    using Base;
    using Cadastro.Pessoa;
    using Cadastro.Valor;
    using Domain.Logic.ConstantTypes.GestaoPessoal;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class EditarOuInserirColaboradorViewModel : BaseViewModel
    {

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "CPF:")]
        public string Cpf { get; set; }

        public int ColaboradorID { get; set; }
        public int? ColaboradorEnquadramentoFuncionalID { get; set; }
        public bool EnquadramentoFuncionalExigeInfoConselho { get; set; }
        public List<InserirColaboradorAreaLotacaoViewModel> Lotacoes { get; set; } = new List<InserirColaboradorAreaLotacaoViewModel>();
        public bool EhEdicao { get; set; }

        [Display(Name = "Colaborador:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? PessoaFisicaID { get; set; }
        public IEnumerable<PessoaFisicaViewModel> PessoasFisicas { get; set; } = new List<PessoaFisicaViewModel>();

        [Display(Name = "Matrícula:")]
        public int? Matricula { get; set; }

        [Display(Name = "Enquadramento:"), Required(ErrorMessage = "Campo obrigatório!")]
        public int? CargoID { get; set; }
        public IEnumerable<CargoViewModel> Cargos { get; set; } = new List<CargoViewModel>();

        [Display(Name = "Data de Início:"), Required(ErrorMessage = "Campo obrigatório!")]
        public DateTime? DataInicioEnquadramento { get; set; }

        [Display(Name = "Tipo Conselho:")]
        public ETipoConselho? TipoConselhoValorID { get; set; }
        public IEnumerable<ValorViewModel> TiposConselho { get; set; } = new List<ValorViewModel>();

        [Display(Name = "Número do Conselho:"), StringLength(20, ErrorMessage = "O <strong>Número do Conselho</strong> deve possuir no máximo 20 caracteres!")]
        public string NumeroConselho { get; set; }

        [Display(Name = "Efetivo?")]
        public bool Efetivo { get; set; }

        [Display(Name = "Data de Validade:")]
        public DateTime? DataValidade { get; set; }
    }
}