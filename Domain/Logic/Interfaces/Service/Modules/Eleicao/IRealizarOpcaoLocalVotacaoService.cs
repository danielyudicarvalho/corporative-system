namespace Domain.Logic.Interfaces.Service.Modules.Eleicao
{
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    public interface IRealizarOpcaoLocalVotacaoService : IBaseService<ProfissionalSistema>
    {
        ProfissionalSistema RealizarOpcao(int localVotacaoID, UsuarioLogado usuarioLogado);
        ProfissionalSistema ObterProfissionalParaRealizarOpcao(UsuarioLogado usuarioLogado);
    }
}
