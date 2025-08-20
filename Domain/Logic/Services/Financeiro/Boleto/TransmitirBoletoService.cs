using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Baixa;

namespace Domain.Logic.Services.Financeiro.Boleto
{
    using Domain.Logic.ConstantTypes.Financeiro;
    using Architecture;
    using Commons.Util;
    using ConstantTypes.Autenticacao;
    using Entities.Autenticacao;
    using Entities.Financeiro.Poco;
    using Entities.Financeiro.Poco.Boleto;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using Interfaces.Repository.Modules.Financeiro.Boleto;
    using Interfaces.Service.Modules.Financeiro.Boleto;
    using System.Collections.Generic;
    using System.Linq;
    using Domain.Logic.Entities.Financeiro.Poco.Boleto.BB.Registro;
    public class TransmitirBoletoService : BaseService<Boleto>, ITransmitirBoletoService
    {
        private readonly IBoletoRepository repository;

        public TransmitirBoletoService(IBoletoRepository repository) : base(repository)
        {
            this.repository = repository;
        }

        public Boleto Transmitir(BoletoRetornoCaixa boletoRetornoCaixa, UsuarioLogado usuarioLogado)
        {
            var boleto = ObterBoletoPorID(boletoRetornoCaixa.BoletoID);

            if (!boleto.EhValido) return boleto;

            if (boletoRetornoCaixa.CodigoTransmissaoBoletoCaixa == ECodigoTransmissaoBoletoCaixa.Registro_Efetuado || boleto.VerificaSeExisteLogNossoNumeroJaCadastrado())
                boleto.AtribuirDataTransmissao(usuarioLogado.UsuarioID, boletoRetornoCaixa.OperacaoTransmissaoBoletoCaixa);
            else
                boleto.AdicionarLogTransmissao(boletoRetornoCaixa, usuarioLogado.UsuarioID);

            return AtulizarTransmissao(boleto);
        }
        public Boleto Transmitir(RetornoRegistroBoletoBB registroBoletoBB, UsuarioLogado usuarioLogado)
        {
            var boleto = ObterBoletoPorID(registroBoletoBB.BoletoID);

            if (!boleto.EhValido) return boleto;

            if (!string.IsNullOrEmpty(registroBoletoBB.codigoBarraNumerico) || boleto.VerificaSeExisteLogNossoNumeroJaCadastrado())
                boleto.AtribuirDataTransmissao(usuarioLogado.UsuarioID, EOperacao.INCLUIR);
            else
                boleto.AdicionarLogTransmissao(registroBoletoBB, usuarioLogado.UsuarioID);

            return !boleto.EhValido ? boleto : AtulizarTransmissao(boleto);
        }

        public Boleto Baixar(RetornoBaixaBoletoBB baixa, UsuarioLogado usuarioLogado)
        {
            var boleto = ObterBoletoPorID(baixa.BoletoID);

            if (!boleto.EhValido) return boleto;

            if(baixa.errors.Any())
                boleto.AdicionarLogTransmissao(baixa, usuarioLogado.UsuarioID);
            else
                boleto.AtribuirDataTransmissao(usuarioLogado.UsuarioID, EOperacao.CANCELAR);

            return !boleto.EhValido ? boleto : AtulizarTransmissao(boleto);
        }

        private Boleto AtulizarTransmissao(Boleto boleto)
        {
            if (boleto.EhValido && repository.Atualizar(boleto))
                boleto.AdicionarMensagem("Boleto transmitido com sucesso!", ETipoMensagem.SUCESSO);
            else
                boleto.AdicionarMensagem("Não foi possível transmitir o boleto!", ETipoMensagem.ERRO);

            return boleto;
        }

        private Boleto ObterBoletoPorID(int boletoID)
        {
            var boleto = repository.ObterPorID(boletoID);

            if (boleto != null) return boleto;

            boleto = new Boleto();
            boleto.AdicionarQuebraDeRegra("Boleto não encontrado!");
            return boleto;
        }

        public bool MarcarParaEmTransmissao(List<int> boletos)
        {
            if (!boletos.Any()) return false;

            var boletosBD = repository.ObterSomente(x => boletos.Any(b => b == x.BoletoID)).ToList();
            if (!boletosBD.Any()) return false;

            boletosBD.ForEach(x => x.BloquearParaTransmissao());

            return repository.AtualizarTodos(boletosBD);
        }

        public Boleto ObterBoletoPendenteAguardandoInclusao(int boletoID,EBanco banco)
        {
            var boleto = repository.ObterPorID(boletoID);

            if (boleto == null)
            {
                boleto = new Boleto();
                boleto.AdicionarQuebraDeRegra("Boleto não encontrado!");
                return boleto;
            }

            boleto.VerificaSePodeSerTransmitidoParaInclusaoNaInstituicaoFinanceira(banco);
            return boleto;
        }

        public bool DesmarcarEmTransmissao(List<int> boletos)
        {
            if (!boletos.Any()) return false;

            var boletosBD = repository.ObterSomente(x => boletos.Any(b => b == x.BoletoID) && x.EmTransmissao).ToList();
            if (!boletosBD.Any()) return false;

            boletosBD.ForEach(x => x.DesbloquearTransmissao());

            return repository.AtualizarTodos(boletosBD);
        }

        public bool DesmarcarBoletosTravadosEmTransmissao(EBanco banco)
        {
            var boletosBD = repository.ObterBoletosEmTransmissaoCujoTempoLimtiteEsgotou(banco).ToList();

            if (!boletosBD.Any()) return true;

            boletosBD.ForEach(x => x.DesbloquearTransmissao());

            return repository.AtualizarTodos(boletosBD);
        }

        public ConsultaBoletoTransmissao ObterEValidarBoletosAguardandoTransmissao(ConsultaBoletoTransmissao consultaBoletoTransmissao)
        {
            consultaBoletoTransmissao.Boletos = repository.ObterBoletosAguardandoTransmissao(consultaBoletoTransmissao).ToList();

            if (consultaBoletoTransmissao.OperacaoTransmissaoBoleto == EOperacaoTransmissaoBoletoBanco.Incluir)
                consultaBoletoTransmissao.Boletos.ForEach(b => b.VerificaSePodeSerTransmitidoParaInclusaoNaInstituicaoFinanceira((EBanco)consultaBoletoTransmissao.BancoID));

            if(consultaBoletoTransmissao.OperacaoTransmissaoBoleto == EOperacaoTransmissaoBoletoBanco.Cancelar)
                consultaBoletoTransmissao.Boletos.ForEach(b=>b.VerificaSePodeSerTransmitidoParaCancelamentoNaInstituicaoFinanceira((EBanco)consultaBoletoTransmissao.BancoID));

            return consultaBoletoTransmissao;
        }

        public void GravarLogBoleto(int boletoID, BoletoRetornoCaixa boletoRetornoCaixa, UsuarioLogado usuarioLogado)
        {
            var boleto = repository.ObterPorID(boletoID);
            if (boleto == null) return;

            boleto.AdicionarLogTransmissao(boletoRetornoCaixa, usuarioLogado.UsuarioID);
            repository.Atualizar(boleto);
        }
    }
}