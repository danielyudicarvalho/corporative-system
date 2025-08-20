namespace Application.AutoMapper.Diaria
{
    using Domain.Logic.Entities.Diaria;
    using global::AutoMapper;
    using ViewModel.Diaria;

    public partial class DiariaMapper : Profile
    {
        public DiariaMapper()
        {
            CreateMap<DiariaMotivo, VisualizarDiariaMotivoViewModel>();

            AlcadaAprovacaoMapper();
            EspeciePagamentoMapper();
            AutorizadorMapper();
            DeslocamentoTerrestreMapper();
            SolicitacaoMapper();
            PrestacaoContaMapper();
            DevolucaoValorMapper();
            CotacaoMapper();
            ReembolsoMapper();
            DocumentoMapper();
        }
    }
}