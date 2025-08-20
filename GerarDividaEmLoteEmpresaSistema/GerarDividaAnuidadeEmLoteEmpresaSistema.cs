namespace GerarDividaAnuidadeEmLoteEmpresaSistema
{
    using Application.Interfaces.Modules.Anuidade.Empresa;
    using Application.Interfaces.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Application.ViewModel.Anuidade;
    using Commons.Log;
    using Domain.Logic.ConstantTypes.Cadastro;
    using GerarAnuidadeEmLote;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;

    internal class GerarDividaAnuidadeEmLoteEmpresaSistema : GerarAnuidadeEmLote
    {
        static void Main(string[] args)
        {
            Console.WriteLine(HorarioInicio());

            try
            {
                GerarDividaAutomaticaEmpresa();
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

        private static void GerarDividaAutomaticaEmpresa()
        {
            var empresas = new List<int>();
            int total;
            int totalRestante;
            var totalGerado = 0;

            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var empresaApp = Container.GetInstance<IEmpresaSistemaApplication>();
                empresas = empresaApp.ObterEmpresasParaGerarDividaAutomatica(Exercicio);

                total = empresas.Count;
                totalRestante = total;

                Console.WriteLine($"Total {total}");
            }

            foreach (var empresa in empresas)
            {
                using (ThreadScopedLifestyle.BeginScope(Container))
                {
                    totalRestante--;

                    var anuidadeEmpresaApp = Container.GetInstance<IGeraAnuidadeEmpresaApplication>();
                    var dividaViewModel = new GerarDividaAnuidadeViewModel { Exercicio = Exercicio, PessoaID = empresa, TipoPessoa = ETipoPessoa.JURÍDICA };

                    anuidadeEmpresaApp.GerarDividaAnuidade(dividaViewModel, UsuarioLogado);

                    if (anuidadeEmpresaApp.Entidade.EhValido) totalGerado++;

                    Console.WriteLine($"Total de dívida empresa gerada: {totalGerado}. Restando processar {totalRestante} de um total de: {total}");
                }
            }
        }
    }
}