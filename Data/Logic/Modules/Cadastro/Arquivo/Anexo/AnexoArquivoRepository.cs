namespace Data.Logic.Modules.Cadastro.Arquivo.Anexo
{
    using Architecture;
    using Commons.Log;
    using Context;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using System;
    using System.Linq;

    public class AnexoArquivoRepository : BaseRepositorio<AnexoArquivo,ArquivoContext>,IAnexoArquivoRepository
    {
        public AnexoArquivo ObterPorArquivoIDNomeBanco(Guid arquivoID, string nomeBanco)
        {
            try
            {
                using (var arquivoContext = new ArquivoContext(nomeBanco))
                {
                    arquivoContext.Database.Connection.Open();
                    return arquivoContext.AnexoArquivo.Where(t => t.stream_id == arquivoID).AsEnumerable().LastOrDefault();
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        public bool Inserir(AnexoArquivo arquivo, string nomeBanco)
        {
            try
            {
                context = new ArquivoContext(nomeBanco);
                context.Database.Connection.Open();
                context.AnexoArquivo.Add(arquivo);
                return Convert.ToBoolean(context.SaveChanges());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        public bool Atualizar(Anexo anexo)
        {
            try
            {
                context = new ArquivoContext(anexo.NomeBanco);
                context.Database.Connection.Open();
                context.AnexoArquivo.First(x => x.stream_id == anexo.ArquivoID).file_stream = anexo.Arquivo;
                return Convert.ToBoolean(context.SaveChanges());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }
    }
}