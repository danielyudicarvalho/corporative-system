using Data.Architecture;
using Data.Logic.Context;
using Domain.Logic.Entities.Receituario;
using Domain.Logic.Interfaces.Repository.Modules.Receiturario;

namespace Data.Logic.Modules.Receiturario
{
    public class ReceitaAgronomicaRecomendacaoTecnicaRepository: BaseRepositorio<ReceitaAgronomicaRecomendacaoTecnica,ECreaContext>, IReceitaAgronomicaRecomendacaoTecnicaRepository
    {
        public ReceitaAgronomicaRecomendacaoTecnica ObterPorDiagnosticoIDIAGRO(int diagnosticoIDIAGRO)
        {
            return Obter(x => x.DiagnosticoIDIAGRO == diagnosticoIDIAGRO);
        }

        public ReceitaAgronomicaRecomendacaoTecnica ObterPorProdutoIDIAGRO(int produtoIDIAGRO)
        {
            return Obter(x => x.ProdutoIDIAGRO == produtoIDIAGRO);
        }

        public ReceitaAgronomicaRecomendacaoTecnica ObterPorClasseAgronomicaIDIAGRO(int classeAgronomicaIDIAGRO)
        {
            return Obter(x => x.ClasseAgronomicaIDIAGRO == classeAgronomicaIDIAGRO);
        }

        public ReceitaAgronomicaRecomendacaoTecnica ObterPorClasseToxicologicaIDIAGRO(int classeToxicologicaIDIAGRO)
        {
            return Obter(x => x.ClasseToxicologicaIDIAGRO == classeToxicologicaIDIAGRO);
        }

        public ReceitaAgronomicaRecomendacaoTecnica ObterPorModalidadeIDIAGRO(int modalidadeIDIAGRO)
        {
            return Obter(x => x.ModalidadeIDIAGRO == modalidadeIDIAGRO);
        }

        public bool ExisteDiagnosticoIDIAGRO(int diagnosticoIDIAGRO)
        {
            return Existe(x => x.DiagnosticoIDIAGRO == diagnosticoIDIAGRO);
        }

        public bool ExisteProdutoIDIAGRO(int produtoIDIAGRO)
        {
            return Existe(x => x.ProdutoIDIAGRO == produtoIDIAGRO);
        }

        public bool ExisteClasseAgronomicaIDIAGRO(int classeAgronomicaIDIAGRO)
        {
            return Existe(x => x.ClasseAgronomicaIDIAGRO == classeAgronomicaIDIAGRO);
        }

        public bool ExisteClasseToxicologicaIDIAGRO(int classeToxicologicaIDIAGRO)
        {
            return Existe(x => x.ClasseToxicologicaIDIAGRO == classeToxicologicaIDIAGRO);
        }

        public bool ExisteModalidadeIDIAGRO(int modalidadeIDIAGRO)
        {
            return Existe(x => x.ModalidadeIDIAGRO == modalidadeIDIAGRO);
        }
    }
}
