namespace Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Processo;
    using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using System;

    public class ResultadoConsultaDistribuicaoLoteProcessoAIViewModel {

        public int ProcessoAIDistribuicaoLoteID { get; set; }
        public int ProcessoAIInstanciaJulgadoraID { get; set; }
        public ENivelInstanciaProcesso NivelInstanciaValorID { get; set; }
        public ESituacaoProcessoAutoInfracao SituacaoProcessoAIValorID { get; set; }
        public ETipoProcessoAutoInfracao? TipoProcessoProcessoAIValorID { get; set; }
        public int? ProfissionalPessoaID { get; set; }
        public ESituacaoProcessoAIDistribuicaoLote SituacaoValorID { get; set; }
        public ETipoDistribuicao TipoDistribuicaoValorID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public string InstanciaJulgadora { get; set; }
        public string ProfissionalSistema { get; set; }
    }
}
