namespace Business.Logic.Financeiro
{
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Architecture;
    using Business.Logic.Administracao;
    using Cadastro;
    using Cadastro.EmpresaSistema;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using DepartamentoAssessoriaTecnica.Processo;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Domain.Logic.Entities.Financeiro;
    using Domain.Logic.Entities.Financeiro.Boleto;
    using Domain.Logic.Entities.Financeiro.Poco;
    using Repository.Logic.Modules.Administracao;
    using Repository.Logic.Modules.Financeiro;
    using Repository.Logic.Modules.IAdministracao;
    using Repository.Logic.Modules.IFinanceiro;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Transactions;
    using static System.DateTime;

    public class TituloBusiness : BaseBusiness<Titulo>
    {
        protected readonly TituloMovimentoBusiness TituloMovimentoBusiness;
        protected readonly TipoCriterioCobrancaBusiness TipoCriterioCobrancaBusiness;
        protected readonly GuiaBusiness GuiaBusiness;
        protected Expression<Func<Titulo, bool>> Predicado;
        protected DateTime DataInicioOperacao { get; set; }

        private ITituloRepository _repository;
        protected ITituloRepository repository => _repository ?? (_repository = new TituloRepository());

        private IConfiguracaoModuloRepository _configuracaoModuloRepository;
        protected IConfiguracaoModuloRepository configuracaoModuloRepository => _configuracaoModuloRepository ?? (_configuracaoModuloRepository = new ConfiguracaoModuloRepository());

        private NaturezaFinanceiraBusiness _naturezaFinanceiraBusiness;
        protected NaturezaFinanceiraBusiness naturezaFinanceiraBusiness => _naturezaFinanceiraBusiness ?? (_naturezaFinanceiraBusiness = new NaturezaFinanceiraBusiness());

        private BoletoBusiness _boletoBusiness;
        protected BoletoBusiness boletoBusiness { get { return _boletoBusiness ?? (_boletoBusiness = new BoletoBusiness()); } set { _boletoBusiness = value; } }

        private RestricaoBusiness _restricaoBusiness;
        protected RestricaoBusiness restricaoBusiness { get { return _restricaoBusiness ?? (_restricaoBusiness = new RestricaoBusiness()); } set { _restricaoBusiness = value; } }

        private PessoaBusiness _pessoaBusiness;
        protected PessoaBusiness pessoaBusiness { get { return _pessoaBusiness ?? (_pessoaBusiness = new PessoaBusiness()); } set { _pessoaBusiness = value; } }

        private CriterioCobrancaBusiness _criterioCobrancaBusiness;
        protected CriterioCobrancaBusiness criterioCobrancaBusiness { get { return _criterioCobrancaBusiness ?? (_criterioCobrancaBusiness = new CriterioCobrancaBusiness()); } set { _criterioCobrancaBusiness = value; } }

        private ProcessoBusiness _processoBusiness;
        protected ProcessoBusiness processoBusiness => _processoBusiness ?? (_processoBusiness = new ProcessoBusiness());

        private INPCBusiness _inpcBusiness;
        protected INPCBusiness inpcBusiness => _inpcBusiness ?? (_inpcBusiness = new INPCBusiness());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        protected ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private EmpresaSistemaBusiness _empresaSistemaBusiness;
        protected EmpresaSistemaBusiness empresaSistemaBusiness => _empresaSistemaBusiness ?? (_empresaSistemaBusiness = new EmpresaSistemaBusiness());

        private FeriadoBusiness _feriadoBusiness;
        protected FeriadoBusiness feriadoBusiness => _feriadoBusiness ?? (_feriadoBusiness = new FeriadoBusiness());

        private ServicoBusiness _servicoBusiness;
        protected ServicoBusiness servicoBusiness => _servicoBusiness ?? (_servicoBusiness = new ServicoBusiness());

        private List<Titulo> titulosGerados;

        public List<Titulo> TitulosGerados
        {
            get { return titulosGerados ?? (titulosGerados = new List<Titulo>()); }
            set { titulosGerados = value; }
        }

        public DateTime DataConclusaoSolicitacao { get; set; }
        public Boleto BoletoSegundaVia { get; set; }
        public Boleto Boleto { get; set; }
        public BaixaManualPoco BaixaManual { get; set; }

        public TituloBusiness()
        {
            TituloMovimentoBusiness = new TituloMovimentoBusiness();
            TipoCriterioCobrancaBusiness = new TipoCriterioCobrancaBusiness();
            GuiaBusiness = new GuiaBusiness();
            DataInicioOperacao = Now;
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(t => t.TituloID == id);
        }

        public void Cancelar(int id)
        {
            Obter(id);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Título não encontrado!");
                return;
            }

            if (!Entidade.PermiteCancelamentoPelaManutencao())
            {
                AdicionarQuebraDeRegra("Título não pode ser cancelado!");
                return;
            }

            Entidade.Cancelar(UsuarioLogado.UsuarioID);
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Título cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarQuebraDeRegra("Não foi possível cancelar o Título!");
        }

        public void Ativar(int id)
        {
            Obter(id);
            if (Entidade == null)
            {
                AdicionarMensagem("Título não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!Entidade.PermiteAtivar())
            {
                AdicionarMensagem("Título não pode ser ativado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var now = Now;
            foreach (var guia in Entidade.Guias.Where(g => g.SituacaoValorID == ESituacaoGuia.CANCELADO && g.Movimentos.Any()))
            {
                guia.SituacaoValorID = ESituacaoGuia.ATIVO;
                guia.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

            }

            Entidade.AtualizarSituacao(ESituacaoTitulo.ATIVO, UsuarioLogado.UsuarioID);
            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Título ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar o Título!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }        

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade.NaturezaFinanceiraID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Natureza Financeira!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (Entidade.TipoTituloValorID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Tipo do Título!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (Entidade.PessoaID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Pessoa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (Entidade.CreditoPlanoContasContabilID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Conta Contábil Crédito!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (Entidade.DebitoPlanoContasContabilID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Conta Contábil Débito!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (Entidade.DataVencimento == MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data de Vencimento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else if (Entidade.DataVencimento < Today)
            {
                EhValido = false;
                AdicionarMensagem("A Data de Vencimento deve ser maior que o dia de hoje!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            if (Entidade.Valor <= 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Valor!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            return EhValido;
        }

        protected void ValidaEnderecoCorrespondencia(Pessoa pagador)
        {
            if (pagador.PossuiEnderecoCorrespondenciaAtivo()) return;

            AdicionarMensagem("O Pagador deve possuir pelo menos um endereço do tipo CORRESPONDÊNCIA!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            EhValido = false;
        }

        public void SalvarBaixaManual()
        {
            if (BaixaManual == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Baixa Manual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            EstadoValidoBaixaManual();
            if (!EhValido) return;

            using (var transacao = new TransactionScope())
            {
                var now = Now;
                var naturezaFinanceira = naturezaFinanceiraBusiness.Obter(BaixaManual.NaturezaFinanceiraID.Value);
                var dataCredito = BaixaManual.DataCredito ?? now;

                if (BaixaManual.Valor.HasValue && BaixaManual.Valor != 0)
                {
                    Entidade.Saldo -= BaixaManual.Valor.Value;
                    var valorBaixado = BaixaManual.Valor.Value;

                    if (Entidade.GuiasValidasParaBaixaManual.Any())
                    {
                        var parcelas = Entidade.GuiasValidasParaBaixaManual.GroupBy(g => g.NumeroParcela).Select(g => new ParcelaBaixaManualPoco { NumeroParcela = g.Key });
                        foreach (var parcela in parcelas)
                        {
                            BaixaManualDeGuiasSemBoleto(parcela.NumeroParcela, valorBaixado, dataCredito, Entidade, naturezaFinanceira, now, BaixaManual.Justificativa, BaixaManual.TipoBaixaValorID, UsuarioLogado.UsuarioID);
                        }
                    }
                    else
                    {
                        var tituloMovimento = TituloMovimentoBusiness.MontarTituloMovimento(BaixaManual.Valor.Value, dataCredito, ESituacaoTituloMovimento.BAIXADO_MANUAL, ETipoMovimentoTitulo.Crédito,
                            EFormaPagamento.Boleto_Bancário, now, UsuarioLogado.UsuarioID, BaixaManual.TipoBaixaValorID, BaixaManual.Justificativa, naturezaFinanceira.DebitoPlanoContasContabilID, naturezaFinanceira.CreditoPlanoContasContabilID);

                        Entidade.Movimentos.Add(tituloMovimento);
                    }
                }
                else
                {
                    Entidade.Saldo -= BaixaManual.Parcelas.Where(x => x.Valor != 0).Sum(b => b.Valor);

                    foreach (var parcela in BaixaManual.Parcelas.Where(x => x.Valor != 0))
                    {
                        if (!string.IsNullOrWhiteSpace(parcela.NossoNumero))
                            BaixaManualDeGuiasComBoleto(parcela.NossoNumero, parcela.Valor, dataCredito, Entidade, naturezaFinanceira, now, BaixaManual.Justificativa, BaixaManual.TipoBaixaValorID, UsuarioLogado.UsuarioID);
                        else
                            BaixaManualDeGuiasSemBoleto(parcela.NumeroParcela, parcela.Valor, dataCredito, Entidade, naturezaFinanceira, now, BaixaManual.Justificativa, BaixaManual.TipoBaixaValorID, UsuarioLogado.UsuarioID);
                    }
                }

                Entidade.AtribuirUsuarioDataDeAtualizacao(UsuarioLogado.UsuarioID);
                EhValido = repository.Atualizar(Entidade);

                if (!EhValido)
                {
                    AdicionarMensagem("Não foi possível realizar a Baixa Manual do título!", ETipoMensagem.ERRO);
                    transacao.Dispose();
                    return;
                }

                RealizarProcedimentosAposBaixa();

                if (EhValido)
                {
                    transacao.Complete();
                    AdicionarMensagem("Baixa Manual realizada com sucesso!", ETipoMensagem.SUCESSO);
                }
                else
                    AdicionarMensagem("Não foi possível realizar a Baixa Manual do título!", ETipoMensagem.ERRO);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void ValidarBaixaManualTitulo()
        {
            if (Entidade == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Título!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (Entidade.SituacaoValorID != ESituacaoTitulo.ATIVO)
            {
                EhValido = false;
                AdicionarMensagem("O Título não está mais ativo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (Entidade.Saldo == 0)
            {
                EhValido = false;
                AdicionarMensagem("O Saldo do Título está zerado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (Entidade.Guias.Any(g => g.BoletoID.HasValue) && !Entidade.GuiasValidasParaBaixaManual.Any())
            {
                EhValido = false;
                AdicionarMensagem("Todas as guias já foram baixadas!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
        }

        public void AtualizarSituacao(bool ehCancelamentoTitulo = false)
        {
            var Now = DateTime.Now;

            if (Entidade.Arts.Any() && new[] { ESituacaoART.CONCLUÍDA, ESituacaoART.ATIVA }.Contains(Entidade.Arts.First().SituacaoValorID))
            {
                if (Entidade.Saldo <= 0)
                {
                    Entidade.Arts.First().Ativar(UsuarioLogado.UsuarioID, configuracaoModuloRepository.ObterConfiguracoesAtivasPorModulo(EModulo.Receituário).ToList());
                    if (!Entidade.Arts.First().EhValido) AdicionarQuebrasDeRegra(Entidade.Arts.First().ObterMensagens());
                }
                else
                {
                    Entidade.Arts.First().Excluido = false;
                    Entidade.Arts.First().AtualizarSituacao(ESituacaoART.CONCLUÍDA, UsuarioLogado.UsuarioID);
                }
            }
            else if (Entidade.Solicitacoes.Any())
            {
                if (Entidade.Saldo > 0)
                {
                    if (Entidade.Solicitacoes.First().SituacaoValorID != ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO)
                    {
                        Entidade.Solicitacoes.First().Situacoes.Add(new SolicitacaoSituacao { SituacaoValorID = ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO, UsuarioID = UsuarioLogado.UsuarioID, DataCadastro = Now, SolicitacaoID = Entidade.Solicitacoes.First().SolicitacaoID });
                        Entidade.Solicitacoes.First().SituacaoValorID = ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO;
                    }
                }
                else if (Entidade.Solicitacoes.First().Titulos.Where(t => t.SituacaoValorID == ESituacaoTitulo.ATIVO).All(t => t.Saldo <= 0))
                {
                    if (!Entidade.Solicitacoes.First().Itens.Any() || Entidade.Solicitacoes.First().Situacoes.Any(s => s.SituacaoValorID == ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO))
                        Entidade.Solicitacoes.First().SituacaoValorID = ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO;
                    else
                    {
                        var situacao = Entidade.Solicitacoes.First().Situacoes.OrderBy(s => s.DataCadastro).LastOrDefault(s => !new[] { ESituacaoSolicitacao.PAGO, ESituacaoSolicitacao.AGUARDANDO_PAGAMENTO, ESituacaoSolicitacao.PENDENTE }.Contains(s.SituacaoValorID))?.SituacaoValorID;
                        if (!situacao.HasValue && Entidade.Solicitacoes.First().Itens.Any())
                            situacao = ESituacaoSolicitacao.AGUARDANDO_DOCUMENTAÇÃO;

                        situacao = situacao ?? ESituacaoSolicitacao.DOCUMENTO_CONFIRMADO;
                        Entidade.Solicitacoes.First().SituacaoValorID = situacao.Value;
                        if (Entidade.Solicitacoes.First().Situacoes.All(s => s.SituacaoValorID != situacao))
                            Entidade.Solicitacoes.First().Situacoes.Add(new SolicitacaoSituacao { SituacaoValorID = situacao.Value, UsuarioID = UsuarioLogado.UsuarioID, DataCadastro = Now, SolicitacaoID = Entidade.Solicitacoes.First().SolicitacaoID });
                    }

                    if (!ehCancelamentoTitulo)
                        Entidade.Solicitacoes.First().Situacoes.Add(new SolicitacaoSituacao { SituacaoValorID = ESituacaoSolicitacao.PAGO, UsuarioID = UsuarioLogado.UsuarioID, DataCadastro = Now, SolicitacaoID = Entidade.Solicitacoes.First().SolicitacaoID });
                }
            }

            if (!EhValido) return;

            Entidade.UsuarioLogado = UsuarioLogado;
            EhValido = repository.Atualizar(Entidade);

            if (!Entidade.TituloEstaQuitado) return;

            if (EhValido && Entidade.Solicitacoes.Any(x => x.ServicoID == (int)EServicoPF.Interrupção_de_Registro))
            {
                profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                profissionalSistemaBusiness.Entidade = new ProfissionalSistema { PessoaID = Entidade.PessoaID };
                profissionalSistemaBusiness.Inativar(EMotivoSituacaoProfissionalSistema.INTERRUPÇÃO_DE_REGISTRO, Entidade.Solicitacoes.First().SolicitacaoID);
                EhValido = profissionalSistemaBusiness.EhValido;
                AdicionarMensagens(profissionalSistemaBusiness.ObterMensagens());
            }
            else if (EhValido && Entidade.Solicitacoes.Any(x => x.ServicoID == (int)EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica))
            {
                empresaSistemaBusiness.UsuarioLogado = UsuarioLogado;
                empresaSistemaBusiness.CancelarRegistro(Entidade.PessoaID, null);
                EhValido = empresaSistemaBusiness.EhValido;
                AdicionarMensagens(empresaSistemaBusiness.ObterMensagens());
            }
        }

        public void GeraBoletoResidual(int boletoID)
        {
            BoletoSegundaVia = null;
            Boleto = boletoBusiness.Obter(boletoID);

            if (!ValidaUsuarioEmissao()) return;

            if (Boleto.SituacaoValorID != ESituacaoBoleto.PENDENTE)
            {
                AdicionarMensagem("Boleto não está mais pendente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!Boleto.Guias.Any(x => x.Movimentos.Any()))
            {
                AdicionarMensagem("Boleto ainda não foi pago!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Boleto.Guias.Any(x => x.Titulo.Saldo <= 0))
            {
                AdicionarMensagem("Boleto já foi pago integralmente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var valorPago = Boleto.Guias.Where(x => x.Movimentos.Any(j => j.TipoBaixaValorID == null && j.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)).Sum(g => g.Movimentos.Where(j => j.TipoBaixaValorID == null && j.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).Sum(t => t.Valor));

            if (valorPago <= 0)
            {
                AdicionarMensagem("Erro ao obter o valor do pagamento!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            var desc = Boleto.Guias.Sum(u => u.ValorDesconto ?? 0);

            if (Boleto.Guias.Sum(u => u.Valor) - desc - valorPago < 1)
            {
                AdicionarMensagem("O valor residual não pode ser inferior a R$ 1,00 (um) real!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade = Boleto.Guias.First().Titulo;

            Entidade.Saldo = Entidade.Valor - Entidade.Guias.Where(x => x.Movimentos.Any(j => j.TipoBaixaValorID == null
                && j.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)).Sum(g => g.Movimentos.Where(j => j.TipoBaixaValorID == null
                && j.SituacaoValorID == ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO).Sum(t => t.Valor));

            decimal capitalSocial = 0;
            var ehAnuidade = false;
            var dataVencimento = Now.AddDays(15);
            var anoReferencia = Boleto.Guias.First().CriterioCobranca.AnoReferencia;


            // Desconto de 90% por tempo ou idade para Profissional ou regra do 50% da empresa
            if (Funcoes.ValidarCNPJ(Entidade.Pessoa.CpfCnpj))
            {
                var pj = (PessoaJuridica)Entidade.Pessoa;

                capitalSocial = pj.CapitalSocial ?? 0;
            }
            if (new[]
            {
                (int)ETipoCriterioCobranca.Renegociação_Anuidade_PJ,
                (int)ETipoCriterioCobranca.Anuidade_PJ,
                (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro,
                (int)ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Superior,
                (int)ETipoCriterioCobranca.Renegociação_Anuidade_PF________Nível_Técnico,
                (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior,
                (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico
            }.Contains(Entidade.TipoCriterioCobrancaID))
            {
                if (Entidade.DataVencimento?.Year == Today.Year && Today.Month <= 3)
                    dataVencimento = new DateTime(Today.Year, (int)EMes.MARÇO, 31);

                ehAnuidade = true;
            }

            var caixaBusiness = new CaixaBusiness();
            var caixa = caixaBusiness.ObterCaixaBoleto();

            if (!caixaBusiness.EhValido)
            {
                AdicionarQuebrasDeRegra(caixaBusiness.ObterMensagens());
                return;
            }

            var guias = Boleto.Guias.Where(g => g.Valor > g.Movimentos.Sum(tm => tm.Valor) || !g.Movimentos.Any());
            if (!guias.Any())
            {
                AdicionarQuebraDeRegra("Erro ao gerar boleto residual!");
                return;

            }

            var convenio = caixa.ContaBancaria.ObterConvenioPorGrupoParticionamentoID(guias.First()?.NaturezaFinanceira?.GrupoParticionamentoID ?? 0);

            if (convenio == null)
            {
                AdicionarQuebraDeRegra("Convênio não encontrado para o grupo de particionamento!");
                return;
            }

            var mensagem = $"Valor residual referente: {Entidade.TipoCriterioCobranca.Descricao} {string.Join(", ", guias.Select(g => g.CriterioCobranca.AnoReferencia).Distinct())}";

            var novoBoleto = new Boleto(convenio, 0, Entidade.Pessoa, ESituacaoBoleto.PENDENTE, dataVencimento, null, mensagem, false, false);
            novoBoleto.ConfiguraNossoNumero(boletoBusiness.GerarSequenciaNossoNumero());
            novoBoleto.BoletoOrigemResidualID = boletoID;

            foreach (var gui in guias)
            {
                decimal? gDesconto = null;

                if (Entidade.TotalParcelas == 1 && ehAnuidade && gui.ValorDesconto != null)
                {
                    //Cancela o desconto
                    var tituloMovimento = gui.Movimentos.FirstOrDefault(x => x.TipoBaixaValorID == ETipoBaixaTitulo.Desconto);

                    if (tituloMovimento != null)
                    {
                        if (!gui.Movimentos.Any(x => x.TipoBaixaValorID == ETipoBaixaTitulo.Desconto && x.Descricao == "Cancelamento Desconto"))
                        {
                            var tm = new TituloMovimento
                            {
                                GuiaID = gui.GuiaID,
                                TipoBaixaValorID = tituloMovimento.TipoBaixaValorID,
                                CreditoPlanoContasContabilID = tituloMovimento.DebitoPlanoContasContabilID,
                                DebitoPlanoContasContabilID = tituloMovimento.CreditoPlanoContasContabilID,
                                Descricao = "Cancelamento Desconto",
                                SituacaoValorID = tituloMovimento.SituacaoValorID,
                                DataCadastro = Now,
                                DataCredito = Now,
                                Tarifa = tituloMovimento.Tarifa * -1,
                                Valor = tituloMovimento.Valor * -1,
                                TipoMovimentoTituloValorID = tituloMovimento.TipoMovimentoTituloValorID == ETipoMovimentoTitulo.Crédito
                                    ? ETipoMovimentoTitulo.Débito : ETipoMovimentoTitulo.Crédito,
                                TituloMovimentoIDPai = tituloMovimento.TituloMovimentoID,
                                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                                TituloID = tituloMovimento.TituloID
                            };

                            gui.Movimentos.Add(tm);

                            Entidade.Guias.Add(new Guia
                            {
                                Valor = 0,
                                SituacaoValorID = ESituacaoGuia.ATIVO,
                                CreditoPlanoContasContabilID = gui.CreditoPlanoContasContabilID,
                                CriterioCobrancaID = gui.CriterioCobrancaID,
                                Exercicio = gui.Exercicio,
                                DataCadastro = tm.DataCadastro,
                                DataVencimento = gui.DataVencimento,
                                DebitoPlanoContasContabilID = gui.DebitoPlanoContasContabilID,
                                FormaPagamentoValorID = gui.FormaPagamentoValorID,
                                NaturezaFinanceiraID = gui.NaturezaFinanceiraID,
                                NumeroParcela = gui.NumeroParcela,
                                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                                ValorDesconto = tm.Valor
                            });
                        }
                    }

                    if (anoReferencia == Today.Year)
                    {
                        // Desconto de fevereiro
                        if (gui.Movimentos.Any(m => m.DataPagamento != null && m.DataPagamento.Value < new DateTime(Today.Year, (int)EMes.MARÇO, 1))
                            && Today < new DateTime(Today.Year, (int)EMes.MARÇO, 1))
                        {
                            gDesconto = decimal.Round(gui.Valor * 10 / 100, 2);
                            dataVencimento = new DateTime(Today.Year, (int)EMes.MARÇO, 1).AddDays(-1);
                        }

                        //Desconto de janeiro
                        if (gui.Movimentos.Any(m => m.DataPagamento != null && m.DataPagamento.Value <= new DateTime(Today.Year, (int)EMes.JANEIRO, 31))
                            && Today <= new DateTime(Today.Year, (int)EMes.JANEIRO, 31))
                        {
                            gDesconto = decimal.Round(gui.Valor * 15 / 100, 2);
                            dataVencimento = new DateTime(Today.Year, (int)EMes.JANEIRO, 31);
                        }
                    }
                }

                var valorGuia = gui.SaldoPagamentoGuia > 0 ? gui.SaldoPagamentoGuia : gui.Valor;

                var guia = new Guia
                {
                    NaturezaFinanceiraID = gui.NaturezaFinanceiraID,
                    CreditoPlanoContasContabilID = gui.CreditoPlanoContasContabilID,
                    DebitoPlanoContasContabilID = gui.DebitoPlanoContasContabilID,
                    NumeroParcela = gui.NumeroParcela,
                    Exercicio = gui.Exercicio,
                    ValorDesconto = gDesconto,
                    FormaPagamentoValorID = EFormaPagamento.Boleto_Bancário,
                    Valor = decimal.Round(valorGuia, 2),
                    SituacaoValorID = ESituacaoGuia.ATIVO,
                    CriterioCobrancaID = gui.CriterioCobrancaID,
                    DataVencimento = dataVencimento,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    Boleto = novoBoleto
                };

                Entidade.Guias.Add(guia);
            }

            // Parcelamento calcula INPC
            if (ehAnuidade && (Entidade.TotalParcelas > 1 || Today > new DateTime(Today.Year, (int)EMes.MARÇO, 31) || anoReferencia < Today.Year))
            {
                var criterioCobrancaAtual = criterioCobrancaBusiness.ObterCriterioAtual((ETipoCriterioCobranca)Entidade.TipoCriterioCobrancaID);

                var ad = criterioCobrancaAtual.AcrescimosDecrescimos.First(x => x.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Recalculo_INPC);
                var naturezaINPC = ad.NaturezaFinanceira;

                if (naturezaINPC == null)
                {
                    EhValido = false;
                    AdicionarMensagem("Não foi possível obter a natureza de inpc!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return;
                }

                var valorTotal = Entidade.Guias.Where(g => g.GuiaID == 0).Sum(t => t.Valor);
                var ccINPC = criterioCobrancaBusiness.ObterCriterioAtual(Boleto.PagadorPessoa is PessoaFisica ? ETipoCriterioCobranca.INPC_PF : ETipoCriterioCobranca.INPC_PJ);

                var gINPC = new Guia
                {
                    CriterioCobrancaID = ccINPC.CriterioCobrancaID,
                    Valor = inpcBusiness.CalcularINPC(Boleto.Guias.First(x => x.GuiaID > 0).DataVencimento, Now, valorTotal),
                    NumeroParcela = Boleto.Guias.First(x => x.GuiaID > 0).NumeroParcela,
                    FormaPagamentoValorID = EFormaPagamento.Boleto_Bancário,
                    DataVencimento = dataVencimento,
                    SituacaoValorID = ESituacaoGuia.ATIVO,
                    DataCadastro = Now,
                    UsuarioCadastroID = UsuarioLogado.UsuarioID,
                    NaturezaFinanceiraID = naturezaINPC.NaturezaFinanceiraID,
                    CreditoPlanoContasContabilID = naturezaINPC.CreditoPlanoContasContabilID,
                    DebitoPlanoContasContabilID = naturezaINPC.DebitoPlanoContasContabilID,
                    Boleto = novoBoleto,
                    Exercicio = ccINPC.AnoReferencia
                };
                if (gINPC.Valor > 0)
                {
                    Entidade.Guias.Add(gINPC);
                    Entidade.Saldo += gINPC.Valor;
                }
            }

            novoBoleto.Valor = Entidade.Guias.Where(x => x.GuiaID == 0).Sum(g => g.Valor);
            if (Entidade.Guias.Any(x => x.GuiaID == 0 && x.ValorDesconto != null && x.ValorDesconto > 0))
                novoBoleto.Valor -= Entidade.Guias.Where(x => x.GuiaID == 0 && x.ValorDesconto != null && x.ValorDesconto > 0).Sum(g => g.ValorDesconto ?? 0);

            Entidade.UsuarioLogado = UsuarioLogado;
            Entidade.Guias.First(x => x.BoletoID == Boleto.BoletoID).Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_AUTOMÁTICO;

            if (repository.Atualizar(Entidade))
            {
                BoletoSegundaVia = novoBoleto;
                Boleto = null;
                AdicionarMensagem("Boleto residual gerado com sucesso!", ETipoMensagem.SUCESSO);
                EhValido = true;
            }
            else
            {
                AdicionarMensagem("Erro ao gerar o Boleto residual!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void CancelaEGeraSegundaViaBoletoResidual(int boletoID)
        {
            Boleto = boletoBusiness.Obter(boletoID);

            if (Boleto == null)
            {
                AdicionarMensagem("Boleto não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!Boleto.BoletoOrigemResidualID.HasValue)
            {
                AdicionarMensagem("Boleto não é residual!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Boleto.DataVencimento >= Today)
            {
                AdicionarMensagem("Boleto não está vencido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Boleto.SituacaoValorID != ESituacaoBoleto.PENDENTE)
            {
                AdicionarMensagem("Boleto não está mais pendente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Boleto.Guias.Any(x => x.Titulo.Saldo <= 0))
            {
                AdicionarMensagem("Boleto já foi pago integralmente!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Boleto.Guias.Any(x => x.Titulo.SituacaoValorID != ESituacaoTitulo.ATIVO))
            {
                AdicionarMensagem("O Título financeiro está cancelado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }


            foreach (var guia in Boleto.Guias)
            {
                guia.SituacaoValorID = ESituacaoGuia.CANCELADO;
                guia.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                guia.DataAtualizacao = Now;
            }

            Boleto.SituacaoValorID = ESituacaoBoleto.CANCELADO;
            Boleto.BoletoOrigemResidual.SituacaoValorID = ESituacaoBoleto.PENDENTE;

            foreach (var guia in Boleto.BoletoOrigemResidual.Guias)
            {
                if (guia.SituacaoValorID == ESituacaoGuia.SUBSTITUIDO)
                    guia.SituacaoValorID = ESituacaoGuia.ATIVO;
            }

            using (var transacao = new TransactionScope())
            {
                boletoBusiness.Atualizar(Boleto);
                EhValido = boletoBusiness.EhValido;

                if (EhValido)
                    GeraBoletoResidual(Boleto.BoletoOrigemResidualID ?? 0);

                if (EhValido)
                    transacao.Complete();
                else
                {
                    LimparMensagem(ETipoMensagem.SUCESSO);
                    AdicionarMensagem("Não foi possível gerar a 2ª via do Boleto!", ETipoMensagem.ERRO);
                }
            }
        }

        public void EmitirSegundaViaBoleto(int boletoID, IBoletoApplication boletoApp, ITituloFinanceiroArtApplication tituloFinanceiroArtApp, IParcelarAnuidadeApplication parcelarAnuidadeApp)
        {
            BoletoSegundaVia = null;
            const int parcelaUnica = 1;

            Boleto = boletoBusiness.Obter(boletoID);
            if (!ValidarSePodeEmitirSegundaViaBoleto()) return;

            if (!Boleto.Guias.Any(x => x.Titulo.Arts.Any()))
            {
                if (Boleto.GuiasAtivas.Any(guia => guia.Titulo.TituloEhDeAnuidade()))
                {
                    parcelarAnuidadeApp.Gerar2ViaAnuidadeProporcional(Boleto.GuiasAtivas.First().TituloID, UsuarioLogado);
                    BoletoSegundaVia = parcelarAnuidadeApp.Entidade.ObterBoletoPorParcela(parcelaUnica);
                    EhValido = parcelarAnuidadeApp.Entidade.EhValido;
                    AdicionarMensagens(parcelarAnuidadeApp.Entidade.ObterMensagens());
                }
                else
                {
                    boletoApp.GerarSegundaVia(boletoID, UsuarioLogado);
                    BoletoSegundaVia = boletoApp.Entidade;
                    EhValido = BoletoSegundaVia.EhValido;
                    AdicionarMensagens(BoletoSegundaVia.ObterMensagens());
                }

                return;
            }

            tituloFinanceiroArtApp.GerarSegundaViaBoleto(Boleto.Guias.First().Titulo.Arts.First(), UsuarioLogado);
            if (!tituloFinanceiroArtApp.Entidade.EhValido)
            {
                AdicionarQuebrasDeRegra(tituloFinanceiroArtApp.Entidade.ObterMensagens());
                return;
            }

            BoletoSegundaVia = tituloFinanceiroArtApp.Entidade.TituloFinanceiro.ObterBoletoPorParcela(parcelaUnica);
        }

        public void ConfigurarTitulo(ETipoCriterioCobranca tipoCriterioCobrancaID, int? naturezaFinanceiraID, int pessoaID, decimal valorTotal, DateTime dataVencimento, int? servicoID, long? faixaReferenciaPrimaryKeyID)
        {
            ConfigurarTitulo(tipoCriterioCobrancaID, naturezaFinanceiraID, pessoaID, valorTotal, dataVencimento, servicoID, faixaReferenciaPrimaryKeyID, 1, null);
        }

        //faixaReferenciaPrimaryKeyID => somente preenchida para criterio que forem calculados por faixa
        //nos casos de art não estão salvando pq ele tem um metodo específico e cálcula em cima da art
        public void ConfigurarTitulo(ETipoCriterioCobranca tipoCriterioCobrancaID, int? naturezaFinanceiraID, int pessoaID, decimal valorTotal, DateTime dataVencimento, int? servicoID, long? faixaReferenciaPrimaryKeyID, int totalParcelas, string observacao)
        {
            Entidade = new Titulo
            {
                TipoTituloValorID = ETipoTitulo.À_Receber,
                PessoaID = pessoaID,
                TipoCriterioCobrancaID = (int)tipoCriterioCobrancaID,
                Valor = valorTotal,
                Saldo = valorTotal,
                DataVencimento = dataVencimento,
                DataCadastro = Now,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                SituacaoValorID = ESituacaoTitulo.ATIVO,
                FaixaReferenciaPrimaryKeyID = faixaReferenciaPrimaryKeyID,
                ServicoID = servicoID,
                NaturezaFinanceiraID = naturezaFinanceiraID,
                TotalParcelas = totalParcelas,
                GeradoManual = false,
                Observacao = observacao
            };
        }

        public void ConfigurarTituloComGuiasEBoletos(CriterioCobranca criterioCobranca, NaturezaFinanceira naturezaFinanceira, int pessoaID, decimal valorTotal, DateTime dataVencimento, int? servicoID, long? faixaReferenciaPrimaryKeyID, int totalParcelas, string observacao, string mensagem, bool calcularAcrescimo, ETipoRestricao? tipoRestricao = null, string mensagemCriterio = null)
        {
            ConfigurarTitulo((ETipoCriterioCobranca)criterioCobranca.TipoCriterioCobrancaID, naturezaFinanceira.NaturezaFinanceiraID, pessoaID, valorTotal, dataVencimento, servicoID, faixaReferenciaPrimaryKeyID);
            ConfigurarGuiasEBoletos(Entidade, criterioCobranca, naturezaFinanceira, dataVencimento, mensagem, calcularAcrescimo, tipoRestricao, mensagemCriterio);
        }

        public void ConfigurarGuiasEBoletos(Titulo titulo, CriterioCobranca criterioCobranca, NaturezaFinanceira naturezaFinanceira, DateTime dataVencimento, string mensagem, bool calcularAcrescimo, ETipoRestricao? tipoRestricao = null, string mensagemCriterio = null)
        {
            GuiaBusiness.UsuarioLogado = UsuarioLogado;
            var guia = GuiaBusiness.ConfigurarERetornarGuia(Entidade.Valor, criterioCobranca.AnoReferencia, criterioCobranca.CriterioCobrancaID, naturezaFinanceira, dataVencimento, 1);
            EhValido = GuiaBusiness.EhValido;
            AdicionarMensagens(GuiaBusiness.ObterMensagens());

            if (!EhValido)
                return;

            Entidade.Guias.Add(guia);
            foreach (var item in criterioCobranca.AcrescimosDecrescimos.Where(x => x.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto))
                if (item.DataInicio <= DataInicioOperacao && DataInicioOperacao <= item.DataFim) guia.ValorDesconto = decimal.Round(guia.Valor * item.Porcentagem / 100, 2);

            if (calcularAcrescimo) GuiaBusiness.GerarEAdicionarGuiasDeJurosEMultasAoTitulo(Entidade, criterioCobranca, guia.Valor, guia.DataVencimento, guia.NumeroParcela);

            //não gerar boleto se a restrição for informada e estiver ativa
            if (!tipoRestricao.HasValue || restricaoBusiness.ObterAtiva(tipoRestricao.Value, titulo.PessoaID) == null)
            {
                if (string.IsNullOrWhiteSpace(mensagem)) mensagem = criterioCobranca.TipoCriterioCobranca.Descricao;

                boletoBusiness.ConfigurarBoleto(Entidade.Guias, pessoaBusiness.Obter(Entidade.PessoaID), mensagem, mensagemCriterio);
                EhValido = boletoBusiness.EhValido;
                AdicionarMensagens(boletoBusiness.ObterMensagens());
            }
        }

        private void BaixaManualDeGuiasComBoleto(string nossoNumero, decimal valor, DateTime dataCredito, Titulo titulo, NaturezaFinanceira naturezaFinanceira, DateTime now, string justificativa, ETipoBaixaTitulo? tipoBaixaTitulo, int usuarioID)
        {
            foreach (var guia in titulo.GuiasValidasParaBaixaManual.Where(g => g.Boleto?.NossoNumero == nossoNumero && g.SaldoGuia > 0).OrderByDescending(g => g.SaldoGuia))
            {
                if (valor <= 0) continue;

                var vBaixado = guia.SaldoGuia > valor ? valor : guia.SaldoGuia;
                var tituloMovimento = TituloMovimentoBusiness.MontarTituloMovimento(vBaixado, dataCredito, ESituacaoTituloMovimento.BAIXADO_MANUAL, ETipoMovimentoTitulo.Crédito, EFormaPagamento.Boleto_Bancário, now, usuarioID, tipoBaixaTitulo, justificativa, naturezaFinanceira.DebitoPlanoContasContabilID, naturezaFinanceira.CreditoPlanoContasContabilID, guia.GuiaID);
                tituloMovimento.Guia = guia;

                titulo.Movimentos.Add(tituloMovimento);
                valor -= tituloMovimento.Valor;
            }

            if (titulo.Guias.Any(g => g.Boleto?.NossoNumero == nossoNumero) && titulo.Guias.First(g => g.Boleto?.NossoNumero == nossoNumero).Boleto.SituacaoValorID != ESituacaoBoleto.BAIXADO_AUTOMÁTICO)
                titulo.Guias.First(g => g.Boleto?.NossoNumero == nossoNumero).Boleto.SituacaoValorID = ESituacaoBoleto.BAIXADO_MANUAL;
        }
        private void BaixaManualDeGuiasSemBoleto(int numeroParcela, decimal valor, DateTime dataCredito, Titulo titulo, NaturezaFinanceira naturezaFinanceira, DateTime now, string justificativa, ETipoBaixaTitulo? tipoBaixaTitulo, int usuarioID)
        {
            foreach (var guia in titulo.GuiasValidasParaBaixaManual.Where(g => g.NumeroParcela == numeroParcela && g.SaldoGuia > 0).OrderByDescending(g => g.SaldoGuia))
            {
                if (valor > 0)
                {
                    var vBaixado = guia.SaldoGuia > valor ? valor : guia.SaldoGuia;

                    var tituloMovimento = TituloMovimentoBusiness.MontarTituloMovimento(vBaixado, dataCredito, ESituacaoTituloMovimento.BAIXADO_MANUAL,
                        ETipoMovimentoTitulo.Crédito, EFormaPagamento.Boleto_Bancário, now, usuarioID, tipoBaixaTitulo, justificativa,
                        naturezaFinanceira.DebitoPlanoContasContabilID, naturezaFinanceira.CreditoPlanoContasContabilID, guia.GuiaID);
                    tituloMovimento.Guia = guia;

                    titulo.Movimentos.Add(tituloMovimento);
                    valor -= tituloMovimento.Valor;
                }
            }
        }
        private void RealizarProcedimentosAposBaixa()
        {
            // atualiza situações de acordo com o estado de todos os pagamentos envolvidos
            // atualiza situacao de art ou de solicitação
            AtualizarSituacao();
            if (!EhValido) return;

            // títulos de ARTs não tem procedimentos, além da alteração da situação da art, a serem realizados após o pagamento.
            // somente os títulos com solicitações que podem ter ou não ações após o pagamento de todos os boletos.
            if (!Entidade.Solicitacoes.Any() || // ARTs não tem solicitacao
                Entidade.Solicitacoes.Any(x => x.Processo == null)) // solicitacao que nem geraram processo
                return;

            if (Entidade.TotalParcelas == 1 && Entidade.Saldo > 0) return;

            var s = Entidade.Solicitacoes.First();

            // deixei com int caso precise adicionar serviços de pj e pf.
            switch (s.ServicoID)
            {
                case (int)EServicoPF.Registro:
                case (int)EServicoPF.Registro_Definitivo__________Diplomados_no_exterior:
                case (int)EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________:
                    if (new[]
                    {
                        (int)ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Técnico,
                        (int)ETipoCriterioCobranca.Primeira_Anuidade_PF________Nível_Superior
                    }.Contains(Entidade.TipoCriterioCobrancaID))
                    {
                        processoBusiness.ExecutarAtivacaoRegistroPFNaBaixaFinanceiro(s.Processo);
                        EhValido = processoBusiness.EhValido;
                        AdicionarMensagens(processoBusiness.ObterMensagens());
                    }
                    break;
                case (int)EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica:
                    if (new[] { (int)ETipoCriterioCobranca.Anuidade_PJ________Solicitação_Registro }.Contains(Entidade.TipoCriterioCobrancaID))
                    {
                        empresaSistemaBusiness.UsuarioLogado = new Domain.Logic.Entities.Autenticacao.UsuarioLogado { UsuarioID = UsuarioSistemaID };
                        empresaSistemaBusiness.Ativar(Entidade.PessoaID, s.SolicitacaoID);
                        EhValido = empresaSistemaBusiness.EhValido;
                        AdicionarMensagens(empresaSistemaBusiness.ObterMensagens());
                    }
                    break;
            }
        }
        private bool ValidaUsuarioEmissao()
        {
            if (!UsuarioLogado.EhFuncionarioDoCrea)
            {
                if (Boleto.PagadorPessoa is PessoaFisica)
                {
                    if (Boleto.PagadorPessoa.CpfCnpj != UsuarioLogado.CPF)
                    {
                        AdicionarMensagem("Você não tem permissão de emitir segunda via de um boleto de um outro pagador!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EhValido = false;
                    }
                }
                else
                {
                    var pj = (PessoaJuridica)Boleto.PagadorPessoa;

                    //a pessoa logada tem que fazer parte dos responsáveis pela empresa do boleto no e-crea
                    if (!pj.GrupoAcessos.Any(gp => gp.GrupoAcessoPerfils.Any(gap => gap.UsuarioGrupoAcessoPerfils.Any(ugap => ugap.Usuario.PessoaID == UsuarioLogado.PessoaID))))
                    {
                        AdicionarMensagem("Você não está cadastrado no quadro de responsáveis por essa empresa no sistema!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EhValido = false;
                    }
                }
            }

            return EhValido;
        }
        private bool ValidarSePodeEmitirSegundaViaBoleto()
        {
            if (Boleto == null)
            {
                AdicionarMensagem("Informe o Boleto!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            // funcionário do crea pode emitir segunda via de qualquer um
            // usuário externo só emite para os seus boletos e pelas empresas que ele é responsável
            if (!ValidaUsuarioEmissao()) return false;

            ValidaEnderecoCorrespondencia(Boleto.PagadorPessoa);
            if (!EhValido) return EhValido;

            Boleto.VerificaSePodeGerarSegundaVia();
            if (Boleto.EhValido) return EhValido;

            AdicionarMensagens(Boleto.ObterMensagens());
            EhValido = false;
            return EhValido;
        }
        private void EstadoValidoBaixaManual()
        {
            if (BaixaManual.TituloID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Título a ser baixado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else
            {
                Obter(BaixaManual.TituloID);
                ValidarBaixaManualTitulo();

                var valor = BaixaManual.Valor.HasValue && BaixaManual.Valor != 0 ? BaixaManual.Valor.Value : BaixaManual.Parcelas.Sum(g => g.Valor);
                if (Entidade.Saldo - valor < 0)
                {
                    EhValido = false;
                    AdicionarMensagem($"O Valor {valor:C} informado para a baixa ultrapassa o saldo {Entidade.Saldo:C} do título!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
            }

            if (BaixaManual.DataCredito == MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data da Baixa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else
            {
                if (BaixaManual.DataCredito > Today)
                {
                    EhValido = false;
                    AdicionarMensagem("A Data da Baixa não pode ser superior ao dia de hoje!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
                if (Entidade != null && BaixaManual.DataCredito < new DateTime(Entidade.DataCadastro.Year, Entidade.DataCadastro.Month, Entidade.DataCadastro.Day))
                {
                    EhValido = false;
                    AdicionarMensagem("A Data da Baixa não pode ser menor que a data de emissão do título!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
            }

            if (!BaixaManual.TipoBaixaValorID.HasValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Tipo da Baixa!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (BaixaManual.Valor == 0 && !BaixaManual.Parcelas.Any())
            {
                EhValido = false;
                AdicionarMensagem("Informe o Valor!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else if (BaixaManual.Parcelas.All(b => b.Valor == 0) && (!BaixaManual.Valor.HasValue || BaixaManual.Valor == 0))
            {
                EhValido = false;
                AdicionarMensagem("Informe ao menos um boleto para ser baixado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }

            if (!BaixaManual.NaturezaFinanceiraID.HasValue || BaixaManual.NaturezaFinanceiraID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Natureza Financeira!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            }
            else
            {
                var naturezaFinanceira = naturezaFinanceiraBusiness.Obter(BaixaManual.NaturezaFinanceiraID.Value);
                if (naturezaFinanceira == null)
                {
                    EhValido = false;
                    AdicionarMensagem("Natureza Financeira não encontrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                }
            }
        }
    }
}