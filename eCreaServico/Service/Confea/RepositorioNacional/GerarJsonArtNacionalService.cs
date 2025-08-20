namespace eCreaServico.Service.Confea.RepositorioNacional
{
    using Domain.Logic.ConstantTypes.Art;
    using Application.Interfaces.Modules.Art.RepositorioNacional;
    using Newtonsoft.Json;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System.Linq;
    using System.IO;
    using System.Configuration;
    using static System.DateTime;
    using Commons.Log;
    using System.Collections.Generic;

    public class GerarJsonArtNacionalService
    {
        private const int quantidadeDeRegistros = 2;
        private readonly Container _container;
        private string diretorioJsonTransmissao => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalTransmissao"];
        private string diretorioJsonGerenciamento => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalGerenciamento"];

        public GerarJsonArtNacionalService(Container container)
        {
            _container = container;
        }

        public void GerarJsonTransmissao()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var geraArtNacionalApp = _container.GetInstance<IGeraArtNacionalApplication>();
                var logger = _container.GetInstance<ILogger>();

                var existeArts = true;
                while (existeArts)
                {
                    var arts = geraArtNacionalApp.ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt.CARGO__FUNÇÃO, quantidadeDeRegistros);
                    arts.AddRange(geraArtNacionalApp.ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt.OBRA_SERVIÇO, quantidadeDeRegistros));
                    //arts.AddRange(geraArtNacionalApp.ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt.MULTIPLA_MENSAL, quantidadeDeRegistros));

                    existeArts = arts.Any();

                    if (existeArts)
                    {
                        var artsNacional = geraArtNacionalApp.GerarArtsParaTransmissao(ref arts);

                        if (SalvarArquivo(logger, artsNacional.ToList(), diretorioJsonTransmissao) && geraArtNacionalApp.AtualizarTransmissao(arts)) continue;

                        //Atribui falso para finalizar o while
                        existeArts = false;
                    }
                }
            }
        }

        public void GerarJsonGerenciamento()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var geraArtNacionalApp = _container.GetInstance<IGeraArtNacionalApplication>();
                var logger = _container.GetInstance<ILogger>();

                var existeArts = true;
                while (existeArts)
                {
                    var arts = geraArtNacionalApp.ObterArtsParaEnvioDoGerenciamentoRepositorioNacionalPorNumeroOuQuantidadeMaximaDeRegistros(quantidadeDeRegistros, null);
                    existeArts = arts.Any();

                    if (existeArts)
                    {
                        var artsNacional = geraArtNacionalApp.GerarArtsParaGerenciamento(ref arts);

                        if (SalvarArquivo(logger, artsNacional.ToList().Select(x => (object)x).ToList(), diretorioJsonGerenciamento) && geraArtNacionalApp.AtualizarTransmissao(arts)) continue;

                        //Atribui falso para finalizar o while
                        existeArts = false;
                    }
                }
            }
        }

        private bool SalvarArquivo(ILogger logger, List<object> artsNacional, string diretorio)
        {
            try
            {
                var dirInfo = new DirectoryInfo(diretorio);
                bool exists = Directory.Exists(dirInfo.FullName);

                if (!exists)
                    Directory.CreateDirectory(dirInfo.FullName);

                var nomeArquivo = $"{Now.Day}_{Now.Month.ToString().PadLeft(2, '0')}_{Now.Year}_{Now.Hour.ToString().PadLeft(2, '0')}_{Now.Minute.ToString().PadLeft(2, '0')}_{Now.Second.ToString().PadLeft(2, '0')}_{Now.Millisecond}";
                var path = Path.Combine(dirInfo.FullName, nomeArquivo);

                using (StreamWriter file = File.CreateText($"{path}.json"))
                {
                    JsonSerializer serializer = new JsonSerializer();
                    serializer.Serialize(file, artsNacional);
                }
            }
            catch (IOException e)
            {
                logger.Error(e);
                return false;
            }

            return true;
        }
    }
}