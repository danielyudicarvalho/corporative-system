namespace Application.ViewModel.Administracao.Versao
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;

    public class VisualizarVersaoViewModel
    {
        public int VersaoID { get; set; }

        [Display(Name = "Versão:")]
        public string NomeVersao { get; set; }

        [Display(Name = "Descrição:")]
        public string Descricao { get; set; }

        [Display(Name = "Tipo da versão:")]
        public ETipoVersao? TipoVersaoValorID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacao SituacaoValorID { get; set; }

        [Display(Name = "Data Cadastro:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "DAta Atulização:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário Cadastro:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário Atulização:")]
        public string UsuarioAtualizacao { get; set; }
        public Guid ArquivoID { get; set; }
    }
}