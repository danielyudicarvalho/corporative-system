namespace Data.Architecture
{
    using Commons.Log;
    using Commons.Util;
    using Domain.Architecture;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Interfaces.Repository.Architecture;
    using LinqKit;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Validation;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Linq.Dynamic;

    public class BaseRepositorio<E, C> : IBaseRepositorio<E>, IDisposable where E : class, new() where C : DbContext, new()
    {
        protected IDbSet<E> dbSet;
        protected C context;

        protected BaseRepositorio()
        {
            context = ContextManager<C>.Getcontext();
            dbSet = context.Set<E>();
            context.Configuration.LazyLoadingEnabled = true;
            context.Configuration.ProxyCreationEnabled = true;
        }

        protected string PaginacaoSqlQuery(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros)
        {
            return PaginacaoSqlQuery($"{sql} ORDER BY {ordenacao}", inicioPesquisa, quantidadeRegistros);
        }

        protected string PaginacaoSqlQuery(string sql, int inicioPesquisa, int quantidadeRegistros)
        {
            return $"{sql} OFFSET {inicioPesquisa} ROWS FETCH NEXT {quantidadeRegistros} ROWS ONLY;";
        }

        public E CriarObjeto()
        {
            return dbSet.Create();
        }

        /// <summary>
        /// Insere um novo objeto persistente
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool Inserir(E entity)
        {
            dbSet.Add(entity);
            return SalvarAlteracoes();
        }

        /// <summary>
        /// Insere um novo objeto persistente
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool Inserir(IList<E> entitys)
        {
            foreach (var entity in entitys)
                dbSet.Add(entity);

            return SalvarAlteracoes();
        }

        /// <summary>
        /// Insere um novo objeto persistente
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool InserirComProxy(E entity)
        {
            var myEntity = CriarObjeto();
            dbSet.Add(myEntity);
            context.Entry(myEntity).CurrentValues.SetValues(entity);
            return SalvarAlteracoes();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual bool Atualizar(E entity)
        {
            var tracked = context.Set<E>().Find(context.KeyValuesFor(entity));

            if (tracked == null) return false;

            context.Entry(tracked).CurrentValues.SetValues(entity);

            if (entity is Auditor auditor)
                Auditoria(auditor);

            return SalvarAlteracoes();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual bool AtualizarTodos(List<E> entity)
        {
            return SalvarAlteracoes();
        }

        /// <summary>
        /// Exclui um objeto persistente
        /// </summary>
        public bool Remover(E entity)
        {
            dbSet.Remove(entity);

            if (entity is Auditor auditor)
                Auditoria(auditor);

            return SalvarAlteracoes();
        }

        public bool Remover(List<E> entities)
        {
            foreach (var entity in entities)
            {
                dbSet.Remove(entity);

                if (entity is Auditor auditor)
                    Auditoria(auditor);
            }

            return SalvarAlteracoes();
        }

        /// <summary>
        ///  Retorna um objeto que satisfaça a cláusula passada como parâmetro.
        /// </summary>
        public E Obter(Expression<Func<E, bool>> where)
        {
            try
            {
                return dbSet.Where(where).FirstOrDefault();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        public E ObterPorID(params object[] chavePrimaria)
        {
            try
            {
                return dbSet.Find(chavePrimaria);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }

        }

        /// <summary>
        ///  Retorna um objeto que satisfaça a cláusula passada como parâmetro e a retira do contexto.
        /// </summary>
        public E ObterEntidadeEncerrandoContexto(Expression<Func<E, bool>> where)
        {
            try
            {
                return dbSet.Where(where).AsNoTracking().FirstOrDefault();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Salva as alterações no banco de dados.
        /// </summary>
        protected bool SalvarAlteracoes()
        {
            try
            {
                context.SaveChanges();
                return true;
            }
            catch (DbEntityValidationException ex)
            {
                // Retrieve the error messages as a list of strings.
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);

                // Join the list to a single string.
                var fullErrorMessage = string.Join(" ", errorMessages);

                // Combine the original exception message with the new one.
                var exceptionMessage = string.Concat(ex.Message, " The validation errors are: ", fullErrorMessage);

                // Throw a new DbEntityValidationException with the improved exception message.
                Log.GetLogger().Error(exceptionMessage);
                return false;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return false;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="auditor"></param>
        protected void Auditoria(Auditor auditor)
        {
            try
            {
                if (auditor?.UsuarioLogado == null || auditor.UsuarioLogado.UsuarioID == 0) return;

                foreach (var ent in context.ChangeTracker.Entries().Where(p => p.State == EntityState.Deleted || p.State == EntityState.Modified))
                {
                    if (!(ent.Entity is Auditor)) continue;
                    var audit = new Auditoria();
                    foreach (var propertyName in ent.OriginalValues.PropertyNames)
                        if (ent.State == EntityState.Deleted || !Equals(ent.OriginalValues.GetValue<object>(propertyName), ent.CurrentValues.GetValue<object>(propertyName)))
                            audit.ValorOriginal += propertyName + ": " + ent.OriginalValues.GetValue<object>(propertyName) + "|";

                    if (ent.State != EntityState.Deleted)
                        foreach (var name in ent.CurrentValues.PropertyNames)
                            if (!name.Contains("ICollection") && !name.Contains("UsuarioLogado"))
                                audit.NovoValor += name + ": " + ent.CurrentValues.GetValue<object>(name) + "|";

                    audit.UsuarioID = auditor.UsuarioLogado.UsuarioID;
                    audit.GrupoAcessoPerfilID = auditor.UsuarioLogado.GrupoAcessoPerfilID;
                    audit.Ip = auditor.UsuarioLogado.Ip;
                    audit.Data = DateTime.Now;
                    audit.Tabela = ent.Entity.GetType().BaseType != null ? ent.Entity.GetType().BaseType.Name : ent.Entity.GetType().Name;
                    audit.Operacao = ent.State == EntityState.Modified ? "EDIÇÃO" : "REMOÇÃO";
                    var c = context.Set<Auditoria>();
                    c.Add(audit);

                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        ///// <summary>
        ///// Rastreia as alterações nas FK
        ///// </summary>
        //public bool DescobrirAlteracoes()
        //{
        //    try
        //    {
        //        context.ChangeTracker.DetectChanges();
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        new NLogLogger().Error(ex);
        //        return false;
        //    }
        //}

        /// <summary>
        ///  Retorna todos os objetos persistentes.
        /// </summary>
        public IQueryable<E> ObterTodos()
        {
            try
            {
                return dbSet;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos usando paginação.
        /// </summary>
        public IQueryable<E> ObterTodosPaginando(int maximumRows, int startRowIndex)
        {
            try
            {
                return dbSet.Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada
        /// </summary>
        public IQueryable<E> ObterSomente(Expression<Func<E, bool>> where)
        {
            try
            {
                return dbSet.Where(where);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada
        /// </summary>
        public IQueryable<E> ObterSomenteComPredicado(Expression<Func<E, bool>> where)
        {
            try
            {
                return dbSet.AsExpandable().Where(where);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada
        /// </summary>
        public IQueryable<E> ObterSomenteEncerrandoContexto(Expression<Func<E, bool>> where)
        {
            try
            {
                return dbSet.Where(where).AsNoTracking();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada, usando paginação
        /// </summary>
        public IQueryable<E> ObterSomentePaginando(Expression<Func<E, bool>> where, Expression<Func<E, int>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.Where(where).OrderBy(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="@where"></param>
        /// <param name="order"></param>
        /// <param name="startRowIndex"></param>
        /// <param name="maximumRows"></param>
        /// <returns></returns>
        public IQueryable<E> ObterSomentePaginando(Expression<Func<E, bool>> @where, Expression<Func<E, string>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.Where(where).OrderBy(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada, usando paginação
        /// </summary>
        public IQueryable<E> ObterSomentePaginando(Expression<Func<E, bool>> where, Expression<Func<E, decimal>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.Where(where).OrderBy(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada por um predicado, usando paginação com ordenação decrescente
        /// </summary>
        public IQueryable<E> ObterUtlilizandoPredicadoPaginandoDecrescente(Expression<Func<E, bool>> where, Expression<Func<E, int>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderByDescending(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada por um predicado, usando paginação com ordenação decrescente
        /// </summary>
        public IQueryable<E> ObterUtlilizandoPredicadoPaginandoDecrescente(Expression<Func<E, bool>> where, Expression<Func<E, string>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderByDescending(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada por um predicado, usando paginação com ordenação decrescente
        /// </summary>
        public IQueryable<E> ObterUtlilizandoPredicadoPaginandoDecrescente(Expression<Func<E, bool>> where, Expression<Func<E, DateTime>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderByDescending(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna todos os objetos que satisfaçam a cláusula passada por um predicado, usando paginação
        /// </summary>
        public IQueryable<E> ObterUtlilizandoPredicadoPaginandoCrescente(Expression<Func<E, bool>> where, Expression<Func<E, int>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderBy(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="where"></param>
        /// <param name="order"></param>
        /// <param name="startRowIndex"></param>
        /// <param name="maximumRows"></param>
        /// <returns></returns>
        public IQueryable<E> ObterUtlilizandoPredicadoPaginandoCrescente(Expression<Func<E, bool>> where, Expression<Func<E, string>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderBy(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="where"></param>
        /// <param name="order"></param>
        /// <param name="startRowIndex"></param>
        /// <param name="maximumRows"></param>
        /// <returns></returns>
        public IQueryable<E> ObterUtlilizandoPredicadoPaginandoCrescente(Expression<Func<E, bool>> where, Expression<Func<E, DateTime>> order, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderBy(order).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        /// <summary>
        /// Retorna o número de objetos
        /// </summary>
        /// <returns></returns>
        public int ContarObjetos()
        {
            try
            {
                return dbSet.Count();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }

        /// <summary>
        /// Retorna o número de objetos que satisfaçam a cláusula passada
        /// </summary>
        public int ContarSomente(Expression<Func<E, bool>> where)
        {
            try
            {
                return dbSet.Where(where).Count();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="where"></param>
        /// <returns></returns>
        public int ContarUtilizandoPredicado(Expression<Func<E, bool>> where)
        {
            try
            {
                //var sql = dbSet.AsExpandable().Where(where).ToString();
                return dbSet.AsExpandable().Where(where).Count();
               
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }

        /// <summary>
        /// Verifica se determinado objeto que satisfaça a condição existe.
        /// </summary>
        public bool Existe(Expression<Func<E, bool>> where)
        {
            return (ContarSomente(@where) != 0);
        }

        /// <summary>
        /// Libera os recursos do Entity Framework.
        /// </summary>
        public void Dispose()
        {
            if (context != null)
            {
                context.Dispose();
                ContextManager<C>.LimparContexto();
            }
        }

        public void Desatachar(E entity)
        {
            try
            {
                context.Entry(entity).State = EntityState.Detached;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }
        }

        public E ObterUltimo(Expression<Func<E, bool>> where)
        {
            try
            {
                return dbSet.Where(where).AsEnumerable().LastOrDefault();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }

        public int ContarSomenteComSqlQuery(string sql, string coluna)
        {
            try
            {
                return context.Database.SqlQuery<int>($"SELECT COUNT(DISTINCT {coluna}) {sql}").First();
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return 0;
            }
        }

        public IQueryable<E> ObterUtlilizandoPredicadoPaginando(Expression<Func<E, bool>> where, string ordenacao, int startRowIndex, int maximumRows)
        {
            try
            {
                return dbSet.AsExpandable().Where(where).OrderBy(ordenacao).Skip(startRowIndex).Take(maximumRows);
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }
    }
}