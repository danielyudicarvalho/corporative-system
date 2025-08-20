namespace Application.Logic.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using global::AutoMapper;
    using Interfaces.Modules.Cadastro;
    using ViewModel.Cadastro;

    public class MensagemPadraoApplication : BaseApplication<MensagemPadrao>, IMensagemPadraoApplication
    {
        private readonly IMensagemPadraoService _service;

        public MensagemPadraoApplication(IMensagemPadraoService service)
        {
            _service = service;
        }

        public MensagemPadraoViewModel ObterMensagemPadraoAtiva(ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos)
        {
            var mensagemPadrao = _service.ObterMensagemPadraoAtiva(tipoMensagemPadrao, argumentos);

            var viewModel = Mapper.Map<MensagemPadraoViewModel>(mensagemPadrao);
            viewModel.EhValido = viewModel.EhValido;
            viewModel.AdicionarMensagens(viewModel.ObterMensagens());
            return viewModel;
        }
    }
}