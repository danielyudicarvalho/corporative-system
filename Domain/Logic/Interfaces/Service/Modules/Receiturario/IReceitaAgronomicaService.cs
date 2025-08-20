namespace Domain.Logic.Interfaces.Service.Modules.Receiturario
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Receituario;
    public interface IReceitaAgronomicaService : IBaseService<ReceitaAgronomica>
    {
        ReceitaAgronomica ObterPorNumeroValidandoSeEstaAtiva(string numero);
        ReceitaAgronomica ObterParaVisualizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
        ReceitaAgronomica Cancelar(ReceitaAgronomica receitaAgronomica, UsuarioLogado usuarioLogado);
        ReceitaAgronomica ObterParaEmissao(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
        ReceitaAgronomica Passo1Produtor(int receitaAgronomicaID, ReceitaAgronomicaProdutor produtor, int culturaIDIAGRO, string culturaDescricao, UsuarioLogado usuarioLogado);
        ReceitaAgronomica ObterParaInformaRecomendacaoTecnica(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
        ReceitaAgronomica AdicionarRecomendacaoTecnica(ReceitaAgronomicaRecomendacaoTecnica recomendacao, UsuarioLogado usuarioLogado);
        ReceitaAgronomica RemoverRecomendacaoTecnica(int receitaAgronomicaID, int recomendacaoTecnicaID, UsuarioLogado usuarioLogado);
        ReceitaAgronomica Passo2RecomendacaoTecnica(int receitaAgronomicaID, int localDescarteEmbalagemID, UsuarioLogado usuarioLogado);
        ReceitaAgronomica Finalizar(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
        ReceitaAgronomica Excluir(int receitaAgronomicaID, UsuarioLogado usuarioLogado);
    }
}