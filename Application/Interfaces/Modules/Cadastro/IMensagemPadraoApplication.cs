namespace Application.Interfaces.Modules.Cadastro
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using ViewModel.Cadastro;

    public interface IMensagemPadraoApplication : IBaseApplication<MensagemPadrao>
    {
        MensagemPadraoViewModel ObterMensagemPadraoAtiva(ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos);
    }
}