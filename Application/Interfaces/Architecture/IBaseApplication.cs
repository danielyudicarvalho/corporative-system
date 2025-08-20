namespace Application.Interfaces.Architecture
{
    public interface IBaseApplication<E>
    {
        E Entidade { get; set; }
    }
}