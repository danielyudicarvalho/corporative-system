namespace Wcf.Cadastro
{
    using Application.Interfaces.Modules.Cadastro;
    using Architecture;
    using AutoMapper;
    using Commons.Log;
    using Commons.Util;
    using DataContract.Cadastro.Municipio;
    using System;
    using System.Collections.Generic;

    public class CadastroService : ServicoBase, ICadastroService
    {
        private const string tagServico = "CadastroService";
        private readonly IMunicipioApplication _municipioApp;

        public CadastroService(IMunicipioApplication municipioApp)
        {
            _municipioApp = municipioApp;
        }

        public IEnumerable<MunicipioMobile> ObterMunicipios(string sysKey, string ufID)
        {
            //http://localhost:56016/Cadastro/CadastroService.svc/ObterMunicipios/json?sysKey=4AC8E05199124D208C3E886BD51D9624&ufid=12

            try
            {
                if (ValidarSysKey(tagServico, sysKey))
                {
                    ufID = ufID.SoNumeros() ?? "0";
                    int id = int.Parse(ufID);

                    return Mapper.Map<IEnumerable<MunicipioMobile>>(_municipioApp.ObterPorUnidadeFederativaID(id));
                }

            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return null;
        }

        public RetornoMunicipioMobile ObterTotalMunicipios(string sysKey)
        {
            var retorno = new RetornoMunicipioMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.TotalDeRegistros = _municipioApp.TotalMunicipiosSincronizacaoMobile();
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

        public RetornoMunicipioMobile ObterMunicipiosV2(string sysKey, string id)
        {
            var retorno = new RetornoMunicipioMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.Municipios = Mapper.Map<List<MunicipioMobile>>(_municipioApp.ObterMunicipiosSincronizacaoMobileComIdMaiorQue(int.Parse(id), QuantidadeRegistrosConsultaMobile));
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
    }
}