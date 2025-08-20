namespace GerarAnuidadeEmLote
{
    using Application.AutoMapper;
    using Application.Interfaces.Modules.Anuidade;
    using Commons.Util;
    using CrossCutting.Logic;
    using Data.Logic.Context;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Anuidade;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Financeiro;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public abstract class GerarAnuidadeEmLote
    {
        protected static readonly Container Container = new Container();
        protected static readonly UsuarioLogado UsuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };
        protected static readonly DateTime DataLimiteCancelamentoRenegociacao = new DateTime(Now.Year, (int)EMes.NOVEMBRO, 30);
        protected static readonly int Exercicio = 2025;
        protected static readonly int QuantidadeMaximaDeRegistros = 400;
        protected static int TotalProcessados;
        protected static int UltimoIdProcessado;
        protected static DateTime DataInicioConsole = Now;

        static GerarAnuidadeEmLote()
        {
            ContextManager<ECreaContext>.UtilizaContextoSessaoWeb = false;
            Container.Options.DefaultScopedLifestyle = new ThreadScopedLifestyle();
            SimpleInjectorContainer.Register(Container);
            Container.Verify();
            AutomapperConfiguracao.CriaMapeamentos();
        }

        protected static void GravarLog(List<KeyValuePair<int, Titulo>> anuidades)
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

        protected static string HorarioInicio()
        {
            return $"Iniciado às {Now.Hour.ToString().PadLeft(2, '0')}:{Now.Minute.ToString().PadLeft(2, '0')}:{Now.Second.ToString().PadLeft(2, '0')}!";
        }

        protected static string HorarioTermino()
        {
            var tempo = Now.Subtract(DataInicioConsole);
            return $"Total de tempo : {((int)tempo.TotalHours).ToString().PadLeft(2, '0')}:{tempo.Minutes.ToString().PadLeft(2, '0')}:{tempo.Seconds.ToString().PadLeft(2, '0')}!";
        }
    }
}