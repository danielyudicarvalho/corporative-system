namespace Domain.Logic.Interfaces.Application.Architecture
{
    public interface IBaseApplication<E>
    {
        E Entidade { get; set; }
    }
}