namespace Application.Logic.Cadastro.PessoaFisica
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.PessoaFisica;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.Pessoa;
    using ViewModel.Cadastro.Pessoa.Fisica;
    using ViewModel.Cadastro.Pessoa.Fisica.Visualizar;

    public class PessoaFisicaApplication : BaseApplication<PessoaFisica>, IPessoaFisicaApplication
    {
        private readonly IPessoaFisicaRepository _repository;
        private readonly IPessoaFisicaService _service;

        public PessoaFisicaApplication(IPessoaFisicaRepository repository, IPessoaFisicaService service)
        {
            _repository = repository;
            _service = service;
        }

        public AtualizacaoCadastralPessoaFisicaViewModel AtualizarCadastro(AtualizacaoCadastralPessoaFisicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarCadastro(Mapper.Map<PessoaFisica>(viewModel), viewModel.Senha, usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public bool VerificaSeDeveAtualizarCadastroParaSolicitarRegistro(int pessoaID)
        {
            var pessoaFisica = _repository.ObterPorID(pessoaID);

            return pessoaFisica != null && pessoaFisica.VerificaSeDeveAtualizarCadastroParaSolicitarRegistro();
        }

        public PessoaFisicaViewModel Editar(PessoaFisicaViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Editar(Mapper.Map<PessoaFisica>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public AtualizacaoCadastralPessoaFisicaViewModel ObterParaAtualizarCadastro(UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ObterPorID(usuarioLogado.PessoaID);

            var viewModel = Mapper.Map<AtualizacaoCadastralPessoaFisicaViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;

            return viewModel;
        }

        public IEnumerable<Select2> ObterPorCpfOuNomeSelect2(Select2Query select2Query, int usuarioLogadoID)
        {
            return usuarioLogadoID == 0 || string.IsNullOrWhiteSpace(select2Query?.q.RemoveMascara()) ? Enumerable.Empty<Select2>() : _repository.ObterPorCpfOuNome(select2Query.q).AsEnumerable().Select(x => new Select2(x.PessoaID, $"{x.Cpf.FormatarCPF()} - {x.Nome}"));
        }

        public PessoaFisicaViewModel ObterPorID(int pessoaID)
        {
            return Mapper.Map<PessoaFisicaViewModel>(_repository.ObterPorID(pessoaID));
        }

        public VisualizarPessoaFisicaViewModel ObterParaVisualizar(int pessoaID)
        {
            return Mapper.Map<VisualizarPessoaFisicaViewModel>(_repository.ObterPorID(pessoaID));
        }

        public List<SelectListItem> ObterPessoasAgentesFiscaisAtivosSelectList()
        {
            return _repository.ObterPessoasAgentesFiscaisAtivos().Select(x => new SelectListItem { Text = x.Nome.ToUpper(), Value = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public List<SelectListItem> ObterFiscaisQuePreencheramFichaDeVisitaSelectList()
        {
            return _repository.ObterFiscaisQuePreencheramFichaDeVisita().Select(x => new SelectListItem { Text = x.Nome.ToUpper(), Value = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public List<SelectListItem> ObterAvaliadoresSelectList()
        {
            return _repository.ObterAvaliadores().Select(x => new SelectListItem { Text = x.Nome.ToUpper(), Value = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public List<SelectListItem> ObterAvaliadosSelectList()
        {
            return _repository.ObterAvaliados().Select(x => new SelectListItem { Text = x.Nome.ToUpper(), Value = x.PessoaID.ToString() }).Distinct().ToList();
        }

        public IEnumerable<PessoaFisicaViewModel> ObterPessoasPorNome(string nome)
        {
            return Mapper.Map<IEnumerable<PessoaFisicaViewModel>>(_repository.ObterPessoasPorNome(nome));
        }

        public IEnumerable<PessoaFisicaViewModel> ObterPessoasPorEmail(string email)
        {
            return Mapper.Map<IEnumerable<PessoaFisicaViewModel>>(_repository.ObterPessoasPorEmail(email));
        }

        public IList<AniversarianteViewModel> ObterAniverssariantesDoMes()
        {
            return Mapper.Map<List<AniversarianteViewModel>>(_repository.ObterAniverssariantesDoMes());
        }

        public IList<PessoaFiscalizacaoViewModel> ObterPessoaPorNome(string nome, int qtdRegistros)
        {
            return Mapper.Map<List<PessoaFiscalizacaoViewModel>>(_repository.ObterPessoaPorNome(nome,qtdRegistros));
        }
    }
}