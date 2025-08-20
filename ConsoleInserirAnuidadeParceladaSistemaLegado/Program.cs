namespace ConsoleInserirAnuidadeParceladaSistemaLegado
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using SimpleInjector;
    using CrossCutting.Logic;
    using Data.Logic.Modules.Financeiro.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Anuidade.Profissional;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade.Profissional;
    using System.Transactions;
    using Business.Logic.Galera.Financeiro;
    using Business.Logic.Galera.Financeiro.Business.Logic.Galera.Financeiro;
    using Commons.Util;
    using Domain.Logic.Entities.Galera.Financeiro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica.EmpresaSistema;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade.Empresa;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade;
    using Business.Logic.Financeiro;
    using Data.Logic.Modules.Financeiro.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro;
    using System.IO;
    using System.Net;
    using System.Net.Http;
    using System.Net.Http.Headers;
    using System.Security.Cryptography.X509Certificates;
    using Domain.Logic.ConstantTypes.Art;
    using Domain.Logic.Interfaces.Repository.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Art;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Converters;
    using Wcf.DataContract.Art;
    using static System.DateTime;

    class Program
    {
        static readonly Container Container;
        static readonly UsuarioLogado usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };

        static Program()
        {
            Container = new Container();
            SimpleInjectorContainer.Register(Container, Lifestyle.Singleton);
            Container.Verify();
        }

        static void Main()
        {
            var anuidadeProfissionalRepository = Container.GetInstance<IAnuidadeProfissionalRepository>();
            var anuidadeEmpresaRepository = Container.GetInstance<IAnuidadeEmpresaRepository>();
            //var anuidadeProfissionalService = Container.GetInstance<IAnuidadeProfissionalService>();
            //var profissionalSistemaRepository = Container.GetInstance<IProfissionalSistemaRepository>();
            //var empresaSistemaRepository = Container.GetInstance<IEmpresaSistemaRepository>();
            //var anuidadeEmpresaService = Container.GetInstance<IAnuidadeEmpresaService>();
            var renegociacaoAnuidadeService = Container.GetInstance<IRenegociacaoAnuidadeService>();
            //var boletoGaleraBusiness = new BoletoGaleraBusiness();
            //var tituloRepository = Container.GetInstance<ITituloFinanceiroRepository>();
            //var tituloService = Container.GetInstance<ITituloService>();

            //InserirAnuidadesSistemaLegado(boletoGaleraBusiness, anuidadeProfissionalRepository, profissionalSistemaRepository, anuidadeProfissionalService, anuidadeEmpresaRepository, empresaSistemaRepository, anuidadeEmpresaService, tituloService);
            CancelarRenegociacoes(anuidadeProfissionalRepository, renegociacaoAnuidadeService, anuidadeEmpresaRepository);
            //ObterART();
            //AtualizarFaixaArt();       
            //AtualizarFaixaPagamentoSubstituicaoLegado();

            Console.WriteLine("Base 64 => " + Convert.ToBase64String(Guid.NewGuid().ToByteArray()));
            Console.WriteLine("1 => " + ShortGuid.NewGuid());
            Console.WriteLine("2 => " + ShortGuid.NewGuid());
            Console.WriteLine("3 => " + ShortGuid.NewGuid());
            Console.WriteLine("4 => " + ShortGuid.NewGuid());
            Console.WriteLine("FIM");
            Console.ReadKey();
        }

        static void AtualizarFaixaArt()
        {
            var artRepository = Container.GetInstance<IArtRepository>();
            var artService = Container.GetInstance<IArtService>();

            var dataInicio = Now;

            while (true)
            {
                var arts = artRepository.ObterSomente(x =>
                    x.SituacaoValorID != ESituacaoART.PENDENTE && x.Excluido == false && x.FaixaCriterioCobrancaID == null &&
                    x.FaixaContrato == null && x.TipoArtValorID != ETipoArt.MULTIPLA_MENSAL).Take(2000).ToList();

                var total = arts.Count;

                if (total > 0)
                {

                    var cont = total;

                    foreach (var art in arts)
                    {
                        artService.ConfigurarFaixaArt(art);

                        cont--;

                        Console.WriteLine($"ArtID {art.ArtID} de um total {total} arts restam {cont}");
                    }

                    artRepository.AtualizarTodos(arts);
                }
                else
                    return;

            }
        }

        static void AtualizarFaixaPagamentoSubstituicaoLegado()
        {
            var artRepository = Container.GetInstance<IArtRepository>();
            var artService = Container.GetInstance<IArtService>();

            var tituloPessoaFisicaBusiness = new TituloPessoaFisicaBusiness { UsuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" } };

            var arts = artRepository.ObterSomente(x =>
                (x.SituacaoValorID == ESituacaoART.ATIVA || x.SituacaoValorID == ESituacaoART.SUBSTITUÍDA) &&
                x.NumeroArtSubstituida != null).ToList();

            foreach (var art in arts)
            {
                tituloPessoaFisicaBusiness.MontarTituloARTAutomatica(art);
                art.NumeroSubstituicoes = 1;
                if (tituloPessoaFisicaBusiness.EhValido && tituloPessoaFisicaBusiness.Entidade.Saldo > 0)
                {
                    art.ValorPrimeiraSubstituicaoLegado =
                        tituloPessoaFisicaBusiness.Entidade.Guias.First().Boleto.Valor;

                    artService.ConfigurarFaixaPagamentoArt(art, tituloPessoaFisicaBusiness.Entidade.Guias.First().CriterioCobrancaID, art.ValorPrimeiraSubstituicaoLegado.Value);
                }
            }

            var atualizar = artRepository.AtualizarTodos(arts);



        }

        static void ObterART()
        {
            var lista = ObterART(0).ToList();

            for (int i = 0; i < 4; i++)
            {
                var l2 = ObterART(lista.Last().ArtID).ToList();

                if (lista.Any(x => l2.Select(t => t.ArtID).Contains(x.ArtID)))
                {
                    var repitidas = lista.Where(x => l2.Select(t => t.ArtID).Contains(x.ArtID));
                }

                lista.AddRange(l2);
            }
        }

        private static IEnumerable<ArtMobile> ObterART(int artid)
        {

            // Create the web request  
            HttpWebRequest request = WebRequest.Create($"https://devwcf.creams.org.br/Art/ArtService.svc/obterArts/json?sysKey=4AC8E05199124D208C3E886BD51D9624&id={artid}&municipioID=2218") as HttpWebRequest;

            // Get response  
            using (HttpWebResponse response = request.GetResponse() as HttpWebResponse)
            {
                // Get the response stream  
                StreamReader reader = new StreamReader(response.GetResponseStream());

                var r = JsonConvert.DeserializeObject<RetornoArtMobile>(reader.ReadToEnd(), new IsoDateTimeConverter { DateTimeFormat = "dd/MM/yyyy" });

                // Console application output  
                //Console.WriteLine(reader.ReadToEnd());

                return r.Arts;

            }
        }

        private static bool CustomValidation(object sender, X509Certificate cert, X509Chain chain, System.Net.Security.SslPolicyErrors error)
        {
            return true;
        }

        static void ObterRetornosBancarios(List<BoletoGaleraPoco> boletos)
        {
            using (BoletoRetornoGaleraBusiness boletoRetornoGaleraBusiness = new BoletoRetornoGaleraBusiness())
            {
                foreach (var item in boletos)
                    item.Retorno = item.NumeroRetorno != 0 ? boletoRetornoGaleraBusiness.ObterPorRetornoBancario(item.NumeroRetorno) : item.Retorno;
            }
        }
        static void CancelarRenegociacoes(IAnuidadeProfissionalRepository anuidadeProfissionalRepository, IRenegociacaoAnuidadeService renegociacaoAnuidadeService, IAnuidadeEmpresaRepository anuidadeEmpresaRepository)
        {
            var usuarioLogado = new UsuarioLogado { UsuarioID = 1, Nome = "Sistema" };
            renegociacaoAnuidadeService.UsuarioLogado = usuarioLogado;
            var dataLimite = new DateTime(2019, (int)EMes.ABRIL, 2);

            var anuidadesEmpresa = anuidadeEmpresaRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                                                                               && x.DataCadastro < dataLimite
                                                                               && x.Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO
                                                                               && x.Titulo.TitulosOrigem.Any()
                                                                               && !x.Titulo.Movimentos.Any()).ToList();
            var total = anuidadesEmpresa.Count;
            var totalEmpresa = 0;

            foreach (var anuidadeEmpresa in anuidadesEmpresa)
            {
                renegociacaoAnuidadeService.PodeCancelarRenegociacao(anuidadeEmpresa);
                if (!anuidadeEmpresa.EhValido) continue;

                renegociacaoAnuidadeService.CancelarRenegociacao(anuidadeEmpresa, usuarioLogado);
                totalEmpresa++;
                total--;
                Console.WriteLine($"Total empresa {totalEmpresa} de um total de: {total}");
            }

            var anuidadesProfissional = anuidadeProfissionalRepository.ObterSomente(x => x.SituacaoValorID == ESituacaoAnuidade.ATIVA
                && x.DataCadastro < dataLimite
                && x.Titulo.SituacaoValorID == ESituacaoTitulo.ATIVO
                && x.Titulo.TitulosOrigem.Any()
                && !x.Titulo.Movimentos.Any()).ToList();
            total = anuidadesProfissional.Count;
            var totalProf = 0;

            foreach (var anuidadeProfissional in anuidadesProfissional)
            {
                renegociacaoAnuidadeService.PodeCancelarRenegociacao(anuidadeProfissional);
                if (!anuidadeProfissional.EhValido) continue;

                renegociacaoAnuidadeService.CancelarRenegociacao(anuidadeProfissional, usuarioLogado);
                totalProf++;
                total--;
                Console.WriteLine($"Total prof {totalProf} de um total de: {total}");
            }
        }
        //static void InserirAnuidadesSistemaLegado(BoletoGaleraBusiness boletoGaleraBusiness, IAnuidadeProfissionalRepository anuidadeProfissionalRepository,
        //    IProfissionalSistemaRepository profissionalSistemaRepository, IAnuidadeProfissionalService anuidadeProfissionalService, IAnuidadeEmpresaRepository anuidadeEmpresaRepository,
        //    IEmpresaSistemaRepository empresaSistemaRepository, IAnuidadeEmpresaService anuidadeEmpresaService, ITituloService tituloService)
        //{
        //    var boletosAnuidades = boletoGaleraBusiness.ObterTodosParcelamentoEmAbertoCargaAnuidade().ToList().GroupBy(x => new { x.Cpf, x.Anuidade });

        //    foreach (var item in boletosAnuidades)
        //    {
        //        if (item.Count() > 5)
        //        {
        //            Console.WriteLine($"O CPF/CNPJ: {item.Key.Cpf} possui parcelamento com mais de 5 parcelas!");
        //            continue;
        //        }

        //        var anos = item.Key.Anuidade.Split('/');
        //        if (anos.Any(x => !int.TryParse(x, out var ano)))
        //        {
        //            Console.WriteLine($"Não foi possível converter o ano {item.Key.Anuidade} do CPF/CNPJ: {item.Key.Cpf}!");
        //            continue;
        //        }
        //        var maiorAnuidade = anos.Max(x => x.StrToInt32());
        //        if (maiorAnuidade < 2015) continue;

        //        using (TransactionScope ts = new TransactionScope())
        //        {
        //            if (item.Key.Cpf.Length == 11)
        //            {
        //                ObterRetornosBancarios(item.ToList());
        //                var anuidadeProfissional = anuidadeProfissionalRepository.Obter(x => x.Ano >= maiorAnuidade && x.ProfissionalSistema.CpfCnpj == item.Key.Cpf);
        //                var profissional = profissionalSistemaRepository.ObterPorCpf(item.Key.Cpf);

        //                if (anuidadeProfissional == null && profissional != null)
        //                {
        //                    var titulo = tituloService.MontarTituloAnuidadeEmAbertoCargaSistemaLegado(anos.Select(x => x.StrToInt32()).ToList(), profissional, item.ToList());

        //                    if (titulo == null)
        //                    {
        //                        Console.WriteLine($"Verificar título referente ao ano {item.Key.Anuidade} do CPF: {item.Key.Cpf}!");
        //                        continue;
        //                    }

        //                    foreach (var ano in anos)
        //                    {
        //                        anuidadeProfissionalService.InserirAnuidadeEmAbertoSistemaLegado(titulo, ano.StrToInt32(), item.ToList(), usuarioLogado);

        //                        if (!titulo.EhValido)
        //                        {
        //                            ts.Dispose();
        //                            break;
        //                        }
        //                    }

        //                    if (titulo.EhValido)
        //                        ts.Complete();
        //                }
        //            }
        //            else
        //            {
        //                ObterRetornosBancarios(item.ToList());
        //                var anuidadeEmpresa = anuidadeEmpresaRepository.Obter(x => x.Ano >= maiorAnuidade && x.EmpresaSistema.CpfCnpj == item.Key.Cpf);
        //                var empresa = empresaSistemaRepository.Obter(x => x.CpfCnpj == item.Key.Cpf);

        //                if (anuidadeEmpresa == null && empresa != null)
        //                {
        //                    var titulo = tituloService.MontarTituloAnuidadeEmAbertoCargaSistemaLegado(anos.Select(x => x.StrToInt32()).ToList(), empresa, item.ToList());

        //                    if (titulo == null)
        //                    {
        //                        Console.WriteLine($"Verificar título referente ao ano {item.Key.Anuidade} do CNPJ: {item.Key.Cpf}!");
        //                        continue;
        //                    }

        //                    foreach (var ano in anos)
        //                    {
        //                        anuidadeEmpresaService.InserirAnuidadeEmAbertoSistemaLegado(titulo, ano.StrToInt32(), anos.Select(x => x.StrToInt32()).ToList(), item.ToList());

        //                        if (!titulo.EhValido)
        //                        {
        //                            ts.Dispose();
        //                            break;
        //                        }
        //                    }

        //                    if (titulo.EhValido)
        //                        ts.Complete();
        //                }
        //            }
        //        }
        //    }
        //}
    }
}