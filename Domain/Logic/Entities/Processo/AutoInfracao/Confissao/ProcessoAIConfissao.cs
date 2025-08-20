namespace Domain.Logic.Entities.Processo.AutoInfracao
{
    using System;
    using Commons.Util;
    using Administrativo;
    using Confissao;
    using ConstantTypes;
    using ConstantTypes.Processo.AutoInfracao;
    using Galera.Financeiro;
    using System.Linq;
    using static System.DateTime;

    public partial class ProcessoAutoInfracao
    {
        public bool PossuiConfissaDeDividaAtiva()
        {
            return ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Any();
        }

        public bool QuitouParcelamentoConfissaoDivida()
        {
            return ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .All(c => c.ConfissaoEstaPaga());
        }

        public void VerificaSePodeInformarNovaConfissaoDivida()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);
            if (!ProcessoAdministrativo.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
                return;
            }

            if (PossuiConfissaDeDividaAtiva())
            {
                AdicionarQuebraDeRegra("Processo já possui confissão de dívida!");
                return;
            }

            var situacaoPermitidas = new[] { ESituacaoProcessoAutoInfracao.JULGADO, ESituacaoProcessoAutoInfracao.APRESENTAR_RECURSO };
            if (!situacaoPermitidas.Contains(SituacaoValorID))
                AdicionarQuebraDeRegra($"Não é permitido informar nova confissão de dívida para processos que não estejam com a situação {string.Join(" ou ", situacaoPermitidas.Select(x => x.Descricao()))}!");


            VerificaSeExisteUltimoJulgamentoAtivo();
        }

        public void VerificaSePodeSolicitarAssinaturaConfissaoDivida()
        {
            ProcessoAdministrativo.VerificaSeEstaComSituacao(ESituacaoProcessoAdministrativo.ATIVO);

            if (!ProcessoAdministrativo.EhValido)
            {
                AdicionarMensagens(ProcessoAdministrativo.ObterMensagens());
                EhValido = false;
                return;
            }

            VerificaSePossuiConfissaDeDivida();

            VerificaSePossuiMaisDeUmaConfissaDeDividaAtiva();

            if (SituacaoValorID != ESituacaoProcessoAutoInfracao.AGUARDANDO_SOLICITAR_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA)
                AdicionarQuebraDeRegra($"Não é permitido solicitar assinatura da confissão de dívida para processos que não estejam com a situação {ESituacaoProcessoAutoInfracao.AGUARDANDO_SOLICITAR_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA.Descricao()}!");
        }


        public ProcessoAIConfissaoDividaParcela ObterParcelaAtivaPorNumero(int numero)
        {
            return ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == numero);
        }

        public void NovaConfissao(ProcessoAIConfissaoDivida confissaoDivida, int usuarioID)
        {
            confissaoDivida.Valor = confissaoDivida.Parcelas.Sum(x => x.Valor);
            confissaoDivida.TotalParcelaPaga = confissaoDivida.Parcelas.Count(x => x.ParcelaEstaPaga);
            confissaoDivida.DataCadastro = Now;
            confissaoDivida.UsuarioCadastroID = usuarioID;
            confissaoDivida.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.ATIVO;
            confissaoDivida.ProcessoAIJulgamentoID = ProcessoAIJulgamentoValido.ProcessoAIJulgamentoID;
            confissaoDivida.ConfigurarNaParcelaDataUsuarioSituacaoCadastro(usuarioID);
            confissaoDivida.EstadoValido();
            confissaoDivida.VerificaSeProcessoAdmDocumentoIDFoiInformado();
            confissaoDivida.ValidarParcelasComNossoNumero();

            if (!confissaoDivida.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(confissaoDivida.ObterMensagens());
                return;
            }
            ConfissoesDeDivida.Add(confissaoDivida);
            AtribuirSituacaoAdicionandoHistorico(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO, EAcaoProcessoAutoInfracao.Nova_Confissão_de_Dívida, usuarioID);
        }

        public void GerarTermoConfissao(ProcessoAIConfissaoDivida confissaoDivida, int usuarioID)
        {
            confissaoDivida.ProcessoAIJulgamentoID = ProcessoAIJulgamentoValido.ProcessoAIJulgamentoID;
            confissaoDivida.EstadoValido();
            confissaoDivida.ValidarParcelasSemNossoNumero();

            if (!confissaoDivida.EhValido)
            {
                AdicionarMensagens(confissaoDivida.ObterMensagens());
                EhValido = false;
                return;
            }

            ConfissoesDeDivida.Add(confissaoDivida);
            AtribuirSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_SOLICITAR_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA,usuarioID);
        }

            
        public void SolicitarAssinatura(int processoAdmDocumentoID, int usuarioID)
        {
            VerificaSePossuiConfissaDeDivida();
            if(!EhValido) return;

            var confissao = ObterUltimaConfissaoDeDividaAtiva();
            confissao.ProcessoAdmDocumentoID = processoAdmDocumentoID;
            confissao.VerificaSeProcessoAdmDocumentoIDFoiInformado();

            if (!confissao.EhValido)
            {
                AdicionarMensagens(confissao.ObterMensagens());
                EhValido = false;
                return;
            }

            AtribuirSituacao(ESituacaoProcessoAutoInfracao.AGUARDANDO_ASSINATURA_DO_TERMO_DE_CONFISSÃO_DE_DÍVIDA, usuarioID);
        }

        public void VerificaSePodeAlterarNossoNumeroParcelaConfissaoDivida(ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela)
        {
            VerificaSePossuiConfissaDeDivida();
            if (!EhValido) return;

            EstadoValidoAlterarNossoNumeroParcelaConfissaoDivida(processoAIConfissaoDividaParcelaTela);
            if (!EhValido) return;

            VerificaSePossuiParcelaAtivaPorNumero(processoAIConfissaoDividaParcelaTela.Numero);
        }

        public void VerificaSePodeAlterarNossoNumeroEAlterarNossoNumeroParcelaConfissaoDivida(ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela, int usuarioID)
        {
            var parcela = ObterParcelaAtivaPorNumero(processoAIConfissaoDividaParcelaTela.Numero);
            parcela.VerificaSePodeAlterarNossoNumero(processoAIConfissaoDividaParcelaTela);
            if (!parcela.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(parcela.ObterMensagens());
                return;
            }

            parcela.AlterarNossoNumero(processoAIConfissaoDividaParcelaTela, usuarioID);
        }

        public void InformarQuitacaoParcelaConfissaoDivida(int numero, int usuarioID, BoletoRetornoGaleraPoco retornoBancario)
        {
            VerificaSePossuiConfissaDeDivida();
            if (!EhValido) return;

            VerificaSePossuiParcelaAtivaPorNumero(numero);
            if (!EhValido) return;

            var parcela = ObterParcelaAtivaPorNumero(numero);
            parcela.InformarQuitacao(usuarioID, retornoBancario);
            if (parcela.EhValido) return;

            EhValido = false;
            AdicionarMensagens(parcela.ObterMensagens());
        }

        public void InformarQuitacaoParcelaConfissaoDividaAutomatica(int usuarioID)
        {
            VerificaSePossuiConfissaDeDivida();

            if (!EhValido) return;

            foreach (var parcela in ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Where(p => !p.ParcelaEstaPaga && p.Boleto.SituacaoValorID == ESituacaoBoleto.BAIXADO_AUTOMÁTICO))
            {
                parcela.InformarQuitacaoBoletoECrea(usuarioID);

                if (parcela.EhValido) continue;

                AdicionarMensagens(parcela.ObterMensagens());

            }
        }

        public void VerificaSePodeGerarSegundaViaBoletoParcelaConfissaoDivida(int numeroParcela)
        {
            VerificaSePossuiConfissaDeDivida();
            if (!EhValido) return;

            VerificaSePossuiParcelaAtivaPorNumero(numeroParcela);
            if (!EhValido) return;

            var parcela = ObterParcelaAtivaPorNumero(numeroParcela);
            parcela.VerificaSePodeGerarSegundaViaBoleto();
            if (parcela.EhValido) return;

            EhValido = false;
            AdicionarMensagens(parcela.ObterMensagens());
        }

        public void VerificaSePodeCancelarConfissaoDivida()
        {
            var termoDeConfissaoDivida = ObterUltimaConfissaoDeDividaAtiva();
            if (termoDeConfissaoDivida == null)
            {
                AdicionarQuebraDeRegra("O processo não possui Termo de Confissão de Dívida!");
                return;
            }

            termoDeConfissaoDivida.VerificaSePodeSerCancelado();
            if (termoDeConfissaoDivida.EhValido) return;

            EhValido = false;
            AdicionarMensagens(termoDeConfissaoDivida.ObterMensagens());
        }
        private void VerificaSePossuiParcelaAtivaPorNumero(int numero)
        {
            if (ConfissoesDeDivida.Last(x => x.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.ATIVO).ParcelasAtivas.Any(p => p.Numero == numero)) return;

            AdicionarQuebraDeRegra($"O Termo de Confissão de Dívida não possui parcela com o número {numero}!");
        }
        private void VerificaSePossuiConfissaDeDivida()
        {
            if (PossuiConfissaDeDividaAtiva()) return;

            AdicionarQuebraDeRegra("O processo não possui um Termo de Confissão de Dívida informado!");
        }
        public void VerificaSePossuiMaisDeUmaConfissaDeDividaAtiva()
        {
            if(ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Count <= 1) return;

            AdicionarQuebraDeRegra($"O processo nº {ProcessoAdministrativo?.NumeroProtocoloFormatado}  possui mais de uma Confissão de Dívida informado!");
        }
        private void EstadoValidoAlterarNossoNumeroParcelaConfissaoDivida(ProcessoAIConfissaoDividaParcela processoAIConfissaoDividaParcelaTela)
        {
            if (string.IsNullOrWhiteSpace(processoAIConfissaoDividaParcelaTela.NossoNumero))
            {
                AdicionarQuebraDeRegra("Obrigatório informar o novo Nosso Número!");
                return;
            }

            if (processoAIConfissaoDividaParcelaTela.Valor <= 0)
            {
                AdicionarQuebraDeRegra("Obrigatório informar o Valor para o novo Nosso Número!");
                return;
            }

            if (processoAIConfissaoDividaParcelaTela.DataVencimento == MinValue)
            {
                AdicionarQuebraDeRegra("Obrigatório informar a Data de Vencimento para o novo Nosso Número!");
                return;
            }

            if (processoAIConfissaoDividaParcelaTela.Numero <= 0)
                AdicionarQuebraDeRegra("Obrigatório informar o Número da Parcela a ser alterada!");
        }

        public void AtualizarParcelasComBoletoSubstituido(int usuarioID)
        {
            foreach (var confissao in ConfissoesDeDivida.Where(x=>x.PossuiBoletoSubstituido()))
            {
                confissao.AtualizarBoletoSubstiuido(usuarioID);
            }
        }

        public void AtualizarParcelasSemBoletoVinculadoQueJaForamGerados(int usuarioID)
        {
            foreach (var confissao in ConfissoesDeDivida.Where(x => x.PossuiBoletoGeraradoQueNaoFoiVinculado()))
            {
                confissao.AtualizarParcelasSemBoletoVinculadoQueJaForamGerados(usuarioID);
            }
        }


        public DateTime? ObterMenorDataDeValidadeDaParcelaSemPagamentoDaConfissaoDeDivida()
        {
            return ObterUltimaConfissaoDeDividaAtiva()?.ParcelasAtivas.Where(x => x.DataPagamento == null)
                .OrderBy(x => x.DataVencimento).FirstOrDefault()?.DataVencimento;
        }
    }
}