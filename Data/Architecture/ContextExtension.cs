namespace Data.Architecture
{
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Core.Metadata.Edm;
    using System.Data.Entity.Core.Objects;
    using System.Data.Entity.Infrastructure;
    using System.Diagnostics.Contracts;
    using System.Linq;
    using System.Data.Entity.ModelConfiguration;

    public static class ContextExtension
    {
        public static object[] KeyValuesFor(this DbContext context, object entity)
        {
            Contract.Requires(context != null);
            Contract.Requires(entity != null);


            var entry = context.Entry(entity);
            return context.KeysFor(entity.GetType())
                .Select(k => entry.Property(k).CurrentValue)
                .ToArray();
        }

        public static IEnumerable<string> KeysFor(this DbContext context, Type entityType)
        {
            Contract.Requires(context != null);
            Contract.Requires(entityType != null);

            entityType = ObjectContext.GetObjectType(entityType);

            var metadataWorkspace = ((IObjectContextAdapter)context).ObjectContext.MetadataWorkspace;
            var objectItemCollection = (ObjectItemCollection)metadataWorkspace.GetItemCollection(DataSpace.OSpace);

            var ospaceType = metadataWorkspace.GetItems<EntityType>(DataSpace.OSpace).SingleOrDefault(t => objectItemCollection.GetClrType(t) == entityType);

            if (ospaceType == null)
            {
                throw new ArgumentException(string.Format("The type '{0}' is not mapped as an entity type.", entityType.Name), "entityType");
            }

            return ospaceType.KeyMembers.Select(k => k.Name);
        }

        public static DbModelBuilder ConfigurarModelBuilder<C>(this DbModelBuilder modelBuilder) where C : DbContext
        {
            var configurationTypes = typeof(C).Assembly.GetTypes().Where(t => t.IsAbstract == false
                && t.BaseType != null
                && t.BaseType.IsGenericType
                && (t.BaseType.GetGenericTypeDefinition() == typeof(EntityTypeConfiguration<>) || t.BaseType.GetGenericTypeDefinition() == typeof(ComplexTypeConfiguration<>))
            ).ToList();

            configurationTypes.ForEach(x =>
            {
                dynamic configurationTypeInstance = Activator.CreateInstance(x);
                modelBuilder.Configurations.Add(configurationTypeInstance);
            });

            return modelBuilder;
        }

        public static DbModelBuilder ConfigurarModelBuilder(this DbContext contexto, DbModelBuilder modelBuilder)
        {
            var configurationTypes = contexto.GetType().Assembly.GetTypes().Where(t => t.IsAbstract == false
                && t.BaseType != null
                && t.BaseType.IsGenericType
                && (t.BaseType.GetGenericTypeDefinition() == typeof(EntityTypeConfiguration<>) || t.BaseType.GetGenericTypeDefinition() == typeof(ComplexTypeConfiguration<>))
            ).ToList();

            configurationTypes.ForEach(x =>
            {
                dynamic configurationTypeInstance = Activator.CreateInstance(x);
                modelBuilder.Configurations.Add(configurationTypeInstance);
            });

            return modelBuilder;
        }
    }
}
