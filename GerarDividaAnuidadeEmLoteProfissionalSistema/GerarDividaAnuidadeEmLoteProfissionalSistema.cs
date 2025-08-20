namespace GerarDividaAnuidadeEmLoteProfissionalSistema
{
    using Application.Interfaces.Modules.Anuidade.Profissional;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Application.ViewModel.Anuidade;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Cadastro;
    using GerarAnuidadeEmLote;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;

    internal class GerarDividaAnuidadeEmLoteProfissionalSistema : GerarAnuidadeEmLote
    {
        static void Main(string[] args)
        {
            Console.WriteLine(HorarioInicio());

            try
            {
                GerarDividaAutomaticaProfissional();
            }
            catch (Exception e)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    var logger = Container.GetInstance<ILogger>();
                    logger.Error(e);
                }
                Console.WriteLine("Erro ao gerar dívida de anuidade!");
            }

            Console.WriteLine(HorarioTermino());
            Console.ReadLine();
        }

        private static void GerarDividaAutomaticaProfissional()
        {
            List<int> profissionais;
            int total;
            int totalRestante;
            var totalGerado = 0;

            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var profissionalApp = Container.GetInstance<IProfissionalSistemaApplication>();
                profissionais = profissionalApp.ObterProfissionaisParaGerarDividaAutomatica(Exercicio);

                total = profissionais.Count;
                totalRestante = total;

                Console.WriteLine($"Total {total}");
            }

            foreach (var profissional in profissionais)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    totalRestante--;

                    var anuidadeProfissionalApp = Container.GetInstance<IGeraAnuidadeProfissionalApplication>();
                    var dividaViewModel = new GerarDividaAnuidadeViewModel { Exercicio = Exercicio, PessoaID = profissional, TipoPessoa = ETipoPessoa.FÍSICA };

                    anuidadeProfissionalApp.GerarDividaAnuidade(dividaViewModel, UsuarioLogado);
                    if (anuidadeProfissionalApp.Entidade.EhValido) totalGerado++;

                    Console.WriteLine($"Total de dívida profissional gerada: {totalGerado}. Restando processar {totalRestante} de um total de: {total}");
                }
            }
        }
    }
}