namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Cadastro.Arquivo.Anexo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;
    public class VisualizarDiariaPrestacaoContaItemViewModel
    {
        public int DiariaPrestacaoContaItemID { get; set; }
        public int DiariaSolicitacaoRoteiroID { get; set; }
        public string Placa { get; set; }
        public string Modelo { get; set; }
        public string Marca { get; set; }
        public ESituacaoDiariaPrestacaoContaItem SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
        public string UsuarioAtualizacao { get; set; }
        public DateTime? DataAtualizacao { get; set; }
        public EMeioTransporte MeioTransporteValorID { get; set; }
        public VisualizarAnexoViewModel AnexoRelatorioPrestacao { get; set; }
    }
}