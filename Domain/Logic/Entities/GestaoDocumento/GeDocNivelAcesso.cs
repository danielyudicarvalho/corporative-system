namespace Domain.Logic.Entities.GestaoDocumento
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Autenticacao;
    using System;
    using static System.DateTime;

    public class GeDocNivelAcesso : BaseEntity
    {
        public GeDocNivelAcesso() { }

        public GeDocNivelAcesso(EGrupoPerfil grupoPerfilValorID, int usuarioID)
        {
            GrupoPerfilValorID = grupoPerfilValorID;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoGeDocNivelAcesso.PENDENTE;
        }

        public GeDocNivelAcesso(EGrupoPerfil grupoPerfilValorID, Perfil perfil, int usuarioID)
        {
            GrupoPerfilValorID = grupoPerfilValorID;
            PerfilID = perfil?.PerfilID ?? 0;
            Perfil = perfil;
            UsuarioCadastroID = usuarioID;
            DataCadastro = Now;
            SituacaoValorID = ESituacaoGeDocNivelAcesso.PENDENTE;
        }

        public int GeDocNivelAcessoID { get; set; }
        public int GeDocID { get; set; }
        public EGrupoPerfil GrupoPerfilValorID { get; set; }
        public int? PerfilID { get; set; }
        public bool Cancelado { get; set; }
        public ESituacaoGeDocNivelAcesso SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual GeDoc Documento { get; set; }
        public virtual Perfil Perfil { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (GrupoPerfilValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o grupo de acesso!");

            if (PerfilID.HasValue && (PerfilID <= 0 || Perfil == null))
                AdicionarQuebraDeRegra("Obrigatório informar o perfil!");
            else if (Perfil != null)
            {
                if (GrupoPerfilValorID > 0)
                    Perfil.VerificaSePertenceAoGrupoPerfil(GrupoPerfilValorID);

                Perfil.VerificaSeEstaComSituacao(ESituacaoPerfil.ATIVO);
                if (!Perfil.EhValido)
                {
                    EhValido = false;
                    AdicionarMensagens(Perfil.ObterMensagens());
                }
            }

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        public override string ToString()
        {
            return $"{GrupoPerfilValorID.Descricao()}{(Perfil != null ? $" - {Perfil.Nome}" : string.Empty)}";
        }

        public void MarcarParaSerCancelado(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            Cancelado = true;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelado();
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoGeDocNivelAcesso.CANCELADO, usuarioID);
        }

        public void Ativar(int usuarioID)
        {
            VerificaSePodeSerAtivado();
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoGeDocNivelAcesso.ATIVO, usuarioID);
        }

        public GeDocNivelAcesso Clonar()
        {
            return new GeDocNivelAcesso
            {
                Perfil = Perfil,
                PerfilID = PerfilID,
                GrupoPerfilValorID = GrupoPerfilValorID
            };
        }

        internal void ConfigurarCamposParaInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoGeDocNivelAcesso.ATIVO;
        }

        private void AtualizarSituacao(ESituacaoGeDocNivelAcesso situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void VerificaSePodeSerCancelado()
        {
            if (SituacaoValorID != ESituacaoGeDocNivelAcesso.CANCELADO) return;

            AdicionarQuebraDeRegra($"Não é possível cancelar o nível de acesso {this} porque o mesmo está com a situação {SituacaoValorID.Descricao().ToLower()}!");
        }
        private void VerificaSePodeSerAtivado()
        {
            if (SituacaoValorID == ESituacaoGeDocNivelAcesso.PENDENTE) return;

            AdicionarQuebraDeRegra($"Não é possível ativar o nível de acesso {this} porque o mesmo está com a situação {SituacaoValorID.Descricao().ToLower()}!");
        }
    }
}