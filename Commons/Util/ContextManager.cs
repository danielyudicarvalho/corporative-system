namespace Commons.Util
{
    using System.Web;
    using System.Data.Entity;

    public static class ContextManager<T> where T : DbContext
    {
        public static bool UtilizaContextoSessaoWeb = true;
        private static T Contexto;

        /// <summary>
        /// Obtém o contexto do Entity Framework usando generics.
        /// </summary>
        public static T Getcontext()
        {
            var ocKey = "ocm_" + typeof(T).Name;

            if (!UtilizaContextoSessaoWeb)
            {
                //Todo somente utilizar na geração da anuidade em lote
                Contexto = Contexto ?? typeof(T).GetConstructor(System.Type.EmptyTypes)?.Invoke(System.Type.EmptyTypes) as T;
                return Contexto;
            }

            if (HttpContext.Current == null) return typeof(T).GetConstructor(System.Type.EmptyTypes)?.Invoke(System.Type.EmptyTypes) as T;

            if (HttpContext.Current.Items[ocKey] != null) return HttpContext.Current.Items[ocKey] as T;

            var ctx = typeof(T).GetConstructor(System.Type.EmptyTypes)?.Invoke(System.Type.EmptyTypes) as T;
            HttpContext.Current.Items.Add(ocKey, ctx);
            return HttpContext.Current.Items[ocKey] as T;
        }

        public static void LimparContexto()
        {
            Contexto = null;
        }
    }
}