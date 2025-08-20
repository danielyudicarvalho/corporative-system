namespace Application.ViewModel.Diaria.Solicitacao.Visualizar
{
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Diaria;
    using System;

    public class VisualizarDiariaReembolsoHistoricoViewModel
    {
        public EAcaoDiariaReembolso AcaoValorID { get; set; }
        public ESituacaoDiariaReembolso SituacaoValorID { get; set; }
        public string UsuarioCadastro { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}