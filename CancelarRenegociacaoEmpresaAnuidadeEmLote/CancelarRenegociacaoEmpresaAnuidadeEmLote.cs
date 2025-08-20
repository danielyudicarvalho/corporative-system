namespace CancelarRenegociacaoEmpresaAnuidadeEmLote
{
    using Application.Interfaces.Modules.Anuidade;
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Commons.Log;
    using GerarAnuidadeEmLote;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal class CancelarRenegociacaoEmpresaAnuidadeEmLote : GerarAnuidadeEmLote
    {
        static void Main(string[] args)
        {
            Console.WriteLine(HorarioInicio());

            try
            {
                CancelarRenegociacoesEmpresaSistema();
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

        private static void CancelarRenegociacoesEmpresaSistema()
        {
            var idsTituloAnuidade = new List<int>();
            int total;
            var totalEmpresa = 0;

            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var anuidadeEmpresaApp = Container.GetInstance<IAnuidadeEmpresaApplication>();
                var anuidades = anuidadeEmpresaApp.ObterAnuidadesComTituloRenegociacaoParaCancelamento(DataLimiteCancelamentoRenegociacao);
                total = anuidades.Count;
                idsTituloAnuidade.AddRange(anuidades.Select(x => x.TituloID));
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
                        totalEmpresa++;
                        Console.WriteLine($"Total anuidades empresas {totalEmpresa} canceladas de um total de: {total}");
                    }

                    total--;
                }
            }
        }
    }
}