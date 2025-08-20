namespace Application.Logic.Cadastro.PessoaFisica.ProfissionalSistema.Conselheiro
{
    using Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro;
    using ViewModel.Cadastro.ProfissionalSistema.Conselheiro.Visualizar;
    using ViewModel.Reuniao.Convocacao;
    using static System.DateTime;

    public class ConselheiroProfissionalSistemaApplication : BaseApplication<ProfissionalSistemaConselheiro>, IConselheiroProfissionalSistemaApplication
    {
        private readonly IConselheiroRepository _repository;
        private readonly IConselheiroProfissionalSistemaService _service;
        private readonly IProfissionalSistemaService _profissionalService;

        public ConselheiroProfissionalSistemaApplication(IConselheiroRepository repository, IConselheiroProfissionalSistemaService service, IProfissionalSistemaService profissionalService)
        {
            _repository = repository;
            _service = service;
            _profissionalService = profissionalService;
        }

        public bool ConselheiroEhSuplente(int profissionalSistemaConselheiroID)
        {
            return _repository.ObterPorID(profissionalSistemaConselheiroID)?.ProfissionalSistemaConselheiroEfetivoID.HasValue ?? false;
        }

        public NovoConselheiroViewModel Inserir(NovoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<ProfissionalSistemaConselheiro>(viewModel), usuarioLogado);

            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            viewModel.EhValido = Entidade.EhValido;
            return viewModel;
        }

        public InserirConselheiroSuplenteViewModel InserirSuplente(InserirConselheiroSuplenteViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            var profissional = _service.InserirSuplente(viewModel.ProfissionalSistemaEfetivoID, viewModel.ProfissionalSistemaSuplenteID ?? 0, usuarioLogado);
            viewModel.AdicionarMensagens(profissional.ObterMensagens());
            viewModel.EhValido = profissional.EhValido;
            return viewModel;
        }

        public VisualizarConselheiroViewModel Cancelar(CancelarConselheiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Cancelar(viewModel.ProfissionalSistemaConselheiroID, viewModel.MotivoID ?? 0, viewModel.Justificativa, usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarConselheiroViewModel>(Entidade.ConselheiroEfetivo ?? Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }

        public VisualizarConselheiroViewModel ObterParaVisualizar(int profissionalSistemaConselheiroID)
        {
            Entidade = _service.ObterParaVisualizar(profissionalSistemaConselheiroID);

            var viewModel = Mapper.Map<VisualizarConselheiroViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public NovoConselheiroViewModel ObterProfissionalValidoParaCadastroConselheiro(string cpf)
        {
            var profissional = _profissionalService.ObterProfissionalValidoParaCadastroConselheiro(cpf);

            var viewModel = Mapper.Map<NovoConselheiroViewModel>(profissional);
            viewModel.AdicionarMensagens(profissional.ObterMensagens());
            return viewModel;
        }

        public EncerrarLicenciarRenunciarMandatoConselheiroViewModel ObterParaEncerrarLicenciarRenunciarMandato(int profissionalSistemaConselheiroID)
        {
            Entidade = _service.ObterParaEncerrarLicenciarRenunciarMandato(profissionalSistemaConselheiroID);

            var viewModel = Mapper.Map<EncerrarLicenciarRenunciarMandatoConselheiroViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EncerrarLicenciarRenunciarMandatoConselheiroViewModel EncerrarLicenciarRenunciarMandato(EncerrarLicenciarRenunciarMandatoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            switch (viewModel.SituacaoValorID)
            {
                case ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro.ENCERRADO:
                    Entidade = _service.EncerrarMandato(viewModel.ProfissionalSistemaConselheiroID, viewModel.DataFinalMandato ?? MinValue, viewModel.MotivoID, viewModel.Justificativa, usuarioLogado);
                    break;
                case ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro.LICENCIADO:
                    Entidade = _service.LicenciarMandato(viewModel.ProfissionalSistemaConselheiroID, viewModel.DataInicioLicenciamento ?? MinValue, viewModel.DataFinalLicenciamento ?? MinValue, viewModel.MotivoID ?? 0, viewModel.Justificativa, usuarioLogado);
                    break;
                case ESituacaoEncerrarLicenciarRenunciarMandatoConselheiro.RENUNCIADO:
                    Entidade = _service.RenunciarMandato(viewModel.ProfissionalSistemaConselheiroID, viewModel.DataFinalMandato ?? MinValue, viewModel.PromoverSuplenteConselheiroTitular == EBoleano.SIM, viewModel.MotivoID ?? 0, viewModel.Justificativa, usuarioLogado);
                    viewModel.ProfissionalSistemaConselheiroID = Entidade.ProfissionalSistemaConselheiroID;
                    break;
            }

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EncerrarLicenciarRenunciarMandatoConselheiroViewModel ObterParaProrrogarLicenciamentoMandato(int profissionalSistemaConselheiroID)
        {
            Entidade = _service.ObterParaProrrogarLicenciamentoMandato(profissionalSistemaConselheiroID);

            var viewModel = Mapper.Map<EncerrarLicenciarRenunciarMandatoConselheiroViewModel>(Entidade);
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public EncerrarLicenciarRenunciarMandatoConselheiroViewModel ProrrogarLicenciamentoMandato(EncerrarLicenciarRenunciarMandatoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.ProrrogarLicenciamentoMandato(viewModel.ProfissionalSistemaConselheiroID, viewModel.DataFinalLicenciamento ?? MinValue, viewModel.MotivoID ?? 0, viewModel.Justificativa, usuarioLogado);

            viewModel.EhValido = Entidade.EhValido;
            viewModel.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModel;
        }

        public VisualizarConselheiroViewModel RetornarLicenciamento(RetornarLicenciamentoConselheiroViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.RetornarLicenciamento(viewModel.ProfissionalSistemaConselheiroID, viewModel.DataRetornoLicenciamento ?? MinValue, usuarioLogado);

            var viewModelVisualizar = Mapper.Map<VisualizarConselheiroViewModel>(Entidade.ConselheiroEfetivo ?? Entidade);
            viewModelVisualizar.AdicionarMensagens(Entidade.ObterMensagens());
            return viewModelVisualizar;
        }

        public List<AdicionarConvocadoConselheiroViewModel> ObterConselheirosParaConvocacao(int areaID)
        {
            return Mapper.Map<List<AdicionarConvocadoConselheiroViewModel>>(_repository.ObterConselheirosParaConvocacao(areaID));
        }

        public List<SelectListItem> ObterCoordenadoresDeCamara()
        {
            return _repository.ObterCoordenadoresDeCamara().ToList().Select(x => new SelectListItem { Value = x.ProfissionalSistemaConselheiroID.ToString(), Text = x.Profissional.Nome}).ToList();
        }

        public List<SelectListItem> ObterConselheirosQuePossuemRelatosParaValidacao()
        {
            return _repository.ObterConselheirosQuePossuemRelatosParaValidacao().ToList().Select(x => new SelectListItem { Value = x.ProfissionalSistemaConselheiroID.ToString(), Text = x.Profissional.Nome }).ToList();
        }
    }
}