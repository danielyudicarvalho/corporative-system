namespace Application.Logic.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.RenovacaoTerco;
    using Interfaces.Modules.Cadastro.RenovacaoTerco;
    using System;
    using ViewModel.Cadastro.RenovacaoTerco;

    public class ProfissionalTituloRenovacaoTercoApplication : BaseApplication<ProfissionalTituloRenovacaoTerco>, IProfissionalTituloRenovacaoTercoApplication
    {
        private readonly IProfissionalTituloRenovacaoTercoService _profissionalTituloRenovacaoTercoService;

        public ProfissionalTituloRenovacaoTercoApplication(IProfissionalTituloRenovacaoTercoService profissionalTituloRenovacaoTercoService)
        {
            _profissionalTituloRenovacaoTercoService = profissionalTituloRenovacaoTercoService;
        }

        public void Inserir(CargaProfissionalTituloRenovacaoTercoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _profissionalTituloRenovacaoTercoService.Inserir(viewModel.Exercicio ?? 0, viewModel.DataLimitePagamento ?? DateTime.MinValue);
        }
    }
}