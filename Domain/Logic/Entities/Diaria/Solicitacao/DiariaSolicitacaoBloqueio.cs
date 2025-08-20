namespace Domain.Logic.Entities.Diaria.Solicitacao
{
    using Architecture;
    using Autenticacao;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using System;
    using static System.DateTime;

    public class DiariaSolicitacaoBloqueio : BaseEntity
    {
        public DiariaSolicitacaoBloqueio() { }

        public DiariaSolicitacaoBloqueio(EMotivoBloqueioSolicitacaoDiaria motivo, int usuarioID)
        {
            MotivoBloqueioValorID = motivo;
            SituacaoValorID = ESituacaoDiariaSolicitacaoBloqueio.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        public int DiariaSolicitacaoBloqueioID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public EMotivoBloqueioSolicitacaoDiaria MotivoBloqueioValorID { get; set; }
        public ESituacaoDiariaSolicitacaoBloqueio SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        internal void Finalizar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoDiariaSolicitacaoBloqueio.FINALIZADO, usuarioID);
        }

        public override bool EstadoValido()
        {
            if (MotivoBloqueioValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o motivo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void Cancelar(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacaoBloqueio.ATIVO);
            if (!EhValido) return;

            AtualizarSituacao(ESituacaoDiariaSolicitacaoBloqueio.CANCELADO, usuarioID);
        }

        private void AtualizarSituacao(ESituacaoDiariaSolicitacaoBloqueio situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
        private void VerificaSeEstaComSituacao(ESituacaoDiariaSolicitacaoBloqueio situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação {situacao.Descricao()}!");
        }
    }
}