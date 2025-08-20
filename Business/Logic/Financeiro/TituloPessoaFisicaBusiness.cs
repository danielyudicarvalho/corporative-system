namespace Business.Logic.Financeiro
{
    using Commons.Log;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class TituloPessoaFisicaBusiness : TituloBusiness
    {
        public TituloPessoaFisicaBusiness()
        {
            DataInicioOperacao = DateTime.Now;
        }

        public void MontarTitulos(Solicitacao solicitacao, bool gerarNoDeferimento, int servicoID, string mensagem = null, List<CriterioCobrancaFaixaReferencia> criterioCobrancaFaixaReferencia = null, string mensagemCriterio = null)
        {
            servicoBusiness.Obter(servicoID);
            MontarTitulos(solicitacao, gerarNoDeferimento, servicoBusiness.Entidade, mensagem, criterioCobrancaFaixaReferencia, mensagemCriterio);
        }

        public void MontarTitulos(Solicitacao solicitacao, bool gerarNoDeferimento, string mensagem = null, List<CriterioCobrancaFaixaReferencia> criterioCobrancaFaixaReferencia = null, string mensagemCriterio = null)
        {
            MontarTitulos(solicitacao, gerarNoDeferimento, solicitacao.Servico, mensagem, criterioCobrancaFaixaReferencia, mensagemCriterio);
        }

        public decimal ObterValorAPagarCriterio(CriterioCobranca criterio, long? faixaReferenciaPrimaryKeyID, ref NaturezaFinanceira naturezaFinanceira)
        {
            // se a natureza não estiver no criterio, ela será uma específica da faixa
            if (criterio.NaturezaFinanceira != null) naturezaFinanceira = criterio.NaturezaFinanceira;

            if (criterio.Valor != null) return (decimal)criterio.Valor;

            if (faixaReferenciaPrimaryKeyID == null || faixaReferenciaPrimaryKeyID == 0)
            {
                AdicionarQuebraDeRegra("Chave referência não informada para calculo do valor! Informe o departamento de TI do CREA-MS!");
                return 0;
            }

            if (string.IsNullOrEmpty(criterio.TabelaFaixaReferencia) || string.IsNullOrEmpty(criterio.CampoRetornoFaixaReferencia) || string.IsNullOrEmpty(criterio.CampoPrimaryKeyFaixaReferencia))
            {
                AdicionarQuebraDeRegra($"O critério {criterio.TipoCriterioCobranca.Descricao} não está configurado corretamente! Informe o departamento financeiro do CREA-MS!");
                return 0;
            }

            var valorReferencia = criterioCobrancaBusiness.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(criterio.TabelaFaixaReferencia, criterio.CampoRetornoFaixaReferencia, criterio.CampoPrimaryKeyFaixaReferencia, (long)faixaReferenciaPrimaryKeyID);
            if (!valorReferencia.EhValido)
            {
                AdicionarQuebrasDeRegra(valorReferencia.ObterMensagens());
                return 0;
            }

            var faixa = criterio.Faixas.FirstOrDefault(x => x.Inicio <= valorReferencia.Valor && (x.Fim == null || valorReferencia.Valor <= x.Fim));
            if (faixa == null)
            {
                AdicionarQuebraDeRegra($"O critério {criterio.TipoCriterioCobranca.Descricao} não está configurado corretamente! Informe o departamento de TI!");
                return 0;
            }

            if (naturezaFinanceira == null || naturezaFinanceira.NaturezaFinanceiraID == 0) naturezaFinanceira = faixa.NaturezaFinanceira;

            return faixa.Valor;
        }

        public void MontarTitulo(int pessoaID, int tipoCriterioCobrancaID, int anoReferencia, string mensagem = null, string mensagemCriterio = null)
        {
            var pessoa = pessoaBusiness.Obter(pessoaID);
            var criterio = criterioCobrancaBusiness.Obter((ETipoCriterioCobranca)tipoCriterioCobrancaID, anoReferencia);
            MontarTitulo(null, pessoa, criterio, null, mensagem, mensagemCriterio);
        }

        private void MontarTitulos(Solicitacao solicitacao, bool gerarNoDeferimento, Servico servico, string mensagem = null, List<CriterioCobrancaFaixaReferencia> criterioCobrancaFaixaReferencia = null, string mensagemCriterio = null)
        {
            try
            {
                if (servico == null)
                {
                    AdicionarQuebraDeRegra("Informe o serviço!");
                    return;
                }

                if (servico.SituacaoValorID != ESituacao.ATIVO)
                {
                    AdicionarQuebraDeRegra("Esse serviço não está ATIVO!");
                    return;
                }

                ValidaEnderecoCorrespondencia(solicitacao.Pessoa);
                if (!EhValido) return;

                var anoReferencia = criterioCobrancaFaixaReferencia != null && criterioCobrancaFaixaReferencia.Any(x => x.AnoReferencia != null) ? criterioCobrancaFaixaReferencia.First(x => x.AnoReferencia != null).AnoReferencia : DataInicioOperacao.Year;
                var criterios = criterioCobrancaBusiness.ObterPorServico(servico.ServicoID, gerarNoDeferimento, anoReferencia).ToList();
                if (!criterios.Any())
                {
                    AdicionarQuebraDeRegra("Erro ao verificar critérios!");
                    return;
                }

                if (criterios.Any(x => x.TipoCriterioCobranca.TipoPessoaValorID == ETipoPessoa.JURÍDICA))
                {
                    AdicionarQuebraDeRegra("Títulos de Pessoa Jurídica não são gerados por esse método!");
                    return;
                }

                ETipoFormacaoCriterio? tipoFormacaoCriterio = null;
                // solicitacao de registro a pessoa ainda não é profissional do sistema
                if (new[] { EServicoPF.Registro, EServicoPF.Registro_Definitivo__________Diplomados_no_exterior }.Contains((EServicoPF)servico.ServicoID))
                {
                    // para filtrar os os critérios específicos
                    tipoFormacaoCriterio = solicitacao.ObterTipoFormacaoCriterio();
                }
                else
                {
                    if (solicitacao.Pessoa is ProfissionalSistema profissionalSistema)
                        tipoFormacaoCriterio = profissionalSistema.TipoFormacaoCriterio;
                }

                criterios = criterios.Where(x => !x.TipoCriterioCobranca.TipoFormacaoCriterioValorID.HasValue || x.TipoCriterioCobranca.TipoFormacaoCriterioValorID == tipoFormacaoCriterio).ToList();

                // um serviço pode ter mais de um criterio cobranca
                // cada criterio cobranca gera uma guia                                
                foreach (var criterio in criterios)
                {
                    long? pk = null;

                    if (criterioCobrancaFaixaReferencia != null && criterioCobrancaFaixaReferencia.Any())
                    {
                        // para um criterio que tenha calculo por faixa, a funcionalidade que chamou esse método deve passar os ids das referencias
                        var tipo = (ETipoCriterioCobranca)criterio.TipoCriterioCobrancaID;
                        var ccfr = criterioCobrancaFaixaReferencia.FirstOrDefault(x => x.TipoCriterioCobrancaID == tipo);
                        pk = ccfr?.PrimaryKeyID;
                    }

                    if (!new[]
                    {
                        ETipoCriterioCobranca.Anuidade_PF________Nível_Superior,
                        ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico,
                        ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior,
                        ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico
                    }.Contains((ETipoCriterioCobranca)criterio.TipoCriterioCobrancaID))
                    {
                        MontarTitulo(servico.ServicoID, solicitacao.Pessoa, criterio, pk, mensagem, mensagemCriterio);
                        if (!EhValido) return;

                        if (Entidade?.Valor > 0) TitulosGerados.Add(Entidade);
                    }
                }
            }
            catch (Exception ex)
            {
                AdicionarQuebraDeRegra("Não foi possível gerar o(s) Títulos(s)!");
                new NLogLogger().Error(ex);
            }
        }
        private void MontarTitulo(int? servicoID, Pessoa pessoa, CriterioCobranca criterio, long? faixaReferenciaPrimaryKeyID, string mensagem, string mensagemCriterio = null)
        {
            Entidade = null;
            var naturezaFinanceira = new NaturezaFinanceira();

            var valorTotal = ObterValorAPagarCriterio(criterio, faixaReferenciaPrimaryKeyID, ref naturezaFinanceira);
            if (!EhValido) return;

            if (valorTotal != 0 && (naturezaFinanceira == null || naturezaFinanceira.NaturezaFinanceiraID == 0))
            {
                AdicionarQuebraDeRegra("Natureza Finaneira não está configurada corretamente!");
                return;
            }

            if (valorTotal == 0) return;

            var dataVencimento = feriadoBusiness.ObterDiaUtilMaisProximo(DataInicioOperacao.AddDays(criterio.QuantidadeDiasAVencer)).Date;
            ConfigurarTituloComGuiasEBoletos(criterio, naturezaFinanceira, pessoa.PessoaID, valorTotal, dataVencimento, servicoID, faixaReferenciaPrimaryKeyID, 1, null, mensagem, true, null, mensagemCriterio);
        }
    }
}