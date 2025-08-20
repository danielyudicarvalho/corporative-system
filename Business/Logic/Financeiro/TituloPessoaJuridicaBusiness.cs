namespace Business.Logic.Financeiro
{
    using Cadastro;
    using Commons.Log;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Administracao;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class TituloPessoaJuridicaBusiness : TituloBusiness
    {
        public TituloPessoaJuridicaBusiness()
        {
            DataInicioOperacao = DateTime.Now;
        }

        public void MontarTitulos(Solicitacao solicitacao, bool gerarNoDeferimento, int servicoID, string mensagem = null, List<CriterioCobrancaFaixaReferencia> criterioCobrancaFaixaReferencia = null)
        {
            servicoBusiness.Obter(servicoID);
            MontarTitulos(solicitacao, gerarNoDeferimento, servicoBusiness.Entidade, mensagem, criterioCobrancaFaixaReferencia);
        }

        public void MontarTitulos(Solicitacao solicitacao, bool gerarNoDeferimento, string mensagem = null, List<CriterioCobrancaFaixaReferencia> criterioCobrancaFaixaReferencia = null)
        {
            MontarTitulos(solicitacao, gerarNoDeferimento, solicitacao.Servico, mensagem, criterioCobrancaFaixaReferencia);
        }

        public decimal ObterValorAPagarCriterio(CriterioCobranca criterio, long? faixaReferenciaPrimaryKeyID, ref NaturezaFinanceira naturezaFinanceira)
        {
            decimal valor = 0;
            // se a natureza não estiver no criterio, ela será uma específica da faixa
            if (criterio.NaturezaFinanceira != null) naturezaFinanceira = criterio.NaturezaFinanceira;

            if (!criterio.Valor.HasValue)
            {
                if (!faixaReferenciaPrimaryKeyID.HasValue || faixaReferenciaPrimaryKeyID == 0)
                    AdicionarQuebraDeRegra("Chave referência não informada para calculo do valor! Informe o departamento de TI do CREA-MS!"); // colocar depois o responsável por esse cadastro
                else if (string.IsNullOrEmpty(criterio.TabelaFaixaReferencia) || string.IsNullOrEmpty(criterio.CampoRetornoFaixaReferencia) || string.IsNullOrEmpty(criterio.CampoPrimaryKeyFaixaReferencia))
                    AdicionarQuebraDeRegra(string.Format("O critério {0} não está configurado corretamente! Informe o departamento financeiro do CREA-MS!", criterio.TipoCriterioCobranca.Descricao));
                else
                {
                    // anuidade de pj possui um tratamento específico, pois o capital social pode não estar no registro de pessoa dele. 
                    // o capital social dele pode estar representado na matriz
                    var eHDesconto50 = false;

                    if (criterio.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.Anuidade_PJ || criterio.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro)
                    {
                        var pessoaJuridicaBusiness = new PessoaJuridicaBusiness();
                        var pessoa = pessoaJuridicaBusiness.Obter((int)faixaReferenciaPrimaryKeyID);
                        if (!pessoa.EhMatriz && pessoa.CapitalSocialInformadoNaMatriz)
                        {
                            faixaReferenciaPrimaryKeyID = pessoa.PessoaPaiID;
                            eHDesconto50 = true;
                        }

                        if (pessoa.EhMatriz && pessoa.UnidadeFederativaCartorioJuntaID.HasValue && pessoa.UnidadeFederativaCartorioJuntaID != EUF.MS)
                            eHDesconto50 = true;
                    }

                    decimal valorReferencia = 0;
                    if (faixaReferenciaPrimaryKeyID.HasValue)
                    {
                        var valorReferenciaOjeto = criterioCobrancaBusiness.ObterValorDecimalParaCalculoQueUtilizaFaixaReferencia(criterio.TabelaFaixaReferencia, criterio.CampoRetornoFaixaReferencia, criterio.CampoPrimaryKeyFaixaReferencia, (long)faixaReferenciaPrimaryKeyID);
                        if (!valorReferenciaOjeto.EhValido)
                        {
                            AdicionarQuebrasDeRegra(valorReferenciaOjeto.ObterMensagens());
                            return valorReferencia;
                        }

                        valorReferencia = valorReferenciaOjeto.Valor ?? 0;
                    }

                    var faixaCriterio = criterio.Faixas.Where(x => x.Inicio <= valorReferencia && (x.Fim == null || valorReferencia <= x.Fim)).FirstOrDefault();
                    if (faixaCriterio == null)
                        AdicionarQuebraDeRegra(string.Format("O critério {0} não está configurado corretamente! Informe o departamento de TI!", criterio.TipoCriterioCobranca.Descricao));
                    else
                    {
                        if (naturezaFinanceira == null || naturezaFinanceira.NaturezaFinanceiraID == 0)
                            naturezaFinanceira = faixaCriterio.NaturezaFinanceira;

                        valor = faixaCriterio.Valor;
                    }

                    // desconto de 50%
                    if (eHDesconto50)
                        valor = decimal.Round(valor / 2, 2);
                }
            }
            else
                valor = criterio.Valor.Value;

            return valor;
        }

        public void MontarTitulo(int pessoaID, int tipoCriterioCobrancaID, int anoReferencia, string mensagem = null)
        {
            var pessoa = pessoaBusiness.Obter(pessoaID);
            var criterio = criterioCobrancaBusiness.Obter((ETipoCriterioCobranca)tipoCriterioCobrancaID, anoReferencia);
            MontarTitulo(null, pessoa as PessoaJuridica, criterio, null, mensagem);
        }

        private void MontarTitulos(Solicitacao solicitacao, bool gerarNoDeferimento, Servico servico, string mensagem = null, List<CriterioCobrancaFaixaReferencia> criterioCobrancaFaixaReferencia = null)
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

                if (criterios.Any(x => x.TipoCriterioCobranca.TipoPessoaValorID == ETipoPessoa.FÍSICA))
                {
                    AdicionarQuebraDeRegra("Títulos de Pessoa Física não são gerados por esse método!");
                    return;
                }

                // REGRA ESPECIFICA DE PJ
                // tipos diferentes desses não cobram anuidade
                var pessoaJuridica = solicitacao.Pessoa as PessoaJuridica;
                if (pessoaJuridica == null)
                {
                    AdicionarQuebraDeRegra("Não foi possível ober a pessoa jurídica!");
                    return;
                }

                if (pessoaJuridica.TipoEmpresaValorID != ETipoEmpresa.Empresa_Especial_no_Sistema_CREA__CONFEA && pessoaJuridica.TipoEmpresaValorID != ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                {
                    var criteriosIDRemover = criterios.Where(x => x.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.Anuidade_PJ || x.TipoCriterioCobrancaID == (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro).Select(c => c.CriterioCobrancaID).ToList();
                    criterios = criterios.Except(criterios.Where(c => criteriosIDRemover.Any(x => x == c.CriterioCobrancaID))).ToList();
                }

                //um serviço pode ter mais de um criterio cobranca
                //cada criterio cobranca gera um titulo
                foreach (var criterio in criterios)
                {
                    if ((ETipoCriterioCobranca)criterio.TipoCriterioCobrancaID == ETipoCriterioCobranca.Registro_PJ && EmpresaDoTipoNormalAtivaSolicitaRegistroParaEspecial(solicitacao)) continue;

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
                        ETipoCriterioCobranca.Anuidade_PJ,
                        ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro
                    }.Contains((ETipoCriterioCobranca)criterio.TipoCriterioCobrancaID))
                    {
                        MontarTitulo(servico.ServicoID, pessoaJuridica, criterio, pk, mensagem);
                        if (!EhValido) break;

                        if (Entidade?.Valor > 0)
                            TitulosGerados.Add(Entidade);
                    }
                }
            }
            catch (Exception ex)
            {
                AdicionarQuebraDeRegra("Não foi possível gerar o(s) Título(s)!");
                new NLogLogger().Error(ex);
            }
        }
        private bool EmpresaDoTipoNormalAtivaSolicitaRegistroParaEspecial(Solicitacao solicitacao)
        {
            //Tarefa nº 47268

            if (!(solicitacao.Pessoa is EmpresaSistema empresa)) return false;

            return empresa.SituacaoEmpresaSistemaValorID == ESituacaoEmpresaSistema.ATIVA && empresa.TipoEmpresaSistemaValorID == ETipoEmpresaSistema.REGISTRO_NORMAL && solicitacao.ServicoID == (int)EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica_em_Regime_de_Empresa_Especial;
        }
        private void MontarTitulo(int? servicoID, PessoaJuridica pessoa, CriterioCobranca criterio, long? faixaReferenciaPrimaryKeyID, string mensagem)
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

            var dataVencimento = feriadoBusiness.ObterDiaUtilMaisProximo(DataInicioOperacao.AddDays(criterio.QuantidadeDiasAVencer));
            ConfigurarTituloComGuiasEBoletos(criterio, naturezaFinanceira, pessoa.PessoaID, valorTotal, dataVencimento, servicoID, faixaReferenciaPrimaryKeyID, 1, null, mensagem, true);
        }
    }
}