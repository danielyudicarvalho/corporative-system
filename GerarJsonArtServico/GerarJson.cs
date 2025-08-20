namespace GerarJsonServico.Service
{
    using Application.Interfaces.Modules.Art;
    using Application.Interfaces.Modules.Art.RepositorioNacional;
    using Application.Interfaces.Modules.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Art;
    using Newtonsoft.Json;
    using SimpleInjector;
    using SimpleInjector.Lifestyles;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using static System.DateTime;

    public class GerarJson
    {
        private const int QuantidadeDeRegistros = 200;
        private readonly Container _container;
        private string _diretorioJsonTransmissao => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalTransmissao"];
        private string _diretorioJsonGerenciamento => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalGerenciamento"];
        private DateTime? _dataInicial => ConfigurationManager.AppSettings["DataInicial"].StrToDateTimeNull() ?? new DateTime(2016, (int)EMes.JANEIRO, 1);
        private DateTime? _dataFinal => ConfigurationManager.AppSettings["DataFinal"].StrToDateTimeNull() ?? new DateTime(Today.Year, (int)EMes.DEZEMBRO, 31);

        public GerarJson(Container container)
        {
            _container = container;
        }

        public void GerarJsonTransmissaoArtNacional()
        {
            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                var geraArtNacionalApp = _container.GetInstance<IGeraArtNacionalApplication>();
                var logger = _container.GetInstance<ILogger>();

                var existeArts = true;
                while (existeArts)
                {
                    var arts = geraArtNacionalApp.ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt.CARGO__FUNÇÃO, QuantidadeDeRegistros, _dataInicial, _dataFinal, null);
                    arts.AddRange(geraArtNacionalApp.ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt.OBRA_SERVIÇO, QuantidadeDeRegistros, _dataInicial, _dataFinal, null));
                    //arts.AddRange(geraArtNacionalApp.ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt.MULTIPLA_MENSAL, QuantidadeDeRegistros, _dataInicial, _dataFinal, null));

                    existeArts = arts.Any();

                    if (!existeArts) continue;

                    var artsNacional = geraArtNacionalApp.GerarArtsParaTransmissao(ref arts);

                    if (SalvarArquivo(logger, artsNacional.ToList(), _diretorioJsonTransmissao) && geraArtNacionalApp.AtualizarTransmissao(arts)) continue;

                    //Atribui falso para finalizar o while
                    existeArts = false;
                }
            }
        }

        public void GerarJsonGerenciamentoArtNacional()
        {
            var existeArts = true;
            while (existeArts)
            {
                using (ThreadScopedLifestyle.BeginScope(_container))
                {
                    var geraArtNacionalApp = _container.GetInstance<IGeraArtNacionalApplication>();
                    var logger = _container.GetInstance<ILogger>();

                    var arts = geraArtNacionalApp.ObterArtsParaEnvioDoGerenciamentoRepositorioNacionalPorNumeroOuQuantidadeMaximaDeRegistros(QuantidadeDeRegistros, null);
                    existeArts = arts.Any();

                    if (!existeArts) continue;
                    var artsNacional = geraArtNacionalApp.GerarArtsParaGerenciamento(ref arts);

                    if (SalvarArquivo(logger, artsNacional.ToList().Select(x => (object)x).ToList(), _diretorioJsonGerenciamento) && geraArtNacionalApp.AtualizarTransmissao(arts)) continue;

                    //Atribui falso para finalizar o while
                    existeArts = false;
                }
            }
        }

        public void GerarJsonArtMobile()
        {
            var existeArts = true;
            while (existeArts)
            {
                using (ThreadScopedLifestyle.BeginScope(_container))
                {
                    var artApp = _container.GetInstance<IArtApplication>();
                    var arts = artApp.ObterArtsParaGerarJsonSincronizaoMobile(QuantidadeDeRegistros, (int)ETipoArt.OBRA_SERVIÇO);
                    arts.AddRange(artApp.ObterArtsParaGerarJsonSincronizaoMobile(QuantidadeDeRegistros, (int)ETipoArt.MULTIPLA_MENSAL));
                    arts.AddRange(artApp.ObterArtsParaGerarJsonSincronizaoMobile(QuantidadeDeRegistros, (int)ETipoArt.CARGO__FUNÇÃO));
                    existeArts = arts.Any();

                    if (!existeArts) continue;

                    _container.GetInstance<IArtJsonSincronizacaoMobileApplication>().InserirAtualizarArts(arts);
                    existeArts = arts.Count >= QuantidadeDeRegistros;
                }
            }

            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                _container.GetInstance<IArtJsonSincronizacaoMobileApplication>().CancelarJsonDeArtsNaoAtivas();
            }
        }

        public void GerarJsonProfissionalMobile()
        {
            var existeProfissionais = true;
            while (existeProfissionais)
            {
                using (ThreadScopedLifestyle.BeginScope(_container))
                {
                    var profissionalSistemaApp = _container.GetInstance<IProfissionalSistemaApplication>();
                    var profissionais = profissionalSistemaApp.ObterProfissionaisParaGerarJsonSincronizaoMobile(QuantidadeDeRegistros);
                    existeProfissionais = profissionais.Any();

                    if (!existeProfissionais) continue;

                    _container.GetInstance<IProfissionalSistemaJsonSincronizacaoMobileApplication>().InserirAtualizarProfissionais(profissionais);
                    existeProfissionais = profissionais.Count >= QuantidadeDeRegistros;
                }
            }

            using (ThreadScopedLifestyle.BeginScope(_container))
            {
                _container.GetInstance<IProfissionalSistemaJsonSincronizacaoMobileApplication>().CancelarJsonDeProfissionaisNaoAtivos();
            }
        }

        private bool SalvarArquivo(ILogger logger, List<object> artsNacional, string diretorio)
        {
            try
            {
                var dirInfo = new DirectoryInfo(diretorio);
                var exists = Directory.Exists(dirInfo.FullName);

                if (!exists)
                    Directory.CreateDirectory(dirInfo.FullName);

                var nomeArquivo = $"{Now.Day}_{Now.Month.ToString().PadLeft(2, '0')}_{Now.Year}_{Now.Hour.ToString().PadLeft(2, '0')}_{Now.Minute.ToString().PadLeft(2, '0')}_{Now.Second.ToString().PadLeft(2, '0')}_{Now.Millisecond}";
                var path = Path.Combine(dirInfo.FullName, nomeArquivo);

                using (var file = File.CreateText($"{path}.json"))
                {
                    var serializer = new JsonSerializer();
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