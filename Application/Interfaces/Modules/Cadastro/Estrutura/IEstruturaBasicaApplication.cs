namespace Application.Interfaces.Modules.Cadastro.Estrutura
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Estrutura;
    using System.Collections.Generic;
    using ViewModel.Cadastro.Estrutura;
    using ViewModel.Cadastro.Estrutura.Visualizar;
    using ViewModel.Reuniao.Convocacao;

    public interface IEstruturaBasicaApplication : IBaseApplication<EstruturaBasica>
    {
        VisualizarEstruturaBasicaViewModel ObterParaVisualizar(int id);
        EstruturaBasicaViewModel Inserir(EstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarEstruturaBasicaViewModel Cancelar(int estruturaBasicaID, UsuarioLogado usuarioLogado);
        IntegranteEstruturaBasicaViewModel InserirIntegrante(IntegranteEstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado);
        IntegranteEstruturaBasicaViewModel InserirIntegranteSuplente(IntegranteEstruturaBasicaViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarEstruturaBasicaViewModel FinalizarIntegrante(int estruturaBasicaID, int pessoaAreaID, UsuarioLogado usuarioLogado);
        List<AdicionarConvocadoIntegranteViewModel> ObterPessoasAreasParaConvocacao(int areaID);
    }
}