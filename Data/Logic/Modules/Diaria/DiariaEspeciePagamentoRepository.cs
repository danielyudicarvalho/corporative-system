namespace Data.Logic.Modules.Diaria
{
    using Architecture;
    using Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Diaria;
    using Domain.Logic.Entities.Diaria.EspeciePagamento;
    using Domain.Logic.Interfaces.Repository.Modules.Diaria;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public class DiariaEspeciePagamentoRepository : BaseRepositorio<DiariaEspeciePagamento, ECreaContext>, IDiariaEspeciePagamentoRepository
    {
        public bool ExisteEspeciePorTipoBeneficiarioEExercicio(EEspeciePagamento especie, ETipoBeneficiario? tipoBeneficiario, int exercicio)
        {
            return Existe(x => x.EspecieValorID == especie
                && x.TipoBeneficiarioValorID == tipoBeneficiario
                && x.Exercicio == exercicio
                && x.SituacaoValorID != ESituacaoDiariaEspeciePagamento.CANCELADO);
        }

        public bool ExisteAtiva(DiariaEspeciePagamento especiePagamento, List<int> ufIDs)
        {
            ufIDs = ufIDs ?? new List<int>();

            return Existe(x => x.EspecieValorID == especiePagamento.EspecieValorID
                               && (!ufIDs.Any() && !x.UFs.Any() || (ufIDs.Any()
                                   && x.UFs.Any(f => ufIDs.Contains(f.UnidadeFederativaID))))
                               && x.TipoBeneficiarioValorID == especiePagamento.TipoBeneficiarioValorID
                               && x.Exercicio == especiePagamento.Exercicio
                               //&& x.DataValidade == especiePagamento.DataValidade
                               && x.SituacaoValorID == ESituacaoDiariaEspeciePagamento.ATIVO);
        }

        public DiariaEspeciePagamento ObterEspecieAtiva(EEspeciePagamento especie, int exercicio)
        {
            return ObterUltimo(e => e.SituacaoValorID == ESituacaoDiariaEspeciePagamento.ATIVO && e.Exercicio == exercicio && e.EspecieValorID == especie);
        }

        public DiariaEspeciePagamento ObterEspecieAtivaDiaria(ETipoBeneficiario tipoBeneficiario, EUF uf)
        {
            return ObterUltimo(e => e.SituacaoValorID == ESituacaoDiariaEspeciePagamento.ATIVO
                && e.Exercicio == Today.Year
                && e.EspecieValorID == EEspeciePagamento.Diária
                && e.TipoBeneficiarioValorID == tipoBeneficiario
                && e.UFs.Any(u => u.UnidadeFederativaID == (int)uf));
        }

        public DiariaEspeciePagamento ObterEspecieAtivaPorEspecie(EEspeciePagamento especie)
        {
            return ObterUltimo(e => e.SituacaoValorID == ESituacaoDiariaEspeciePagamento.ATIVO && e.Exercicio == Today.Year && e.EspecieValorID == especie);
        }
    }
}