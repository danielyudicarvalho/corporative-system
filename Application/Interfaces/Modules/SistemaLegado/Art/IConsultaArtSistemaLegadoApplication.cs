namespace Application.Interfaces.Modules.SistemaLegado.Art
{
    using Architecture;
    using ViewModel.SistemaLegado.Art.Manutencao;

    public interface IConsultaArtSistemaLegadoApplication : IBasePaginacaoApplication<ConsultaArtSistemaLegadoViewModel>
    {
        ConsultaPublicaArtSistemaLegadoViewModel ObterPorCodigoVerificacaoParaExibicaoNaConsultaPublica(ConsultaPublicaArtSistemaLegadoViewModel viewModel);
    }
}