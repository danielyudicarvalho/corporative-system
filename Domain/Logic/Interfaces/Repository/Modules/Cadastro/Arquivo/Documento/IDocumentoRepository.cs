namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Documento
{
    using Architecture;
    using ConstantTypes.Cadastro.Arquivo;
    using Entities.Cadastro.Arquivo;
    using System.Linq;

    public interface IDocumentoRepository : IBaseRepositorio<Documento>
    {
        Documento ObterPendente(int documentoID);
        IQueryable<Documento> ObterAtivosPorServicoID(int servicoID);
        IQueryable<Documento> ObterAtivosQueNaoSaoAutomaticosPorServicoID(int servicoID);
        Documento ObterAtivoAutomaticoPorServicoIDTipoDocumento(int servicoID, ETipoDocumentoAutomatico tipoDocumentoAutomatico);
        Documento ObterAtivoAutomaticoPorTipoDocumento(ETipoDocumentoAutomatico tipoDocumentoAutomatico);
        IQueryable<Documento> ObterAtivosPorDescricao(string descricao);
    }
}