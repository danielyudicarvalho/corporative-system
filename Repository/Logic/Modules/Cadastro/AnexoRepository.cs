namespace Repository.Logic.Modules.Cadastro
{
    using System;
    using System.Linq;
    using Commons.Log;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Context;
    public class AnexoRepository : IDisposable
    {
        public _ArquivoContext context { get; set; }

        public bool Atualizar(Anexo anexo)
        {
            try
            {
                context = new _ArquivoContext(anexo.NomeBanco);
                context.Database.Connection.Open();
                context.Entry(anexo).State = System.Data.Entity.EntityState.Modified;
                return Convert.ToBoolean(context.SaveChanges());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        public bool Inserir(Anexo anexo)
        {
            try
            {
                context = new _ArquivoContext(anexo.NomeBanco);
                context.Database.Connection.Open();
                context.Anexo.Add(anexo);
                return Convert.ToBoolean(context.SaveChanges());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }


        public Anexo ObterPorArquivoID(Guid arquivoID, string nomeBanco)
        {
            try
            {
                using (_ArquivoContext c = new _ArquivoContext(nomeBanco))
                {
                    c.Database.Connection.Open();
                    return c.Anexo.FirstOrDefault(t => t.ArquivoID == arquivoID);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }


        public Anexo Obter(int anexoID, string nomeBanco)
        {
            try
            {
                using (_ArquivoContext c = new _ArquivoContext(nomeBanco))
                {
                    c.Database.Connection.Open();
                    return c.Anexo.FirstOrDefault(t => t.AnexoID == anexoID);
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        public Anexo Obter(Func<Anexo, bool> where, string nomeBanco)
        {
            try
            {
                using (_ArquivoContext c = new _ArquivoContext(nomeBanco))
                {
                    c.Database.Connection.Open();
                    return c.Anexo.Where(where).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        public IQueryable<Anexo> ObterSomente(Func<Anexo, bool> where, string nomeBanco)
        {
            try
            {
                context = new _ArquivoContext(nomeBanco);
                context.Configuration.LazyLoadingEnabled = true;
                context.Configuration.ProxyCreationEnabled = true;
                context.Database.Connection.Open();
                return context.Anexo.Where(where).AsQueryable();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }


        public AnexoArquivo ObterAnexoArquivoPorArquivoIDNomeBanco(Guid arquivoID, string nomeBanco)
        {
            try
            {
                using (_ArquivoContext arquivoContext = new _ArquivoContext(nomeBanco))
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
        public bool InserirAnexoArquivo(AnexoArquivo arquivo, string nomeBanco)
        {
            try
            {
                context = new _ArquivoContext(nomeBanco);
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


        public void Dispose()
        {
            context.Dispose();
        }
    }
}
