namespace GerarAnuidadeEmLote
{
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Empresa;
    using Domain.Logic.Interfaces.Service.Modules.Financeiro.Anuidade;
    using Application.Interfaces.Modules.Financeiro.Boleto;
    using Commons.Log;
    using Domain.Logic.Interfaces.Repository.Modules.Financeiro.Boleto;
    using SimpleInjector.Lifestyles;
    using System;
    using System.IO;
    using System.Linq;
    using Domain.Logic.Interfaces.Repository.Modules.Anuidade.Profissional;
    using Boleto = Domain.Logic.Entities.Financeiro.Boleto.Boleto;
    using Endereco = Domain.Logic.Entities.Cadastro.Endereco;

    public class Program : GerarAnuidadeEmLote
    {
        static void Main(string[] args)
        {
            Console.WriteLine(HorarioInicio());

            try
            {
                /*ANUIDADE EMPRESAS*/
                //GerarBoletosAnuidadeEmpresa();
                //GerarPdfBoletoAnuidadeEmpresa();

                /*ANUIDADE PROFISSIONAIS*/
                GerarBoletosAnuidadeProfissional();
                //GerarPdfBoletoAnuidadeProfissional(); 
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

        private static void GerarPdfBoletoAnuidadeEmpresa()
        {
            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var boletoRepository = Container.GetInstance<IBoletoRepository>();
                var boletoNetApp = Container.GetInstance<IBoletoNetApplication>();
                var boletos      = boletoRepository.ObterBoletosPendentesParaImpressaoAnuidadeEmpresaPorExercicio(Exercicio).OrderBy(b => b.BoletoID).ToList();
                StreamWriter arquivoTxt   = new StreamWriter($@"D:\CREA\Anuidade\2025\Empresa\CREA_MS_ANUIDADE_{DateTime.Now.ToString("yyyyMMddHHmm")}.txt");
                //TESTE PARA MASSA ENVIO AO CORREIOS
                //StreamWriter arquivoTxt   = new StreamWriter($@"D:\CREA\Anuidade\2025\Testes\CREA_MS_ANUIDADE_{DateTime.Now.ToString("yyyyMMddHHmm")}.txt"); 
                var quantidadeProcessados = 0;
                Console.WriteLine($"Total de {boletos.Count} Boletos ANUIDADE EMPRESA Sendo Gerados...");
                foreach (var boleto in boletos)
                {
                    var boletoPdf = boletoNetApp.GerarBoletoBancario(boleto.BoletoID);
                    var pdf = boletoPdf.MontaBytesPDF();
                    var nomeArquivo  = $"{boleto.BoletoID}_complementar.pdf";
                    var endereco     = boleto.PagadorPessoa.ObterEnderecoCorrespondencia();
                    var linhaArquivo = MontarLinhaArquivo(boleto, nomeArquivo, endereco);
                    arquivoTxt.WriteLine(linhaArquivo);
                    SalvarArquivo($@"D:\CREA\Anuidade\2025\Empresa\{nomeArquivo}", pdf);

                    //MASSA DE TESTES PARA ENVIO AO CORREIOS
                    //SalvarArquivo($@"D:\CREA\Anuidade\2025\Testes\{nomeArquivo}", pdf);
                    //if(quantidadeProcessados == 20) break;

                    quantidadeProcessados++;
                    if ((quantidadeProcessados % 500) == 0)
                    {
                        Console.WriteLine($"Total Processados: {quantidadeProcessados}...");
                    } 
                }
                arquivoTxt.Close();
            }
            Console.WriteLine("Fim");
        }

        private static void GerarPdfBoletoAnuidadeProfissional()
        {
            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var quantidadeLote   = 2;
                var boletoRepository = Container.GetInstance<IBoletoRepository>();
                var boletoNetApp     = Container.GetInstance<IBoletoNetApplication>();
                var boletos    = boletoRepository.ObterBoletosPendentesParaImpressaoAnuidadeProfissionalPorExercicio(Exercicio).ToList();
                var quantidade = (boletos.Count % quantidadeLote) == 0 ? (boletos.Count / quantidadeLote) : (boletos.Count / quantidadeLote) + 1;

                Console.WriteLine($"Total {boletos.Count} boletos, divididos em {quantidadeLote} LOTES pdf.");
                var quantidadeProcessados = 0;
                for (var i = 0; i < quantidadeLote; i++)
                {
                    var inicioPesquisa = i > 0 ? i * quantidade : 0;
                    var boletosBancarios = boletos.Skip(inicioPesquisa).Take(quantidade).ToList();

                    string folder = $@"D:\CREA\Anuidade\2025\Profissional\Lote{ i + 1}";
                    if (!Directory.Exists(folder))
                        Directory.CreateDirectory(folder);
                    StreamWriter arquivoTxt   = new StreamWriter($@"D:\CREA\Anuidade\2025\Profissional\Lote{i + 1}\CREA_MS_ANUIDADE_{DateTime.Now.ToString("yyyyMMddhhmm")}.txt");
                    foreach (var boletoID in boletosBancarios)
                    {
                        var boletoPdf = boletoNetApp.GerarBoletoBancario(boletoID);
                        var pdf = boletoPdf.MontaBytesPDF();
                        var nomeArquivo  = $"{boletoID}_complementar.pdf";
                        var boleto       = boletoRepository.ObterPorID(boletoID);
                        var endereco     = boleto.PagadorPessoa.ObterEnderecoCorrespondencia();
                        var linhaArquivo = MontarLinhaArquivo(boleto, nomeArquivo, endereco);
                        arquivoTxt.WriteLine(linhaArquivo);
                        SalvarArquivo($@"D:\CREA\Anuidade\2025\Profissional\Lote{i + 1}\{nomeArquivo}", pdf);
                        quantidadeProcessados++;
                        if ((quantidadeProcessados % 500) == 0)
                        {
                            Console.WriteLine($"Total Processados: {quantidadeProcessados}...");
                        }
                    }
                    arquivoTxt.Close();
                }
            }
            Console.WriteLine("Fim");
        }

        private static string MontarLinhaArquivo(Boleto boleto, string nomeArquivo, Endereco endereco)
        {
            return $"{boleto.BoletoID}|{nomeArquivo}|{boleto.PagadorPessoa.Nome}|{endereco.Logradouro}|{endereco.Numero}|{endereco.Complemento}|{endereco.Bairro}|{endereco.Municipio.Nome}|{endereco.Municipio.UnidadeFederativa.UF}|{endereco.Cep}";
        }

        public static void SalvarArquivo(string nomeArquivo, byte[] bytes)
        {
            if (string.IsNullOrEmpty(nomeArquivo) || bytes == null) return;
            if (!Directory.Exists(Path.GetDirectoryName(nomeArquivo)))
                Directory.CreateDirectory(Path.GetDirectoryName(nomeArquivo));
            var file = File.Create(nomeArquivo);
            file.Write(bytes, 0, bytes.Length);
            file.Close();
        }
        private static void GerarBoletosAnuidadeProfissional()
        {
            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var anuidadeRepository = Container.GetInstance<IAnuidadeProfissionalRepository>();
                var service = Container.GetInstance<IGerarBoletoAnuidadeService>();
                var ids = anuidadeRepository.ObterTitulosIDsParaGerarBoletoAutomaticoPorExercicio(Exercicio);
                var contador = ids.Count;
                Console.WriteLine($"Total {contador} anuidades para gear boleto.");
                foreach (var id in ids)
                {
                    Console.WriteLine($"{contador} => Gerando o boleto em {DateTime.Now}");
                    var boleto = service.GerarBoletoPorParcela(id, 1, UsuarioLogado);

                    Console.WriteLine($"{contador} => {boleto.ObterMensagensPorExtenso()} em {DateTime.Now}");

                    contador--;
                }

            }
        }

        private static void GerarBoletosAnuidadeEmpresa()
        {
            using (ThreadScopedLifestyle.BeginScope(Container))
            {
                var anuidadeRepository = Container.GetInstance<IAnuidadeEmpresaRepository>();
                var service = Container.GetInstance<IGerarBoletoAnuidadeService>();
                var anuidades = anuidadeRepository.ObterParaGerarBoletoAutomaticoPorExercicio(Exercicio).ToList();

                var contador = anuidades.Count;

                Console.WriteLine($"Total {contador} anuidades para gear boleto.");

                foreach (var anuidade in anuidades)
                {

                    Console.WriteLine($"{contador} => Gerando o boleto em {DateTime.Now}");

                    var boleto = service.GerarBoletoPorParcela(anuidade.TituloID, 1, UsuarioLogado);

                    Console.WriteLine($"{contador} => {boleto.ObterMensagensPorExtenso()} em {DateTime.Now}");

                    contador --;
                }

            }
        }

    }
}