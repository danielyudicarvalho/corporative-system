namespace Wcf.Fiscalizacao.Cadastro
{
    using Application.Interfaces.Modules.Fiscalizacao.Cadastro;
    using Architecture;
    using AutoMapper;
    using Commons.Log;
    using Commons.Util;
    using DataContract.Fiscalizacao.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using System.Collections.Generic;
    using Exception = System.Exception;

    public class CadastroFiscalizacaoService : ServicoBase, ICadastroFiscalizacaoService
    {
        private const string tagServico = "CadastroFiscalizacaoService";
        private readonly IMotivoFiscalizacaoApplication _motivoFiscalizacaoApp;
        private readonly IAtividadeFiscalizadaApplication _atividadeFiscalizadaApp;
        private readonly IFaseExecucaoFiscalizacaoApplication _faseExecucaoFiscalizacaoApp;

        public CadastroFiscalizacaoService(IMotivoFiscalizacaoApplication motivoFiscalizacaoApp, IAtividadeFiscalizadaApplication atividadeFiscalizadaApp, IFaseExecucaoFiscalizacaoApplication faseExecucaoFiscalizacaoApp)
        {
            _motivoFiscalizacaoApp = motivoFiscalizacaoApp;
            _atividadeFiscalizadaApp = atividadeFiscalizadaApp;
            _faseExecucaoFiscalizacaoApp = faseExecucaoFiscalizacaoApp;
        }

        public IEnumerable<MotivoFiscalizacao> ObterMotivos(string sysKey, string tipoID)
        {
            //http://localhost:56016/Fiscalizacao/Cadastro/CadastroFiscalizacaoService.svc/ObterMotivos/json?sysKey=4AC8E05199124D208C3E886BD51D9624&tipoID=529

            try
            {
                if (ValidarSysKey(tagServico, sysKey))
                {
                    tipoID = tipoID.SoNumeros() ?? "0";
                    int empresaID = int.Parse(tipoID);

                    return Mapper.Map<IEnumerable<MotivoFiscalizacao>>(_motivoFiscalizacaoApp.ObterAtivosPorTipo((ETipoMotivoFiscalizacao)empresaID));
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return null;
        }

        public IEnumerable<AtividadeFiscalizada> ObterAtividades(string sysKey)
        {
            //http://localhost:56016/Fiscalizacao/Cadastro/CadastroFiscalizacaoService.svc/ObterAtividades/json?sysKey=4AC8E05199124D208C3E886BD51D9624
            try
            {
                if (ValidarSysKey(tagServico, sysKey)) return Mapper.Map<IEnumerable<AtividadeFiscalizada>>(_atividadeFiscalizadaApp.ObterAtivas());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return null;
        }

        public IEnumerable<FaseExecucaoFiscalizacao> ObterFases(string sysKey)
        {
            try
            {
                if (ValidarSysKey(tagServico, sysKey)) return Mapper.Map<IEnumerable<FaseExecucaoFiscalizacao>>(_faseExecucaoFiscalizacaoApp.ObterAtivos());
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
            }

            return null;
        }
    }
}