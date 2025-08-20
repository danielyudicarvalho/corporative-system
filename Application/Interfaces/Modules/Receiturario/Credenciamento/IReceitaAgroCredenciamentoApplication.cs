using System.Web.Mvc;

namespace Application.Interfaces.Modules.Receiturario.Credenciamento
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using System.Collections.Generic;
    using ViewModel.Receituario.Credencimamento;
    using ViewModel.Receituario.Credencimamento.Manutencao;
    using ViewModel.Receituario.Credencimamento.Visualizar;
    using ViewModel.Receituario.Credencimamento.VisualizarProfissional;

    public interface IReceitaAgroCredenciamentoApplication : IBaseApplication<ReceitaAgroCredenciamento>
    {
        NovoCredenciamentoReceitaAgroViewModel Novo(NovoCredenciamentoReceitaAgroViewModel viewModel,UsuarioLogado usuarioLogado);
        AutorizarCredenciamentoProfissionalViewModel Autorizar(AutorizarCredenciamentoProfissionalViewModel viewModel,UsuarioLogado usuarioLogado);
        ConsultaReceitaAgroCredenciamentoViewModel Cancelar(ConsultaReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        ConsultaReceitaAgroCredenciamentoViewModel Ativar(ConsultaReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        VisualizarReceitaAgroCredenciamentoViewModel ObterParaVisualizar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado);
        VisualizarReceitaAgroCredenciamentoViewModel DesvincularProfissional(int receitaAgroCredenciamentoID, int receitaAgroCredenciamentoProfissionalID, UsuarioLogado usuarioLogado);
        VisualizarReceitaAgroCredenciamentoViewModel VincularProfissional(VincularProfissionalReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado);
        List<VisualizarCredenciamentoProfissionalViewModel> ObterParaVisualizarProfissional(UsuarioLogado usuarioLogado);
        VisualizarReceitaAgroCredenciamentoViewModel ObterParaVisualizarEmpresa(UsuarioLogado usuarioLogado);
        IEnumerable<SelectListItem> ObterTodosCredenciamentosQueEmitiramReceitasSelectList(UsuarioLogado usuarioLogado);
    }
}