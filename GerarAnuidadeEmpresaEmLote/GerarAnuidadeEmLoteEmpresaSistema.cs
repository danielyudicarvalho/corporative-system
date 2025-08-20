namespace GerarAnuidadeEmLoteEmpresaSistema
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.Interfaces.Modules.Financeiro.TituloFinanceiro;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Financeiro;
    using GerarAnuidadeEmLote;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal class GerarAnuidadeEmLoteEmpresaSistema : GerarAnuidadeEmLote
    {
        static void Main(string[] args)
        {
            Console.WriteLine(HorarioInicio());

            try
            {
                GerarAnuidadeEmpresa();
            }
            catch (Exception e)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var logger = Container.GetInstance<ILogger>();
                    logger.Error(e);
                }
                Console.WriteLine("Erro ao processar anuidade!");
            }
            Console.WriteLine(HorarioTermino());
            Console.ReadLine();
        }

        private static void GerarAnuidadeEmpresa()
        {
            UltimoIdProcessado = 0;
            while (UltimoIdProcessado >= 0)
            {
                var anuidades = new List<KeyValuePair<int, Titulo>>();

                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var empresaSistemaApp = Container.GetInstance<IEmpresaSistemaApplication>();
                    var empresas = empresaSistemaApp.ObterTodasGeracaoAnuidade(Exercicio, UltimoIdProcessado, QuantidadeMaximaDeRegistros).ToList();

                    UltimoIdProcessado = empresas.Any() ? empresas.Max(x => x.PessoaID) : -1;
                    if (UltimoIdProcessado < 0) continue;

                    ProcessarGerarAnuidadeEmpresa(empresas, ref anuidades);
                    if (!anuidades.Any()) continue;
                }

                if (anuidades.Any(x => !x.Value.EhValido))
                    GravarLog(anuidades);

                if (anuidades.Any(x => x.Value.EhValido))
                    GerarAnuidadeEmpresa(anuidades);
            }

            Console.WriteLine($"Total de empresas processadas: {TotalProcessados}!");
        }
        private static void ProcessarGerarAnuidadeEmpresa(List<EmpresaSistema> empresas, ref List<KeyValuePair<int, Titulo>> anuidades)
        {
            var geraAnuidadeEmpresaApp = Container.GetInstance<IGeraAnuidadeEmpresaApplication>();
            var tituloApp = Container.GetInstance<ITituloFinanceiroApplication>();

            Console.WriteLine(Environment.NewLine);
            Console.WriteLine($"Processando {empresas.Count} anuidades de empresas!");
            foreach (var empresaSistema in empresas)
            {
                empresaSistema.UsuarioLogado = UsuarioLogado;
                geraAnuidadeEmpresaApp.GerarAnuidadeIndividualAutomatica(empresaSistema, Exercicio, UsuarioLogado);
                anuidades.Add(new KeyValuePair<int, Titulo>(empresaSistema.PessoaID, geraAnuidadeEmpresaApp.Entidade));
            }
            Console.WriteLine($"Fim do processamento das {empresas.Count} anuidades de empresas!");

            if (anuidades.All(p => p.Value.EhValido))
            {
                var inseriu = tituloApp.InserirEmLote(anuidades.Select(x => x.Value).ToList());
                Console.WriteLine($"Inseriu anuidades: {inseriu.SimNao()}, Total:{anuidades.Count(x => x.Value.EhValido)}!");
                anuidades.Clear();
            }

            TotalProcessados += anuidades.Count;
        }
        private static void GerarAnuidadeEmpresa(List<KeyValuePair<int, Titulo>> anuidades)
        {
            var idsEmpresas = anuidades.Where(x => x.Value.EhValido).Select(x => x.Value.PessoaID).ToList();
            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var geraAnuidadeEmpresaApp = Container.GetInstance<IGeraAnuidadeEmpresaApplication>();
                var empresaSistemaApp = Container.GetInstance<IEmpresaSistemaApplication>();
                var tituloApp = Container.GetInstance<ITituloFinanceiroApplication>();
                var empresasValidas = empresaSistemaApp.ObterPorIds(idsEmpresas);
                var anuidadesGerar = new List<Titulo>();

                Console.WriteLine($"Processando {empresasValidas.Count()} anuidades de empresas!");
                foreach (var empresaSistema in empresasValidas)
                {
                    empresaSistema.UsuarioLogado = UsuarioLogado;
                    geraAnuidadeEmpresaApp.GerarAnuidadeIndividualAutomatica(empresaSistema, Exercicio, UsuarioLogado);
                    anuidadesGerar.Add(geraAnuidadeEmpresaApp.Entidade);
                }
                Console.WriteLine($"Fim do processamento das {empresasValidas.Count()} anuidades de empresas!");

                if (!anuidadesGerar.All(p => p.EhValido)) return;

                var inseriu = tituloApp.InserirEmLote(anuidadesGerar);
                Console.WriteLine($"Inseriu anuidades: {inseriu.SimNao()}, Total:{anuidadesGerar.Count(x => x.EhValido)}!");
            }
        }
    }
}