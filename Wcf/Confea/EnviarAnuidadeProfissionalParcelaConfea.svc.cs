namespace Wcf.Confea
{
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Autenticacao;
    using Architecture;
    using Commons.Util;
    using ConfeaAnuidadeService;
    using DataContract.Architecture;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Interface;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using static System.DateTime;

    public class EnviarAnuidadeProfissionalParcelaConfea : ServicoBase, IEnviarAnuidadeProfissionalParcelaConfea
    {
        private string _cpfUsuarioEnvioCrea => "66298385134";
        private readonly IAnuidadeProfissionalApplication _anuidadeProfissionalApp;
        private readonly IUsuarioWbsApplication _usuarioWbsApp;

        public EnviarAnuidadeProfissionalParcelaConfea(IAnuidadeProfissionalApplication anuidadeProfissionalApp, IUsuarioWbsApplication usuarioWbsApp)
        {
            _anuidadeProfissionalApp = anuidadeProfissionalApp;
            _usuarioWbsApp = usuarioWbsApp;
        }

        public RetornoBase EnviarParcelasNaoEnviadasAoConfeaPorProfissional(string chaveAcesso, int profissionalSistemaID)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "EnviarParcelasNaoEnviadasAoConfeaPorProfissional", _usuarioWbsApp);
            if (!retorno.EhValido) return retorno;

            return Enviar(_anuidadeProfissionalApp.ObterParcelasQueDevemSerEnviadasAoConfea(profissionalSistemaID).ToList());
        }

        public RetornoBase EnviarParcelasNaoEnviadasAoConfeaPorProfissionalPeloEcrea(string chaveAcesso, int profissionalSistemaID)
        {
            var retorno = ValidarChaveAcessoEUrl(chaveAcesso, "EnviarParcelasNaoEnviadasAoConfeaPorProfissional", _usuarioWbsApp);
            if (!retorno.EhValido) return retorno;

            return Enviar(_anuidadeProfissionalApp.ObterParcelasQueDevemSerEnviadasAoConfea(profissionalSistemaID, true).ToList());
        }

        private RetornoBase Enviar(List<AnuidadeProfissionalParcela> parcelas)
        {
            var confeaAnuidadeService = new Service();
            var retorno = new RetornoBase();

            foreach (var parcela in parcelas)
            {
                if (parcela.LogsTransmissaoConfea.Any(l => DbFunctions.TruncateTime(l.Data).Value == Today) || parcela.AnuidadeProfissional.LogsTransmissaoConfea.Any(l => DbFunctions.TruncateTime(l.Data).Value == Today)) continue;

                if (!parcela.AnuidadeProfissional.SituacaoPagamentoValorID.HasValue || parcela.AnuidadeProfissional.SituacaoPagamentoValorID != parcela.AnuidadeProfissional.ObterSituacaoPagamentoParaEnvioAoCONFEA())
                {
                    if (!EnviarAnuidade(retorno, parcela.AnuidadeProfissional, confeaAnuidadeService)) continue;
                }

                EnviarParcela(retorno, parcela, confeaAnuidadeService);
            }

            return retorno;
        }
        private bool EnviarAnuidade(RetornoBase retorno, AnuidadeProfissional anuidade, Service confeaAnuidadeService)
        {
            var situacaoPagamentoAnuidade = anuidade.ObterSituacaoPagamentoParaEnvioAoCONFEA();
            var atualizaAnuidade = confeaAnuidadeService.atualizaAnuidade(anuidade.ProfissionalSistema.RegistroNacionalProfissional, situacaoPagamentoAnuidade.Descricao().Substring(0, 1).ToUpper(), anuidade.Ano.ToString(), _cpfUsuarioEnvioCrea, ((int)EConselhoRegional.CREA___MS).ToString());

            if (string.IsNullOrWhiteSpace(atualizaAnuidade) || atualizaAnuidade.Contains("erro"))
            {
                retorno.Mensagem += $"Erro ao transmitir a anuidade do exercício {anuidade.Ano} do profissional {anuidade.ProfissionalSistema.Nome} com o RNP {anuidade.ProfissionalSistema.RegistroNacionalProfissional} ao confea: {atualizaAnuidade}!";
                retorno.EhValido = false;
                _anuidadeProfissionalApp.InserirLogTransmissaoAnuidadeNaoEnviadaAoConfea(anuidade.AnuidadeProfissionalID, atualizaAnuidade, _usuarioLogado);
                return false;
            }

            _anuidadeProfissionalApp.AtualizarAnuidadeEnviadaAoConfea(anuidade.AnuidadeProfissionalID, situacaoPagamentoAnuidade, atualizaAnuidade, _usuarioLogado);
            return true;
        }
        private void EnviarParcela(RetornoBase retorno, AnuidadeProfissionalParcela parcela, Service confeaAnuidadeService)
        {
            var dataPagamento = string.Empty;
            var valorPago = new decimal(0);
            var nossoNumero = parcela.Boleto?.NossoNumero ?? parcela.NossoNumero;
            var numeroBoleto = !string.IsNullOrWhiteSpace(nossoNumero) ? nossoNumero.SoNumeros().PadLeft(17, '0') : string.Empty;
            if (numeroBoleto.Length > 17) numeroBoleto = numeroBoleto.Remove(0, 1);

            if (parcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_AUTOMÁTICO || (parcela.SituacaoBaixaValorID == ESituacaoBaixaAnuidade.BAIXADO_MANUAL && !string.IsNullOrWhiteSpace(parcela.NossoNumero)))
            {
                valorPago = parcela.ValorPago;
                dataPagamento = parcela.DataPagamento.DateToStr();
            }

            var insereParcelaAnuidade = confeaAnuidadeService.insereParcelaAnuidade(parcela.AnuidadeProfissional.ProfissionalSistema.RegistroNacionalProfissional, parcela.AnuidadeProfissional.Ano.ToString(), ((int)EConselhoRegional.CREA___MS).ToString(), _cpfUsuarioEnvioCrea, parcela.NumeroParcela, numeroBoleto, valorPago, dataPagamento);

            if (string.IsNullOrWhiteSpace(insereParcelaAnuidade) || insereParcelaAnuidade.Contains("erro") && !insereParcelaAnuidade.Contains("parcAnuidade_PK_prfCad_CodRnp_anoPag_nroPar"))
            {
                retorno.Mensagem += $"Erro ao transmitir a parcela nº {parcela.NumeroParcela} da anuidade de {parcela.AnuidadeProfissional.Ano} do profissional {parcela.AnuidadeProfissional.ProfissionalSistema.Nome} com o RNP {parcela.AnuidadeProfissional.ProfissionalSistema.RegistroNacionalProfissional}!";
                _anuidadeProfissionalApp.InserirLogTransmissaoAnuidadeParcelaNaoEnviadaAoConfea(parcela.AnuidadeProfissionalParcelaID, insereParcelaAnuidade, _usuarioLogado);
                return;
            }

            retorno.Mensagem += $"A parcela nº {parcela.NumeroParcela} da anuidade de {parcela.AnuidadeProfissional.Ano} do profissional {parcela.AnuidadeProfissional.ProfissionalSistema.Nome} com o RNP {parcela.AnuidadeProfissional.ProfissionalSistema.RegistroNacionalProfissional} foi transmitida ao confea com sucesso!";
            _anuidadeProfissionalApp.AtualizarParcelaEnviadaAoConfea(parcela.AnuidadeProfissionalParcelaID, insereParcelaAnuidade, _usuarioLogado);
        }
    }
}