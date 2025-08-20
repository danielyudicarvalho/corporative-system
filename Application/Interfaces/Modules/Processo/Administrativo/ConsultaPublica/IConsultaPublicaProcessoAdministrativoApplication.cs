namespace Application.Interfaces.Modules.Processo.Administrativo.ConsultaPublica
{
    using ViewModel.Processo.Administrativo.ConsultaPublica;
    using ViewModel.Processo.Administrativo.Visualizar;

    public interface IConsultaPublicaProcessoAdministrativoApplication
    {
        ConsultaPublicaProcessoPublicoExternoViewModel ConsultaProcessoPublicoExterno(ConsultaPublicaProcessoPublicoExternoViewModel viewModel);
        ConsultaPublicaProcessoPublicoInternoViewModel ConsultaProcessoPublicoInterno(ConsultaPublicaProcessoPublicoInternoViewModel viewModel);
        VisualizarProcessoAdministrativoViewModel ObterPorNumeroProtocoloTipoPublicacao(string numeroProtocolo);
    }
}