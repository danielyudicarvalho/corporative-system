namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro
{
    using Entities.Cadastro;
    using Architecture;
    using ConstantTypes.Cadastro;

    public interface IMensagemPadraoRepository : IBaseRepositorio<MensagemPadrao>
    {
        MensagemPadrao ObterMensagemPadraoAtiva(ETipoMensagemPadrao tipoMensagemPadrao);
    }
}