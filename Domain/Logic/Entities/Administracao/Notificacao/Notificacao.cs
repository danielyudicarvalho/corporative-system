namespace Domain.Logic.Entities.Administracao.Notificacao
{
    using Architecture;
    using Autenticacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class Notificacao : BaseEntity
    {
        public Notificacao() { }

        public Notificacao(string titulo, string mensagem, Usuario usuarioNotificado)
        {
            Titulo = titulo;
            Mensagem = mensagem;
            Usuarios.Add(usuarioNotificado);
        }

        public int NotificacaoID { get; set; }
        public string Titulo { get; set; }
        public string Mensagem { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataValidade { get; set; }
        public int UsuarioCadastroID { get; set; }

        public virtual Usuario Usuario { get; set; }

        public virtual ICollection<Perfil> Perfis { get; set; } = new List<Perfil>();
        public virtual ICollection<Usuario> Usuarios { get; set; } = new List<Usuario>();
        public virtual ICollection<NotificacaoLida> NotificacoesLidas { get; set; } = new List<NotificacaoLida>();

        public string Resumo => Mensagem.Length > 100 ? Mensagem.Substring(0, 99) : Mensagem;

        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(Titulo))
                AdicionarQuebraDeRegra("Obrigatório informar o Titulo!");

            if (string.IsNullOrWhiteSpace(Mensagem))
                AdicionarQuebraDeRegra("Obrigatório informar a Mensagem!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário de Cadastro!");

            if (!Usuarios.Any() && !Perfis.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um Usuário ou Perfil de Acesso!");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
    }
}