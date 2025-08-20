namespace Application.ViewModel.Autenticacao.Usuario
{
    using Base;
    using Commons.Util;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;

    public class UsuarioViewModel : BaseViewModel
    {
        public int PessoaID { get; set; }
        public int UsuarioID { get; set; }
        public string CpfNome => $"{Cpf.FormatarCPF()} - {Nome}";
        public List<GrupoAcessoPerfil> GrupoAcessoPerfils { get; set; } = new List<GrupoAcessoPerfil>();
        public List<int> GrupoAcessoPerfisPermitidos { get; set; } = new List<int>();

        [Required(ErrorMessage = "Informe o CPF."), Display(Name = "CPF:")]
        public string Cpf { get; set; }

        [Required(ErrorMessage = "Informe o nome."), StringLength(200, ErrorMessage = "Nome deve possuir no máximo 200 caracteres!"), Display(Name = "Nome:")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "Informe o e-mail."), RegularExpression(@"\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*", ErrorMessage = "E-mail em formato inválido"), StringLength(100, ErrorMessage = "O e-mail deve possuir no máximo 100 caracteres!"), Display(Name = "E-mail:")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Informe a data de nascimento."), Display(Name = "Data de Nascimento:")]
        public DateTime? DataNascimento { get; set; }
    }
}