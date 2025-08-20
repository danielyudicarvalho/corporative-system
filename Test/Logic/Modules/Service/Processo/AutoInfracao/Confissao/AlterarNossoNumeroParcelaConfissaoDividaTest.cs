namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Confissao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Financeiro;
    using Builders.Financeiro.Boleto;
    using Builders.Fiscalizacao.Ficha;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Financeiro.Boleto;
    using global::Domain.Logic.Entities.Galera.Financeiro;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao.Confissao;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AlterarNossoNumeroParcelaConfissaoDividaTest : BaseProcessoAIServiceTest
    {
        public AlterarNossoNumeroParcelaConfissaoDividaTest()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(1, NovoNossoNumeroParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Em_Que_O_Termo_De_Confissão_De_Dívida_Não_Esteja_Ativo_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, NovoNossoNumeroParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Novo_Nosso_Número_Não_Exista_No_ECrea_E_No_Sistema_Legado_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, NovoNossoNumeroParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Novo_Nosso_Número_Seja_Do_ECrea_E_Que_Não_Pertença_Ao_Autuado_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoAutuado = BoletoAutuado();
            boletoAutuado.PagadorPessoa.PessoaID = boletoAutuado.PagadorPessoa.PessoaID + 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(boletoAutuado);
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, NovoNossoNumeroParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Novo_Nosso_Número_Seja_Do_Sistema_Legado_E_Que_Não_Pertença_Ao_Autuado_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var boletoAutuado = BoletoSistemaLegadoAutuado();
            boletoAutuado.Cpf = "12345678911";
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(x => x.ObterPorNossoNumero(It.IsAny<string>())).Returns(boletoAutuado);
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, NovoNossoNumeroParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Novo_Nosso_Número_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.NossoNumero = string.Empty;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_A_SituaçãoPenalidadeValorID_Do_Último_Julgamento_Seja_Diferente_De_Grau_Máximo_Ou_Mínimo_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.Julgamentos.ToList().ForEach(j => j.SituacaoPenalidadeValorID = ESituacaoPenalidade.Arquivamento);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, NovoNossoNumeroParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Valor_Do_Novo_Nosso_Número_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.Valor = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_A_Data_De_Vencimento_Do_Novo_Nosso_Número_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.DataVencimento = MinValue;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Número_Da_Parcela_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.Numero = 0;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Número_Da_Parcela_Não_Exista_No_Termo_De_Confissão_De_Dívida_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.Numero = 2;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Número_Da_Parcela_Exista_No_Termo_De_Confissão_De_Dívida_Mas_Não_Esteja_Ativa_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(t => t.Parcelas.ToList().ForEach(p => p.SituacaoValorID = ESituacaoProcessoAIConfissaoDivida.CANCELADO));
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.Numero = 1;
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Novo_Nosso_Número_Seja_O_Mesmo_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.NossoNumero = "123456";
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Termo_De_Confissão_Possua_Parcelas_Posteriores_A_Alterada_E_A_Data_De_Vencimento_Informada_Seja_Maior_Que_A_Da_Próxima_Parcela_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(x =>
            {
                x.QuantidadeParcela = 3;
                x.Valor = 300;

                var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                    .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                    .ComNossoNumero("12345678")
                    .ComValor(50)
                    .ComDataVencimento(Today.AddDays(40))
                    .ComBoletoID(1)
                    .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                    .ComNumero(2)
                    .Criar();
                x.Parcelas.Add(confissaoDividaParcela);
                confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                    .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                    .ComNossoNumero("123456789")
                    .ComValor(50)
                    .ComDataVencimento(Today.AddDays(50))
                    .ComBoletoID(1)
                    .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                    .ComNumero(3)
                    .Criar();
                x.Parcelas.Add(confissaoDividaParcela);
            });
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            novoNossoNumero.DataVencimento = Today.AddDays(45);
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_A_Parcela_A_Ser_Alterada_Esteja_Paga_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            processoAutoInfracao.ConfissoesDeDivida.ToList().ForEach(x => x.Parcelas.ToList().ForEach(p =>
            {
                p.DataPagamento = Today;
                p.ValorPago = p.Valor;
            }));
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Em_Que_O_Novo_Nosso_Número_Já_Esteja_Sendo_Ultilizado_Por_Outra_Parcela_Ativa_Não_Deve_Permitir_Alterar_O_Nosso_Número()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(true);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, NovoNossoNumeroParcelaConfissaoDividaValido(), _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_SituaçãoValorID_Da_Parcela_Alterada_Deve_Estar_Com_A_Situação_De_Substituída()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var parcelaFicouSubstituida = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Any(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == novoNossoNumero.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaFicouSubstituida);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_DataAtualizacao_Da_Parcela_Alterada_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == novoNossoNumero.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaAlterada.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_DataAtualizacao_Da_Parcela_Alterada_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == novoNossoNumero.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaAlterada.DataAtualizacao.HasValue);
            Assert.AreEqual(parcelaAlterada.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Parcela_Alterada_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == novoNossoNumero.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(parcelaAlterada.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_UsuarioAtualizacaoID_Da_Parcela_Alterada_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == novoNossoNumero.Numero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(parcelaAlterada.UsuarioAtualizacaoID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Termo_De_Confissão_Deve_Possuir_A_Nova_Parcela_Ativa()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Any(p => p.Numero == novoNossoNumero.Numero && p.NossoNumero == novoNossoNumero.NossoNumero));
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_ParcelaSubstitutaID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Estar_Preenchida()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == novoNossoNumero.Numero && p.NossoNumero == novoNossoNumero.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaParcela.ParcelaSubstitutaID.HasValue);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_ParcelaSubstitutaID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Ser_O_ProcessoAIConfissaoDividaParcelaID_Da_Parcela_Alterada()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var parcelaAlterada = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().Parcelas.Last(p => p.SituacaoValorID == ESituacaoProcessoAIConfissaoDivida.SUBSTITUÍDO && p.Numero == novoNossoNumero.Numero);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == novoNossoNumero.Numero && p.NossoNumero == novoNossoNumero.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.ParcelaSubstitutaID, parcelaAlterada.ProcessoAIConfissaoDividaParcelaID);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_Em_Que_O_Novo_Nosso_Número_Pertença_Ao_ECrea_O_Campo_BoletoID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == novoNossoNumero.Numero && p.NossoNumero == novoNossoNumero.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.True(novaParcela.BoletoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_Em_Que_O_Novo_Nosso_Número_Pertença_Ao_Sistema_Legado_O_Campo_BoletoID_Da_Nova_Parcela_Do_Termo_De_Confissão_Não_Deve_Estar_Preenchido()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == novoNossoNumero.Numero && p.NossoNumero == novoNossoNumero.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(novaParcela.BoletoID.HasValue);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_DataCadastro_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == novoNossoNumero.Numero && p.NossoNumero == novoNossoNumero.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.DataCadastro.Date, Today);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_UsuarioDataCadastroID_Da_Nova_Parcela_Do_Termo_De_Confissão_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var novaParcela = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last().ParcelasAtivas.Last(p => p.Numero == novoNossoNumero.Numero && p.NossoNumero == novoNossoNumero.NossoNumero);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novaParcela.UsuarioCadastroID, _usuarioLogado.UsuarioID);
        }

        [Test]
        public void Dada_Uma_Alteração_De_Nosso_Número_Realizada_O_Campo_Valor_Do_Termo_De_Confissão_Deve_Corresponder_A_Somatório_Das_Parcelas_Ativas()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoValido();
            var novoNossoNumero = NovoNossoNumeroParcelaConfissaoDividaValido();
            _repository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracao);
            _boletoRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>()));
            _boletoGaleraRepository.Setup(_ => _.ObterPorNossoNumero(It.IsAny<string>())).Returns(BoletoSistemaLegadoAutuado());
            _processoAIConfissaoDividaParcelaRepository.Setup(_ => _.ExisteParcelaAtivaComNossoNumero(It.IsAny<string>())).Returns(false);

            processoAutoInfracao = _service.AlterarNossoNumeroParcelaConfissaoDivida(processoAutoInfracao.ProcessoAutoInfracaoID, novoNossoNumero, _usuarioLogado);
            var termoConfissaoDivida = processoAutoInfracao.ConfissoesDeDividaComSituacao(ESituacaoProcessoAIConfissaoDivida.ATIVO).Last();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(termoConfissaoDivida.Valor, termoConfissaoDivida.ParcelasAtivas.Sum(t => t.Valor));
        }

        private ProcessoAIConfissaoDividaParcela NovoNossoNumeroParcelaConfissaoDividaValido()
        {
            return ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComNumero(1)
                .ComNossoNumero("1234567")
                .ComValor(100)
                .ComDataVencimento(Today.AddDays(30))
                .Criar();
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoValido()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado")
                .ComCpfCnpj("99999999999")
                .ComEmail("interessado@gmail.com")
                .ComPessoaID(10)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComAreaAtual(areaAtual)
                .ComNumeroProtocolo("123456")
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarDocumento(documento)
                .AdicionarInteressado(interessado)
                .Criar();
            var confissaoDivida = ProcessoAIConfissaoDividaBuilder
                .CriarUmNovoProcessoAIConfissaoDivida()
                .ComProcessoAIConfissaoDividaID(1)
                .ComProcessoAutoInfracaoID(1)
                .ComValor(200)
                .ComQuantidadeParcela(1)
                .ComDataGeracao(Today.AddDays(-30))
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .Criar();
            var confissaoDividaParcela = ProcessoAIConfissaoDividaParcelaBuilder
                .CriarUmNovoProcessoAIConfissaoDividaParcelaBuilder()
                .ComProcessoAIConfissaoDividaParcelaID(10)
                .ComNossoNumero("123456")
                .ComValor(200)
                .ComDataVencimento(Today)
                .ComBoletoID(1)
                .ComSituacaoValorID(ESituacaoProcessoAIConfissaoDivida.ATIVO)
                .ComNumero(1)
                .Criar();
            confissaoDividaParcela.ConfissaoDivida = confissaoDivida;
            confissaoDivida.Parcelas.Add(confissaoDividaParcela);
            var penalidade = PenalidadeBuilder
                .CriarUmaNovaPenalidade()
                .ComNome("Penalidade")
                .ComSituacao(ESituacao.ATIVO)
                .ComTipoCriterioCobrancaMaximoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMaximoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComTipoCriterioCobrancaMinimoPessoaFisica(ETipoCriterioCobrancaAutoInfracaoPF.Multa________PF________Alínea_A________Grau_Mínimo)
                .ComTipoCriterioCobrancaMinimoPessoaJuridica(ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Mínimo)
                .Criar();
            var irregularidadeFiscalizada = IrregularidadeFiscalizadaBuilder
                .CriarUmaNovaIrregularidadeFiscalizada()
                .ComIrregularidadeFiscalizadaID(1)
                .ComNome("Irregularidade")
                .ComDescricao("Irregularidade")
                .ComPenalidade(penalidade)
                .ComSituacao(ESituacaoIrregularidadeFiscalizada.ATIVO)
                .Criar();
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.EM_PAGAMENTO)
                .AdicionarConfissaoDivida(confissaoDivida)
                .ComIrregularidadeFiscalizada(irregularidadeFiscalizada)
                .Criar();
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComAnexoID(1)
                .ComChavePrimariaTabela(1)
                .ComArquivo(new byte[10])
                .ComArquivoID(Guid.NewGuid())
                .ComNomeArquivo("Anexo.pdf")
                .ComNomeTabela("NomeTabela")
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoPrimeiraInstancia = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComDescricao("Primeira Instância")
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComNome("Relator")
                .ComPessoaID(1)
                .Criar();
            var processoAIJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComNivelInstancia(ENivelInstanciaProcesso.Primeira_Instância)
                .ComProcessoAIInstanciaJulgadora(processoPrimeiraInstancia)
                .ComDataEnvioInstancia(Today.AddDays(-5))
                .ComDataDecisaoInstancia(Today)
                .ComExercicioSessao(Today.Year)
                .ComRelatorProcesso(relator)
                .ComNumeroSessao(123)
                .ComTipoSessao(ETipoSessao.Extraordinária)
                .ComSituacaoPenalidade(ESituacaoPenalidade.Grau_máximo)
                .ComAnexo(anexo)
                .ComProcessoAIJulgamentoID(1)
                .ComProcessoAutoInfracao(processoAutoInfracao)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            processoAutoInfracao.Julgamentos.Add(processoAIJulgamento);
            processoAutoInfracao.ProcessoAIJulgamentoValido = processoAIJulgamento;
            processoAutoInfracao.ProcessoAIJulgamentoValidoID = processoAIJulgamento.ProcessoAIJulgamentoID;
            return processoAutoInfracao;
        }
        private Boleto BoletoAutuado()
        {
            var pagador = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComNome("Pagador")
                .ComCpfCnpj(ProcessoAutoInfracaoValido().ObterAutuado().CpfCnpj)
                .Criar();
            var titulo = TituloBuilder
                .CriarUmTitulo()
                .ComDataVencimento(Today)
                .ComValor(100)
                .ComSaldo(100)
                .ComTipoCriterioCobrancaID((ETipoCriterioCobranca)ETipoCriterioCobrancaAutoInfracaoPJ.Multa________PJ________Alínea_A________Grau_Máximo)
                .ComSituacao(ESituacaoTitulo.ATIVO)
                .ComPessoa(pagador)
                .Criar();
            var guia = GuiaBuilder
                .CriarUmaGuia()
                .ComTitulo(titulo)
                .ComValor(titulo.Valor)
                .ComSituacao(ESituacaoGuia.ATIVO)
                .ComExercicio(Today.Year)
                .Criar();
            titulo.Guias.Add(guia);
            return BoletoBuilder
                .CriarUmNovoBoleto()
                .ComBoletoID(1)
                .ComDataVencimento(Today.AddDays(30))
                .ComNossoNumero("1234567")
                .ComPagadorPessoa(pagador)
                .AdicionarGuia(guia)
                .ComValor(guia.Valor)
                .Criar();
        }
        private BoletoGaleraPoco BoletoSistemaLegadoAutuado()
        {
            return new BoletoGaleraPoco
            {
                Cpf = ProcessoAutoInfracaoValido().ObterAutuado().CpfCnpj,
                Vencimento = Today.AddDays(30),
                Valor = 100,
                NossoNumero = "1234567"
            };
        }
    }
}