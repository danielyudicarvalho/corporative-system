namespace Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo
{
    using System;
    using System.Linq;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Architecture;
    public interface ISumarioAnexoRepository : IBaseRepositorio<SumarioAnexo>
    {
        IQueryable<SumarioAnexo> ObterAtivosPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        SumarioAnexo ObterAtivoPorChaveENomeTabela(int chavePrimaria, string nomeClass);
        bool PossuiAnexo(int chavePrimaria, string nomeClass);
        SumarioAnexo ObterPorAnexoID(int anexoID);
        SumarioAnexo ObterPorArquivoID(Guid arquivoID);
        void Inserir(Anexo anexo);
    }
}