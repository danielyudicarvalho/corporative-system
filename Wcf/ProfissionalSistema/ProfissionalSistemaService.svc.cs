namespace Wcf.ProfissionalSistema
{
    using Application.Interfaces.Modules.Autenticacao;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Architecture;
    using AutoMapper;
    using Commons.Log;
    using Commons.Util;
    using DataContract.ProfissionalSistema;
    using Domain.Logic.ConstantTypes.Cadastro;
    using System;
    using System.Collections.Generic;
    using Application.ViewModel.Autenticacao.Wbs;
    public class ProfissionalSistemaService : ServicoBase, IProfissionalSistemaService
    {
        private const string tagServico = "ProfissionalSistemaService";
        private readonly IProfissionalSistemaApplication profissionalSistemaApp;
        private readonly IProfissionalSistemaJsonSincronizacaoMobileApplication profissionalSistemaJsonSincronizacaoMobileApp;
        private readonly IUsuarioWbsApplication usuarioWbsApp;
        private IWbsLogAcessoApplication logAcessoApp;

        public ProfissionalSistemaService(IProfissionalSistemaApplication profissionalSistemaApp,
            IUsuarioWbsApplication usuarioWbsApp,
            IProfissionalSistemaJsonSincronizacaoMobileApplication profissionalSistemaJsonSincronizacaoMobileApp, IWbsLogAcessoApplication logAcessoApp)
        {
            this.profissionalSistemaApp = profissionalSistemaApp;
            this.usuarioWbsApp = usuarioWbsApp;
            this.profissionalSistemaJsonSincronizacaoMobileApp = profissionalSistemaJsonSincronizacaoMobileApp;
            this.logAcessoApp = logAcessoApp;
        }

        public RetornoProfissionalMobile ObterTotalProfissionais(string sysKey)
        {
            var retorno = new RetornoProfissionalMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.TotalDeRegistros = profissionalSistemaJsonSincronizacaoMobileApp.ObterTotalProfissionaisSincronizacaoMobile();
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

        public RetornoProfissionalMobile ObterProfissionaisV2(string sysKey, string profissionalSistemaGerencialJsonID)
        {
            var retorno = new RetornoProfissionalMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                    return retorno;
                }

                retorno.ProfissionaisV2 = profissionalSistemaJsonSincronizacaoMobileApp.ObterProfissionaisSincronizacaoMobile(QuantidadeRegistrosConsultaMobile, profissionalSistemaGerencialJsonID.StrToInt32());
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

        public RetornoProfissionalMobile ObterProfissionais(string sysKey, string id)
        {
            var retorno = new RetornoProfissionalMobile();

            try
            {
                if (!ValidarSysKey(tagServico, sysKey))
                {
                    retorno.Mensagem = Mensagem;
                    retorno.EhValido = false;
                }
                else
                {
                    id = id.SoNumeros() ?? "0";
                    var profID = int.Parse(id);

                    retorno.TotalDeRegistros = profissionalSistemaApp.ObterTotalDeProfissionaisComIdMaiorQue(profID);
                    retorno.Profissionais = Mapper.Map<List<ProfissionalSistemaMobile>>(profissionalSistemaApp.ObterProfissionaisComIdMaiorQue(profID, QuantidadeRegistrosConsultaMobile));
                }
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retorno.Mensagem = "Falha no Web Service!";
                retorno.EhValido = false;
            }

            return retorno;
        }

        public RetornoProfissionalParaEmissaoDeReceita ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(string chaveAcesso, string cpf)
        {
            RetornoProfissionalParaEmissaoDeReceita retornoProfissional;

            try
            {
                logAcessoApp.Inserir(new WbsLogAcessoViewModel(chaveAcesso, ObterUrl(), ObterIP(), cpf));

                retornoProfissional = ValidarChaveAcessoEUrl(chaveAcesso, "ObterProfissionalValidoParaEmissaoDeReceitaPorCpf");
                if (!retornoProfissional.EhValido) return retornoProfissional;

                var profissional = profissionalSistemaApp.ObterProfissionalValidoParaEmissaoDeReceitaPorCpf(cpf);
                retornoProfissional = Mapper.Map<RetornoProfissionalParaEmissaoDeReceita>(profissional);
                retornoProfissional.Mensagem = profissional.ObterMensagensPorExtenso();
                return retornoProfissional;

            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retornoProfissional = new RetornoProfissionalParaEmissaoDeReceita();
                retornoProfissional.AdicionarQuebraDeRegra("Não foi possível obter o profissional!");
                return retornoProfissional;
            }
        }

        public RetornoProfissionalParaEmissaoDeReceita ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(string chaveAcesso, EUF ufRegistro, string numeroRegistro)
        {
            RetornoProfissionalParaEmissaoDeReceita retornoProfissional;

            try
            {
                logAcessoApp.Inserir(new WbsLogAcessoViewModel(chaveAcesso, ObterUrl(), ObterIP(),$"ufRegistro: {ufRegistro} | numeroRegistro {numeroRegistro}" ));
                retornoProfissional = ValidarChaveAcessoEUrl(chaveAcesso, "ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro");
                if (!retornoProfissional.EhValido) return retornoProfissional;

                var profissional = profissionalSistemaApp.ObterProfissionalValidoParaEmissaoDeReceitaPorNumeroDeRegistro(ufRegistro, numeroRegistro);
                retornoProfissional = Mapper.Map<RetornoProfissionalParaEmissaoDeReceita>(profissional);
                retornoProfissional.Mensagem = profissional.ObterMensagensPorExtenso();
                return retornoProfissional;
            }
            catch (Exception ex)
            {
                new NLogLogger().Error(ex);
                retornoProfissional = new RetornoProfissionalParaEmissaoDeReceita();
                retornoProfissional.AdicionarQuebraDeRegra("Não foi possível obter o profissional!");
                return retornoProfissional;
            }

        }

        private RetornoProfissionalParaEmissaoDeReceita ValidarChaveAcessoEUrl(string chaveAcesso, string url)
        {
            var retornoProfissional = new RetornoProfissionalParaEmissaoDeReceita();

            var retorno = usuarioWbsApp.ValidarChaveAcessoEUrl(chaveAcesso, url);
            if (retorno.EhValido) return retornoProfissional;

            retornoProfissional.EhValido = false;
            retornoProfissional.Mensagem = retorno.ObterMensagensPorExtenso();
            return retornoProfissional;
        }
    }
}