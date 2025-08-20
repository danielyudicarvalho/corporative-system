namespace Business.Logic.Financeiro
{
    using Architecture;
    using Cadastro;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Collections.Generic;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto;
    public class BoletoManualBusiness : BaseBusiness<BoletoManual>
    {
        private readonly ITituloRepository tituloRepository;

        private BoletoBusiness _boletoBusiness;
        protected BoletoBusiness boletoBusiness => _boletoBusiness ?? (_boletoBusiness = new BoletoBusiness());

        private PessoaBusiness _pessoaBusiness;
        protected PessoaBusiness pessoaBusiness => _pessoaBusiness ?? (_pessoaBusiness = new PessoaBusiness());

        private TipoCriterioCobrancaBusiness _tipoCriterioCobrancaBusiness;
        protected TipoCriterioCobrancaBusiness tipoCriterioCobrancaBusiness => _tipoCriterioCobrancaBusiness ?? (_tipoCriterioCobrancaBusiness = new TipoCriterioCobrancaBusiness());

        private CriterioCobrancaBusiness _criterioCobrancaBusiness;
        protected CriterioCobrancaBusiness criterioCobrancaBusiness => _criterioCobrancaBusiness ?? (_criterioCobrancaBusiness = new CriterioCobrancaBusiness());

        private CaixaBusiness _caixaBusiness;
        protected CaixaBusiness caixaBusiness => _caixaBusiness ?? (_caixaBusiness = new CaixaBusiness());

        private FeriadoBusiness _feriadoBusiness;
        protected FeriadoBusiness feriadoBusiness => _feriadoBusiness ?? (_feriadoBusiness = new FeriadoBusiness());

        private CriterioCobranca criterioCobranca { get; set; }
        private DateTime Now { get; set; }

        public Titulo TituloGerado { get; set; }
        private List<Boleto> BoletosGerados { get; set; } // utilizado para gerar o "NossoNumero"

        public BoletoManualBusiness()
        {
            tituloRepository = new TituloRepository();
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
            if (Entidade == null)
            {
                AdicionarMensagem("Informe o Boleto Manual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.PagadorPessoaID == 0)
            {
                AdicionarMensagem("Informe o Pagador!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.TipoCriterioCobrancaID == 0)
            {
                AdicionarMensagem("Informe o Tipo de Critério de Cobrança!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else
            {
                if (Entidade.PagadorPessoaID != 0)
                {
                    // valida se o tipo de criterio para o tipo da pessoa informada
                    var tipoCriterio = tipoCriterioCobrancaBusiness.Obter(Entidade.TipoCriterioCobrancaID);
                    if (Entidade.PagadorPessoa is PessoaFisica)
                    {
                        if (tipoCriterio.TipoPessoaValorID != ETipoPessoa.FÍSICA)
                        {
                            AdicionarMensagem("Esse tipo de critério não pode ser atribuido para uma Pessoa Física!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                            EhValido = false;
                        }
                    }
                    else
                    {
                        if (tipoCriterio.TipoPessoaValorID != ETipoPessoa.JURÍDICA)
                        {
                            AdicionarMensagem("Esse tipo de critério não pode ser atribuido para uma Pessoa Jurídica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                            EhValido = false;
                        }
                    }
                }
            }

            if (Entidade.DataVencimento == new DateTime())
            {
                AdicionarMensagem("Data de Vencimento inválida ou não informada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else
            {
                if (Entidade.DataVencimento.Date < DateTime.Now.Date)
                {
                    AdicionarMensagem("A Data de Vencimento não pode ser anterior a data atual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                var diaUtilMaisProximo = feriadoBusiness.ObterDiaUtilMaisProximo(Entidade.DataVencimento);
                if (Entidade.DataVencimento != diaUtilMaisProximo)
                {
                    AdicionarMensagem("A Data de Vencimento da primeira parcela não pode ser feriado/sábado/domingo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }

            decimal valorParaValidacao = 0;

            if (Entidade.QuantidadeParcelas == 0)
            {
                AdicionarMensagem("Informe a quantidade de Parcelas!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else
            {
                // valida se a quantidade de parcelas informada não ultrapassou o limite máximo permitido pelo tipo de critério
                if (Entidade.TipoCriterioCobrancaID != 0)
                {
                    criterioCobranca = criterioCobrancaBusiness.ObterCriterioAtual((ETipoCriterioCobranca)Entidade.TipoCriterioCobrancaID);

                    if (criterioCobranca == null)
                    {
                        AdicionarMensagem("Erro ao obter o critério de cobrança vigente do tipo informado! Verifique se existe configuração cadastrada no sistema!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        return EhValido = false;
                    }

                    if (!criterioCobranca.PermiteBoletoManual)
                    {
                        AdicionarMensagem("Esse critério de cobrança não permite geração de boleto manual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        return EhValido = false;
                    }

                    if (criterioCobranca.ValorMutavel)
                    {
                        if (Entidade.Valor <= 0)
                        {
                            AdicionarMensagem("O valor deve ser maior que zero!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                            EhValido = false;
                        }
                        valorParaValidacao = Entidade.Valor;
                    }
                    else
                    {
                        if (criterioCobranca.Valor == 0)
                        {
                            AdicionarMensagem("O critério informado não é cobrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                            EhValido = false;
                        }

                        if (criterioCobranca.Valor == null)
                        {
                            AdicionarMensagem("Geração de boleto com critério por faixa ainda não foi implementado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                            EhValido = false;
                        }

                        valorParaValidacao = criterioCobranca.Valor ?? 0;
                    }

                    if (Entidade.QuantidadeParcelas > criterioCobranca.QuantidadeMaximaParcelamento)
                    {
                        AdicionarMensagem("Quantidade de parcelas informada não pode ultrapassar a quantidade máxima estipulada para esse tipo de critério! Tipo: " +
                                          criterioCobranca.TipoCriterioCobranca.Descricao + " - Quantidade Máxima:" + criterioCobranca.QuantidadeMaximaParcelamento, ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EhValido = false;
                    }
                }

                if (valorParaValidacao != 0)
                {
                    var pow = (decimal)Math.Pow(10, 2);
                    var valorParcelas = Math.Truncate(valorParaValidacao / Entidade.QuantidadeParcelas * pow) / pow;
                    var restoValor = valorParaValidacao - (valorParcelas * Entidade.QuantidadeParcelas);
                    var valorPrimeiroBoleto = valorParcelas + restoValor;

                    if (valorParcelas <= 0)
                    {
                        AdicionarMensagem("Não é possível parcelar esse valor por essa quantidade de parcelas, pois gera um boleto com valor zerado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EhValido = false;
                    }

                    if (valorPrimeiroBoleto <= 0)
                    {
                        AdicionarMensagem("Não é possível parcelar esse valor por essa quantidade de parcelas, pois gera um boleto com valor zerado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EhValido = false;
                    }
                }
            }

            // se for liberar adicionar desconto, verificar se o desconto nao zera ou negativa o valor total

            return EhValido;
        }

        public void PreVisualizarBoletoManual()
        {
            if (Entidade != null && Entidade.PagadorPessoaID != 0)
                Entidade.PagadorPessoa = pessoaBusiness.Obter(Entidade.PagadorPessoaID);

            if (!EstadoValido())
            {
                Entidade = null;
                return;
            }

            MontaTituloManual();
        }

        public void Inserir()
        {
            try
            {
                if (Entidade != null && Entidade.PagadorPessoaID != 0)
                    Entidade.PagadorPessoa = pessoaBusiness.Obter(Entidade.PagadorPessoaID);

                if (!EstadoValido())
                    return;

                MontaTituloManual();
                if (!EhValido)
                    return;

                // gera nosso número nos boletos // não gera no metodo MontaTituloManual(), pois a pré visualização para o usuário é montada por esse método // para nao queimar numero
                foreach (var item in BoletosGerados)
                    item.ConfiguraNossoNumero(boletoBusiness.GerarSequenciaNossoNumero());

                EhValido = tituloRepository.Inserir(TituloGerado);

                if (EhValido)
                    AdicionarMensagem("Boleto(s) gerado(s) com sucesso!", ETipoMensagem.SUCESSO);
                else
                    AdicionarMensagem("Não foi possível gerar o(s) Boleto(s)!", ETipoMensagem.ERRO);
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Erro ao gerar o(s) Boleto(s)!", ETipoMensagem.ERRO);
                Entidade = null;
                TituloGerado = null;
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        private void MontaTituloManual()
        {
            Caixa caixa = caixaBusiness.ObterCaixaBoleto();
            if (!caixaBusiness.EhValido)
            {
                AdicionarMensagens(caixaBusiness.ObterMensagens());
                EhValido = false;
                return;
            }

            TituloGerado = new Titulo();
            BoletosGerados = new List<Boleto>();
            var tituloFianceiro = TituloGerado;
            decimal restoValor = 0;

            tituloFianceiro.TipoTituloValorID = ETipoTitulo.À_Receber;
            tituloFianceiro.PessoaID = Entidade.PagadorPessoaID;

            //criterioCobranca => preenchido no EstadoValido()
            tituloFianceiro.TipoCriterioCobrancaID = criterioCobranca.TipoCriterioCobrancaID;

            tituloFianceiro.Valor = criterioCobranca.ValorMutavel ? Entidade.Valor : criterioCobranca.Valor ?? 0;

            tituloFianceiro.Saldo = tituloFianceiro.Valor;

            var naturezaFinanceira = criterioCobranca.NaturezaFinanceira;

            tituloFianceiro.NaturezaFinanceiraID = naturezaFinanceira.NaturezaFinanceiraID;
            tituloFianceiro.DebitoPlanoContasContabilID = naturezaFinanceira.DebitoPlanoContasContabilID;
            tituloFianceiro.CreditoPlanoContasContabilID = naturezaFinanceira.CreditoPlanoContasContabilID;
            tituloFianceiro.TotalParcelas = Entidade.QuantidadeParcelas;
            Now = DateTime.Now;
            tituloFianceiro.DataVencimento = Entidade.DataVencimento;
            tituloFianceiro.SituacaoValorID = ESituacaoTitulo.ATIVO;
            tituloFianceiro.DataCadastro = Now;
            tituloFianceiro.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            tituloFianceiro.GeradoManual = true;


            #region Verifica se sobra algum valor na divisao do valor por parcelamento - joga a diferença na PRIMEIRA PARCELA
            //calcula o valor por parcela arredondando e subtrai do valor total para ver se tem sobra.            
            var pow = (decimal)Math.Pow(10, 2);
            var valorPorParcelas = Math.Truncate(tituloFianceiro.Valor / tituloFianceiro.TotalParcelas * pow) / pow;
            restoValor = tituloFianceiro.Valor - (valorPorParcelas * tituloFianceiro.TotalParcelas);
            #endregion


            // gera as guias de cada parcela
            for (int i = 1; i <= tituloFianceiro.TotalParcelas; i++)
            {
                var boleto = new Boleto();

                //////////////////////////////
                // guia da parcela do valor //
                //////////////////////////////
                var guia = new Guia();
                tituloFianceiro.Guias.Add(guia); // faz o vinculo da guia no titulo
                guia.Boleto = boleto;

                guia.CriterioCobrancaID = criterioCobranca.CriterioCobrancaID;
                guia.Valor = valorPorParcelas;
                guia.Exercicio = criterioCobranca.AnoReferencia;

                // valor o resto na primeira parcela
                if (i == 1)
                    guia.Valor += restoValor;

                boleto.Valor = guia.Valor - (guia.ValorDesconto ?? 0); // prepara valor do boleto // se tiver multa é adicionada no if da multa                
                guia.NumeroParcela = i;
                guia.FormaPagamentoValorID = EFormaPagamento.Boleto_Bancário;
                guia.DataVencimento = Entidade.DataVencimento.AddMonths(i - 1);
                guia.SituacaoValorID = ESituacaoGuia.ATIVO;
                guia.DataCadastro = Now;
                guia.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                guia.NaturezaFinanceiraID = naturezaFinanceira.NaturezaFinanceiraID;
                guia.CreditoPlanoContasContabilID = naturezaFinanceira.CreditoPlanoContasContabilID;
                guia.DebitoPlanoContasContabilID = naturezaFinanceira.DebitoPlanoContasContabilID;


                ////////////////////
                // Monta o boleto //
                ////////////////////
                boleto.BeneficiarioContaBancariaID = caixa.ContaBancariaID ?? 0;
                boleto.BeneficiarioContaBancaria = caixa.ContaBancaria;
                boleto.CarteiraCobrancaValorID = caixa.ContaBancaria.CarteiraCobrancaValorID ?? 0;
                boleto.BloqueiaSegundaViaManutencao = true;
                // b.Valor // é preenchido em cada montagem do valor das guias
                boleto.DataVencimento = guia.DataVencimento;
                boleto.DataDocumento = Now;
                boleto.PagadorPessoaID = Entidade.PagadorPessoaID;
                boleto.SituacaoValorID = ESituacaoBoleto.PENDENTE;
                boleto.GeradoManual = true;
                boleto.PermiteCancelar = true;
                boleto.MensagemCriteriosCobranca = criterioCobranca.TipoCriterioCobranca.Descricao;
                boleto.Convenio = caixa.ContaBancaria
                    .ObterConvenioPorGrupoParticionamentoID(naturezaFinanceira.GrupoParticionamentoID ?? 0);


                #region Montando a Mensagem                
                if (!string.IsNullOrEmpty(Entidade.MensagemLinha1))
                    boleto.Mensagem = Entidade.MensagemLinha1;

                if (!string.IsNullOrEmpty(Entidade.MensagemLinha2))
                {
                    if (string.IsNullOrEmpty(boleto.Mensagem))
                        boleto.Mensagem = string.Empty;
                    else
                        boleto.Mensagem += "<br>";

                    boleto.Mensagem += Entidade.MensagemLinha2;
                }

                if (!string.IsNullOrEmpty(Entidade.MensagemLinha3))
                {
                    if (string.IsNullOrEmpty(boleto.Mensagem))
                        boleto.Mensagem = string.Empty;
                    else
                        boleto.Mensagem += "<br>";

                    boleto.Mensagem += Entidade.MensagemLinha3;
                }
                if (!string.IsNullOrEmpty(Entidade.MensagemLinha4))
                {
                    if (string.IsNullOrEmpty(boleto.Mensagem))
                        boleto.Mensagem = string.Empty;
                    else
                        boleto.Mensagem += "<br>";

                    boleto.Mensagem += Entidade.MensagemLinha4;
                }
                #endregion


                if (tituloFianceiro.TotalParcelas != 1)
                    boleto.MensagemCriteriosCobranca += " - Parcela " + i + "/" + tituloFianceiro.TotalParcelas;

                ///////////////////////////////////////////////////////////////////////////////////////////
                // preenchido antes de salvar no banco. 
                // o usuário terá uma pré visualização da cobrança a ser gerada utilizando esse método. 
                // por isso não gera esse número aqui
                ///////////////////////////////////////////////////////////////////////////////////////////
                // b.NossoNumero 
                ///////////////////////////////////////////////////////////////////////////////////////////
                // antes do inserir vai acessar os boletos nessa lista para setar o NossoNumero
                BoletosGerados.Add(boleto);
                ///////////////////////////////////////////////////////////////////////////////////////////
            }
        }

        public void CancelarBoletoManual(int boletoID)
        {
            var boleto = boletoBusiness.Obter(boletoID);

            boleto.CancelarBoletoManual(UsuarioLogado);

            if (!boleto.EhValido)
            {
                AdicionarQuebrasDeRegra(boleto.ObterMensagens());
                return;
            }

            boletoBusiness.Atualizar(boleto);
            EhValido = boletoBusiness.EhValido;
            if (EhValido)
                AdicionarMensagem("Boleto cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Erro ao cancelar o Boleto!", ETipoMensagem.ERRO);

        }
    }
}