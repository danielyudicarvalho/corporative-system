using Business.Architecture;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Financeiro;
using Domain.Logic.Entities.Financeiro;
using Repository.Logic.Modules.Financeiro;
using Repository.Logic.Modules.IFinanceiro;
using System;
using System.Linq;

namespace Business.Logic.Financeiro
{
    public class CriterioCobrancaBusiness : BaseBusiness<CriterioCobranca>
    {
        private readonly ICriterioCobrancaRepository repository;

        public CriterioCobrancaBusiness()
        {
            repository = new CriterioCobrancaRepository();
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public CriterioCobranca Obter(int id)
        {
            return repository.Obter(x => x.CriterioCobrancaID == id);
        }

        public IQueryable<CriterioCobranca> ObterPorServico(int servicoID, bool? gerarNoDeferimento, int? anoReferencia = null)
        {
            int ano = anoReferencia ?? DateTime.Now.Year;
            return repository.ObterSomente(x => x.AnoReferencia == ano &&
                                                x.SituacaoValorID == ESituacao.ATIVO &&
                                                x.ServicosCriterioCobranca.Any(s => s.ServicoID == servicoID &&
                                                (gerarNoDeferimento == null || s.GerarNoDeferimento == gerarNoDeferimento)));
        }

        public CriterioCobranca Obter(ETipoCriterioCobranca tipoCriterioCobrancaID, int anoReferencia)
        {
            CriterioCobranca criterioCobranca = repository.ObterSomente(x => x.TipoCriterioCobrancaID == (int)tipoCriterioCobrancaID && x.AnoReferencia == anoReferencia && x.SituacaoValorID == ESituacao.ATIVO).FirstOrDefault();

            if (criterioCobranca == null)
            {
                EhValido = false;
                AdicionarMensagem($"Critério cobrança {tipoCriterioCobrancaID.Descricao()} não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            return criterioCobranca;
        }

        public CriterioCobranca ObterCriterioAtual(ETipoCriterioCobranca tipoCriterioCobranca, int? exercicio = null)
        {
            exercicio = exercicio ?? DateTime.Now.Year;
            return repository.ObterSomente(x => x.TipoCriterioCobrancaID == (int)tipoCriterioCobranca
                && x.AnoReferencia == exercicio
                && x.SituacaoValorID == ESituacao.ATIVO).FirstOrDefault();
        }

        public IQueryable<TipoCriterioCobranca> ObterTiposCriteriosQuePodemGerarBoletoManual(ETipoPessoa tipoPessoa)
        {
            var anoReferencia = DateTime.Now.Year;
            return repository.ObterSomente(x => x.AnoReferencia == anoReferencia &&
                                                x.TipoCriterioCobranca.TipoPessoaValorID == tipoPessoa &&
                                                x.SituacaoValorID == ESituacao.ATIVO &&
                                                x.PermiteBoletoManual)
                             .Select(x => x.TipoCriterioCobranca);
        }

        public CriterioCobranca ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(string tabela, string campoRetorno, string campoPK, long valorPK)
        {
           return repository.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(tabela, campoRetorno, campoPK, valorPK);
        }
    }
}