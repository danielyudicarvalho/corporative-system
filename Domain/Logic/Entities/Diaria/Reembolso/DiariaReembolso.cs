namespace Domain.Logic.Entities.Diaria.Reembolso
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Cadastro.Arquivo;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Diaria;
    using Solicitacao;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaReembolso : BaseEntity
    {
        public int DiariaReembolsoID { get; set; }
        public int DiariaSolicitacaoID { get; set; }
        public long ProtocoloID { get; set; }
        public decimal Valor { get; set; }
        public int? SumarioAnexoID { get; set; }
        public string Justificativa { get; set; }
        public ESituacaoDiariaReembolsoAnalise? SituacaoAnaliseValorID { get; set; }
        public string JustificativaAnalise { get; set; }
        public DateTime? DataAnalise { get; set; }
        public int? UsuarioAnaliseID { get; set; }
        public string JustificativaIndeferimento { get; set; }
        public ESituacaoDiariaReembolsoAutorizacao? SituacaoAutorizacaoValorID { get; set; }
        public int? DiariaMotivoIndeferimentoID { get; set; }
        public DateTime? DataAutorizacao { get; set; }
        public int? UsuarioAutorizadorID { get; set; }
        public int? DiariaAutorizadorID { get; set; }
        public int? SumarioAnexoPagamentoID { get; set; }
        public int? UsuarioInformouPagamentoID { get; set; }
        public DateTime? DataInformouPagamento { get; set; }
        public ESituacaoDiariaReembolso SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual DiariaSolicitacao Solicitacao { get; set; }
        public virtual Protocolo Protocolo { get; set; }
        public virtual SumarioAnexo Anexo { get; set; }
        public virtual SumarioAnexo AnexoPagamento { get; set; }
        public virtual DiariaMotivo MotivoIndeferimento { get; set; }
        public virtual Usuario UsuarioAnalise { get; set; }
        public virtual Usuario UsuarioAutorizador { get; set; }
        public virtual Usuario UsuarioInformouPagamento { get; set; }
        public virtual DiariaAutorizador Autorizador { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }

        public virtual ICollection<DiariaMotivo> MotivosRejeicao { get; set; } = new List<DiariaMotivo>();
        public virtual ICollection<DiariaReembolsoHistorico> Historicos { get; set; } = new List<DiariaReembolsoHistorico>();

        public List<Anexo> Anexos { get; set; } = new List<Anexo>();
        public Anexo AnexoPag { get; set; }

        public override bool EstadoValido()
        {
            if (Protocolo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o protocolo!");

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor total para reembolso!");

            if (string.IsNullOrWhiteSpace(Justificativa))
                AdicionarQuebraDeRegra("Obrigatório informar a justificativa!");

            if (!Anexos.Any())
                AdicionarQuebraDeRegra("Obrigatório informar ao menos um anexo!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            return EhValido;
        }

        internal void ConfigurarCamposInsercao(int usuarioID)
        {
            SituacaoValorID = ESituacaoDiariaReembolso.AGUARDANDO_ANÁLISE;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;

            AdicionarHistorico(EAcaoDiariaReembolso.Solicitação_de_Reembolso, usuarioID);
        }

        internal void VerificaSeEstaComSituacao(ESituacaoDiariaReembolso situacao)
        {
            if (SituacaoValorID == situacao) return;

            AdicionarQuebraDeRegra($"A situação do reembolso{(Protocolo != null ? $" {Protocolo.ProtocoloFormatado}" : string.Empty)} não é {situacao.Descricao()}!");
        }

        private void AdicionarHistorico(EAcaoDiariaReembolso acaoValorID, int usuarioID)
        {
            var historico = new DiariaReembolsoHistorico(acaoValorID, SituacaoValorID, usuarioID);
            historico.EstadoValido();
            if (historico.EhValido)
            {
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }
        private void AtualizarSituacaoGerandoHistorico(EAcaoDiariaReembolso acaoValorID, ESituacaoDiariaReembolso situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtualizarDataAtualizacaoUsuarioAtualizacaoID(usuarioID);
            AdicionarHistorico(acaoValorID, usuarioID);
        }
        private void AtualizarDataAtualizacaoUsuarioAtualizacaoID(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }
    }
}