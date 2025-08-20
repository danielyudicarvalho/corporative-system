using System;
using System.ComponentModel.DataAnnotations;
using Domain.Logic.ConstantTypes;

namespace Application.ViewModel.GestaoPessoal.Folha
{
    public class FolhaPagamentoViewModel
    {
        public int FolhaPagamentoID { get; set; }

        [Display(Name = "Código:")]
        [Required(ErrorMessage = "Informe o Código?")]
        public int? Codigo { get; set; }

        [Display(Name = "Situação:")]
        public ESituacaoFolhaPagamento? SituacaoValorID { get; set; }

        [Display(Name = "Data Cadastro:")]
        public DateTime? DataCadastro { get; set; }

        public int? UsuarioCadastroID { get; set; }

        [Display(Name = "Data Atualização:")]
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        [Display(Name = "Data Ativação:")]
        public DateTime? DataAtivacao { get; set; }
        public int? UsuarioAtivacaoID { get; set; }

        [Display(Name = "Usuário Cadastro:")]
        public string NomeUsuarioCadastro { get; set; }

        [Display(Name = "Usuário Atualização:")]
        public string NomeUsuarioAtualizacao { get; set; }

        [Display(Name = "Usuário Ativação:")]
        public string NomeUsuarioAtivacao { get; set; }
    }
}
