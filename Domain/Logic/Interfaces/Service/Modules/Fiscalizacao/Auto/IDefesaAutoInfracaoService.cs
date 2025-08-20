namespace Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Auto
{
    using Entities.Fiscalizacao.Auto;
    using Architecture;
    using Entities.Cadastro;
    using Entities.Fiscalizacao.DefesaRecurso;

    public interface IDefesaAutoInfracaoService : IBaseService<DefesaAutoInfracao>
    {
        void ApresentarDefesa(DefesaRecurso entidade, Protocolo protocolo);
    }
}