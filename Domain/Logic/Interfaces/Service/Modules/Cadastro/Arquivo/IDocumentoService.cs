namespace Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo
{
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Architecture;
    using ConstantTypes.Cadastro.Arquivo;

    public interface IDocumentoService : IBaseService<Documento>
    {
        Documento ObterPorID(int documentoID);
        Documento ObterAtivoAutomaticoPorServicoIDTipoDocumento(int servicoID, ETipoDocumentoAutomatico tipoDocumento);
        Documento ObterAtivoAutomaticoPorTipoDocumento(ETipoDocumentoAutomatico tipoDocumento);
        Documento Inserir(Documento documento, UsuarioLogado usuarioLogado);
        Documento Editar(Documento documento, UsuarioLogado usuarioLogado);
        Documento Cancelar(int documentoID, UsuarioLogado usuarioLogado);
        Documento Ativar(int documentoID, UsuarioLogado usuarioLogado);
        Documento VincularServico(DocumentoServico servico, UsuarioLogado usuarioLogado);
        Documento DesvincularServico(DocumentoServico servico, UsuarioLogado usuarioLogado);
        Documento ObterParaVincularServicos(int documentoID);
    }
}
