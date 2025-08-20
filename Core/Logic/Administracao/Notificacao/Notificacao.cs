using System;
using System.Collections.Generic;
using Core.Logic.Autenticacao;

namespace Core.Logic.Administracao.Notificacao
{
    public class Notificacao
    {
        public Notificacao()
        {
            Perfis = new List<Perfil>();
            Usuarios = new List<Usuario>();
            NotificacoesLidas = new List<NotificacaoLida>();
        }


        public int NotificacaoID { get; set; }

        public string Titulo { get; set; }

        public string Mensagem { get; set; }

        public string Resumo => Mensagem.Length > 100  ? Mensagem.Substring(0, 99) : Mensagem;

        public DateTime DataCadastro { get; set; }

        public DateTime? DataValidade { get; set; }

        public int UsuarioCadastroID { get; set; }

        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<Perfil> Perfis { get; set; }

        public virtual ICollection<Usuario> Usuarios { get; set; }

        public virtual ICollection<NotificacaoLida> NotificacoesLidas { get; set; }
    }
}
