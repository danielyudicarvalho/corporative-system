namespace Domain.Logic.Entities.Diaria.SolicitacaoDevolucao
{
    using Architecture;
    using Autenticacao;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using System;
    using static System.DateTime;

    public class DiariaDevolucaoValorItem : BaseEntity
    {
        public DiariaDevolucaoValorItem() { }

        public DiariaDevolucaoValorItem(string observacao, int usuarioID)
        {
            Observacao = observacao;
            ConfigurarCamposInsercao(usuarioID);
        }

        public int DiariaDevolucaoValorItemID { get; set; }
        public int DiariaDevolucaoValorID { get; set; }
        public int? SumarioAnexoID { get; set; }
        public string Observacao { get; set; }
        public int? DiariaMotivoRejeicaoID { get; set; }
        public string JustificativaRejeicao { get; set; }
        public string ObservacaoRejeicao { get; set; }
        public ESituacaoDiariaDevolucaoValorItem SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaDevolucaoValor DevolucaoValor { get; set; }
        public virtual SumarioAnexo SumarioAnexo { get; set; }
        public virtual DiariaMotivo MotivoRejeicao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public Anexo ComprovantePagamento { get; set; }

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaDevolucaoValorItem situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação não é {situacao.Descricao()}!");
        }

        public override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        internal void EstadoValidoManual()
        {
            EstadoValidoManualOuGeradoPelaAnalise();

            if (ComprovantePagamento?.Arquivo == null || ComprovantePagamento.Arquivo.Length <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o comprovante de pagamento!");
        }

        internal void EstadoValidoItemGeradoPelaAnaliseDePrestacao()
        {
            EstadoValidoManualOuGeradoPelaAnalise();

            if (string.IsNullOrWhiteSpace(Observacao))
                AdicionarQuebraDeRegra("Obrigatório informar a observação!");
        }

        public void Rejeitar(string justificativa, string observacao, int motivoRejeicaoID, int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaDevolucaoValorItem.PENDENTE);
            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaDevolucaoValorItem.REJEITADA;
            JustificativaRejeicao = justificativa;
            ObservacaoRejeicao = observacao;
            DiariaMotivoRejeicaoID = motivoRejeicaoID;
            InformarUsuarioDataAtualizacao(usuarioID);

            ValidarRejeicao();

        }

        public void Deferir(int usuarioID)
        {
            VerificaSeEstaComSituacao(ESituacaoDiariaDevolucaoValorItem.PENDENTE);

            if (!EhValido) return;

            SituacaoValorID = ESituacaoDiariaDevolucaoValorItem.DEFERIDA;
            InformarUsuarioDataAtualizacao(usuarioID);
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoDiariaDevolucaoValorItem.PENDENTE;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        private void EstadoValidoManualOuGeradoPelaAnalise()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");
        }
        private void ValidarRejeicao()
        {
            if (string.IsNullOrEmpty(JustificativaRejeicao))
                AdicionarQuebraDeRegra("A justificativa da rejeição não foi informada!");


            if (DiariaMotivoRejeicaoID == null || DiariaMotivoRejeicaoID <= 0)
                AdicionarQuebraDeRegra("O motivo da rejeição não foi informado!");

        }
        private void InformarUsuarioDataAtualizacao(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            DataAtualizacao = Now;
        }
    }
}