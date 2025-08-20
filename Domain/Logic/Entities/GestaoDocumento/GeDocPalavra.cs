namespace Domain.Logic.Entities.GestaoDocumento
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class GeDocPalavra : BaseEntity
    {
        public GeDocPalavra() { }

        public GeDocPalavra(GeDocPalavraChave palavraChave, int usuarioID)
        {
            PalavraChave = palavraChave;
            GeDocPalavraChaveID = palavraChave.GeDocPalavraChaveID;
            SituacaoValorID = ESituacaoGeDocPalavra.PENDENTE;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int GeDocPalavraID { get; set; }
        public int GeDocPalavraChaveID { get; set; }
        public int GeDocID { get; set; }
        public bool Cancelada { get; set; }
        public ESituacaoGeDocPalavra SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual GeDocPalavraChave PalavraChave { get; set; }
        public virtual GeDoc Documento { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (PalavraChave == null)
                AdicionarQuebraDeRegra("Obrigatório informar a palavra chave!");
            else
            {
                PalavraChave.VerificaSeEstaComSituacao(ESituacaoGeDocPalavraChave.ATIVA);
                if (!PalavraChave.EhValido) AdicionarQuebrasDeRegra(PalavraChave.ObterMensagens());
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
            return PalavraChave?.Descricao ?? string.Empty;
        }

        public void MarcarParaSerCancelada(int usuarioID)
        {
            VerificaSePodeSerCancelada();
            if (!EhValido) return;

            Cancelada = true;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSePodeSerCancelada();
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoGeDocPalavra.CANCELADA, usuarioID);
        }

        public void Ativar(int usuarioID)
        {
            VerificaSePodeSerAtivada();
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoGeDocPalavra.ATIVA, usuarioID);
        }

        private void AtualizarSituacao(ESituacaoGeDocPalavra situacao, int usuarioID)
        {
            SituacaoValorID = situacao;
            AtribuirDataAtualizacaoUsuarioAtualizacao(usuarioID);
        }
        private void AtribuirDataAtualizacaoUsuarioAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
        private void VerificaSePodeSerCancelada()
        {
            if (SituacaoValorID != ESituacaoGeDocPalavra.CANCELADA) return;

            AdicionarQuebraDeRegra($"Não é possível cancelar a palavra {this} porque a mesmo está com a situação {SituacaoValorID.Descricao().ToLower()}!");
        }
        private void VerificaSePodeSerAtivada()
        {
            if (SituacaoValorID == ESituacaoGeDocPalavra.PENDENTE) return;

            AdicionarQuebraDeRegra($"Não é possível ativar a palavra {this} porque a mesmo está com a situação {SituacaoValorID.Descricao().ToLower()}!");
        }

        public void ConfigurarCamposParaInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
            SituacaoValorID = ESituacaoGeDocPalavra.ATIVA;
        }
    }
}