namespace Application.Interfaces.Modules.Reuniao.Pauta
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Reuniao.Pauta;
    using ViewModel.Reuniao.Pauta.Configurador;
    using ViewModel.Reuniao.Pauta.Configurador.Visualizar;

    public interface IReuniaoConfiguradorPautaApplication : IBaseApplication<ReuniaoConfiguradorPauta>
    {
        int? ObterMaiorSequenciaPorFinalidade(EFinalidadeReuniao finalidadeValorID, int? reuniaoConfiguradorPautaPaiID);
        VisualizarReuniaoConfiguradorPautaFinalidadeViewModel Inserir(InserirOuEditarReuniaoConfiguradorPautaViewModel viewModel, UsuarioLogado usuarioLogado);
        InserirOuEditarReuniaoConfiguradorPautaViewModel ObterParaEditar(int reuniaoConfiguradorPautaID);
        VisualizarReuniaoConfiguradorPautaFinalidadeViewModel Editar(InserirOuEditarReuniaoConfiguradorPautaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarReuniaoConfiguradorPautaFinalidadeViewModel ObterParaVisualizar(EFinalidadeReuniao finalidadeValorID);
        VisualizarReuniaoConfiguradorPautaFinalidadeViewModel Cancelar(int reuniaoConfiguradorPautaID, UsuarioLogado usuarioLogado);
    }
}