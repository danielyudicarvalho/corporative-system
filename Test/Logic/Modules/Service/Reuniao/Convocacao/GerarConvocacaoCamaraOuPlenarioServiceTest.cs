namespace Test.Logic.Modules.Service.Reuniao.Convocacao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.GestaoPessoal.Colaborador;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class ReuniaoConvocacaoServiceTest
    {
        [Test]
        public void Dado_Gerar_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Em_Que_Nenhum_Conselheiro_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int>(), null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Em_Que_O_Conselheiro_Informado_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Em_Que_O_Conselheiro_Informado_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            var conselheiro = Conselheiro();
            conselheiro.SituacaoValorID = ESituacaoProfissionalSistemaConselheiro.CANCELADO;
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.False(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var convocacaoTela = ConvocacaoTela();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(Conselheiro());

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Nome_Do_Convocado_Deve_Ser_O_Nome_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoTela();
            var conselheiro = Conselheiro();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.Nome, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Nome);
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Email_Do_Convocado_Deve_Ser_O_Email_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoTela();
            var conselheiro = Conselheiro();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.Email, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Email);
        }

        [Test]
        public void Dado_Gerar_Convocação_De_Câmara_Especializada_Ou_Sessão_Plenária_Realizada_Em_Que_O_Convocado_Seja_Conselheiro_O_Cargo_Do_Convocado_Deve_Ser_O_Cargo_Do_Conselheiro()
        {
            var convocacaoTela = ConvocacaoTela();
            var conselheiro = Conselheiro();
            _pautaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PautaValidaParaGerarConvocacao());
            _conselheiroRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(conselheiro);

            var convocacao = _service.Gerar(convocacaoTela.ReuniaoPautaID, convocacaoTela.Texto, convocacaoTela.Convocados.ToList(), new List<int> { 10 }, null, _usuarioLogado);

            Assert.True(convocacao.EhValido, convocacao.ObterMensagensPorExtenso());
            Assert.AreEqual(conselheiro.Profissional.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo, convocacao.ConvocadosAtivos.First(c => c.Conselheiro != null).Cargo);
        }

        private ProfissionalSistemaConselheiro Conselheiro()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(10)
                .ComCpfCnpj("94235276808")
                .ComEmail("email@gmail.com")
                .ComNome("Nome")
                .Criar();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComNome(ECargo.CONSELHEIRO.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Conselheiro)
                .Criar();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComColaboradorEnquadramentoFuncionalID(1574269)
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .ComSituacao(ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var colaboradorConselheiro = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(1574)
                .ComEnquadramentoFuncional(enquadramento)
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
            var pessoaFisicaConselheiro = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .AdicionarColaborador(colaboradorConselheiro)
                .Criar();
            var profissionalConselheiro = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisicaConselheiro)
                .Criar();

            return ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComProfissional(profissionalConselheiro)
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .Criar();
        }
    }
}