namespace CopiarJsonArtNacional
{
    using Commons.Log;
    using System.Configuration;
    using System.IO;
    using static System.DateTime;

    public class CopiarJsonArtNacionalService
    {
        private string diretorioJsonTransmissao => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalTransmissao"];
        private string diretorioJsonGerenciamento => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalGerenciamento"];
        private string diretorioJsonArquivosTransmissaoGerados => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalTransmissaoArquivosGerados"];
        private string diretorioJsonArquivosGerenciamentoGerados => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalGerenciamentoArquivosGerados"];
        private string diretorioJsonTransmissaoServidor => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalTransmissaoServidor"];
        private string diretorioJsonGerenciamentoServidor => ConfigurationManager.AppSettings["PastaArquivosJsonArtNacionalGerenciamentoServidor"];

        public void CopiarArquivosJson(ILogger logger)
        {
            CopiarArquivosTransmissao(logger);
            CopiarArquivosGerenciamento(logger);
        }

        private void CopiarArquivosTransmissao(ILogger logger)
        {
            try
            {
                CopiarArquivo(new DirectoryInfo(diretorioJsonTransmissaoServidor), Directory.GetFiles(new DirectoryInfo(diretorioJsonTransmissao).FullName), true);
            }
            catch (IOException e)
            {
                logger.Error(e);
            }
        }
        private void CopiarArquivosGerenciamento(ILogger logger)
        {
            try
            {
                CopiarArquivo(new DirectoryInfo(diretorioJsonGerenciamentoServidor), Directory.GetFiles(new DirectoryInfo(diretorioJsonGerenciamento).FullName), false);
            }
            catch (IOException e)
            {
                logger.Error(e);
            }
        }
        private void CopiarArquivo(DirectoryInfo dirInfoDestino, string[] arquivos, bool ehTransmissao)
        {
            foreach (var arquivo in arquivos)
            {
                var nomeArquivo = Path.GetFileName(arquivo);
                File.Copy(arquivo, Path.Combine(dirInfoDestino.FullName, nomeArquivo), true);

                RealizarCopiaDoArquivoJsonAntesDaExclusao(arquivo, nomeArquivo, ehTransmissao);

                File.Delete(arquivo);
            }
        }
        private void RealizarCopiaDoArquivoJsonAntesDaExclusao(string arquivo, string nomeArquivo, bool ehTransmissao)
        {
            var dirInfo = new DirectoryInfo($"{(ehTransmissao ? diretorioJsonArquivosTransmissaoGerados : diretorioJsonArquivosGerenciamentoGerados)}");
            var caminhoPorDataExecucao = Path.Combine(dirInfo.FullName, Today.ToString("yyyyMMdd"));
            var dirInfoPorDataExecucao = new DirectoryInfo(caminhoPorDataExecucao);

            if (!Directory.Exists(dirInfoPorDataExecucao.FullName))
                Directory.CreateDirectory(dirInfoPorDataExecucao.FullName);

            var destFile = Path.Combine(dirInfoPorDataExecucao.FullName, nomeArquivo);
            File.Copy(arquivo, destFile, true);
        }
    }
}