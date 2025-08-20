namespace Wcf.Financeiro.Boleto
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Application.ViewModel.Financeiro.Boleto.WbsBancos;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Autenticacao;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Autenticacao;
    using Interface;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Xml;
    using System.Xml.Serialization;

    public class TransmitirBoletoCaixaService : BaseBoletoCaixaService, ITransmitirBoletoCaixaService
    {
        public TransmitirBoletoCaixaService(ITransmitirBoletoApplication transmitirBoletoCaixaApp, ILogger logger, IUsuarioWbsApplication usuarioWbsApp) : base(transmitirBoletoCaixaApp, logger, usuarioWbsApp)
        {
        }

        public void TransmitirBoletos(string chaveAcesso)
        {
            try
            {
                if (!ValidarChaveAcessoEUrl(chaveAcesso)) return;

                TransmitirBoletoApp.DesmarcarBoletosTravadosEmTransmissao(EBanco.CAIXA_ECONOMICA_FEDERAL);

                var boletos = TransmitirBoletoApp.ObterBoletosAguardandoTransmissao(new TransmissaoBoletoBancoViewModel { OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Incluir,EBanco = EBancoFiltroPesquisa.CAIXA_ECONOMICA_FEDERAL, Quantidade = 30});

                if (!TransmitirBoletoApp.MarcarParaEmTransmissao(boletos)) return;

                boletos.ForEach(b => Transmitir(b, UsuarioLogado, EOperacao.INCLUIR));
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
        }

        public bool TransmitirBoleto(int boletoID, int usuarioID, string chaveAcesso)
        {
            try
            {
                if (!ValidarChaveAcessoEUrl(chaveAcesso)) return false;

                var BoletoWbsBancoViewModel = TransmitirBoletoApp.ObterBoletoPendenteAguardandoTransmissao(boletoID,EBanco.CAIXA_ECONOMICA_FEDERAL);
                if (!BoletoWbsBancoViewModel.EhValido) return false;

                if (!TransmitirBoletoApp.MarcarParaEmTransmissao(new List<BoletoWbsBancoViewModel> { BoletoWbsBancoViewModel })) return false;

                UsuarioLogado.UsuarioID = usuarioID;
                var boletoViewModel = Transmitir(BoletoWbsBancoViewModel, UsuarioLogado, EOperacao.INCLUIR);
                return boletoViewModel.Transmitiu;
            }
            catch (Exception e)
            {
                Logger.Error(e);
                return false;
            }
        }

        public void TransmitirBoletosSegundaVia(string chaveAcesso)
        {
            try
            {
                if (!ValidarChaveAcessoEUrl(chaveAcesso)) return;

                var boletos = TransmitirBoletoApp.ObterBoletosAguardandoTransmissao(new TransmissaoBoletoBancoViewModel { OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Alterar,EBanco =  EBancoFiltroPesquisa.CAIXA_ECONOMICA_FEDERAL});

                if (boletos == null || !boletos.Any()) return;

                if (!TransmitirBoletoApp.MarcarParaEmTransmissao(boletos)) return;

                boletos.ForEach(b => Transmitir(b, UsuarioLogado, EOperacao.ALTERAR));
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
        }

        public bool TransmitirBoletoSegundaVia(int boletoID, int usuarioID, string chaveAcesso)
        {
            try
            {
                if (!ValidarChaveAcessoEUrl(chaveAcesso)) return false;

                var boletos = TransmitirBoletoApp.ObterBoletosAguardandoTransmissao(new TransmissaoBoletoBancoViewModel
                {
                    OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Alterar,
                    BoletoID = boletoID,
                    EBanco = EBancoFiltroPesquisa.CAIXA_ECONOMICA_FEDERAL
                });

                if (boletos == null || !boletos.Any()) return false;

                if (!TransmitirBoletoApp.MarcarParaEmTransmissao(boletos)) return false;

                UsuarioLogado.UsuarioID = usuarioID;
                var BoletoWbsBancoViewModel = boletos.First();
                var viewModel = Transmitir(BoletoWbsBancoViewModel, UsuarioLogado, EOperacao.ALTERAR);
                return viewModel.Transmitiu;
            }
            catch (Exception e)
            {
                Logger.Error(e);
                return false;
            }
        }

        public void TransmitirBoletosCancelados(string chaveAcesso)
        {
            try
            {
                if (!ValidarChaveAcessoEUrl(chaveAcesso)) return;

                TransmitirBoletoApp.DesmarcarBoletosTravadosEmTransmissao(EBanco.CAIXA_ECONOMICA_FEDERAL);

                var boletos = TransmitirBoletoApp.ObterBoletosAguardandoTransmissao(new TransmissaoBoletoBancoViewModel
                {
                    OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Cancelar,
                    EBanco = EBancoFiltroPesquisa.CAIXA_ECONOMICA_FEDERAL,
                    Quantidade = 30
                });

                if (boletos == null || !boletos.Any()) return;

                if (!TransmitirBoletoApp.MarcarParaEmTransmissao(boletos)) return;

                boletos.ForEach(b => Transmitir(b, UsuarioLogado, EOperacao.CANCELAR));
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
        }

        public bool TransmitirBoletoCancelado(int boletoID, int usuarioID, string chaveAcesso)
        {
            try
            {
                if (!ValidarChaveAcessoEUrl(chaveAcesso)) return false;

                var boletos = TransmitirBoletoApp.ObterBoletosAguardandoTransmissao(new TransmissaoBoletoBancoViewModel
                    {
                        OperacaoTransmissaoBoleto = EOperacaoTransmissaoBoletoBanco.Cancelar,
                        EBanco = EBancoFiltroPesquisa.CAIXA_ECONOMICA_FEDERAL,
                        BoletoID = boletoID
                    });

                if (boletos == null || !boletos.Any()) return false;

                if (!TransmitirBoletoApp.MarcarParaEmTransmissao(boletos)) return false;

                UsuarioLogado.UsuarioID = usuarioID;
                var BoletoWbsBancoViewModel = boletos.First();
                var viewModel = Transmitir(BoletoWbsBancoViewModel, UsuarioLogado, EOperacao.CANCELAR);
                return viewModel.Transmitiu;
            }
            catch (Exception e)
            {
                Logger.Error(e);
                return false;
            }
        }

        public string ConsultarBoletoCaixa(string chaveAcesso, string nossoNumero)
        {
            try
            {
                var retorno = UsuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, "TransmitirBoletos");
                if (!retorno.EhValido)
                {
                    Logger.Error(retorno.ObterMensagensPorExtenso());
                    retorno.ObterMensagensPorExtenso();
                }

                var BoletoWbsBancoViewModel = TransmitirBoletoApp.ObterBoletoPorNossoNumero(nossoNumero);

                if (BoletoWbsBancoViewModel == null) return "Boleto não encontrado!";

                BoletoWbsBancoViewModel.Valor = 0;
                BoletoWbsBancoViewModel.DataVencimento = DateTime.MinValue;

                var soapEnvelopeXml = CreateSoapEnvelope(BoletoWbsBancoViewModel, EOperacao.MANUTENÇÃO);
                var webRequest = CreateWebRequest("http://caixa.gov.br/sibar/consulta_cobranca_bancaria/boleto/NewOperation", true);
                InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);
                var asyncResult = webRequest.BeginGetResponse(null, null);
                asyncResult.AsyncWaitHandle.WaitOne();

                using (var webResponse = webRequest.EndGetResponse(asyncResult))
                {
                    var stream = webResponse.GetResponseStream();

                    if (stream == null) return string.Empty;

                    using (var rd = new StreamReader(stream))
                    {
                        return rd.ReadToEnd();
                    }
                }
            }
            catch (Exception e)
            {
                Logger.Error(e);
                return e.Message;
            }
        }

        private BoletoWbsBancoViewModel Transmitir(BoletoWbsBancoViewModel BoletoWbsBancoViewModel, UsuarioLogado usuarioLogado, EOperacao operacao)
        {
            var action = string.Empty;

            switch (operacao)
            {
                case EOperacao.ALTERAR:
                    action = "AlteraBoleto";
                    break;
                case EOperacao.CANCELAR:
                    action = "BaixaBoleto";
                    BoletoWbsBancoViewModel.Valor = 0;
                    BoletoWbsBancoViewModel.DataVencimento = DateTime.MinValue;
                    break;
                case EOperacao.INCLUIR:
                    action = "IncluiBoleto";
                    break;

            }

            XmlDocument soapEnvelopeXml;
            try
            {
                soapEnvelopeXml = CreateSoapEnvelope(BoletoWbsBancoViewModel, operacao);
            }
            catch (Exception e)
            {
                Logger.Error(e);
                BoletoWbsBancoViewModel.Transmitiu = false;
                BoletoWbsBancoViewModel.AdicionarQuebraDeRegra($"Não foi possível gerar o xml para a transmissão do boleto {BoletoWbsBancoViewModel.NossoNumero}!");
                TransmitirBoletoApp.GravarLogBoleto(BoletoWbsBancoViewModel, usuarioLogado);
                return BoletoWbsBancoViewModel;
            }

            StreamReader resposta;
            try
            {
                var webRequest = CreateWebRequest(action);
                InsertSoapEnvelopeIntoWebRequest(soapEnvelopeXml, webRequest);
                var asyncResult = webRequest.BeginGetResponse(null, null);
                asyncResult.AsyncWaitHandle.WaitOne();
                var webResponse = webRequest.EndGetResponse(asyncResult);
                resposta = new StreamReader(webResponse.GetResponseStream());

                //Para verificar erro no xml
                //string linha;
                //string linhas = "";
                //while ((linha = resposta.ReadLine()) != null)
                //{
                //    linhas += linha;
                //}

            }
            catch (Exception e)
            {
                Logger.Error(e);
                BoletoWbsBancoViewModel.Transmitiu = false;
                BoletoWbsBancoViewModel.AdicionarQuebraDeRegra($"Não foi possível realizar a comunicação com o sistema da caixa para o boleto {BoletoWbsBancoViewModel.NossoNumero}!");
                TransmitirBoletoApp.GravarLogBoleto(BoletoWbsBancoViewModel, usuarioLogado);
                return BoletoWbsBancoViewModel;
            }

            Envelope retornoBoletoWbs;
            try
            {
                var serializer = new XmlSerializer(typeof(Envelope));
                retornoBoletoWbs = (Envelope)serializer.Deserialize(resposta);
            }
            catch (Exception e)
            {
                Logger.Error(e);
                BoletoWbsBancoViewModel.Transmitiu = false;
                BoletoWbsBancoViewModel.AdicionarQuebraDeRegra($"Não foi possível ler a resposta do sistema da caixa para o boleto {BoletoWbsBancoViewModel.NossoNumero}!");
                TransmitirBoletoApp.GravarLogBoleto(BoletoWbsBancoViewModel, usuarioLogado);
                return BoletoWbsBancoViewModel;
            }

            var boletoViewModel = TransmitirBoletoApp.Transmitir(retornoBoletoWbs, usuarioLogado, operacao, BoletoWbsBancoViewModel.BoletoID);
            BoletoWbsBancoViewModel.Transmitiu = boletoViewModel.EhValido && (operacao == EOperacao.INCLUIR && boletoViewModel.DataTransmissaoCaixa.HasValue
                || operacao == EOperacao.ALTERAR && boletoViewModel.DataAlteracaoCaixa.HasValue || operacao == EOperacao.CANCELAR && boletoViewModel.DataCancelamentoCaixa.HasValue);

            return BoletoWbsBancoViewModel;
        }
        private bool ValidarChaveAcessoEUrl(string chaveAcesso)
        {
            var retorno = UsuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, UrlAcessoWbsCrea);

            if (!retorno.EhValido)
                Logger.Error(retorno.ObterMensagensPorExtenso());

            return retorno.EhValido;
        }
    }
}