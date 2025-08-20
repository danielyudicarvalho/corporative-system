namespace BaixarArquivoRetornoCaixa
{
    using Application.AutoMapper;
    using Commons.Log;
    using System;
    using System.ServiceProcess;

    public class Program
    {
        private static readonly ILogger Logger;

        static Program()
        {
            AutomapperConfiguracao.CriaMapeamentos();
            Logger = new NLogLogger();
        }

        static void Main()
        {
            try
            {
                //new ServicoBaixarArquivoRetornoCaixa(Logger).OnDebug();
                //return;

                var servicesToRun = new ServiceBase[]
                {
                    new ServicoBaixarArquivoRetornoCaixa(Logger)
                };
                ServiceBase.Run(servicesToRun);
            }
            catch (Exception e)
            {
                Logger.Error(e);
            }
        }
    }
}