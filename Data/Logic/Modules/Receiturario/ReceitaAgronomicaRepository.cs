namespace Data.Logic.Modules.Receiturario
{
    using Commons.Util;
    using System;
    using Commons.Log;
    using Architecture;
    using Context;
    using Domain.Logic.Entities.Receituario;
    using Domain.Logic.Interfaces.Repository.Modules.Receiturario;
    using Domain.Logic.ConstantTypes;
    using System.Linq;
    using System.Collections.Generic;
    public class ReceitaAgronomicaRepository : BaseRepositorio<ReceitaAgronomica, ECreaContext>, IReceitaAgronomicaRepository
    {
        public string ObterMaiorNumeroReceitaAtivaDoAno(int profissionalID)
        {
            try
            {
                return dbSet.Where(x => x.NumeroReceita != null && x.ProfissionalID == profissionalID && x.DataEmissao.Year == DateTime.Today.Year).Max(x => x.NumeroReceita);

            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return "Erro";
            }

        }

        public ReceitaAgronomica ObterReceitaAgronomicaPorNumero(string numero)
        {
            return Obter(x => x.NumeroReceita == numero);
        }

        public ReceitaAgronomica ObterReceitaAgronomicaAtivaOuCanceladaPorNumero(string numero)
        {
            return Obter(x => new[] { ESituacaoReceituario.ATIVO, ESituacaoReceituario.CANCELADO }.Contains(x.SituacaoValorID) && !x.Excluido && x.NumeroReceita == numero);
        }

        public ReceitaAgronomica ObterPorCulturaIDIAGRO(int culturaIDIAGRO)
        {
            return Obter(x => x.CulturaIDIAGRO == culturaIDIAGRO);
        }

        public ReceitaAgronomica ObterPorCpfCnpJProdutorEProfissionalID(string cpfCnpj, int pessoaID)
        {
            cpfCnpj = cpfCnpj.RemoveMascara();

            return ObterUltimo(x => x.ReceitaAgronomicaProdutor.CpfCnpj == cpfCnpj && !x.Excluido && x.ProfissionalID == pessoaID);
        }

        public ReceitaAgronomica ObterPorIePropriedadeEProfissionalID(string ie, int pessoaID)
        {
            ie = ie.RemoveMascara();
            return ObterUltimo(x => x.ReceitaAgronomicaProdutor.InscricaoEstadual == ie
                                    && !x.Excluido && x.ProfissionalID == pessoaID);
        }

        public bool ExisteParaCulturaIDIAGRO(int culturaIDIAGRO)
        {
            return Existe(x => x.CulturaIDIAGRO == culturaIDIAGRO);
        }

        public bool AtualizarComExclusao(ReceitaAgronomica receita)
        {
            foreach (var recomendacao in new List<ReceitaAgronomicaRecomendacaoTecnica>(receita.RecomendacoesTecnicas.Where(x => x.DeveExcluir)))
            {
                context.ReceitaAgronomicaRecomendacaoTecnica.Remove(recomendacao);
            }

            return Atualizar(receita);
        }
    }
}