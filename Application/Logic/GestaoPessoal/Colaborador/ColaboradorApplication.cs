namespace Application.Logic.GestaoPessoal.Colaborador
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Acesso;
    using Domain.Logic.Entities.GestaoPessoal.Colaborador.Afastamento;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.GestaoPessoal;
    using Domain.Logic.Interfaces.Service.Modules.GestaoPessoal.Colaborador;
    using global::AutoMapper;
    using Interfaces.Modules.GestaoPessoal.Colaborador;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.DividaAtiva.Executiva.Peticionamento;
    using ViewModel.GestaoPessoal.Colaborador;
    using ViewModel.GestaoPessoal.Colaborador.Visualizar;

    public class ColaboradorApplication : BaseApplication<Colaborador>, IColaboradorApplication
    {
        private readonly IColaboradorService _service;
        private readonly ICargoRepository _cargoRepository;
        private readonly IColaboradorRepository _repository;

        public ColaboradorApplication(IColaboradorService service, ICargoRepository cargoRepository, IColaboradorRepository repository)
        {
            _service = service;
            _cargoRepository = cargoRepository;
            _repository = repository;
        }

        public KeyValuePair<bool, IEnumerable<Select2>> EnquadramentoFuncionalExigeInfoConselho(int cargoID)
        {
            var cargo = _cargoRepository.ObterPorID(cargoID);
            var conselhos = cargo.EnquadramentoFuncionalExigeInfoConselho() ? cargo.TiposConselho.Select(tc => new Select2(tc.ValorID, tc.Descricao)) : Enumerable.Empty<Select2>();
            return new KeyValuePair<bool, IEnumerable<Select2>>(cargo.EnquadramentoFuncionalExigeInfoConselho(), conselhos);
        }

        public EditarOuInserirColaboradorViewModel Inserir(EditarOuInserirColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<Colaborador>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarOuInserirColaboradorViewModel ObterParaEditar(int colaboradorID)
        {
            Entidade = _service.ObterParaEditar(colaboradorID);

            var viewModel = Mapper.Map<EditarOuInserirColaboradorViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EditarOuInserirColaboradorViewModel Editar(EditarOuInserirColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Editar(Mapper.Map<Colaborador>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public void Ativar(int colaboradorID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Ativar(colaboradorID, usuarioLogado);
        }

        public void Inativar(int colaboradorID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inativar(colaboradorID, usuarioLogado);
        }

        public IEnumerable<Select2> ObterColaboradoresAtivosQuePossuamUsuarioPorNomeCpfEmailSelect2(Select2Query select2Query)
        {
            var colaboradores = Enumerable.Empty<Select2>();
            if (string.IsNullOrWhiteSpace(select2Query?.q.RemoveMascara())) return colaboradores;

            colaboradores = _repository.ObterColaboradoresAtivosQuePossuamUsuarioPorNomeCpfEmail(select2Query.q.RemoveMascara()).AsEnumerable().Select(x => new Select2(x.ColaboradorID, $"{x.PessoaFisica.CpfCnpj.FormatarCPF()} - {x.PessoaFisica.Nome} / E-mail: {x.PessoaFisica.Email}"));
            return colaboradores;
        }

        public ColaboradorViewModel ObterPorID(int colaboradorID)
        {
            return Mapper.Map<ColaboradorViewModel>(_repository.ObterPorID(colaboradorID));
        }

        public List<ColaboradorGerarPeticionamentoDividaAtivaExecutivaViewModel> ObterColaboradoresAtivosParaGeracaoDePeticionamentoDividaAtivaExecutiva()
        {
            return Mapper.Map<List<ColaboradorGerarPeticionamentoDividaAtivaExecutivaViewModel>>(_repository.ObterColaboradoresAtivosParaGeracaoDePeticionamentoDividaAtivaExecutiva());
        }

        public VisualizarColaboradorViewModel ObterParaVisualizar(int id)
        {
            return Mapper.Map<VisualizarColaboradorViewModel>(_repository.ObterPorID(id));
        }

        public LotacaoColaboradorViewModel AtualizarInserirLotacao(LotacaoColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.AtualizarInserirLotacao(viewModel.ColaboradorID, Mapper.Map<PessoaArea>(viewModel), usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public LotacaoColaboradorViewModel FinalizarLotacao(LotacaoColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade =_service.FinalizarLotacao(viewModel.ColaboradorID, viewModel.PessoaAreaID, usuarioLogado);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public LotacaoColaboradorViewModel ObterParaParaEditarLotacao(int id, int pessoAreaID)
        {
            LotacaoColaboradorViewModel viewModel;
            Entidade = _service.ObterParaEditar(id);

            if (Entidade.EhValido)
                viewModel = Mapper.Map<LotacaoColaboradorViewModel>(Entidade.PessoaFisica.ObterPessoaArea(pessoAreaID));
            else
            {
                viewModel = new LotacaoColaboradorViewModel();
                viewModel.AdicionarMensagens(Entidade.ObterMensagens());
                viewModel.EhValido = false;
            }
            return viewModel;
        }

        public RamalColaboradorViewModel InserirRamal(RamalColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirRamal(viewModel.ColaboradorID, Mapper.Map<ColaboradorAreaLotacaoRamal>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public RamalColaboradorViewModel CancelarRamal(RamalColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarRamal(viewModel.ColaboradorID, Mapper.Map<ColaboradorAreaLotacaoRamal>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public AfastamentoColaboradorViewModel InserirAfastamento(AfastamentoColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InserirAfastamento(Mapper.Map<ColaboradorAfastamento>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public AfastamentoColaboradorViewModel FinalizarAfastamento(int colaboradorID, int colaboradorAfastamentoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.FinalizarAfastamento(colaboradorID,colaboradorAfastamentoID,usuarioLogado);

            var viewModel = Mapper.Map<AfastamentoColaboradorViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AfastamentoColaboradorViewModel CancelarAfastamento(int colaboradorID, int colaboradorAfastamentoID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarAfastamento(colaboradorID, colaboradorAfastamentoID, usuarioLogado);

            var viewModel = Mapper.Map<AfastamentoColaboradorViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public AcessoColaboradorViewModel ConcederAcesso(AcessoColaboradorViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ConcederAcesso(Mapper.Map<ColaboradorAcessoForaExpediente>(viewModel), usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());

            return viewModel;
            
        }

        public AcessoColaboradorViewModel CancelarAcesso(int colaboradorID, int colaboradorAcessoForaExpedienteID, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.CancelarAcesso(colaboradorID, colaboradorAcessoForaExpedienteID, usuarioLogado);

            var viewModel = new AcessoColaboradorViewModel();
            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            
            return viewModel;
        }
    }
}