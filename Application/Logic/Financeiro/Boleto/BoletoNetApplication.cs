namespace Application.Logic.Financeiro.Boleto
{
    using Architecture;
    using BoletoNet;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Boleto;
    using global::AutoMapper;
    using Interfaces.Modules.Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class BoletoNetApplication : BaseApplication<Boleto>, IBoletoNetApplication
    {
        private readonly IBoletoService _service;
        private readonly IBoletoRepository _repository;

        public BoletoNetApplication(IBoletoService service, IBoletoRepository repository)
        {
            _service = service;
            _repository = repository;
        }

        public BoletoBancario GerarBoletoBancario(int boletoID, UsuarioLogado usuario)
        {
            var boletoEcrea = _service.ObterParaGerarBoletoNet(boletoID, usuario);
            return !boletoEcrea.EhValido ? null : GerarBoletoBancario(boletoEcrea);
        }

        public List<BoletoBancario> ObterBoletosImpressao(List<int> boletos)
        {
            return boletos.Select(GerarBoletoBancario).ToList();
        }

        public List<Boleto> ObterBoletosNoFormatoBoletoNET(List<int> boletos)
        {
            return boletos.Select(boletoID => GeraBoletoNet(_repository.ObterPorID(boletoID))).ToList();
        }

        public BoletoBancario GerarBoletoBancario(int boletoID)
        {
            return GerarBoletoBancario(_repository.ObterPorID(boletoID));
        }

        public BoletoBancario GerarBoletoBancarioConsultaPublica(int boletoID, string nossoNumero)
        {
            return GerarBoletoBancario(_repository.ObterParaConsultaPublica(boletoID, nossoNumero));
        }

        private BoletoBancario GerarBoletoBancario(Domain.Logic.Entities.Financeiro.Boleto.Boleto boletoCrea)
        {
            if (boletoCrea == null) return null;

            try
            {
                var boletoBancario = Mapper.Map<BoletoBancario>(boletoCrea);
                ConfigurarBoletoNet(boletoBancario.Boleto, boletoCrea);
                boletoBancario.Boleto.Valida();
                return boletoBancario;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }
        private Boleto GeraBoletoNet(Domain.Logic.Entities.Financeiro.Boleto.Boleto boletoCrea)
        {
            if (boletoCrea == null) return null;

            try
            {
                var boleto = Mapper.Map<Boleto>(boletoCrea);
                ConfigurarBoletoNet(boleto, boletoCrea);
                return boleto;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                return null;
            }
        }
        private void ConfigurarBoletoNet(Boleto boleto, Domain.Logic.Entities.Financeiro.Boleto.Boleto boletoCrea)
        {
            const int quantidadeDeDiasVencer = 5;
            const string mensagemNaoReceberAposVencimento = "Não receber após vencimento!";
            const string codigoEspecieDocumentoBanco = "99";
            const string especieDocumentoBanco = "OUTROS";
            const string siglaEspecieDocumentoBanco = "OU";
            const int naoReceberAposNDias = (int)EnumInstrucoes_Caixa.NaoReceberAposNDias;
            var banco = new Banco(Convert.ToInt16(boletoCrea.BeneficiarioContaBancaria.Banco.Codigo));

            switch ((EBanco)boletoCrea.BeneficiarioContaBancaria.BancoID)
            {
                case EBanco.BANCO_DO_BRASIL_S__________A__________:
                    boleto.NossoNumero = boletoCrea.NossoNumeroImpressao.Substring(3);
                    boleto.EspecieDocumento = new EspecieDocumento_BancoBrasil { Codigo = codigoEspecieDocumentoBanco, Especie = especieDocumentoBanco, Sigla = siglaEspecieDocumentoBanco, Banco = banco };
                    boleto.Instrucoes.Add(new Instrucao_BancoBrasil(naoReceberAposNDias) { QuantidadeDias = quantidadeDeDiasVencer, Descricao = mensagemNaoReceberAposVencimento });
                    boleto.Carteira = boletoCrea.Convenio.NumeroCarteira.ToString();
                    boleto.VariacaoCarteira = boletoCrea.Convenio.Digito.ToString();
                    break;
                case EBanco.CAIXA_ECONOMICA_FEDERAL:
                    boleto.NossoNumero = boletoCrea.NossoNumeroImpressao.Substring(0, 17);
                    boleto.EspecieDocumento = new EspecieDocumento_Caixa { Codigo = codigoEspecieDocumentoBanco, Especie = especieDocumentoBanco, Sigla = siglaEspecieDocumentoBanco, Banco = banco };
                    boleto.Instrucoes.Add(new Instrucao_Caixa(naoReceberAposNDias) { QuantidadeDias = quantidadeDeDiasVencer, Descricao = mensagemNaoReceberAposVencimento });
                    break;
            }

            if (!string.IsNullOrEmpty(boletoCrea.MensagemCriteriosCobranca))
            {
                foreach (var msg in boletoCrea.MensagemCriteriosCobranca.Split('|'))
                {
                    var descricao = $"Cobrança(s): {msg}";

                    switch ((EBanco)boletoCrea.BeneficiarioContaBancaria.BancoID)
                    {
                        case EBanco.BANCO_DO_BRASIL_S__________A__________:
                            boleto.Instrucoes.Add(new Instrucao_BancoBrasil { Descricao = descricao });
                            break;
                        case EBanco.CAIXA_ECONOMICA_FEDERAL:
                            boleto.Instrucoes.Add(new Instrucao_Caixa { Descricao = descricao });
                            break;
                    }
                }
            }

            if (string.IsNullOrEmpty(boletoCrea.Mensagem)) return;
            {
                foreach (var msg in boletoCrea.Mensagem.Split('|'))
                {
                    switch ((EBanco)boletoCrea.BeneficiarioContaBancaria.BancoID)
                    {
                        case EBanco.BANCO_DO_BRASIL_S__________A__________:
                            boleto.Instrucoes.Add(new Instrucao_BancoBrasil { Descricao = msg });
                            break;
                        case EBanco.CAIXA_ECONOMICA_FEDERAL:
                            boleto.Instrucoes.Add(new Instrucao_Caixa { Descricao = msg });
                            break;
                    }
                }
            }
        }
    }
}