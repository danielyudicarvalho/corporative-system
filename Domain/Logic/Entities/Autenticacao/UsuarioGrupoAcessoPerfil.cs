namespace Domain.Logic.Entities.Autenticacao
{
    using Architecture;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class UsuarioGrupoAcessoPerfil : BaseEntity
    {

        public UsuarioGrupoAcessoPerfil() {}

        public UsuarioGrupoAcessoPerfil(int grupoAcessoPerfilID, int usuarioID)
        {
            GrupoAcessoPerfilID = grupoAcessoPerfilID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoID = ESituacao.ATIVO;
        }
        public UsuarioGrupoAcessoPerfil(GrupoAcessoPerfil grupoAcessoPerfil, int usuarioID)
        {
            GrupoAcessoPerfil = grupoAcessoPerfil;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoID = ESituacao.ATIVO;
        }

        public int UsuarioID { get; set; }
        public int GrupoAcessoPerfilID { get; set; }
        public ESituacao SituacaoID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual GrupoAcessoPerfil GrupoAcessoPerfil { get; set; }
        public virtual Usuario Usuario { get; set; }

        public void Ativar(int usuarioID)
        {
            if(SituacaoID == ESituacao.ATIVO) return;

            SituacaoID = ESituacao.ATIVO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            if(SituacaoID == ESituacao.CANCELADO) return;

            SituacaoID = ESituacao.CANCELADO;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public override bool EstadoValido()
        {
            if(GrupoAcessoPerfilID <=0)
                AdicionarQuebraDeRegra("Grupo acesso perfil não informado!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Usuario de cadastro não informado!");

            if (SituacaoID == 0)
                AdicionarQuebraDeRegra("Situação não informada!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Data de cadastro não informada!");

            return EhValido;
        }

        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}