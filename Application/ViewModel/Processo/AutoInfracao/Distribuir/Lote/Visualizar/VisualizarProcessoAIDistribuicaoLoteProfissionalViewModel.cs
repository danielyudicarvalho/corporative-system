namespace Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote.Visualizar
{
    using System.Collections.Generic;
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarProcessoAIDistribuicaoLoteProfissionalViewModel
    {
        public int ProcessoAIDistribuicaoLoteProfissionalID { get; set; }
        public int ProcessoAIDistribuicaoLoteID { get; set; }
        public int ConselheiroPessoaID { get; set; }
        public ESituacaoProcessoAIDistribuicaoLoteConselheiro SituacaoValorID { get; set; }
        public DateTime? DataPrevisaoTerminoMandato { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string Conselheiro { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public IList<VisualizarProcessoAIDistribuicaoLoteProcessoViewModel> ProcessosDistribuicao { get; set; } = new List<VisualizarProcessoAIDistribuicaoLoteProcessoViewModel>();
    }
}
