namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo
{
    using System;
    using Architecture;
    using Entities.Cadastro.Arquivo;
    public interface IAnexoArquivoRepository : IBaseRepositorio<AnexoArquivo>
    {
        AnexoArquivo ObterPorArquivoIDNomeBanco(Guid arquivoID, string nomeBanco);
        bool Inserir(AnexoArquivo arquivo, string nomeBanco);
        bool Atualizar(Anexo anexo);
    }
}
