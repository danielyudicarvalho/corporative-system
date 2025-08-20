namespace GerarAnuidadeEmLoteProfissionalSistema
{
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Financeiro.TituloFinanceiro;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using GerarAnuidadeEmLote;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    internal partial class GerarAnuidadeEmLoteProfissionalSistema : GerarAnuidadeEmLote
    {
        static void Main(string[] args)
        {
            Console.WriteLine(HorarioInicio());

            try
            {
                //GerarAnuidadeProfissionalNivelTecnico();
                GerarAnuidadeProfissionalNivelSuperior();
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

        private static void ProcessarGerarAnuidadeProfissional(List<ProfissionalSistema> profissionais, ref List<KeyValuePair<int, Titulo>> anuidades, string nivelProfissional)
        {
            var geraAnuidadeProfissionalApp = Container.GetInstance<IGeraAnuidadeProfissionalApplication>();
            var tituloApp = Container.GetInstance<ITituloFinanceiroApplication>();

            Console.WriteLine(Environment.NewLine);
            Console.WriteLine($"Processando {profissionais.Count} anuidades de profissionais nível {nivelProfissional}!");
            foreach (var profissionalSistema in profissionais)
            {
                profissionalSistema.UsuarioLogado = UsuarioLogado;
                geraAnuidadeProfissionalApp.GerarAnuidadeIndividualAutomatica(profissionalSistema, Exercicio, UsuarioLogado);
                anuidades.Add(new KeyValuePair<int, Titulo>(profissionalSistema.PessoaID, geraAnuidadeProfissionalApp.Entidade));
            }
            Console.WriteLine($"Fim do processamento das {profissionais.Count} anuidades de profissionais nível {nivelProfissional}!");

            if (anuidades.All(p => p.Value.EhValido))
            {
                var inseriu = tituloApp.InserirEmLote(anuidades.Select(x => x.Value).ToList());
                Console.WriteLine($"Inseriu anuidades: {inseriu.SimNao()}, Total:{anuidades.Count(x => x.Value.EhValido)}!");
                anuidades.Clear();
            }

            TotalProcessados += anuidades.Count;
        }
        private static void GerarAnuidadeProfissional(List<KeyValuePair<int, Titulo>> anuidades, string nivelProfissional)
        {
            var idsProfissionais = anuidades.Where(x => x.Value.EhValido).Select(x => x.Value.PessoaID).ToList();

            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var profissionalSistemaApp = Container.GetInstance<IProfissionalSistemaApplication>();
                var geraAnuidadeProfissionalApp = Container.GetInstance<IGeraAnuidadeProfissionalApplication>();
                var tituloApp = Container.GetInstance<ITituloFinanceiroApplication>();
                var profissionaisValidos = profissionalSistemaApp.ObterPorIds(idsProfissionais);
                var anuidadesGerar = new List<Titulo>();

                Console.WriteLine($"Processando {profissionaisValidos.Count()} anuidades de profissionais nível {nivelProfissional}!");
                foreach (var profissionalSistema in profissionaisValidos)
                {
                    profissionalSistema.UsuarioLogado = UsuarioLogado;
                    geraAnuidadeProfissionalApp.GerarAnuidadeIndividualAutomatica(profissionalSistema, Exercicio, UsuarioLogado);
                    anuidadesGerar.Add(geraAnuidadeProfissionalApp.Entidade);
                }
                Console.WriteLine($"Fim do processamento das {profissionaisValidos.Count()} anuidades de profissionais nível {nivelProfissional}!");

                if (!anuidadesGerar.All(p => p.EhValido)) return;

                var inseriu = tituloApp.InserirEmLote(anuidadesGerar);
                Console.WriteLine($"Inseriu anuidades: {inseriu.SimNao()}, Total:{anuidadesGerar.Count(x => x.EhValido)}!");
            }
        }
    }
}