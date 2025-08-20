namespace Application.Architecture
{
    using Interfaces.Architecture;

    public class BaseApplication<E> : IBaseApplication<E> where E : class, new()
    {
        public E Entidade { get; set; }
    }
}