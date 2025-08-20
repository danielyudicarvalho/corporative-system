namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using System;
    using static System.DateTime;

    public class UsuarioHistoricoLogin : BaseEntity
    {
        public int UsuarioHistoricoLoginID { get; set; }
        public int UsuarioID { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public DateTime DataLogin { get; set; }
        public string Ip { get; set; }
        public Guid? UsuarioAcessoGovBrID { get; set; }

        public virtual Usuario Usuario { get; set; }
        public virtual GrupoAcessoPerfil GrupoAcessoPerfil { get; set; }

        public override bool EstadoValido()
        {
            if (GrupoAcessoPerfilID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o grupo de acesso!");

            if (DataLogin == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de login!");

            return EhValido;
        }
    }
}