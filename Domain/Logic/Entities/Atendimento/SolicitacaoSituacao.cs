namespace Domain.Logic.Entities.Atendimento
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using System;
    using static System.DateTime;
    using Commons.Util;

    public class SolicitacaoSituacao : BaseEntity
    {
        public SolicitacaoSituacao() { }

        public SolicitacaoSituacao(ESituacaoSolicitacao situacaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AtribuirUsuarioDataCadastro(usuarioID);
        }

        public SolicitacaoSituacao(Solicitacao solicitacao, int usuarioID)
        {
            SituacaoValorID = solicitacao.SituacaoValorID;
            TipoEntregaDocumentoValorID = solicitacao.TipoEntregaDocumentoValorID;
            MunicipioID = solicitacao.MunicipioID;
            AtribuirUsuarioDataCadastro(usuarioID);
        }

        public int SolicitacaoSituacaoID { get; set; }
        public int SolicitacaoID { get; set; }
        public ESituacaoSolicitacao SituacaoValorID { get; set; }
        public int UsuarioID { get; set; }
        public DateTime DataCadastro { get; set; }
        public ETipoEntregaDocumento? TipoEntregaDocumentoValorID { get; set; }
        public int? MunicipioID { get; set; }

        public virtual Municipio Municipio { get; set; }
        public virtual Solicitacao Solicitacao { get; set; }
        public virtual Usuario Usuario { get; set; }

        public override bool EstadoValido()
        {
            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a Situação!");

            if (UsuarioID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Usuário!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Cadastro!");

            if (TipoEntregaDocumentoValorID == ETipoEntregaDocumento.Apresentar_todos_documentos_originais_em_uma_unidade_do_CREA___MS && !MunicipioID.HasValue)
                AdicionarQuebraDeRegra("Obrigatório informar o Município!");

            return EhValido;
        }

        private void AtribuirUsuarioDataCadastro(int usuarioID)
        {
            UsuarioID = usuarioID;
            DataCadastro = Now;
        }

        public string ObterParaEnviarEmailOuNotificacao()
        {
            switch (SituacaoValorID)
            {
                case ESituacaoSolicitacao.DOCUMENTAÇÃO_RECEBIDA:
                    return $"Teve a sua {SituacaoValorID.Descricao().ToLower()}";
                case ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO:
                    return "Teve a sua documentação confirmada";
                case ESituacaoSolicitacao.DOCUMENTO_NÃO_CONFERE:
                    return "Teve a sua documentação rejeitada, acesse a solicitação para reenviar os anexos solicitados";
                default:
                    throw new ArgumentOutOfRangeException(nameof(SituacaoValorID), SituacaoValorID, null);
            }
        }
    }
}