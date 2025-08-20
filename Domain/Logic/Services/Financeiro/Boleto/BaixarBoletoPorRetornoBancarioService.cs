namespace Domain.Logic.Services.Financeiro.Boleto
{
    using Architecture;
    using Commons.Util;
    using Entities.Autenticacao;
    using Entities.Financeiro;
    using Entities.Financeiro.Boleto;
    using Entities.Financeiro.Boleto.BancoBrasil;
    using Interfaces.Repository.Modules.Financeiro;
    using Interfaces.Repository.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using System;
    using System.Collections.Generic;
    using static System.DateTime;

    public class BaixarBoletoPorRetornoBancarioService : BaseService<Boleto>, IBaixarBoletoPorRetornoBancarioService
    {
        private new readonly IBoletoRepository _repository;
        private readonly IArquivoRetornoCaixaRepository _arquivoRetornoCaixaRepository;
        private readonly IBoletoBancoBrasilListaRepository _boletoBancoBrasilListaRepository;

        public BaixarBoletoPorRetornoBancarioService(IBoletoRepository repository, IArquivoRetornoCaixaRepository arquivoRetornoCaixaRepository, IBoletoBancoBrasilListaRepository boletoBancoBrasilListaRepository)
            : base(repository)
        {
            _repository = repository;
            _arquivoRetornoCaixaRepository = arquivoRetornoCaixaRepository;
            _boletoBancoBrasilListaRepository = boletoBancoBrasilListaRepository;
        }

        public void BaixarBoletoPorArquivoRetorno(Action<int, int, int, string, Boleto> atualizacaoProcessamento, List<ArquivoRetornoCaixa> arquivos, UsuarioLogado usuarioLogado)
        {
            var qtdBaixada = 0;
            var qtdProcessados = 0;

            foreach (var arquivoRetorno in arquivos)
            {
                var mensagem = string.Empty;
                Boleto boleto = null;

                if (arquivoRetorno.PodeSerBaixadao())
                {
                    boleto = BaixarBoletoPorArquivoRetorno(arquivoRetorno, usuarioLogado.UsuarioID);
                    if (!boleto.EhValido)
                    {
                        mensagem = boleto.ObterMensagensPorExtenso();
                        InserirArquivoRetorno(boleto, arquivoRetorno, usuarioLogado.UsuarioID);
                    }
                    else
                        qtdBaixada++;
                }

                qtdProcessados++;
                atualizacaoProcessamento(arquivos.Count, qtdProcessados, qtdBaixada, mensagem, boleto);
            }
        }

        public Boleto BaixarBoletoPorRetornoBoletoDetalheBancoBrasil(string nossoNumero, BoletoBancoBrasilDetalhe boletoDetalhe, UsuarioLogado usuarioLogado)
        {
            var boleto = ObterBoletoPorNossoNumero(nossoNumero);
            if (!boleto.EhValido) return boleto;

            if (boletoDetalhe?.BoletoBancoBrasilListaID.HasValue ?? false)
                boletoDetalhe.BoletoBB = _boletoBancoBrasilListaRepository.ObterPorID(boletoDetalhe.BoletoBancoBrasilListaID);

            boleto.BaixarPorRetornoBoletoDetalheBancoBrasil(boletoDetalhe, usuarioLogado.UsuarioID);
            if (!boleto.EhValido) return boleto;

            if (_repository.Atualizar(boleto))
                boleto.AdicionarMensagemDeSucesso($"Boleto nº {nossoNumero} baixado com sucesso!");
            else
                boleto.AdicionarQuebraDeRegra($"Não foi possível baixar o boleto nº {nossoNumero}!");

            return boleto;
        }

        private Boleto BaixarBoletoPorArquivoRetorno(ArquivoRetornoCaixa arquivoRetorno, int usuarioID)
        {
            var boleto = new Boleto();
            VerificaSeArquivoDeRetornoPodeSerUtilizadoNaBaixa(arquivoRetorno, boleto);
            if (!boleto.EhValido) return boleto;

            boleto = ObterBoleto(arquivoRetorno);
            if (!boleto.EhValido) return boleto;

            boleto.BaixarPorArquivoRetorno(arquivoRetorno, usuarioID);
            if (!boleto.EhValido) return boleto;

            if (_repository.Atualizar(boleto))
                boleto.AdicionarMensagemDeSucesso($"Boleto nº {boleto.NossoNumero} baixado com sucesso!");
            else
                boleto.AdicionarQuebraDeRegra($"Não foi possível baixar o boleto nº {boleto.NossoNumero}!");

            return boleto;
        }
        private void VerificaSeArquivoDeRetornoPodeSerUtilizadoNaBaixa(ArquivoRetornoCaixa arquivoRetorno, Boleto boleto)
        {
            arquivoRetorno.VerificaSePodeSerUtilizadoNaBaixa();
            if (arquivoRetorno.EhValido) return;

            boleto.AdicionarQuebrasDeRegra(arquivoRetorno.ObterMensagens());
        }
        private Boleto ObterBoleto(ArquivoRetornoCaixa arquivoRetorno)
        {
            return string.IsNullOrEmpty(arquivoRetorno.SegmentoTNumeroDocumento) ?
                ObterBoletoPorNossoNumero(arquivoRetorno.SegmentoTNossoNumeroDigitoModulo11) :
                ObterBoletoPorNossoNumeroPorBoletoID(arquivoRetorno.SegmentoTNossoNumeroDigitoModulo11, arquivoRetorno.SegmentoTNumeroDocumento);
        }
        private Boleto ObterBoletoPorNossoNumero(string nossoNumero)
        {
            var boleto = _repository.ObterPorNossoNumero(nossoNumero);
            if (boleto != null) return boleto;

            boleto = new Boleto();
            boleto.AdicionarQuebraDeRegra($"Não foi possível localizar o boleto {nossoNumero}!");
            return boleto;
        }
        private Boleto ObterBoletoPorNossoNumeroPorBoletoID(string nossoNumero, string numeroDocumento)
        {
            int.TryParse(numeroDocumento.SoNumeros(), out var boletoID);

            var boleto = _repository.ObterPorNossoNumeroComBoletoID(nossoNumero, boletoID);
            if (boleto != null) return boleto;

            boleto = new Boleto();
            boleto.AdicionarQuebraDeRegra($"Não foi possível localizar o boleto {nossoNumero} com o número de documento {boletoID}!");
            return boleto;
        }
        private void InserirArquivoRetorno(Boleto boleto, ArquivoRetornoCaixa arquivoRetorno, int usuarioID)
        {
            if (arquivoRetorno == null) return;

            arquivoRetorno.UsuarioCadastroID = usuarioID;
            arquivoRetorno.DataCadastro = Now;
            boleto.ObterMensagens().ForEach(m => arquivoRetorno.Mensagens.Add(new ArquivoRetornoCaixaMensagem(m.Texto, usuarioID)));
            if (_arquivoRetornoCaixaRepository.Inserir(arquivoRetorno)) return;

            boleto.AdicionarQuebraDeRegra($"Não foi possível cadastrar o arquivo {arquivoRetorno.NomeArquivo}!");
        }
    }
}