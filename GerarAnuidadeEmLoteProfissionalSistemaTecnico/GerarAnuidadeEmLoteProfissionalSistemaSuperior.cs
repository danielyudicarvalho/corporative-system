namespace GerarAnuidadeEmLoteProfissionalSistema
{
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Entities.Financeiro;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    partial class GerarAnuidadeEmLoteProfissionalSistema
    {
        private static void GerarAnuidadeProfissionalNivelSuperior()
        {
            const string nivel = "superior";
            UltimoIdProcessado = 0;

            while (UltimoIdProcessado >= 0)
            {
                var anuidades = new List<KeyValuePair<int, Titulo>>();

                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var profissionalSistemaApp = Container.GetInstance<IProfissionalSistemaApplication>();
                    var profissionais = profissionalSistemaApp.ObterTodosNivelSuperiorGeracaoAnuidadeAutomatica(Exercicio, UltimoIdProcessado, QuantidadeMaximaDeRegistros).ToList();

                    UltimoIdProcessado = profissionais.Any() ? profissionais.Max(x => x.PessoaID) : -1;
                    if (UltimoIdProcessado < 0) continue;

                    ProcessarGerarAnuidadeProfissional(profissionais, ref anuidades, nivel);
                    if (!anuidades.Any()) continue;
                }

                if (anuidades.Any(x => !x.Value.EhValido))
                    GravarLog(anuidades);

                if (anuidades.Any(x => x.Value.EhValido))
                    GerarAnuidadeProfissional(anuidades, nivel);
            }

            Console.WriteLine($"Total de profissionais nível {nivel} processados: {TotalProcessados}!");
        }
    }
}