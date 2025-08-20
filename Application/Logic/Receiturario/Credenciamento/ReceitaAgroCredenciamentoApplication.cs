namespace Application.Logic.Receiturario.Credenciamento
{
    using Architecture;
    using Castle.Components.DictionaryAdapter;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Receituario.Credenciamento;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario.Credenciamento;
    using Domain.Logic.Interfaces.Service.Modules.Receiturario.Credenciamento;
    using global::AutoMapper;
    using Interfaces.Modules.Receiturario.Credenciamento;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Receituario.Credencimamento;
    using ViewModel.Receituario.Credencimamento.Manutencao;
    using ViewModel.Receituario.Credencimamento.Visualizar;
    using ViewModel.Receituario.Credencimamento.VisualizarProfissional;
    using System.Web.Mvc;

    public class ReceitaAgroCredenciamentoApplication : BaseApplication<ReceitaAgroCredenciamento>, IReceitaAgroCredenciamentoApplication
    {
        private readonly IReceitaAgroCredenciamentoService _service;
        private readonly IReceitaAgroCredenciamentoRepository repository;

        public ReceitaAgroCredenciamentoApplication(IReceitaAgroCredenciamentoService service, IReceitaAgroCredenciamentoRepository repository)
        {
            _service = service;
            this.repository = repository;
        }

        public NovoCredenciamentoReceitaAgroViewModel Novo(NovoCredenciamentoReceitaAgroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var credenciamento = _service.Novo(viewModel.PessoaID ?? 0, usuarioLogado);

            viewModel.AdicionarMensagens(credenciamento.ObterMensagens());
            viewModel.EhValido = credenciamento.EhValido;
            return viewModel;
        }

        public AutorizarCredenciamentoProfissionalViewModel Autorizar(AutorizarCredenciamentoProfissionalViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var credenciamento = _service.Autorizar(viewModel.ReceitaAgroCredenciamentoID,viewModel.Senha, viewModel.Autoriza,usuarioLogado);

            viewModel.AdicionarMensagens(credenciamento.ObterMensagens());
            viewModel.EhValido = credenciamento.EhValido;
            return viewModel;
        }

        public ConsultaReceitaAgroCredenciamentoViewModel Cancelar(ConsultaReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = _service.Cancelar(viewModel.ReceitaAgroCredenciamentoID, usuarioLogado);

            viewModel.EhValido = receitaAgroCredenciamento.EhValido;
            viewModel.AdicionarMensagens(receitaAgroCredenciamento.ObterMensagens());
            return viewModel;
        }

        public ConsultaReceitaAgroCredenciamentoViewModel Ativar(ConsultaReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = _service.Ativar(viewModel.ReceitaAgroCredenciamentoID, usuarioLogado);

            viewModel.EhValido = receitaAgroCredenciamento.EhValido;
            viewModel.AdicionarMensagens(receitaAgroCredenciamento.ObterMensagens());
            return viewModel;
        }

        public VisualizarReceitaAgroCredenciamentoViewModel ObterParaVisualizar(int receitaAgroCredenciamentoID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = _service.ObterParaVisualizar(receitaAgroCredenciamentoID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReceitaAgroCredenciamentoViewModel>(receitaAgroCredenciamento);
            viewModel.AdicionarMensagens(receitaAgroCredenciamento.ObterMensagens());
            return viewModel;
        }

        public VisualizarReceitaAgroCredenciamentoViewModel DesvincularProfissional(int receitaAgroCredenciamentoID, int receitaAgroCredenciamentoProfissionalID, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = _service.DesvincularProfissional(receitaAgroCredenciamentoID, receitaAgroCredenciamentoProfissionalID, usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReceitaAgroCredenciamentoViewModel>(receitaAgroCredenciamento);
            viewModel.AdicionarMensagens(receitaAgroCredenciamento.ObterMensagens());
            return viewModel;
        }

        public VisualizarReceitaAgroCredenciamentoViewModel VincularProfissional(VincularProfissionalReceitaAgroCredenciamentoViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = _service.VincularProfissional(Mapper.Map<ReceitaAgroCredenciamentoProfissional>(viewModel), usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarReceitaAgroCredenciamentoViewModel>(receitaAgroCredenciamento);
            viewModelVisualizar.AdicionarMensagens(receitaAgroCredenciamento.ObterMensagens());
            return viewModelVisualizar;
        }

        public List<VisualizarCredenciamentoProfissionalViewModel> ObterParaVisualizarProfissional(UsuarioLogado usuarioLogado)
        {
            List<VisualizarCredenciamentoProfissionalViewModel> credenciamentos = new EditableList<VisualizarCredenciamentoProfissionalViewModel>();

            if (!usuarioLogado.EhProfissionalSistema) return credenciamentos;

            var credenciamentosBD = repository.ObterCredenciamentosAtivosParaOProfissional(usuarioLogado.PessoaID);

            foreach (var credenciamento in credenciamentosBD)
                credenciamentos.AddRange(Mapper.Map<List<VisualizarCredenciamentoProfissionalViewModel>>(credenciamento.Profissionais.Where(t=>t.ProfissionalSistemaID == usuarioLogado.PessoaID)));


            return credenciamentos;

        }

        public VisualizarReceitaAgroCredenciamentoViewModel ObterParaVisualizarEmpresa(UsuarioLogado usuarioLogado)
        {
            var receitaAgroCredenciamento = _service.ObterParaVisualizarEmpresa(usuarioLogado);

            var viewModel = Mapper.Map<VisualizarReceitaAgroCredenciamentoViewModel>(receitaAgroCredenciamento);
            viewModel.AdicionarMensagens(receitaAgroCredenciamento.ObterMensagens());
            return viewModel;
        }

        public IEnumerable<SelectListItem> ObterTodosCredenciamentosQueEmitiramReceitasSelectList(UsuarioLogado usuarioLogado)
        {
            int? pessoaID = !usuarioLogado.EhFuncionarioDoCrea ? usuarioLogado.PessoaID : (int?)null;

            var credenciamentos = repository.ObterTodosCredenciamentosQueEmitiramReceitas(pessoaID);

            if (!credenciamentos.Any()) return null;

           return credenciamentos.ToList().Select(x=> new SelectListItem {Text = x.UsuarioWbs.Pessoa.Nome, Value = x.UsuarioWbs.PessoaID.ToString()}).Distinct().OrderBy(t=>t.Text);
        }
    }
}