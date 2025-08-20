namespace Domain.Logic.Entities.Atendimento
{
    using Autenticacao;
    using Cadastro.Arquivo;
    using ConstantTypes;
    using ConstantTypes.Administracao;
    using System;
    using static System.DateTime;

    public class SolicitacaoItem
    {
        public int SolicitacaoItemID { get; set; }
        public int SolicitacaoID { get; set; }
        public ETipoAnexoServico TipoAnexoValorID { get; set; }
        public int? SolicitacaoItemRegistroID { get; set; }
        public int? SolicitacaoPessoaJuridicaItemID { get; set; }
        public int? SolicitacaoPFExclusaoResponsabilidadeID { get; set; }
        public string Observacao { get; set; }
        public bool Reapresentar { get; set; }
        public ESituacao SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }

        public virtual SolicitacaoPessoaJuridicaItem SolicitacaoPessoaJuridicaItem { get; set; }
        public virtual SolicitacaoItemRegistro SolicitacaoItemRegistro { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Solicitacao Solicitacao { get; set; }
        public virtual SolicitacaoPFExclusaoResponsabilidade SolicitacaoPFExclusaoResponsabilidade { get; set; }

        public void Cancelar(int usuarioID)
        {
            UsuarioAtualizacaoID = usuarioID;
            SituacaoValorID = ESituacao.CANCELADO;
            DataAtualizacao = Now;
        }

        public void InformarSituacaoUsuarioDataCadastro(int usuarioID)
        {
            SituacaoValorID = ESituacao.ATIVO;
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }

        //Colunas não mapeadas
        public SumarioAnexo SumarioAnexo { get; set; }
        public Anexo Anexo { get; set; }
        public bool AnexoValido { get; set; }
        public bool AnexoConferido => SituacaoValorID != ESituacao.ATIVO;
        public bool AnexoItem => SolicitacaoPFExclusaoResponsabilidadeID.HasValue || SolicitacaoPessoaJuridicaItemID.HasValue;
    }
}