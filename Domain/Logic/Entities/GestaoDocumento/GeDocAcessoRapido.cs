namespace Domain.Logic.Entities.GestaoDocumento
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class GeDocAcessoRapido : BaseEntity
    {
        public GeDocAcessoRapido() { }

        public GeDocAcessoRapido(UsuarioLogado usuarioLogado, ESituacaoGeDocAcessoRapido situacaoValorID)
        {
            UsuarioID = usuarioLogado.UsuarioID;
            UsuarioCadastroID = usuarioLogado.UsuarioID;
            DataCadastro = Now;
            SituacaoValorID = situacaoValorID;
        }

        public int GeDocAcessoRapidoID { get; set; }
        public int GeDocID { get; set; }
        public int UsuarioID { get; set; }
        public ESituacaoGeDocAcessoRapido SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual GeDoc Documento { get; set; }
        public virtual Usuario Usuario { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public override bool EstadoValido()
        {
            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        public void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoGeDocAcessoRapido.ATIVO);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoGeDocAcessoRapido.CANCELADO;
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void VerificaSeEstaComSituacao(ESituacaoGeDocAcessoRapido situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"O acesso rápido não está {situacao.Descricao()}!");
        }
    }
}