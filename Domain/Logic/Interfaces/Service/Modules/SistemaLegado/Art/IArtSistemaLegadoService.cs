namespace Domain.Logic.Interfaces.Service.Modules.SistemaLegado.Art
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Galera;

    public interface IArtSistemaLegadoService : IBaseService<ArtSistemaLegado>
    {
        ArtSistemaLegado ObterPorNumeroECpfProfissional(string numero, string cpf);
        ArtSistemaLegado ObterPorNumero(string numero);
        ArtSistemaLegado ObterParaVisualizarPorProfissionalEmpresa(long artID, UsuarioLogado usuarioLogado);
        ArtSistemaLegado ObterParaEditar(long artID);
        ArtSistemaLegado Alterar(ArtSistemaLegado artTela, UsuarioLogado usuarioLogado);
        ArtSistemaLegado Inserir(ArtSistemaLegado artTela, UsuarioLogado usuarioLogado);
        ArtSistemaLegado ObterPorID(long artID);
    }
}