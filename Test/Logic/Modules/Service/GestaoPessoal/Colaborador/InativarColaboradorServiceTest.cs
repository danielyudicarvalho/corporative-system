namespace Test.Logic.Modules.Service.GestaoPessoal.Colaborador
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.GestaoPessoal.Colaborador;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.GestaoPessoal;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.GestaoPessoal.Colaborador;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class InativarColaboradorServiceTest : BaseColaboradorServiceTest
    {
        [Test]
        public void Dado_Colaborador_Que_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var colaborador = _service.Inativar(1, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var colaborador = ColaboradorValido();
            colaborador.SituacaoValorID = ESituacaoColaborador.INATIVO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Colaborador_Que_Esteja_Vinculado_Ao_Conselheiro_E_O_Conselheiro_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var colaborador = ColaboradorValido();
            var conselheiro = ProfissionalSistemaConselheiroBuilder
                .CriarUmNovoConselheiro()
                .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                .Criar();
            colaborador.PessoaFisica = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(PessoaFisica())
                .AdicionarConselheiro(conselheiro)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.False(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inativar_Colaborador_Realizado_O_Campo_SituaçãoValorID_Deve_Ser_Inativo()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoColaborador.INATIVO, colaborador.SituacaoValorID);
        }

        [Test]
        public void Dado_Inativar_Colaborador_Realizado_Os_Campos_De_Atualização_Devem_Estar_Preenchidos_E_Validos()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.DataAtualizacao.HasValue);
            Assert.True(colaborador.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(Today, colaborador.DataAtualizacao.Value.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, colaborador.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dado_Inativar_Colaborador_Realizado_Em_Que_O_Colaborador_Possuia_Lotações_Ativas_As_Lotações_Ativas_Devem_Ser_Finalizadas_Com_A_DataFinal_Com_O_Dia_Atual()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.False(colaborador.PessoaFisica.PessoasAreasValidas.Any());
            Assert.True(colaborador.PessoaFisica.PessoasAreas.Any(l => l.DataFinal.HasValue && l.DataFinal.Value.Date == Today));
        }

        [Test]
        public void Dado_Inativar_Colaborador_Realizado_Em_Que_O_Colaborador_Possuia_Enquadramento_Ativo_O_Enquadramento_Ativo_Deve_Estar_Finalizado_Com_A_DataFinal_Com_O_Dia_Atual()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.False(colaborador.EnquadramentosAtivos.Any());
            Assert.AreEqual(ESituacaoColaboradorEnquadramentoFuncional.FINALIZADO, colaborador.EnquadramentoFuncional.SituacaoValorID);
            Assert.True(colaborador.EnquadramentoFuncional.DataFinal.HasValue);
            Assert.AreEqual(Today, colaborador.EnquadramentoFuncional.DataFinal.Value.Date);
        }

        [Test]
        public void Dado_Inativar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.EhValido, colaborador.ObterMensagensPorExtenso());
            Assert.True(colaborador.Historicos.Any());
        }

        [Test]
        public void Dado_Inativar_Colaborador_Realizado_O_Colaborador_Deve_Possuir_Histórico_Valido()
        {
            var colaborador = ColaboradorValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(colaborador);

            colaborador = _service.Inativar(colaborador.ColaboradorID, _usuarioLogado);

            Assert.True(colaborador.Historicos.Any(h => h.AcaoValorID == EAcaoColaborador.Inativado && h.SituacaoValorID == ESituacaoColaborador.INATIVO));
        }

        private Colaborador ColaboradorValido()
        {

            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComColaboradorEnquadramentoFuncionalID(1574269)
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(Cargo())
                .ComSituacao(ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
                .Criar();
            return ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComColaboradorID(1)
                .ComPessoaFisica(PessoaFisica())
                .ComMatricula(123)
                .ComDataValidade(Today.AddYears(1))
                .ComEnquadramentoFuncional(enquadramento)
                .AdicionarEnquadramentoFuncional(enquadramento)
                .ComTipoConselho(ETipoConselho.CRC)
                .ComNumeroConselho("321")
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
        }
        private PessoaFisica PessoaFisica()
        {
            var lotacao = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoaAreaID(1596357)
                .ComArea(Area())
                .ComCargo(Cargo())
                .ComDataInicio(Today.AddDays(-1))
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComPessoaID(147)
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarPessoaArea(lotacao)
                .Criar();
        }
        private Area Area()
        {
            var ramal = AreaRamalBuilder
                .CriarUmaNovaAreaRamal()
                .ComRamal(1000)
                .ComAreaRamalID(1574)
                .ComSituacao(ESituacaoAreaRamal.ATIVO)
                .Criar();
            return AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComDescricao(EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS.Descricao())
                .ComSituacao(ESituacaoArea.ATIVA)
                .AdicionarRamal(ramal)
                .Criar();
        }
        private Cargo Cargo()
        {
            return CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.CONTADOR)
                .ComNome(ECargo.CONTADOR.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .Criar();
        }
    }
}