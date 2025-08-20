namespace Domain.Logic.Entities.Cadastro.Calendario
{
    using System;
    using Architecture;
    using ConstantTypes;
    using Autenticacao;
    public class CalendarioPerfil : BaseEntity
    {
        public CalendarioPerfil() { }
        public CalendarioPerfil(int perfilID, int metodoID, int usuarioID)
        {
            PerfilID = perfilID;
            MetodoID = metodoID;
            SituacaoValorID = ESituacaoCalendario.ATIVO;
            UsuarioCadastroID = usuarioID;
            DataCadastro = DateTime.Now;
        }
        public int CalendarioPerfilID { get; set; }
        public int CalendarioID { get; set; }
        public int PerfilID { get; set; }
        public int MetodoID { get; set; }
        public ESituacaoCalendario SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Calendario Calendario { get; set; }
        public virtual Perfil Perfil { get; set; }
        public virtual Metodo Metodo { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        internal void Cancelar(int usuarioID)
        {
            if(SituacaoValorID == ESituacaoCalendario.CANCELADO) return;

            SituacaoValorID = ESituacaoCalendario.CANCELADO;
            DataAtualizacao = DateTime.Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        public override bool EstadoValido()
        {
            if (PerfilID <= 0)
                AdicionarQuebraDeRegra("Informe o Perfil!");

            if (MetodoID <= 0)
                AdicionarQuebraDeRegra("Informe o Método!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Informe a Situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Informe o Usuário de Cadastro!");

            if (DataCadastro == DateTime.MinValue)
                AdicionarQuebraDeRegra("Informe a Data de Cadastro!");

            return EhValido;
        }
    }
}
