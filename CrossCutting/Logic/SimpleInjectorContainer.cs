namespace CrossCutting.Logic
{
    using SimpleInjector;

    public static class SimpleInjectorContainer
    {
        public static void Register(Container container, Lifestyle lifestyle = null)
        {
            SimpleInjectorContainerInfra.Register(container, lifestyle);
            SimpleInjectorContainerService.Register(container, lifestyle);
            SimpleInjectorContainerApplication.Register(container, lifestyle);
            SimpleInjectorContainerRepository.Register(container, lifestyle);
        }
    }
}
