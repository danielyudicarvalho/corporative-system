namespace Wcf.EmpresaSistema
{
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Architecture;
    using AutoMapper;
    using Commons.Log;
    using Commons.Util;
    using DataContract.EmpresaSistema;
    using System;
    using System.Collections.Generic;
    using Application.Interfaces.Modules.Autenticacao;
    using Application.ViewModel.Autenticacao.Wbs;
    public class EmpresaSistemaService : ServicoBase, IEmpresaSistemaService
    {
        private const string tagServico = "EmpresaSistemaService";
        private readonly IEmpresaSistemaApplication empresaSistemaApp;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private readonly IWbsLogAcessoApplication logAcessoApp;

        public EmpresaSistemaService(IEmpresaSistemaApplication empresaSistemaApp, IUsuarioWbsApplication usuarioWbsApp, IWbsLogAcessoApplication logAcessoApp)
        {
            this.empresaSistemaApp = empresaSistemaApp;
            this.usuarioWbsApp = usuarioWbsApp;
            this.logAcessoApp = logAcessoApp;
        }

        public RetornoEmpresaMobile ObterTotalEmpresas(string sysKey)
        {
            var retorno = new RetornoEmpresaMobile();

            try
            {
                logAcessoApp.Inserir(new WbsLogAcessoViewModel(sysKey, ObterUrl(), ObterIP(), null));

                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.TotalDeRegistros = empresaSistemaApp.TotalEmpresasSincronizacaoMobile();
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

        public RetornoEmpresaMobile ObterEmpresas(string sysKey, string id)
        {
            var retorno = new RetornoEmpresaMobile();

            try
            {
                logAcessoApp.Inserir(new WbsLogAcessoViewModel(sysKey, ObterUrl(), ObterIP(), id));

                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                id = id.SoNumeros() ?? "0";
                var empresaID = int.Parse(id);
                retorno.TotalDeRegistros = empresaSistemaApp.TotalEmpresasSincronizacaoMobile();
                retorno.Empresas = Mapper.Map<IEnumerable<EmpresaSistemaMobile>>(empresaSistemaApp.ObterEmpresasSincronizacaoMobileComIdMaiorQue(empresaID, QuantidadeRegistrosConsultaMobile));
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

        public RetornoEmpresaConfea ObterTodasEmpresas(string sysKey)
        {
            RetornoEmpresaConfea retorno = new RetornoEmpresaConfea();

            try
            {
                logAcessoApp.Inserir(new WbsLogAcessoViewModel(sysKey, ObterUrl(), ObterIP(), null));

                var usuario = usuarioWbsApp.ValidarChaveAcessoEUrl(sysKey, "EmpresaSistema/EmpresaSistemaService.svc/ObterEmpresas");
                if (!usuario.EhValido)
                {
                    retorno.AdicionarQuebraDeRegra(usuario.ObterMensagensPorExtenso());
                    return retorno;
                }

                retorno.TotalDeRegistros = empresaSistemaApp.TotalEmpresasSincronizacaoMobile();
                retorno.Empresas = Mapper.Map<IEnumerable<EmpresaSistemaConfea>>(empresaSistemaApp.ObterEmpresasSincronizacaoMobileComIdMaiorQue(0, retorno.TotalDeRegistros));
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