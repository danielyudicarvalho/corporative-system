namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.RenovacaoTerco
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.RenovacaoTerco;

    public interface IOpcaoRenovacaoTercoService : IBaseService<OpcaoProfissionalRenovacaoTerco>
    {
        OpcaoProfissionalRenovacaoTerco SalvarOpcao(OpcaoProfissionalRenovacaoTerco opcaoTela, UsuarioLogado usuarioLogado);
        OpcaoProfissionalRenovacaoTerco NaoOptar(OpcaoProfissionalRenovacaoTerco opcaoTela, UsuarioLogado usuarioLogado);
        OpcaoProfissionalRenovacaoTerco ObterParaAlterarOpcao(int opcaoProfissionalRenovacaoTercoID, UsuarioLogado usuarioLogado);
    }
}