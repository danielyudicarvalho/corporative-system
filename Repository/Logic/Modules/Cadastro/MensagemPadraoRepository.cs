namespace Repository.Logic.Modules.Cadastro
{
    using Domain.Logic.Entities.Cadastro;
    using Architecture;
    using Context;
    using ICadastro;

    public class MensagemPadraoRepository : RepositorioGenerico<MensagemPadrao, CadastroContext>, IMensagemPadraoRepository
    {
    }
}
