namespace Domain.Architecture
{
    using Logic.Interfaces.Repository.Architecture;
    using Logic.Interfaces.Service.Architecture;
    using System;
    using static System.DateTime;
    public abstract class BaseService<E> : IBaseService<E> where E : class, new()
    {
        protected readonly IBaseRepositorio<E> _repository;
        protected DateTime DataInicioOperacao;

        protected BaseService(IBaseRepositorio<E> repository)
        {
            _repository = repository;
            DataInicioOperacao = Now;
        }
    }
}