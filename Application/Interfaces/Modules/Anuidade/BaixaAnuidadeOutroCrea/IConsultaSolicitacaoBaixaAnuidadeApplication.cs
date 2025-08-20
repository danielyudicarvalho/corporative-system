using Application.Interfaces.Architecture;
using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
using Domain.Logic.Entities.Anuidade.Poco;

namespace Application.Interfaces.Modules.Anuidade.BaixaAnuidadeOutroCrea
{
    public interface IConsultaSolicitacaoBaixaAnuidadeApplication : IBaseConsultaApplication<SolicitacaoBaixaAnuidade>
    {
        ConsultaSolicitacaoBaixaAnuidadePoco ConsultaSolicitacaoBaixaAnuidade { get; set; }
    }
}