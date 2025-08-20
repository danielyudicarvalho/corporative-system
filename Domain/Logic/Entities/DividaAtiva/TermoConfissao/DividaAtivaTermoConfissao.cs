namespace Domain.Logic.Entities.DividaAtiva.TermoConfissao
{
    using Architecture;
    using Autenticacao;
    using Cadastro;
    using Commons.Util;
    using ConstantTypes;
    using ConstantTypes.DividaAtiva;
    using Cadastro.Calendario;
    using Entities.Poco.DividaAtiva;
    using Executiva;
    using Financeiro;
    using Financeiro.Boleto;
    using GestaoPessoal.Colaborador;
    using MemoriaCalculo;
    using Processo.Administrativo;
    using Processo.Administrativo.Documento;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;
    public partial class DividaAtivaTermoConfissao : BaseEntity
    {
        private const int QtdDividasPermitidas = 1;
        private const decimal PercentualMultaRecuperacaoCreditoRescindida = 5;
        public DividaAtivaTermoConfissao() { }

        internal DividaAtivaTermoConfissao(ProcessoAdministrativo processoAdministrativo, Titulo titulo, Pessoa interessado, int usuarioID)
        {
            NovoTermo(processoAdministrativo, titulo, interessado, usuarioID);
        }

        internal DividaAtivaTermoConfissao(ProcessoAdministrativo processoAdministrativo, Titulo titulo, Pessoa interessado, Calendario calendario, decimal percentualDesconto, int usuarioID)
        {
            NovoTermo(processoAdministrativo, titulo, interessado, usuarioID);
            CalendarioID = calendario?.CalendarioID;
            CalendarioRecuperacaoCredito = calendario;
            PercentualMultaDescumprimento = PercentualMultaRecuperacaoCreditoRescindida;
            PercentualDesconto = percentualDesconto;
        }

        public int DividaAtivaTermoConfissaoID { get; set; }
        public string CpfCnpjInteressado { get; set; }
        public string NomeInteressado { get; set; }
        public int PessoaInteressadoID { get; set; }
        public int QuantidadeParcela { get; set; }
        public int TotalParcelasPagas { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorDevido { get; set; }
        public decimal? PercentualDesconto { get; set; }
        public decimal? PercentualMultaDescumprimento { get; set; }

        public int DividaAtivaMemoriaCalculoID { get; set; }
        public int ProcessoAdministrativoID { get; set; }
        public string Numero { get; set; }
        public DateTime DataEmissao { get; set; }
        public DateTime? DataAssinatura { get; set; }
        public int? ColaboradorID { get; set; }
        public int? UsuarioPrimeiraTestemunhaID { get; set; }
        public int? UsuarioSegundaTestemunhaID { get; set; }
        public int? UsuarioDevedorID { get; set; }
        public int? UsuarioRepresentanteLegalID { get; set; }
        public string IdentificacaoRepresentanteLegal { get; set; }
        public int? ProcessoAdmDocumentoID { get; set; }
        public ESituacaoDividaAtivaTermoConfissao SituacaoValorID { get; set; }
        public int? CalendarioID { get; set; }
        public int UsuarioCadastroID { get; set; }
        public DateTime DataCadastro { get; set; }
        public int? UsuarioAtualizacaoID { get; set; }
        public DateTime? DataAtualizacao { get; set; }

        public virtual Pessoa PessoaInteressado { get; set; }
        public virtual DividaAtivaMemoriaCalculo MemoriaCalculo { get; set; }
        public virtual Colaborador Colaborador { get; set; }
        public virtual Usuario PrimeiraTestemunha { get; set; }
        public virtual Usuario SegundaTestemunha { get; set; }
        public virtual Usuario UsuarioDevedor { get; set; }
        public virtual Usuario RepresentanteLegal { get; set; }
        public virtual ProcessoAdministrativo ProcessoAdministrativo { get; set; }
        public virtual ProcessoAdmDocumento DocumentoTermoConfissao { get; set; }
        public virtual Usuario UsuarioCadastro { get; set; }
        public virtual Usuario UsuarioAtualizacao { get; set; }
        public virtual Calendario CalendarioRecuperacaoCredito { get; set; }


        public virtual ICollection<DividaAtivaTermoConfissaoParcela> Parcelas { get; set; } = new List<DividaAtivaTermoConfissaoParcela>();
        public virtual ICollection<DividaAtivaCobrancaPagamento> Pagamentos { get; set; } = new List<DividaAtivaCobrancaPagamento>();
        public virtual ICollection<DividaAtivaTermoConfissaoHistorico> Historicos { get; set; } = new List<DividaAtivaTermoConfissaoHistorico>();
        public virtual ICollection<DividaAtivaCobrancaExecFiscMemoriaPag> MemoriasPagamentoExecucaoFiscal { get; set; } = new List<DividaAtivaCobrancaExecFiscMemoriaPag>();

        public IEnumerable<DividaAtivaTermoConfissaoParcela> ParcelasAtivas => Parcelas.Where(p => p.SituacaoValorID == ESituacaoDividaAtivaTermoConfissaoParcela.ATIVA);
        public IEnumerable<DividaAtivaCobrancaPagamento> PagamentosAtivos => Pagamentos.Where(p => p.SituacaoValorID == ESituacaoDividaAtivaCobrancaPagamento.ATIVO);
        public bool EhTermoFisico => Numero != ProcessoAdministrativo?.NumeroProtocolo;
        public bool PossuiDesconto => ParcelasAtivas.Any(x => x.ValorDesconto.HasValue);


        public bool NaoQuitouNenhumaParcela => ParcelasAtivas.All(p => !p.ParcelaEstaPaga);

        public DateTime? ObterProximaDataVencimento()
        {
            return ParcelasAtivas.Where(x => x.DataPagamento == null).OrderBy(x => x.DataVencimento).FirstOrDefault()?.DataVencimento;
        }

        public bool ParcelaEstaPaga(int numero)
        {
            return ParcelasAtivas.Any(r => r.Numero == numero && r.ParcelaEstaPaga);
        }

        internal Boleto ObterBoletoPorBoletoID(int boletoID)
        {
            return ParcelasAtivas.FirstOrDefault(x => x.BoletoID == boletoID)?.Boleto;
        }

        internal DividaAtivaTermoConfissaoParcela ObterParcelaAtivaPorNumero(int numero)
        {
            return ParcelasAtivas.FirstOrDefault(x => x.Numero == numero);
        }

        internal DividaAtivaTermoConfissaoParcela ObterValidandoParcelaAtivaPorNumero(int numeroParcela)
        {
            var parcela = ObterParcelaAtivaPorNumero(numeroParcela);
            if (parcela == null)            
                AdicionarQuebraDeRegra($"Não existe parcela com número {numeroParcela} para o termo {Numero}");            
            return parcela;
        }

        public IList<DividaAtivaTermoConfissaoParcela> ObterParcelasAtivasSemPagamento()
        {
            return ParcelasAtivas.Where(x => !x.ParcelaEstaPaga).OrderBy(c => c.Numero).ToList();
        }

        public IList<DividaAtivaTermoConfissaoParcela> ObterParcelasAtivasSemPagamentoMenorIgual(int numeroParcela)
        {
            return ObterParcelasAtivasSemPagamento().Where(t=>t.Numero <= numeroParcela).ToList();
        }


        public override bool EstadoValido()
        {
            if (string.IsNullOrWhiteSpace(CpfCnpjInteressado))
                AdicionarQuebraDeRegra("Obrigatório informar o CPF/CNPJ do interessado!");

            if (string.IsNullOrWhiteSpace(NomeInteressado))
                AdicionarQuebraDeRegra("Obrigatório informar o nome do interessado!");

            if (PessoaInteressadoID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o interessado!");

            if (ProcessoAdministrativo == null)
                AdicionarQuebraDeRegra("Obrigatório informar o processo administrativo!");

            if (QuantidadeParcela <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a quantidade de parcelas!");

            if (Valor <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o valor!");

            if (string.IsNullOrWhiteSpace(Numero))
                AdicionarQuebraDeRegra("Obrigatório informar o número!");

            if (SituacaoValorID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar a situação!");

            if (UsuarioCadastroID <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o usuário de cadastro!");

            if (DataCadastro == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de cadastro!");

            if (DataEmissao == MinValue)
                AdicionarQuebraDeRegra("Obrigatório informar a data de emissão!");

            if (DataEmissao.Date > DataCadastro)
                AdicionarQuebraDeRegra($"A data de emissão não pode ser maior que a data de cadastro {DataCadastro.ToShortDateString()}!");

            if (!ParcelasAtivas.Any())
                AdicionarQuebraDeRegra("Obrigatório informar as parcelas!");
            else
            {
                foreach (var parcela in ParcelasAtivas)
                {
                    parcela.TermoConfissao = this;
                    parcela.EstadoValido();
                    if (parcela.EhValido) continue;

                    AdicionarQuebrasDeRegra(parcela.ObterMensagens());
                }
            }


            if (CalendarioID.HasValue)
            {
                if (!PercentualDesconto.HasValue)
                    AdicionarQuebraDeRegra("Para termo de recuperação de crédito o percentual de desconto deve ser informado!");

                if (!PercentualMultaDescumprimento.HasValue)
                    AdicionarQuebraDeRegra("Para termo de recuperação de crédito o percentual da multa por descunprimento do termo deve ser informada!");
            }
            else
            {
                if (PercentualDesconto.HasValue)
                    AdicionarQuebraDeRegra("Para termo de confissão o percentual de desconto não deve ser informado!");

                if (PercentualMultaDescumprimento.HasValue)
                    AdicionarQuebraDeRegra("Para termo de confissão o percentual da multa por descunprimento do termo não deve ser informada!");
            }


            return EhValido;
        }

        internal bool PossuiParcelaEmAtraso()
        {
            return ParcelasAtivas.Any(x => x.ParcelaEstaAtrasada);
        }
        internal bool PossuiPagamento()
        {
            return ParcelasAtivas.Any(x => x.ParcelaEstaPaga);
        }
        internal void AtribuirSituacaoPagamentoParaAsDividas(int usuarioID)
        {
            foreach (var controlePagamento in PagamentosAtivos.First().ControlesDePagamentosAtivos)
            {
                var situacaoPagamento = (controlePagamento.Pagamento.Titulo?.TituloEstaQuitadoPorBaixaAutomatica() ?? false)
                    || ParcelasAtivas.Any() && ParcelasAtivas.All(p => p.ParcelaEstaPagaPorBaixaAutomatica) ? ESituacaoPagamentoDividaAtivaCobranca.PAGO : ESituacaoPagamentoDividaAtivaCobranca.PARCELADO;
                controlePagamento.Cobranca.AtribuirSituacaoPagamento(situacaoPagamento, usuarioID);
            }
        }

        internal void VerificaSeDividasPodemGerarTermoConfissaoFisico(List<DividaAtiva> dividas)
        {
            VerificaSeDividasPodemGerarTermoConfissao(dividas, false);
        }


        internal void VerificaSeDividasPodemGerarTermoConfissaoDigital(List<DividaAtiva> dividas)
        {
            VerificaSeDividasPodemGerarTermoConfissao(dividas, true);
        }


        private void VerificaSeDividasPodemGerarTermoConfissao(List<DividaAtiva> dividas, bool ehDigital)
        {
            if (!dividas.Any())
            {
                AdicionarQuebraDeRegra("Obrigatório informar ao menos uma dívida!");
                return;
            }

            if (dividas.GroupBy(p => p.FaseValorID).Count() > 1)
            {
                AdicionarQuebraDeRegra("Não é permitido informar processos com fases diferentes!");
                return;
            }

            if (dividas.Any(p => p.FaseValorID == EFaseDividaAtiva.Executiva)
                && dividas.Where(d => d.FaseValorID == EFaseDividaAtiva.Executiva)
                    .GroupBy(d => d.DividaAtivaCobrancaValida.ExecucaoFiscal.DividaAtivaCobrancaExecucaoFiscalID).Count() > QtdDividasPermitidas)
            {
                AdicionarQuebraDeRegra($"Só é permitido informar {QtdDividasPermitidas} dívida quando for de {ESituacaoDividaAtiva.EXECUÇÃO_FISCAL.Descricao()}!");
                return;
            }

            if (dividas.GroupBy(p => p.ObterInteressado().CpfCnpj).Count() > QtdDividasPermitidas)
                AdicionarQuebraDeRegra("Só é permitido informar dívidas do mesmo interessado!");

            if (dividas.GroupBy(p => p.TipoProcessoValorID).Count() > QtdDividasPermitidas)
                AdicionarQuebraDeRegra("Só é permitido informar dívidas do mesmo tipo!");

            // Na Fase Administrativa é permitido gerar o termo quando as dívidas estão e situações diferentes
            //if (dividas.GroupBy(p => p.SituacaoValorID).Count() > QtdDividasPermitidas)
            //   AdicionarQuebraDeRegra("Só é permitido informar dívidas com a mesma situação!");

            if (dividas.Any(p => !new DividaAtiva().ObterSituacoesPermitidasParaGerarTermoConfissao().Contains(p.SituacaoValorID)))
                AdicionarQuebraDeRegra($"Somente dívidas com as situações: {string.Join(",", new DividaAtiva().ObterSituacoesPermitidasParaGerarTermoConfissao().Select(x => x.Descricao()))} podem ser informados!");

            foreach (var dividaAtiva in dividas)
            {
                dividaAtiva.ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
                if (!dividaAtiva.ProcessoAdministrativo.EhValido)
                    AdicionarQuebrasDeRegra(dividaAtiva.ProcessoAdministrativo.ObterMensagens());

                if (ehDigital && !dividaAtiva.PossuiCobrancaAtivaPorTipo(ETipoCobrancaDividaAtiva.CDA))
                    AdicionarQuebraDeRegra($"A dívida {dividaAtiva.ProcessoAdministrativo?.NumeroProtocoloFormatado} não possui CDA gerada!");

                dividaAtiva.VerificaSePossuiTermoConfissaoAtivoOuAguardandoSolicitarAssinaturaOuAguardandoAssinatura();
                if (dividaAtiva.EhValido) continue;

                AdicionarQuebrasDeRegra(dividaAtiva.ObterMensagens());
            }
        }

        internal void VerificaSeDividasPodemGerarTermoConfissaoDeRecuperacaoCredito(List<DividaAtiva> dividas, Calendario calendario)
        {

            VerificaSeDividasPodemGerarTermoConfissaoDigital(dividas);

            if (!EhValido) return;

            if (calendario == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a calendário da recuperação de crédito!");
                return;
            }

            calendario.VerificaSeEhDoTipo(ETipoCalendario.Recuperação_de_Crédito);
            calendario.VerificaSeEstaComASituacao(ESituacaoCalendario.ATIVO);
            calendario.VerificaSeEstaVigente();

            if (!calendario.EhValido)
            {
                AdicionarQuebrasDeRegra(calendario.ObterMensagens());
                return;
            }

            if (dividas.All(x => x.FaseValorID == EFaseDividaAtiva.Executiva)) return;

            foreach (var divida in dividas)
            {
                if (divida.ObterDataTermoInicial().DiferencaDeMeses(Today) < 24)
                    AdicionarQuebraDeRegra($"O processo {divida.ProcessoAdministrativo?.NumeroProtocoloFormatado} não pode participar do programa de recuperação de crédito pois o débito não está vencido a mais de dois anos!");
            }

        }

        internal void InformarTituloHonorariosSucumbencia(Titulo titulo)
        {
            var pagamento = PagamentosAtivos.Last();
            if (pagamento == null)
            {
                AdicionarQuebraDeRegra("Pagamento não foi informada!");
                return;
            }

            pagamento.ConfiguraTituloFinanceiroHonorariosSucumbencia(titulo);
        }

        internal void GerarParcelasTermoFisico(List<Boleto> boletosParcela, int usuarioID)
        {
            foreach (var boleto in boletosParcela)
            {
                var parcela = new DividaAtivaTermoConfissaoParcela(boleto.GuiasAtivas.First().NumeroParcela, boleto, usuarioID);
                AdicionarParcela(parcela);
                if (!EhValido) return;

                boleto.BloquearSegundaViaNaManutencao(usuarioID);
            }
        }

        internal void ConfigurarCamposInsercaoTermoFisico(GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, List<DividaAtiva> dividasAtivas, int usuarioID)
        {
            NomeInteressado = dividasAtivas.First().ObterInteressado().Nome;
            CpfCnpjInteressado = dividasAtivas.First().ObterInteressado().CpfCnpj;
            PessoaInteressadoID = dividasAtivas.First().ObterInteressado().PessoaID ?? 0;

            Numero = gerarTermoConfissaoPoco.NumeroProtocolo;
            DataEmissao = gerarTermoConfissaoPoco.DataCelebracaoTermoConfissao ?? MinValue;

            QuantidadeParcela = ParcelasAtivas.Count();
            Valor = ParcelasAtivas.Sum(p => p.Valor);
            ValorDevido = ParcelasAtivas.Sum(p => p.ValorDevido);
            AtualizarTotalDeParcelasPagas();

            SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.ATIVO;
            AdicionarHistorico(EAcaoDividaAtivaTermoConfissao.Novo, usuarioID);
            ConfigurarMemoriaCalculoTermoFisico(usuarioID);
            ConfigurarCamposInsercao(usuarioID);
        }

        internal void ConfigurarCamposInsercaoTermoFisicoSistemaLegado(GerarDividaAtivaTermoConfissaoPoco gerarTermoConfissaoPoco, List<DividaAtiva> dividasAtivas, int usuarioID)
        {
            NomeInteressado = dividasAtivas.First().ObterInteressado().Nome;
            CpfCnpjInteressado = dividasAtivas.First().ObterInteressado().CpfCnpj;
            PessoaInteressadoID = dividasAtivas.First().ObterInteressado().PessoaID ?? 0;

            Numero = gerarTermoConfissaoPoco.NumeroProtocolo;
            QuantidadeParcela = gerarTermoConfissaoPoco.QuantidadeParcelas ?? 0;
            Valor = gerarTermoConfissaoPoco.ValorTermoConfissao ?? 0;
            ValorDevido = Valor;
            DataEmissao = gerarTermoConfissaoPoco.DataCelebracaoTermoConfissao ?? MinValue;

            foreach (var parcela in gerarTermoConfissaoPoco.ParcelasSistemaLegado.Select(parcelaSistemaLegado => new DividaAtivaTermoConfissaoParcela(parcelaSistemaLegado, usuarioID)))
            {
                AdicionarParcela(parcela);
                if (!EhValido) return;
            }

            AtualizarTotalDeParcelasPagas();
            SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.ATIVO;
            AdicionarHistorico(EAcaoDividaAtivaTermoConfissao.Novo, usuarioID);
            ConfigurarMemoriaCalculoTermoFisico(usuarioID);
            ConfigurarCamposInsercao(usuarioID);
        }

        internal void AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtiva(DividaAtivaCobrancaPagamento pagamento, List<DividaAtiva> dividasAtivas, int usuarioID)
        {
            if (dividasAtivas.Any(d => d.FaseValorID == EFaseDividaAtiva.Executiva)) return;

            pagamento.EstadoValido();
            if (!pagamento.EhValido)
            {
                AdicionarQuebrasDeRegra(pagamento.ObterMensagens());
                return;
            }

            foreach (var divida in dividasAtivas)
            {
                if (divida.DividaAtivaCobrancaValida.ControlePagamentoValido?.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                {
                    divida.DividaAtivaCobrancaValida.CancelarPagamento(usuarioID);
                    if (!divida.DividaAtivaCobrancaValida.EhValido)
                    {
                        AdicionarQuebrasDeRegra(divida.DividaAtivaCobrancaValida.ObterMensagens());
                        return;
                    }
                }

                var controlePagamento = new DividaAtivaCobrancaControlePagamento(divida.DividaAtivaCobrancaValida, pagamento, usuarioID);
                controlePagamento.EstadoValido();
                if (!controlePagamento.EhValido)
                {
                    AdicionarQuebrasDeRegra(controlePagamento.ObterMensagens());
                    return;
                }

                pagamento.ControlesDePagamentos.Add(controlePagamento);
                divida.DividaAtivaCobrancaValida.AtribuirControlePagamentoValido(controlePagamento);
            }

            Pagamentos.Add(pagamento);
        }

        internal void AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtiva(DividaAtivaCobrancaPagamento pagamento, DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, int usuarioID)
        {
            pagamento.EstadoValido();
            if (!pagamento.EhValido)
            {
                AdicionarQuebrasDeRegra(pagamento.ObterMensagens());
                return;
            }

            if (execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido?.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
            {
                execucaoFiscal.DividaAtivaCobranca.CancelarPagamento(usuarioID);
                if (!execucaoFiscal.DividaAtivaCobranca.EhValido)
                {
                    AdicionarQuebrasDeRegra(execucaoFiscal.DividaAtivaCobranca.ObterMensagens());
                    return;
                }
            }

            var controlePagamento = new DividaAtivaCobrancaControlePagamento(execucaoFiscal.DividaAtivaCobranca, pagamento, usuarioID);
            controlePagamento.EstadoValido();
            if (!controlePagamento.EhValido)
            {
                AdicionarQuebrasDeRegra(controlePagamento.ObterMensagens());
                return;
            }

            pagamento.ControlesDePagamentos.Add(controlePagamento);
            execucaoFiscal.DividaAtivaCobranca.AtribuirControlePagamentoValido(controlePagamento);
            Pagamentos.Add(pagamento);
        }

        internal void AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtivaComMemoriaDeCalculo(List<DividaAtivaMemoriaCalculo> memoriasDeCalculo, int usuarioID)
        {
            if (memoriasDeCalculo.Any(m => m.DividaAtiva.FaseValorID == EFaseDividaAtiva.Executiva)) return;

            var pagamento = new DividaAtivaCobrancaPagamento(this, ParcelasAtivas.First().Guias.First().Titulo, usuarioID);
            pagamento.EstadoValido();
            if (!pagamento.EhValido)
            {
                AdicionarQuebrasDeRegra(pagamento.ObterMensagens());
                return;
            }

            foreach (var memoriaCalculo in memoriasDeCalculo)
            {
                var controlePagamento = new DividaAtivaCobrancaControlePagamento(memoriaCalculo.DividaAtiva.DividaAtivaCobrancaValida, pagamento, memoriaCalculo, usuarioID);
                controlePagamento.EstadoValido();
                if (!controlePagamento.EhValido)
                {
                    AdicionarQuebrasDeRegra(controlePagamento.ObterMensagens());
                    return;
                }

                if (memoriaCalculo.DividaAtiva.DividaAtivaCobrancaValida.ControlePagamentoValido?.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
                {
                    memoriaCalculo.DividaAtiva.DividaAtivaCobrancaValida.CancelarPagamento(usuarioID);
                    if (!memoriaCalculo.DividaAtiva.DividaAtivaCobrancaValida.EhValido)
                    {
                        AdicionarQuebrasDeRegra(memoriaCalculo.DividaAtiva.DividaAtivaCobrancaValida.ObterMensagens());
                        return;
                    }
                }

                pagamento.ControlesDePagamentos.Add(controlePagamento);
                memoriaCalculo.DividaAtiva.DividaAtivaCobrancaValida.AtribuirControlePagamentoValido(controlePagamento);
            }

            ConfigurarMemoriaCalculo(memoriasDeCalculo.Sum(m => m.ValorOriginal), memoriasDeCalculo.Sum(m => m.ValorAtualizado), usuarioID, string.Join("<br>", memoriasDeCalculo.Select(m => m.Calculo)));
            if (!EhValido) return;

            Pagamentos.Add(pagamento);
        }

        internal void AdicionarPagamentoVinculandoNaUltimaCobrancaDaDividaAtivaComMemoriaDeCalculo(DividaAtivaCobrancaExecucaoFiscal execucaoFiscal, int usuarioID)
        {
            var pagamento = new DividaAtivaCobrancaPagamento(this, ParcelasAtivas.First().Guias.First().Titulo, usuarioID);
            pagamento.EstadoValido();
            if (!pagamento.EhValido)
            {
                AdicionarQuebrasDeRegra(pagamento.ObterMensagens());
                return;
            }

            if (execucaoFiscal.DividaAtivaCobranca.ControlePagamentoValido?.SituacaoValorID == ESituacaoDividaAtivaCobrancaControlePagamento.ATIVO)
            {
                execucaoFiscal.DividaAtivaCobranca.CancelarPagamento(usuarioID);
                if (!execucaoFiscal.DividaAtivaCobranca.EhValido)
                {
                    AdicionarQuebrasDeRegra(execucaoFiscal.DividaAtivaCobranca.ObterMensagens());
                    return;
                }
            }

            var controlePagamento = new DividaAtivaCobrancaControlePagamento(execucaoFiscal.DividaAtivaCobranca, pagamento, execucaoFiscal.UltimaMemoriaCalculoPagamento, usuarioID);
            controlePagamento.EstadoValido();
            if (!controlePagamento.EhValido)
            {
                AdicionarQuebrasDeRegra(controlePagamento.ObterMensagens());
                return;
            }

            MemoriaCalculo = execucaoFiscal.UltimaMemoriaCalculoPagamento.MemoriaCalculoFinal;
            pagamento.ControlesDePagamentos.Add(controlePagamento);
            execucaoFiscal.DividaAtivaCobranca.AtribuirControlePagamentoValido(controlePagamento);
            Pagamentos.Add(pagamento);
        }

        internal void AdicionarHistoricoTermoConfissaoGeradoNasDividas(List<DividaAtiva> dividas, int usuarioID)
        {
            foreach (var divida in dividas)
            {
                divida.AdicionarHistorico(EAcaoDividaAtiva.Termo_de_Confissão_de_Dívida_Gerado, usuarioID);
                if (divida.EhValido) continue;

                AdicionarQuebrasDeRegra(divida.ObterMensagens());
            }
        }

        private void AtribuirSituacaoAdicionandoHistorico(ESituacaoDividaAtivaTermoConfissao situacaoValorID, EAcaoDividaAtivaTermoConfissao acaoValorID, int usuarioID)
        {
            SituacaoValorID = situacaoValorID;
            AdicionarHistorico(acaoValorID, usuarioID);
            if (!EhValido) return;

            AtribuirUsuarioEDataDeAtualizacao(usuarioID);
        }
        private void ConfigurarCamposInsercao(int usuarioID)
        {
            DataCadastro = Now;
            UsuarioCadastroID = usuarioID;
        }
        private void AdicionarHistorico(EAcaoDividaAtivaTermoConfissao acaoValorID, int usuarioID)
        {
            var historico = new DividaAtivaTermoConfissaoHistorico(acaoValorID, usuarioID);
            historico.CriarHistorico(this);
            if (historico.EstadoValido())
            {
                Historicos.Add(historico);
                return;
            }

            AdicionarQuebrasDeRegra(historico.ObterMensagens());
        }
        private void AdicionarParcela(DividaAtivaTermoConfissaoParcela parcela)
        {
            if (parcela.EstadoValido())
            {
                Parcelas.Add(parcela);
                return;
            }

            AdicionarQuebrasDeRegra(parcela.ObterMensagens());
        }
        private void ConfigurarMemoriaCalculo(decimal valorOriginal, decimal valorAtualizado, int usuarioID, string calculo)
        {
            var dividaAtivaMemoriaCalculo = new DividaAtivaMemoriaCalculo(valorOriginal, valorAtualizado, usuarioID, calculo);
            dividaAtivaMemoriaCalculo.EstadoValido();
            if (dividaAtivaMemoriaCalculo.EhValido)
            {
                MemoriaCalculo = dividaAtivaMemoriaCalculo;
                return;
            }

            AdicionarQuebrasDeRegra(dividaAtivaMemoriaCalculo.ObterMensagens());
        }
        private void ConfigurarMemoriaCalculoTermoFisico(int usuarioID)
        {
            ConfigurarMemoriaCalculo(Valor, Valor, usuarioID, null);
        }
        private void ConfigurarParcelaPorTitulo(Titulo titulo, int usuarioID)
        {
            for (var i = 1; i <= titulo.TotalParcelas; i++)
            {
                var guias = titulo.ObterGuiasAtivasPorParcela(i).ToList();
                if (guias.Any()) AdicionarParcela(new DividaAtivaTermoConfissaoParcela(guias.ToList(), usuarioID));
            }
        }
        internal void VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao situacaoValorID)
        {
            if (SituacaoValorID == situacaoValorID) return;

            AdicionarQuebraDeRegra($"O termo de confissão {Numero} não está {situacaoValorID.Descricao()}!");
        }

        internal ENaturezaTermoRescindido ObterNaturezaDoTermo()
        {
            var tipo = PagamentosAtivos.FirstOrDefault()?.ControlesDePagamentosAtivos.FirstOrDefault()?.Cobranca
                ?.Dividas?.FirstOrDefault()?.ObterTipoProcessoParaCalculoTermoConfissao();

            switch (tipo)
            {
                case ETipoProcessoDividaAtiva.Anuidade:
                    return ENaturezaTermoRescindido.Anuidade;
                case ETipoProcessoDividaAtiva.Auto_de_infração:
                    return ENaturezaTermoRescindido.Auto_de_Infração;
                default:
                    return 0;
            }
        }


        private void VerificaSeEstaComSituacao(ESituacaoDividaAtivaTermoConfissao[] situacoes)
        {
            if (situacoes.Contains(SituacaoValorID)) return;

            AdicionarQuebraDeRegra($"O termo de confissão {Numero} está {SituacaoValorID.Descricao()}!");
        }
        private void VerificaSeProcessoAdministrativoEstaAtivo()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);

            if (ProcessoAdministrativo.EhValido) return;

            AdicionarQuebrasDeRegra(ProcessoAdministrativo.ObterMensagens());
        }
        private void AtribuirUsuarioEDataDeAtualizacao(int usuarioID)
        {
            DataAtualizacao = Now;
            UsuarioAtualizacaoID = usuarioID;
        }

        private void NovoTermo(ProcessoAdministrativo processoAdministrativo, Titulo titulo, Pessoa interessado, int usuarioID)
        {
            ProcessoAdministrativo = processoAdministrativo;
            ProcessoAdministrativoID = processoAdministrativo?.ProcessoAdministrativoID ?? 0;
            Numero = processoAdministrativo?.NumeroProtocoloFormatado;
            DataEmissao = Now;
            CpfCnpjInteressado = interessado.CpfCnpj;
            NomeInteressado = interessado.Nome;
            PessoaInteressadoID = interessado.PessoaID;
            QuantidadeParcela = titulo.TotalParcelas;
            Valor = titulo.Valor;
            SituacaoValorID = ESituacaoDividaAtivaTermoConfissao.AGUARDANDO_SOLICITAR_ASSINATURA;
            ConfigurarCamposInsercao(usuarioID);
            ConfigurarParcelaPorTitulo(titulo, usuarioID);
            ValorDevido = ParcelasAtivas.Sum(x => x.ValorDevido);
            AdicionarHistorico(EAcaoDividaAtivaTermoConfissao.Novo, usuarioID);

        }
    }
}