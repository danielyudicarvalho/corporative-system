namespace CrossCutting.Logic
{
    using Commons.Log;
    using Domain.Logic.Interfaces.Infra.Architecture;
    using Infra.Architecture;
    using SimpleInjector;

    public static class SimpleInjectorContainerInfra
    {
        public static void Register(Container container, Lifestyle lifestyle = null)
        {
            lifestyle = lifestyle ?? Lifestyle.Scoped;
            container.Register<IEnviarEmail, EnviarEmail>(lifestyle);
            container.Register<ILogger, NLogLogger>(lifestyle);
        }
    }
}
