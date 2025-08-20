namespace Application.Interfaces.Modules.Eleicao
{
    using Domain.Logic.Entities.Eleicao;
    using Domain.Logic.Entities.Poco.Eleicao;
    public interface IConsultaLocalVotacaoApplication
    {
        CadernoVotacao ConsultaPulicaLocalVotacao(ConsultaLocalVotacao consultaLocalVotacao);
    }
}
