namespace Application.ViewModel.Autenticacao.Usuario
{
    using Base;
    using Domain.Logic.ConstantTypes;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class VisualizarUsuarioViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }
        public int UsuarioID { get; set; }

        [Display(Name = "Cpf:")]
        public string Cpf { get; set; }

        [Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Display(Name = "Data de Validade da Senha:")]
        public DateTime? DataValidadeSenha { get; set; }

        [Display(Name = "Situação da Senha:")]
        public ESituacao SituacaoSenhaID { get; set; }

        [Display(Name = "Situação:")]
        public ESituacao SituacaoUsuarioID { get; set; }

        [Display(Name = "E-mail válido:")]
        public EBoleano EmailValido { get; set; }

        [Display(Name = "Imagem:")]
        public string Imagem { get; set; }
        public Guid? AvatarArquivoID { get; set; }

        [Display(Name = "Data:")]
        public DateTime DataCadastro { get; set; }

        [Display(Name = "Data:")]
        public DateTime? DataAtualizacao { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioCadastro { get; set; }

        [Display(Name = "Usuário:")]
        public string UsuarioAtualizacao { get; set; }

        //campo utlizado para seleção na grid
        public bool Selecionado { get; set; }

        public List<VisualizarUsuarioConfiguracaoNotificacaoViewModel> ConfiguracoesNotificacao { get; set; } = new List<VisualizarUsuarioConfiguracaoNotificacaoViewModel>();
    }
}