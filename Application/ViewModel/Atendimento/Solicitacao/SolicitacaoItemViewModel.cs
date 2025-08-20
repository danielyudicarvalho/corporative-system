namespace Application.ViewModel.Atendimento.Solicitacao
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Administracao;

    public class SolicitacaoItemViewModel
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
    }
}