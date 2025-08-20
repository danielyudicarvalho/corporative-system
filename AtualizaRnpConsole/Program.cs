namespace AtualizaRnpConsole
{
    using Application.AutoMapper;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Log;
    using Commons.Util;
    using CrossCutting.Logic;
    using Domain.Logic.ConstantTypes.Cadastro;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Configuration;
    using WcfRnpProfissional;
    using static System.DateTime;

    class Program
    {
        private static readonly Container Container = new Container();
        private static string ChaveDeAcesso => ConfigurationManager.AppSettings["ChaveDeAcessoConfea"];

        static Program()
        {
            Container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(Container);
            Container.Verify();
            AutomapperConfiguracao.CriaMapeamentos();
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Now);

            try
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var profissionalSistemaSituacaoApp = Container.GetInstance<IProfissionalSistemaApplication>();

                    foreach (var uf in (EUF[])Enum.GetValues(typeof(EUF)))
                    {
                        Console.WriteLine($"Obtendo profissionais do {uf.Descricao()}!");

                        var profissionais = profissionalSistemaSituacaoApp.ObterProfissionaisAtivosComRNPPorUfDeRegistro(uf);
                        var client = new RnpProfissionalSistemaServiceClient();

                        foreach (var viewModel in profissionais)
                        {
                            Console.WriteLine(client.AtualizarRNPAtivosPorProfissionalID(viewModel.PessoaID, ChaveDeAcesso));
                        }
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

                Console.WriteLine("Erro ao processar a atualização do RNP!");
            }

            Console.WriteLine(Now);
            Console.ReadLine();
        }
    }
}