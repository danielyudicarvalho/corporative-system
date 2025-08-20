namespace Domain.Logic.Entities.Financeiro
{
    using Cadastro.PF.Profissional;
    using Cadastro.PJ.Empresa;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.Atendimento;
    using ConstantTypes.Financeiro;
    using FluentDateTime;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class Titulo
    {
        public ETipoAnuidade ObtemTipoAnuidade()
        {
            return AnuidadesProfissionalAtivas.Any() ? AnuidadesProfissionalAtivas.First().TipoAnuidadeValorID : AnuidadesEmpresaAtivas.FirstOrDefault()?.TipoAnuidadeValorID ?? 0;
        }

        public bool NaoPermiteQueParcelamentoDeAnuidadeUltrapasseOExercicio()
        {
            return AnuidadesProfissionalAtivas.Any()
                ? AnuidadesProfissionalAtivas.Any(x => x.NaoPermiteQueParcelamentoUltrapasseOExercicio())
                : AnuidadesEmpresaAtivas.Any(x => x.NaoPermiteQueParcelamentoUltrapasseOExercicio());
        }

        public bool PermiteGerarBoletoDeAnuidadePorGuias()
        {
            return AnuidadesProfissionalAtivas.Any(a => a.PermiteGerarBoletoPorGuias()) ||
                   AnuidadesEmpresaAtivas.Any(x => x.PermiteGerarBoletoPorGuias());
        }

        public bool PermiteAtualizacaoDeTituloDeAnuidade()
        {
            CopiarMensagensEstadoDoObjeto();

            ValidarAtualizacaoDeTituloDeAnuidade();

            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();
            return false;
        }

        public bool PodeGerar2ViaAnuidadeProporcional()
        {
            CopiarMensagensEstadoDoObjeto();

            VerificaSePodeGerar2ViaAnuidadeProporcional();

            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();
            return false;
        }

        public bool TituloEhDeAnuidadeDiferenteDeIntegral()
        {
            return AnuidadesProfissionalAtivas.Any(a => ETipoAnuidade.Integral != a.TipoAnuidadeValorID && (a.Ano == Today.Year || a.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção)) || AnuidadesEmpresaAtivas.Any(a => ETipoAnuidade.Integral != a.TipoAnuidadeValorID && (a.Ano == Today.Year || a.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção));
        }

        public decimal ObterSaldoDevedorPorExercicioParaCobrancaDeAnuidade(int exercicio)
        {
            var valor = GuiasAtivas.Where(x => x.Exercicio == exercicio && (x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) || x.NaoEhSegundaVia())).Sum(x => x.Valor);
            valor -= MovimentosComBaixaAutomatica.Where(x => x.Guia.Exercicio == exercicio).Sum(x => x.Valor);
            return valor;
        }

        public decimal ObterSaldoDevedorPorExercicioPorParcelaParaCobrancaDeAnuidade(int exercicio, int numeroParcela)
        {
            var valor = GuiasAtivas.Where(x => x.Exercicio == exercicio && x.NumeroParcela == numeroParcela && (x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) || x.NaoEhSegundaVia())).Sum(x => x.Valor);
            valor -= MovimentosComBaixaAutomatica.Where(x => x.Guia.Exercicio == exercicio && x.Guia.NumeroParcela == numeroParcela).Sum(x => x.Valor);
            return valor;
        }

        public decimal ObterSomaGuiasPorExercicioParaCobrancaDeAnuidade(int exercicio)
        {
            return GuiasAtivas.Where(x => x.Exercicio == exercicio && (x.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO) || x.NaoEhSegundaVia())).Sum(x => x.Valor);
        }

        internal decimal ObterValorPagoAnuidadePorExercicio(int exercicio)
        {
            if (!EhRenegociacao || TitulosOrigem.Count == 1) return ValorPagoComArquivoDeRetornoComDesconto;

            return MovimentosComBaixaAutomatica.Where(x => x.Guia.Exercicio == exercicio).Sum(x => x.Valor);
        }

        public bool TituloEhDeAnuidade()
        {
            return new[]
            {
                ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Superior,
                ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Superior,
                ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Superior,
                ETipoCriterioCobrancaAnuidade.Renegociação_Primeira_Anuidade_PF________Nível_Superior,
                ETipoCriterioCobrancaAnuidade.Anuidade_PF________Nível_Técnico,
                ETipoCriterioCobrancaAnuidade.Primeira_Anuidade_PF________Nível_Técnico,
                ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PF________Nível_Técnico,
                ETipoCriterioCobrancaAnuidade.Renegociação_Primeira_Anuidade_PF________Nível_Técnico,
                ETipoCriterioCobrancaAnuidade.Anuidade_PJ,
                ETipoCriterioCobrancaAnuidade.Renegociação_Anuidade_PJ,
                ETipoCriterioCobrancaAnuidade.Anuidade_PJ________Solicitação_Registro
            }.Contains((ETipoCriterioCobrancaAnuidade)TipoCriterioCobrancaID) || AnuidadesEmpresaAtivas.Any() || AnuidadesProfissionalAtivas.Any();
        }

        internal bool EhDeAnuidadeDoExercicio(int exercicio)
        {
            return AnuidadesProfissionalAtivas.Any(x => x.Ano == exercicio) || AnuidadesEmpresaAtivas.Any(x => x.Ano == exercicio);
        }

        public bool PodeEmitirSegundaViaParcelamentoDeAnuidade()
        {
            CopiarMensagensEstadoDoObjeto();
            VerificaSePodeGerar2ViaBoletoAnuidadeParcelada();

            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();
            return false;
        }


        public bool PodeGerarBoletoResidualDeAnuidadeParcelada()
        {
            CopiarMensagensEstadoDoObjeto();
            VerificaSePodeGerarBoletoResidualDeAnuidadeParcelada();

            if (EhValido) return true;

            ReverterMensagensEstadoDoObjeto();
            return false;
        }


        internal void VerificaSePodeGerarBoletoDeAnuidadePorParcela(int numeroDaParcela)
        {
            VerificaSeTituloEhDeAnuidade();

            if (!EhValido) return;

            var guias = ObterGuiasAtivasPorParcela(numeroDaParcela);

            if (guias == null || !guias.Any())
            {
                AdicionarQuebraDeRegra($"Não foi encontrado guias ativas para a parcela nº {numeroDaParcela}!");
                return;
            }

            if (guias.Any(g => g.BoletoID.HasValue))
            {
                AdicionarQuebraDeRegra($"O boleto da parcela nº {numeroDaParcela} já foi gerado!");
                return;
            }

            if (guias.Any(g => g.EstaVencida()))
            {
                AdicionarQuebraDeRegra($"Não é permitido gerar o boleto da parcela nº {numeroDaParcela} pois as guias já estão vencidas!");
                return;
            }

            if (!PermiteGerarBoletoDeAnuidadePorGuias())
                AdicionarQuebraDeRegra("Não é permitido gerar o boleto para esta anuidade!");

            if (AnuidadesProfissionalAtivas.Any(a => a.ParcelasValidas.Any(p => p.NumeroParcela == numeroDaParcela && !p.PermiteGerarBoletoPorGuias())) || AnuidadesEmpresaAtivas.Any(a => a.ParcelasAtivas.Any(p => p.NumeroParcela == numeroDaParcela && !p.PermiteGerarBoletoPorGuias())))
                AdicionarQuebraDeRegra($"Não é permitido gerar o boleto para parcela nº {numeroDaParcela}!");

        }

        internal void ValidarTituloParaParcelamentoDeAnuidade(DateTime data)
        {
            if (SituacaoValorID != ESituacaoTitulo.ATIVO)
                AdicionarQuebraDeRegra($"A anuidade não pode ser parcelada pois está com a situação de {SituacaoValorID.Descricao()}!");

            if (Saldo <= 0)
                AdicionarQuebraDeRegra("A anuidade não possui saldo!");

            if (Movimentos.Any() && Movimentos.Sum(m => m.Valor) > 0)
                AdicionarQuebraDeRegra("A anuidade não pode ser parcelada, pois existem movimentos no título!");

            VerificaSeTituloPossuiVinculoComSolicitacaoEPermiteParcelamento();

            var criterioPrincipal = ObterGuiasAtivasPorParcela(GuiasAtivas.Min(x => x.NumeroParcela)).FirstOrDefault(g => g.EhGuiaPrincipal)?.CriterioCobranca;
            if (criterioPrincipal == null)
            {
                AdicionarQuebraDeRegra("Anuidade não possui critério cobrança!");
                return;
            }

            if (ObtemTipoAnuidade() == 0)
            {
                AdicionarQuebraDeRegra("Não foi possível identificar o tipo da anuidade!");
                return;
            }

            if (ObtemTipoAnuidade() == ETipoAnuidade.Integral && criterioPrincipal.ExisteMultaNoPeriodo(data))
            {
                var acrescimo = criterioPrincipal.ObterPrimeiroAcrescimoDecrescimo(EAcrescimoDecrescimo.Multa);
                AdicionarQuebraDeRegra($"Só é permitido o parcelamento de anuidades até {acrescimo.DataInicio.AddDays(-1).ToShortDateString()}!");
            }

            if (TitulosOrigem.Any() && TitulosOrigem.Any(to => to.DataVencimento?.Year != data.Year) || criterioPrincipal.AnoReferencia != data.Year)
                AdicionarQuebraDeRegra("Não é permitido realizar o parcelamento de anuidades de exercícios anteriores!");

            //if (EhParcelamento)
            //    AdicionarQuebraDeRegra("Não é permitido fazer parcelamento de título já parcelado!");

            if (UsuarioLogado == null)
                AdicionarQuebraDeRegra("Obrigatório informar o responsável pelo parcelamento!");

            else if (!UsuarioLogado.EhFuncionarioDoCrea && PessoaID != UsuarioLogado.PessoaID && UsuarioLogado.PessoaJuridicaID != PessoaID)
                AdicionarQuebraDeRegra(UsuarioLogado.EhProfissionalSistema ? "A anuidade não pertence ao profissional!" : "A anuidade não pertence a empresa!");
        }

        private void VerificaSeTituloPossuiVinculoComSolicitacaoEPermiteParcelamento()
        {
            if (!ServicoID.HasValue && !Solicitacoes.Any()) return;

            ServicoID = ServicoID ?? Solicitacoes.First().ServicoID;

            var servicosPermitidos = new[]
            {
                (int) EServicoPF.Registro,
                (int) EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                (int) EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________,
                (int) EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório,
                (int) EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
                (int) EServicoPessoaJuridica.Registro_de_Pessoa_Jurídica,
                (int) EServicoPessoaJuridica.Reabilitação_de_Registro_de_Pessoa_Jurídica,
                (int) EServicoPessoaJuridica.Renovação_de_Registro_Empresa_Especial
            };

            if (!servicosPermitidos.Contains(ServicoID.Value))
                AdicionarQuebraDeRegra("Só é permitido o parcelamento de anuidades dos serviços de Registro, Reabilitação e Conversão/Prorrogação da Validade de Registro Provisório!");

            //else if (Solicitacoes.Any(s => s.Processo != null && s.Processo.VotacoesProcessoValidas.Any(vp => !vp.AprovacaoFoiFeitaEmJaneiro())))
            //    AdicionarQuebraDeRegra("Só é permitido o parcelamento de anuidades de solicitação que foram geradas no mês de Janeiro!");
        }

        internal void ValidarParcelamento()
        {
            var criterioCobranca = ObterGuiasAtivasPorParcela(parcelaUnica).FirstOrDefault(g => g.EhGuiaPrincipal)?.CriterioCobranca;

            if (TotalParcelas < parcelaUnica)
            {
                AdicionarQuebraDeRegra("É obrigatório informar a quantidade de parcelas!");
                return;
            }

            if (!EhRenegociacao && TotalParcelas == parcelaUnica)
                AdicionarQuebraDeRegra($"Não é permitido parcelar em {TotalParcelas}x!");

            if (ObtemTipoAnuidade() == ETipoAnuidade.Proporcional_de_Interrupção)
                AdicionarQuebraDeRegra($"Não é permitido parcelar anuidade do tipo {ObtemTipoAnuidade().Descricao()}!");

            if (criterioCobranca == null) return;

            if (TotalParcelas > criterioCobranca.QuantidadeMaximaParcelamento)
                AdicionarQuebraDeRegra($"Só é permitido parcelamento em até {criterioCobranca.QuantidadeMaximaParcelamento}x!");

            if (TotalParcelas > parcelaUnica && GuiasAtivas.Select(x => x.NumeroParcela).Distinct().Any(parcela => ObterGuiasAtivasPorParcela(parcela).Sum(x => x.ValorMenosDesconto()) < criterioCobranca.ValorMinimoParcela))
                AdicionarQuebraDeRegra($"O valor da parcela não pode ser inferior a {criterioCobranca.ValorMinimoParcela}!");

            var ultimoDiaDoAno = (GuiasAtivas.OrderBy(x => x.NumeroParcela).FirstOrDefault()?.DataVencimento ?? Today).LastDayOfYear();

            if (NaoPermiteQueParcelamentoDeAnuidadeUltrapasseOExercicio() && GuiasAtivas.Any(g => g.DataVencimento > ultimoDiaDoAno))
                AdicionarQuebraDeRegra($"A data de vencimento das parcelas não pode ultrapassar {ultimoDiaDoAno.ToShortDateString()}!");

            //if(TotalParcelas > parcelaUnica && ObterExerciciosAnuidade().Count > 2)
            //    AdicionarQuebraDeRegra("Não é permitido parcelar anuidades de mais de dois exercícios!");

        }

        public void ValidarAtualizacaoDeTituloDeAnuidade()
        {
            VerificaSeTituloEhDeAnuidade();
            if (!EhValido) return;

            if (EhParcelamento)
            {
                AdicionarQuebraDeRegra("Não é permitido atualizar anuidade parcelada!");
                return;
            }

            if (!Guias.Any() || !GuiasAtivas.Any())
            {
                AdicionarQuebraDeRegra("Anuidade está sem guias ativas!");
                return;
            }

            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios();
            if (!EhValido) return;

            if (GuiasAtivas.Any(x => !x.BoletoID.HasValue || x.Boleto.BloqueiaImpressaoManutencao))
            {
                AdicionarQuebraDeRegra("Anuidade não tem boleto para ser atualizada!");
                return;
            }

            if (GuiasAtivas.Any(x => !x.BoletoID.HasValue))
            {
                AdicionarQuebraDeRegra("Anuidade não tem boleto para ser atualizada!");
                return;
            }

            if (GuiasAtivas.Any(x => x.BoletoID.HasValue && !x.Boleto.EstaVencido()))
            {
                AdicionarQuebraDeRegra("O boleto da Anuidade não está vencido!");
                return;
            }

            if (Guias.First().Titulo.Solicitacoes.Any(s => new[]
            {
                (int)EServicoPF.Interrupção_de_Registro,
                (int)EServicoPessoaJuridica.Cancelamento_de_Registro_de_Pessoa_Jurídica
            }.Contains(s.ServicoID)))
            {
                AdicionarQuebraDeRegra("Anuidade de Interrupção/Cancelamento de Registro não pode ser atualizada pelo recálculo!");
                return;
            }

            // tem que ter ao menos uma anuidade do ano vigente
            if (!GuiasAtivas.Any(g => g.CriterioCobranca.AnoReferencia == Today.Year && new[]
            {
                (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Superior,
                (int)ETipoCriterioCobranca.Anuidade_PF________Nível_Técnico,
                (int)ETipoCriterioCobranca.Anuidade_PJ
            }.Contains(g.CriterioCobranca.TipoCriterioCobrancaID)))
            {
                AdicionarQuebraDeRegra("Não é permitido atualizar anuidade fora do exercício!");
                return;
            }

            ValidaCancelamento();
        }

        internal void VerificaSeTituloEhDeAnuidadeEEstaParcelada()
        {
            VerificaSeTituloEhDeAnuidade();

            if (!EhParcelamento)
                AdicionarQuebraDeRegra("A anuidade não está parcelada!");
        }

        internal void VerificaSeTituloEhDeAnuidade()
        {
            if (!TituloEhDeAnuidade())
                AdicionarQuebraDeRegra("Titulo não é de anuidade!");
        }

        internal string ObterExerciciosAnuidadeString()
        {
            return string.Join(",", ObterExerciciosAnuidade());
        }

        public List<int> ObterExerciciosAnuidade()
        {
            return EhRenegociacao ? TitulosOrigem.Select(a => a.DataVencimento?.Year ?? 0).OrderBy(x => x).ToList()
                : GuiasAtivas.Any(x => x.CriterioCobranca.AnoReferencia == x.Exercicio) ? new List<int> { GuiasAtivas.Last().CriterioCobranca.AnoReferencia }
               : GuiasAtivas.Select(x => x.Exercicio).Distinct().ToList();
        }

        public decimal ValorTotalDosBoletosDasGuiasAtivas()
        {
            return GuiasAtivas.Select(g => g.Boleto).Distinct().Sum(g => g.Valor);
        }

        internal void GerarParcelasPorGuia(Guia guiaAnterior, int usuarioID, int quantidadeDeParcelas, DateTime dataVencimentoPrimeiraParcela)
        {
            guiaAnterior.CriarParcelas(quantidadeDeParcelas, dataVencimentoPrimeiraParcela, usuarioID).ForEach(g =>
            {
                g.GuiaSubstituida = guiaAnterior;
                AdicionarGuia(g);
            });
        }

        internal void VerificaSeNaoEstaParceladoPelaQuantidadeDeParcelas(int quantidadeParcelas)
        {
            if(quantidadeParcelas <= 0)
                AdicionarQuebraDeRegra("Informe a quantidade de parcelas!");

            if (TotalParcelas == quantidadeParcelas) 
                AdicionarQuebraDeRegra($"A anuidade já está parcelada em {TotalParcelas} vezes!");
        }

        internal void VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios()
        {
            if (!TituloEhDeAnuidade()) return;


            if (Pessoa is ProfissionalSistema profissionalSistema)
            {
                profissionalSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios(ObterExerciciosAnuidade());

                if (!profissionalSistema.EhValido)
                    AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return;
            }

            if (!(Pessoa is EmpresaSistema empresaSistema)) return;

            empresaSistema.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios(ObterExerciciosAnuidade());
            if (!empresaSistema.EhValido)
                AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());

        }

        public void VerificaSeEhDeAnuidadeProporcionalDeReabilitacaoComAnuidadeAnteriorEmAberto()
        {
            if (!TituloEhDeAnuidade()) return;

            var exercicioAnterior = GuiasAtivas.First().Exercicio - 1;
            if (AnuidadesProfissionalAtivas.Any())
            {
                if (AnuidadesProfissionalAtivas.All(a => a.TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção)) return;

                var profissionalSistema = (ProfissionalSistema)Pessoa;
                profissionalSistema.VerificaSePossuiAnuidadeAnteriorAoExercicioSemIniciarPagamentoOuEmAtrasoQueNaoEstaNaDivida(exercicioAnterior);
                if (profissionalSistema.EhValido) return;

                AdicionarQuebrasDeRegra(profissionalSistema.ObterMensagens());
                return;
            }

            if (AnuidadesEmpresaAtivas.All(a => a.TipoAnuidadeValorID != ETipoAnuidade.Proporcional_de_Interrupção)) return;

            var empresaSistema = (EmpresaSistema)Pessoa;
            empresaSistema.VerificaSePossuiAnuidadeAnteriorAoExercicioSemIniciarPagamentoOuEmAtrasoQueNaoEstaNaDivida(exercicioAnterior);
            if (empresaSistema.EhValido) return;

            AdicionarQuebrasDeRegra(empresaSistema.ObterMensagens());
        }

        public void VerificaSePodeGerar2ViaBoletoAnuidadeParcelada()
        {
            VerificaSeTituloEhDeAnuidadeEEstaParcelada();

            //TFS 6055: Permitir ter mais de um parcelamento concomitante
            //Os exercícios de Anuidade que estão em Divida Ativa não impedem a impressão dos boletos dos restantes dos exercícios
            /*VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios(); */

            if (AnuidadesProfissionalAtivas.Any(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção)))
                AdicionarQuebraDeRegra("Anuidade de interrupção não deve ser parcelada!");

            if (GuiasAtivas.Any(g => g.EstaVencida() && g.NumeroParcela == MenorParcelaSemPagamento() && (g.Boleto == null || g.Boleto.EstaVencido()))) return;
            AdicionarQuebraDeRegra("Anuidade não possui parcela vencida sem pagamento!");
        }

        internal void VerificaSePodeGerarBoletoResidualDeAnuidadeParcelada() 
        {
            VerificaSeTituloEhDeAnuidadeEEstaParcelada();
            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios();

            VerificaSeTituloEstaComASituacao(ESituacaoTitulo.ATIVO);

            if (!EhValido) return;

            TipoCriterioCobranca.VerificaSePodeGerarSegundaViaBoleto();

            if (!TipoCriterioCobranca.EhValido)
            {
                AdicionarQuebrasDeRegra(TipoCriterioCobranca.ObterMensagens());
                return;
            }

            if (AnuidadesProfissionalAtivas.Any(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção)))
                AdicionarQuebraDeRegra("Anuidade de interrupção não deve ser parcelada!");

            if (!GuiasAtivas.Any(g => g.SaldoGuia > 0))
                AdicionarQuebraDeRegra("Anuidade não possui parcela sem pagamento!");

            if (GuiasAtivas.Where(g => g.SaldoGuia > 0).Select(n => n.NumeroParcela).Distinct().Count() == 1)
                AdicionarQuebraDeRegra("Anuidade só possui uma parcela em aberto!");

            if (GuiasAtivas.Any(x => x.BoletoID.HasValue && x.Boleto.EstaValidoParaPagamento() && x.Boleto.EhResidualDeParcelamento()))
                AdicionarQuebraDeRegra("Anuidade já possui boleto residual válido gerado!");

        }

        internal void VincularBoletoNasParcelaDeAnuidade(int numeroParcela, int usuarioID)
        {
            if (!TituloEhDeAnuidade()) return;

            foreach (var anuidade in AnuidadesProfissionalAtivas)
            {
                anuidade.ConfigurarBoletoDasGuiasVinculadasNaParcela(numeroParcela, usuarioID);
                if (anuidade.EhValido) continue;

                AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                return;
            }

            foreach (var anuidade in AnuidadesEmpresaAtivas)
            {
                anuidade.ConfigurarBoletoDasGuiasVinculadasNaParcela(numeroParcela, usuarioID);
                if (anuidade.EhValido) continue;

                AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                return;
            }

        }

        internal void VincularBoletoSegundaViaNasParcelaDeAnuidade(Boleto.Boleto boleto, int numeroParcela, int usuarioID)
        {
            if (!TituloEhDeAnuidade()) return;

            foreach (var anuidade in AnuidadesProfissionalAtivas)
            {
                anuidade.AtribuirBoletoSegundaViaVinculandoNaParcela(boleto, numeroParcela, usuarioID);
                if (anuidade.EhValido) continue;

                AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                return;
            }

            foreach (var anuidade in AnuidadesEmpresaAtivas)
            {
                anuidade.AtribuirBoletoSegundaViaVinculandoNaParcela(boleto, numeroParcela, usuarioID);
                if (anuidade.EhValido) continue;

                AdicionarQuebrasDeRegra(anuidade.ObterMensagens());
                return;
            }
        }

        internal void VerificaSePodeGerarSegundaViaParcelaAnuidade(int numeroParcela)
        {
            VerificaSeTituloEstaComASituacao(ESituacaoTitulo.ATIVO);

            if (!EhValido) return;

            TipoCriterioCobranca.VerificaSePodeGerarSegundaViaBoleto();

            if (!TipoCriterioCobranca.EhValido)
            {
                AdicionarQuebrasDeRegra(TipoCriterioCobranca.ObterMensagens());
                return;
            }

            var guias = ObterGuiasAtivasPorParcela(numeroParcela).ToList();

            if (!guias.Any())
            {
                AdicionarQuebraDeRegra($"Não existe guia ativa para parcela nº {numeroParcela}!");
                return;
            }

            if (guias.Any(g => g.PossuiBaixaComSituacao(ESituacaoTituloMovimento.BAIXADO_AUTOMÁTICO)))
            {
                AdicionarQuebraDeRegra($"A parcela nº {numeroParcela} possui pagamento, só é permitido gerar segunda via de parcelas que não tenham pagamento parcial ou total realizados!");
                return;
            }

            if (guias.All(g => !g.EstaVencida()))
                AdicionarQuebraDeRegra("Não é possível emitir a segunda via de parcela que não está vencida!");

            if (guias.All(g => g.Boleto != null && !g.Boleto.EstaVencido()))
                AdicionarQuebraDeRegra("Não é possível emitir a segunda via pois existe um boleto que não está vencido!");

            if (numeroParcela == parcelaUnica) return;

            var parcelaAnterior = numeroParcela - 1;

            if (GuiasAtivas.Any(x => x.NumeroParcela == parcelaAnterior && x.SaldoGuia > 0))
                AdicionarQuebraDeRegra($"Não é possível emitir a segunda via da parcela nº {numeroParcela} pois a parcela nº {parcelaAnterior} ainda não foi paga!");
        }

        internal void VerificaSePodeGerar2ViaAnuidadeProporcional()
        {
            VerificaSeTituloEhDeAnuidade();
            if (!EhValido) return;

            if (AnuidadesProfissionalAtivas.Any(a => a.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção)) || AnuidadesEmpresaAtivas.Any(a => a.TipoAnuidadeValorID == ETipoAnuidade.Proporcional_de_Interrupção))
            {
                AdicionarQuebraDeRegra("Não é permitido gerar 2ª via de anuidade do Proporcional de Interrupção!");
                return;
            }


            if (AnuidadesProfissionalAtivas.Any(a => a.EhDoTipoIntegral()) || AnuidadesEmpresaAtivas.Any(a => a.EhDoTipoIntegral()))
            {
                AdicionarQuebraDeRegra("Não é permitido gerar 2ª via de anuidade do tipo integral!");
                return;
            }

            if (AnuidadesProfissionalAtivas.Any(a => a.Ano != Today.Year) || AnuidadesEmpresaAtivas.Any(a => a.Ano != Today.Year))
            {
                AdicionarQuebraDeRegra("Não é permitido gerar 2ª via de anuidade proporcional fora do exercício vigente!");
                return;
            }

            if (EhParcelamento)
            {
                AdicionarQuebraDeRegra("Não é permitido gerar 2ª via de anuidade proporcional parcelada!");
                return;
            }

            if (EhRenegociacao)
            {
                AdicionarQuebraDeRegra("Não é permitido gerar 2ª via de anuidade proporcional renegociada!");
                return;
            }

            VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaOuDividaAtivaValidaParaExercicios();

            if (!EhValido) return;

            var boleto = ObterBoletoBoletoDaPrimeiraParcela();
            if (boleto != null && !boleto.EstaVencido())
            {
                AdicionarQuebraDeRegra("Não é possível gerar 2ª via de um boleto que não está vencido!");
                return;
            }

            if (boleto == null && GuiasAtivas.Any(guia => !guia.EstaVencida()))
            {
                AdicionarQuebraDeRegra($"Não é permitido gerar 2ª da parcela nº {parcelaUnica} pois as guias não estão vencidas!");
                return;
            }
        }
        internal void VerificaSePodeGerarSegundaViaDeAnuidadeDeInterrupcaoEmpresa()
        {
            if (!AnuidadesEmpresaAtivas.Any(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção)))
            {
                AdicionarQuebraDeRegra("Anuidade não é proporcional de interrupção!");
                return;
            }

            if (GuiasAtivas.Any(x => !x.EstaVencida()))
            {
                AdicionarQuebraDeRegra("Anuidade não está vencida!");
                return;
            }

            if (!(Pessoa is EmpresaSistema empresa))
            {
                AdicionarQuebraDeRegra("Anuidade não é de empresa do sistema!");
                return;
            }

            var exercicio = AnuidadesEmpresaAtivas
                .Last(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção)).Ano;

            empresa.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(exercicio);
            empresa.VerificaSePossuiDividaAtivaValidaParaExercicio(exercicio);
            empresa.VerificaSePossuiEnderecoDeCorrespondencia();
            empresa.VerificaSePossuiRestricaoDeAnuidadeAtiva();
            empresa.VerificaSeAnuidadeDoTipoIntegralDoExercicioNaoEstaPaga(exercicio);
            empresa.VerificaSePossuiAnuidadeAnteriorAoExercicioSemIniciarPagamentoOuEmAtrasoQueNaoEstaNaDivida(exercicio);
            empresa.VerificaSePossuiRenegociacaoEmAberto();
            empresa.VerificaSePossuiParcelamentoIniciadoEComParcelasEmAbertoQueNaoEstaNaDivida();

            if (empresa.EhValido) return;
            AdicionarQuebrasDeRegra(empresa.ObterMensagens());
        }

        internal void VerificaSePodeGerarSegundaViaDeAnuidadeDeInterrupcaoProfissional()
        {
            if (!AnuidadesProfissionalAtivas.Any(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção)))
            {
                AdicionarQuebraDeRegra("Anuidade não é proporcional de interrupção!");
                return;
            }

            if (GuiasAtivas.Any(x => !x.EstaVencida()))
            {
                AdicionarQuebraDeRegra("Anuidade não está vencida!");
                return;
            }

            if (!(Pessoa is ProfissionalSistema profissional))
            {
                AdicionarQuebraDeRegra("Anuidade não é de profissional do sistema!");
                return;
            }

            var exercicio = AnuidadesProfissionalAtivas
                .Last(x => x.EhDoTipo(ETipoAnuidade.Proporcional_de_Interrupção)).Ano;

            profissional.VerificaSePossuiCobrancaDeAnuidadeComSituacaoEncaminharParaDividaAtivaParaExercicio(exercicio);
            profissional.VerificaSePossuiDividaAtivaValidaParaExercicio(exercicio);
            profissional.VerificaSePossuiEnderecoDeCorrespondencia();
            profissional.VerificaSePossuiRestricaoDeAnuidadeAtiva();
            profissional.VerificaSeAnuidadeDoTipoIntegralDoExercicioNaoEstaPaga(exercicio);
            profissional.VerificaSePossuiAnuidadeAnteriorAoExercicioSemIniciarPagamentoOuEmAtrasoQueNaoEstaNaDivida(exercicio);
            profissional.VerificaSePossuiRenegociacaoEmAberto();
            profissional.VerificaSePossuiParcelamentoIniciadoEComParcelasEmAberto();


            if (profissional.EhValido) return;
            AdicionarQuebrasDeRegra(profissional.ObterMensagens());
        }

        internal void VerificaSePodeCancelarParcelamento()
        {
            if (!EhParcelamento)
            {
                AdicionarQuebraDeRegra("Título financeiro não é de parcelamento!");
                return;
            }

            if (!GuiasAtivas.Any(g => g.GuiaSubstituidaID.HasValue))
                AdicionarQuebraDeRegra("O Título financeiro não possui guias substituidas para serem ativadas!");
        }

        internal void CancelarParcelamento(int usuarioID)
        {

            VerificaSePodeCancelarParcelamento();

            if(!EhValido) return;

            foreach (var guia in GuiasAtivas)
            {
                guia.GuiaSubstituida.Ativar(usuarioID);

                if (!guia.GuiaSubstituida.EhValido)
                {
                    AdicionarQuebrasDeRegra(guia.GuiaSubstituida.ObterMensagens());
                    return;
                }

                guia.Cancelar(usuarioID);

                if (guia.EhValido) continue;

                AdicionarQuebrasDeRegra(guia.ObterMensagens());
                return;
            }

            if (!EhValido) return;

            AtribuirTotalDeParcelasDeAcordoComGuiasAtivas();
        }
    }
}