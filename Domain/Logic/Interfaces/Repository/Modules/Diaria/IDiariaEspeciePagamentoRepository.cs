namespace Domain.Logic.Interfaces.Repository.Modules.Diaria
{
    using Architecture;
    using ConstantTypes.Cadastro;
    using ConstantTypes.Diaria;
    using Entities.Diaria.EspeciePagamento;
    using System.Collections.Generic;

    public interface IDiariaEspeciePagamentoRepository : IBaseRepositorio<DiariaEspeciePagamento>
    {
        bool ExisteEspeciePorTipoBeneficiarioEExercicio(EEspeciePagamento especie, ETipoBeneficiario? tipoBeneficiario, int exercicio);
        bool ExisteAtiva(DiariaEspeciePagamento especiePagamento, List<int> ufIDs);
        DiariaEspeciePagamento ObterEspecieAtivaDiaria(ETipoBeneficiario tipoBeneficiario, EUF uf);
        DiariaEspeciePagamento ObterEspecieAtivaPorEspecie(EEspeciePagamento especie);
    }
}