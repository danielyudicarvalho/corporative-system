namespace Application.ViewModel.DividaAtiva.Executiva.Acompanhamento
{
    using System;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.ConstantTypes.DividaAtiva;
    public class ExecucaoFiscalAcompanhamentoTipoViewModel
    {
        public int ExecucaoFiscalAcompanhamentoTipoID { get; set; }
        public ETipoMetadado TipoMetadadoValorID { get; set; }
        public ETipoAcompanhamentoAcaoExecucaoFiscal TipoAcompanhamentoValorID { get; set; }
        public bool EhObrigatorio { get; set; }
        public ESituacaoExecucaoFiscalAcompanhamento SituacaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public sbyte UsuarioAtualizacao { get; set; }
    }
}
