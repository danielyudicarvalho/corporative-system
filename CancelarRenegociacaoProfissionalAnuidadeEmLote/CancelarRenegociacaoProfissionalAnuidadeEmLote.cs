namespace CancelarRenegociacaoProfissionalAnuidadeEmLote
{
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Commons.Log;
    using GerarAnuidadeEmLote;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal class CancelarRenegociacaoProfissionalAnuidadeEmLote : GerarAnuidadeEmLote
    {
        static void Main(string[] args)
        {
            Console.WriteLine(HorarioInicio());

            try
            {
                CancelarRenegociacoesProfissionalSistema();
            }
            catch (Exception e)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var logger = Container.GetInstance<ILogger>();
                    logger.Error(e);
                }
                Console.WriteLine("Erro ao cancelar as renegociações!");
            }

            Console.WriteLine(HorarioTermino());
            Console.ReadLine();
        }

        private static void CancelarRenegociacoesProfissionalSistema()
        {
            var idsTituloAnuidade = new List<int>();
            int total;
            var totalProf = 0;

            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var anuidadeProfissionalApp = Container.GetInstance<IAnuidadeProfissionalApplication>();
                var anuidadesProfissional = anuidadeProfissionalApp.ObterAnuidadesCancelamentoComTituloRenegociacaoParaCancelamento(DataLimiteCancelamentoRenegociacao);
                total = anuidadesProfissional.Count;
                idsTituloAnuidade.AddRange(anuidadesProfissional.Select(x => x.TituloID ?? 0));
                Console.WriteLine($"Total {total}");
            }

            foreach (var tituloID in idsTituloAnuidade)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var renegociacaoAnuidadeApp = Container.GetInstance<IRenegociacaoAnuidadeApplication>();

                    renegociacaoAnuidadeApp.CancelarRenegociacao(tituloID, UsuarioLogado);
                    if (renegociacaoAnuidadeApp.Entidade.EhValido)
                    {
                        totalProf++;
                        Console.WriteLine($"Total anuidade profissional {totalProf} canceladas de um total de: {total}");
                    }

                    total--;
                }
            }
        }
    }
}