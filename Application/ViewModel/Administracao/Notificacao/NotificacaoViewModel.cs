namespace Application.ViewModel.Administracao.Notificacao
{
    using Application.ViewModel.Autenticacao.Perfil;
    using Base;
    using Domain.Logic.Entities.Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using System.Web.Mvc;

    public class NotificacaoViewModel : BaseViewModel
    {
        [StringLength(50, ErrorMessage = "O Título deve ter no máximo 50 caracteres."), Display(Name = "Título:"), Required(ErrorMessage = "Informe o título.")]
        public string Titulo { get; set; }

        [Display(Name = "Mensagem:"), Required(ErrorMessage = "Informe a mensagem."), AllowHtml, DataType(DataType.MultilineText)]
        public string Mensagem { get; set; }

        [Display(Name = "Data de Validade:")]
        public DateTime? DataValidade { get; set; }

        public IList<ResultadoConsultaPerfilViewModel> Perfis { get; set; } = new List<ResultadoConsultaPerfilViewModel>();
        public List<int> PerfisSelecionado { get; set; } = new List<int>();

        [Display(Name = "Usuários notificados:")]
        public List<int> UsuariosPermitidos { get; set; } = new List<int>();

        public IQueryable<Usuario> Usuarios { get; set; }
    }
}