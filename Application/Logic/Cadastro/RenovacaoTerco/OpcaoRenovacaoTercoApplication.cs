namespace Application.Logic.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.RenovacaoTitulo;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.RenovacaoTerco;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.RenovacaoTerco;
    using System.Collections.Generic;
    using ViewModel.Cadastro.RenovacaoTerco.OpcaoProfissionalRenovacaoTerco;

    public class OpcaoRenovacaoTercoApplication : BaseApplication<OpcaoProfissionalRenovacaoTerco>, IOpcaoRenovacaoTercoApplication
    {
        private readonly IOpcaoRenovacaoTercoService _service;
        private readonly IOpcaoProfissionalRenovacaoTercoRepository _repository;

        public OpcaoRenovacaoTercoApplication(IOpcaoRenovacaoTercoService service, IOpcaoProfissionalRenovacaoTercoRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public OpcaoProfissionalRenovacaoTercoViewModel SalvarOpcao(OpcaoProfissionalRenovacaoTercoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var opcaoTela = Mapper.Map<OpcaoProfissionalRenovacaoTerco>(viewModel);
            Entidade = !viewModel.OptarPelaEntidadeClasse ? _service.NaoOptar(opcaoTela, usuarioLogado) : _service.SalvarOpcao(opcaoTela, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public List<OpcaoProfissionalRenovacaoTerco> ObterOpcoesAtivasPorProfissionalPorExercicioQuitacaoAnuidade(int profissionalSistemaID, int exercicioQuitacaoAnuidade)
        {
            return _repository.ObterOpcoesAtivasPorProfissionalPorExercicioQuitacaoAnuidade(profissionalSistemaID, exercicioQuitacaoAnuidade);
        }

        public OpcaoProfissionalRenovacaoTercoViewModel ObterParaAlterarOpcao(int opcaoProfissionalRenovacaoTercoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterParaAlterarOpcao(opcaoProfissionalRenovacaoTercoID, usuarioLogado);

            var viewModel = Mapper.Map<OpcaoProfissionalRenovacaoTercoViewModel>(Entidade);
            return viewModel;
        }
    }
}