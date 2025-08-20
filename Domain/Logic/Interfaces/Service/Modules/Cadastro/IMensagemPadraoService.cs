namespace Domain.Logic.Interfaces.Service.Modules.Cadastro
{
    using Entities.Cadastro;
    using Architecture;
    using ConstantTypes.Cadastro;

    public interface IMensagemPadraoService : IBaseService<MensagemPadrao>
    {
        MensagemPadrao ObterMensagemPadraoAtiva(ETipoMensagemPadrao tipoMensagemPadrao, object[] argumentos);
    }
}