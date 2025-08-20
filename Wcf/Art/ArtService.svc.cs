namespace Wcf.Art
{
    using Application.Interfaces.Modules.Art;
    using Architecture;
    using AutoMapper;
    using Commons.Log;
    using Commons.Util;
    using DataContract.Art;
    using System;
    using System.Collections.Generic;

    public class ArtService : ServicoBase, IArtService
    {
        private const string tagServico = "ArtService";
        private readonly IArtJsonSincronizacaoMobileApplication _artJsonSincronizacaoMobileApp;
        private readonly IUnidadeAtividadeArtApplication _unidadeAtividadeArtApp;

        public ArtService(IUnidadeAtividadeArtApplication unidadeAtividadeArtApp, IArtJsonSincronizacaoMobileApplication artJsonSincronizacaoMobileApp)
        {
            _unidadeAtividadeArtApp = unidadeAtividadeArtApp;
            _artJsonSincronizacaoMobileApp = artJsonSincronizacaoMobileApp;
        }

        public RetornoArtMobile ObterArts(string sysKey, string artJsonSincronizacaoMobileID, string municipioID)
        {
            var retorno = new RetornoArtMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.Arts = _artJsonSincronizacaoMobileApp.ObterArtsSincronizacaoMobile(municipioID.StrToInt32(), QuantidadeRegistrosConsultaMobile, artJsonSincronizacaoMobileID.StrToInt32());
                return retorno;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno.Mensagem = "Falha no Web Service!";
                retorno.EhValido = false;
                return retorno;
            }
        }

        public RetornoArtMobile ObterTotalArts(string sysKey, string municipioID)
        {
            var retorno = new RetornoArtMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.TotalDeRegistros = _artJsonSincronizacaoMobileApp.ObterTotalArtsSincronizacaoMobile(municipioID.StrToInt32());
                return retorno;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno.Mensagem = "Falha no Web Service!";
                retorno.EhValido = false;
                return retorno;
            }
        }

        public RetornoArtMobile ObterArtsMultiplaMensal(string sysKey, string artJsonSincronizacaoMobileID)
        {
            var retorno = new RetornoArtMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.Arts = _artJsonSincronizacaoMobileApp.ObterArtsMultiplaMensalSincronizacaoMobile(QuantidadeRegistrosConsultaMobile, artJsonSincronizacaoMobileID.StrToInt32());
                return retorno;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno.Mensagem = "Falha no Web Service!";
                retorno.EhValido = false;
                return retorno;
            }
        }

        public RetornoArtMobile ObterTotalArtsMultiplaMensal(string sysKey)
        {
            var retorno = new RetornoArtMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.TotalDeRegistros = _artJsonSincronizacaoMobileApp.ObterTotalArtsMultiplaMensalSincronizacaoMobile();
                return retorno;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno.Mensagem = "Falha no Web Service!";
                retorno.EhValido = false;
                return retorno;
            }
        }

        public IEnumerable<UnidadeMedidaArt> ObterUnidadesDeMedidas(string sysKey)
        {
            try
            {
                if (ValidarSysKey(tagServico, sysKey))
                    return Mapper.Map<IEnumerable<UnidadeMedidaArt>>(_unidadeAtividadeArtApp.ObterUnidadesAtivas());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return null;
        }
    }
}