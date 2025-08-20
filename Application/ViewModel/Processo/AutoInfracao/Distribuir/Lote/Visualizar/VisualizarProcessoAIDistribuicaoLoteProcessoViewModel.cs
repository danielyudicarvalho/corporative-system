namespace Application.ViewModel.Processo.AutoInfracao.Distribuir.Lote.Visualizar
{
    using System;
    using Domain.Logic.ConstantTypes;
    public class VisualizarProcessoAIDistribuicaoLoteProcessoViewModel
    {
        public int ProcessoAIDistribuicaoLoteProcessoID { get; set; }
        public int ProcessoAIDistribuicaoLoteID { get; set; }
        public int ProcessoAutoInfracaoID { get; set; }
        public string NumeroProtocolo { get; set; }
        public string Autuado { get; set; }
        public int? ProcessoAIDistribuicaoLoteProfissionalID { get; set; }
        public ESituacaoProcessoAIDistribuicaoLoteProcesso SituacaoValorID { get; set; }
        public DateTime? DataDistribuicao { get; set; }
        public string MensagemErroDistribuicao { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string ProfissionalDistribuicao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }

        public bool FoiProcessada => DataDistribuicao.HasValue || !string.IsNullOrEmpty(MensagemErroDistribuicao);

    }
}
