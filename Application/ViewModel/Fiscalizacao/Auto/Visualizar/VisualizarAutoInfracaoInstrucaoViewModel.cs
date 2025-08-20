namespace Application.ViewModel.Fiscalizacao.Auto.Visualizar
{
    using System;
    using System.Collections.Generic;
    using Application.ViewModel.Cadastro.Arquivo.Anexo.Sumario;
    using Domain.Logic.ConstantTypes;
    public class VisualizarAutoInfracaoInstrucaoViewModel
    {
        public int AutoInfracaoInstrucaoID { get; set; }
        public int AutoInfracaoID { get; set; }
        public string Descricao { get; set; }
        public ESituacaoInstrucaoAI SituacaoValorID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int UsuarioCadastroID { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public string UsuarioCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public List<SumarioAnexoViewModel> Anexos { get; set; } = new List<SumarioAnexoViewModel>();
        public VisualizarAutoInfracaoComplementacaoViewModel Complementacao { get; set; }
    }
}
