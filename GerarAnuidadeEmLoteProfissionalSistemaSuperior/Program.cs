namespace GerarAnuidadeEmLoteProfissionalSistemaSuperior
{
    using Application.AutoMapper;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.Interfaces.Modules.Financeiro;
    using Application.Interfaces.Modules.Financeiro.Anuidade;
    using Application.Interfaces.Modules.Financeiro.Anuidade.Profissional;
    using Commons.Log;
    using Commons.Util;
    using CrossCutting.Logic;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Financeiro;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    class Program
    {
        private static readonly Container Container;
        private static int Exercicio => 2020;
        private static int QuantidadeMaximaDeRegistros => 400;
        private static readonly UsuarioLogado UsuarioLogado;
        private static int _totalProcessados;
        private static int _ultimoIdProcessado;

        static Program()
        {
            UsuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };
            Container = new Container();
            Container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(Container);
            Container.Verify();
            AutomapperConfiguracao.CriaMapeamentos();
        }

        static void Main(string[] args)
        {
            var dataInicio = Now;
            Console.WriteLine($"Iniciado às {dataInicio.Hour}:{dataInicio.Minute}:{dataInicio.Second}!");

            try
            {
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

            var tempo = Now.Subtract(dataInicio);
            Console.WriteLine($"Total de tempo : {(int)tempo.TotalHours}:{tempo.Minutes}:{tempo.Seconds}!");
            Console.ReadLine();
        }

        private static void GerarAnuidadeProfissionalNivelSuperior()
        {
            _ultimoIdProcessado = 0;
            while (_ultimoIdProcessado >= 0)
            {
                var anuidades = new List<KeyValuePair<int, Titulo>>();

                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var profissionalSistemaApp = Container.GetInstance<IProfissionalSistemaApplication>();
                    var profissionais = profissionalSistemaApp.ObterTodosNivelSuperiorGeracaoAnuidadeAutomatica(Exercicio, _ultimoIdProcessado, QuantidadeMaximaDeRegistros).ToList();

                    _ultimoIdProcessado = profissionais.Any() ? profissionais.Max(x => x.PessoaID) : -1;
                    if (_ultimoIdProcessado < 0) continue;

                    ProcessarGerarAnuidadeProfissional(profissionais, ref anuidades);
                    if (!anuidades.Any()) continue;
                }

                if (anuidades.Any(x => !x.Value.EhValido))
                    GravarLog(anuidades);

                if (anuidades.Any(x => x.Value.EhValido))
                    GerarAnuidadeProfissional(anuidades);
            }

            Console.WriteLine($"Total de profissionais nível superior processados: {_totalProcessados}!");
        }
        private static void ProcessarGerarAnuidadeProfissional(List<ProfissionalSistema> profissionais, ref List<KeyValuePair<int, Titulo>> anuidades)
        {
            var geraAnuidadeProfissionalApp = Container.GetInstance<IGeraAnuidadeProfissionalApplication>();
            var tituloApp = Container.GetInstance<ITituloApplication>();
            geraAnuidadeProfissionalApp.UsuarioLogado = UsuarioLogado;

            Console.WriteLine(Environment.NewLine);
            Console.WriteLine($"Processando {profissionais.Count} anuidades de profissionais!");
            foreach (var profissionalSistema in profissionais)
            {
                profissionalSistema.UsuarioLogado = UsuarioLogado;
                geraAnuidadeProfissionalApp.GerarAnuidadeIndividualAutomatica(profissionalSistema, Exercicio, UsuarioLogado);
                anuidades.Add(new KeyValuePair<int, Titulo>(profissionalSistema.PessoaID, geraAnuidadeProfissionalApp.Entidade));
            }
            Console.WriteLine($"Fim do processamento das {profissionais.Count} anuidades de profissionais!");

            if (anuidades.All(p => p.Value.EhValido))
            {
                var inseriu = tituloApp.InserirEmLote(anuidades.Select(x => x.Value).ToList());
                Console.WriteLine($"Inseriu anuidades: {inseriu.SimNao()}, Total:{anuidades.Count(x => x.Value.EhValido)}!");
                anuidades.Clear();
            }

            _totalProcessados += anuidades.Count;
        }
        private static void GerarAnuidadeProfissional(List<KeyValuePair<int, Titulo>> anuidades)
        {
            var idsProfissionais = anuidades.Where(x => x.Value.EhValido).Select(x => x.Value.PessoaID).ToList();

            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var profissionalSistemaApp = Container.GetInstance<IProfissionalSistemaApplication>();
                var geraAnuidadeProfissionalApp = Container.GetInstance<IGeraAnuidadeProfissionalApplication>();
                var tituloApp = Container.GetInstance<ITituloApplication>();
                var profissionaisValidos = profissionalSistemaApp.ObterPorIds(idsProfissionais);
                var anuidadesGerar = new List<Titulo>();
                geraAnuidadeProfissionalApp.UsuarioLogado = UsuarioLogado;

                Console.WriteLine($"Processando {profissionaisValidos.Count()} anuidades de profissionais!");
                foreach (var profissionalSistema in profissionaisValidos)
                {
                    profissionalSistema.UsuarioLogado = UsuarioLogado;
                    geraAnuidadeProfissionalApp.GerarAnuidadeIndividualAutomatica(profissionalSistema, Exercicio, UsuarioLogado);
                    anuidadesGerar.Add(geraAnuidadeProfissionalApp.Entidade);
                }
                Console.WriteLine($"Fim do processamento das {profissionaisValidos.Count()} anuidades de profissionais!");

                if (!anuidadesGerar.All(p => p.EhValido)) return;

                var inseriu = tituloApp.InserirEmLote(anuidadesGerar);
                Console.WriteLine($"Inseriu anuidades: {inseriu.SimNao()}, Total:{anuidadesGerar.Count(x => x.EhValido)}!");
            }
        }
        private static void GravarLog(List<KeyValuePair<int, Titulo>> anuidades)
        {
            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var anuidadeAutomaticaAuditoriaApp = Container.GetInstance<IAnuidadeAutomaticaAuditoriaApplication>();

                Console.WriteLine("Inserindo logs de anuidade!");
                var logs = new List<AnuidadeAutomaticaAuditoria>();
                anuidades.Where(x => !x.Value.EhValido).ToList().ForEach(x =>
                {
                    x.Value.ObterMensagens().ForEach(m =>
                    {
                        logs.Add(new AnuidadeAutomaticaAuditoria
                        {
                            PessoaID = x.Key,
                            Exercicio = Exercicio,
                            Mensagem = m.Texto,
                            TipoMensagem = "Erro",
                            DataCadastro = Now,
                            UsuarioCadastroID = UsuarioLogado.UsuarioID
                        });
                    });
                });
                var inseriu = anuidadeAutomaticaAuditoriaApp.InserirEmLote(logs);
                Console.WriteLine($"Inseriu logs: {inseriu.SimNao()}, Total: {logs.Count}!");
            }
        }
    }
}