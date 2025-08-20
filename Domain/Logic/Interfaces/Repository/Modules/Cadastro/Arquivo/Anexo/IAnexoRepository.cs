namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo
{
    using Architecture;
    using Entities.Cadastro.Arquivo;
    using System;
    using System.Collections.Generic;

    public interface IAnexoRepository : IBaseRepositorio<Anexo>
    {
        Anexo ObterPorArquivoIDNomeBanco(Guid arquivoID, string nomeBanco);
        void Inserir(Anexo anexo, string nomeBanco);
        bool InserirAnexo(Anexo anexo);
        bool AtualizarAnexo(Anexo anexo);
        List<Anexo> ObterAtivosPorChaveNomeTabela(int chavePrimaria, string nomeClass);
    }
}