namespace EnviarSituacaoProfissionalAoConfea
{
    using Application.AutoMapper;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Log;
    using CrossCutting.Logic;
    using Domain.Logic.ConstantTypes;
    using EnviaSituacaoProfissionalConfeaService;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Configuration;
    using System.Linq;

    class Program
    {
        private static readonly Container Container = new Container();
        private static string _chaveDeAcesso => ConfigurationManager.AppSettings["ChaveDeAcessoConfea"];

        static Program()
        {
            Container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(Container);
            Container.Verify();
            AutomapperConfiguracao.CriaMapeamentos();
        }

        static void Main(string[] args)
        {
            try
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var profissionalSistemaSituacaoApp = Container.GetInstance<IProfissionalSistemaSituacaoConfeaApplication>();
                    var profissionais = profissionalSistemaSituacaoApp.ObterParaTransmissaoPorSituacaoEMotivo(ESituacaoProfissionalSistema.INATIVO, EMotivoSituacaoProfissionalSistema.CONSELHO_TÉCNICO);
                    var service = new EnviaSituacaoProfissionalConfeaClient();

                    foreach (var viewModel in profissionais.Where(x => x.RegistroNacionalProfissional.Substring(0, 2).Equals("13") && x.DataUltimoMovimentoProfissional.HasValue))
                    {
                        service.EnviarPorProfissionalSistema(_chaveDeAcesso, viewModel.PessoaID);
                    }

                    foreach (var viewModel in profissionais.Where(x => x.DataUltimoMovimentoProfissional.HasValue))
                    {
                        service.ReceberPorProfissionalSistema(_chaveDeAcesso, viewModel.PessoaID);
                    }
                }
            }
            catch (Exception e)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var logger = Container.GetInstance<ILogger>();
                    logger.Error(e);
                }
                Console.WriteLine("Erro ao processar o envio das situações!");
            }
        }
    }
}