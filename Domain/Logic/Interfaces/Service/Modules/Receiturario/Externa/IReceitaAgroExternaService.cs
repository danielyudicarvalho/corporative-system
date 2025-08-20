namespace Domain.Logic.Interfaces.Service.Modules.Receiturario.Externa
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Receituario.Externa;

    public interface IReceitaAgroExternaService : IBaseService<ReceitaAgroExterna>
    {
        ReceitaAgroExterna Inserir(string chaveAcesso, string url, ReceitaAgroExterna receitaAgroExterna);
        ReceitaAgroExterna ObterParaVisualizar(int receitaAgroExternaID, UsuarioLogado usuarioLogado);
        ReceitaAgroExterna ObterPorCpfNumeroReceitaExternaParaConsultaWbs(string chaveAcesso, string url, string cpf, string numeroReceitaExterna);
    }
}