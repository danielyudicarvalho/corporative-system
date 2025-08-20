using Core.Logic.ConstantTypes.Administracao;

namespace Core.Logic.Atendimento
{
    using Autenticacao;
    using Cadastro;
    using ConstantTypes;
    using System;

    public class SolicitacaoItem
    {
        public int SolicitacaoItemID { get; set; }
        public int SolicitacaoID { get; set; }
        public ETipoAnexoServico TipoAnexoValorID { get; set; }
        public int? SolicitacaoItemRegistroID { get; set; }
        public int? SolicitacaoPessoaJuridicaItemID { get; set; }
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

        //Colunas não mapeadas
        public Anexo Anexo { get; set; }
        public bool AnexoValido { get; set; }
        public bool AnexoConferido => SituacaoValorID != ESituacao.ATIVO;
    }
}