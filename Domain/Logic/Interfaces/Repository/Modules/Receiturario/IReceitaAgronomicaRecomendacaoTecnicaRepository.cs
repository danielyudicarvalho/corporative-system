using Domain.Logic.Entities.Receituario;
using Domain.Logic.Interfaces.Repository.Architecture;

namespace Domain.Logic.Interfaces.Repository.Modules.Receiturario
{
    public interface IReceitaAgronomicaRecomendacaoTecnicaRepository : IBaseRepositorio<ReceitaAgronomicaRecomendacaoTecnica>
    {
        ReceitaAgronomicaRecomendacaoTecnica ObterPorDiagnosticoIDIAGRO(int diagnosticoIDIAGRO);
        ReceitaAgronomicaRecomendacaoTecnica ObterPorProdutoIDIAGRO(int produtoIDIAGRO);
        ReceitaAgronomicaRecomendacaoTecnica ObterPorClasseAgronomicaIDIAGRO(int classeAgronomicaIDIAGRO);
        ReceitaAgronomicaRecomendacaoTecnica ObterPorClasseToxicologicaIDIAGRO(int classeToxicologicaIDIAGRO);
        ReceitaAgronomicaRecomendacaoTecnica ObterPorModalidadeIDIAGRO(int modalidadeIDIAGRO);

        bool ExisteDiagnosticoIDIAGRO(int diagnosticoIDIAGRO);
        bool ExisteProdutoIDIAGRO(int produtoIDIAGRO);
        bool ExisteClasseAgronomicaIDIAGRO(int classeAgronomicaIDIAGRO);
        bool ExisteClasseToxicologicaIDIAGRO(int classeToxicologicaIDIAGRO);
        bool ExisteModalidadeIDIAGRO(int modalidadeIDIAGRO);

    }
}
