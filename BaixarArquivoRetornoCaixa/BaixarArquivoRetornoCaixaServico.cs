namespace BaixarArquivoRetornoCaixa
{
    using Application.ViewModel.Financeiro;
    using AutoMapper;
    using BaixarArquivoRetornoCaixaWcf;
    using BoletoNet;
    using Commons.Log;
    using Commons.Util;
    using System;
    using System.Collections.Generic;
    using System.Configuration;
    using System.IO;
    using System.Linq;
    using static System.DateTime;

    public class BaixarArquivoRetornoCaixaServico
    {
        private readonly string _diretorioArquivosExecutados;
        private readonly string _diretorioArquivosRetornoCaixa;
        private readonly string _chaveDeAcessoUsuarioWbsCrea;
        private readonly ILogger _logger;

        public BaixarArquivoRetornoCaixaServico(ILogger logger)
        {
            _diretorioArquivosExecutados = ConfigurationManager.AppSettings["PastaArquivosExecutados"];
            _diretorioArquivosRetornoCaixa = ConfigurationManager.AppSettings["PastaArquivosRetornoCaixa"];
            _chaveDeAcessoUsuarioWbsCrea = ConfigurationManager.AppSettings["ChaveDeAcessoUsuarioWbsCrea"];
            _logger = logger;
        }

        public void BaixarArquivos()
        {
            try
            {
                var dirInfoOrigem = new DirectoryInfo(_diretorioArquivosRetornoCaixa);
                var arquivos = Directory.GetFiles(dirInfoOrigem.FullName);
                var arquivosComErro = new List<string>();

                while (arquivos.Any())
                {
                    var arquivo = arquivos.First();
                    var nomeArquivo = Path.GetFileName(arquivo);

                    try
                    {
                        if (!arquivo.ArquivoEstaLocado())
                        {
                            var streamArquivo = new FileStream(arquivo, FileMode.Open, FileAccess.Read, FileShare.None);

                            var arquivoRetornoCnab240 = new ArquivoRetornoCNAB240(streamArquivo);
                            arquivoRetornoCnab240.LerArquivoRetorno(new Banco(104));
                            var client = new BaixarArquivoRetornoCaixaServiceClient();

                            foreach (var arquivoRetorno in arquivoRetornoCnab240.ListaDetalhes.Select(Mapper.Map<ArquivoRetornoCaixaViewModel>))
                            {
                                arquivoRetorno.AtribuirNomeArquivoTipoArquivo(nomeArquivo);

                                var retorno = client.BaixarArquivo(arquivoRetorno, _chaveDeAcessoUsuarioWbsCrea);
                                _logger.Info(retorno.Mensagem);
                            }

                            MoverArquivoParaPastaDeExecutados(arquivo, nomeArquivo);
                        }
                    }
                    catch (Exception e)
                    {
                        _logger.Error(e);
                        arquivosComErro.Add(arquivo);
                    }

                    arquivos = Directory.GetFiles(dirInfoOrigem.FullName);
                    if (arquivosComErro.Any())
                        arquivos = arquivos.Except(arquivosComErro).ToArray();
                }
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }
        }

        private void MoverArquivoParaPastaDeExecutados(string arquivoDeRetorno, string nomeArquivo)
        {
            try
            {
                var dirInfoDestino = new DirectoryInfo(_diretorioArquivosExecutados);
                var tipoArquivo = nomeArquivo.Substring(0, 3).ToUpper();
                var caminhoPorDataExecucao = Path.Combine(dirInfoDestino.FullName, Today.ToString("yyyyMMdd"));
                var caminhoPorTipo = Path.Combine(caminhoPorDataExecucao, tipoArquivo);

                var dirInfo = new DirectoryInfo(caminhoPorTipo);
                var exists = Directory.Exists(dirInfo.FullName);

                if (!exists) Directory.CreateDirectory(dirInfo.FullName);

                var destinoArquivoRetorno = Path.Combine(caminhoPorTipo, nomeArquivo);
                File.Copy(arquivoDeRetorno, destinoArquivoRetorno, true);
                File.Delete(arquivoDeRetorno);
            }
            catch (Exception e)
            {
                _logger.Error($"Não foi possível mover o arquivo: {nomeArquivo}, erro: {e.Message}");
            }
        }
    }
}