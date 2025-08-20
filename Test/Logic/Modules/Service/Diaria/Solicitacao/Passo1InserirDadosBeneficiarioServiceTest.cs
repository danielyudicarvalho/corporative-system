namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria.Solicitacao;
    using Builders.Financeiro;
    using Builders.GestaoPessoal.Colaborador;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Em_Que_O_Beneficiário_Possua_Solicitação_Com_Bloqueio_Ativo_Por_Devolução_De_Valores_Ou_Por_Falta_De_Prestação_De_Contas_Deve_Retornar_Quebra_De_Regra()
        {
            var pessoaFisica = PessoaFisica();
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(true);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_O_Nome_Do_Beneficiário_Da_Solicitação_De_Diária_Deve_Corresponder_Ao_Nome_Da_Pessoa_Física()
        {
            var pessoaFisica = PessoaFisica();
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.Nome, solicitacao.Nome);
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_Em_Que_O_Beneficiário_Seja_Colaborador_Ativo_O_Tipo_Do_Beneficiário_Da_Solicitação_De_Diária_Deve_Corresponder_Ao_Tipo_Do_Beneficiário_Do_Enquadramento_Ativo_Do_Colaborador()
        {
            var pessoaFisica = PessoaFisica();
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID, solicitacao.TipoBeneficiarioValorID);
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_Em_Que_O_Beneficiário_Não_Seja_Colaborador_O_Tipo_Do_Beneficiário_Da_Solicitação_De_Diária_Deve_Ser_Convidado()
        {
            var pessoaFisica = PessoaFisica();
            pessoaFisica.Colaboradores.Clear();
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(pessoaFisica);
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoBeneficiario.Convidado, solicitacao.TipoBeneficiarioValorID);
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_A_Última_Ação_Da_Solicitação_De_Diária_Deve_Ser_Passo_1_Dados_Beneficiário()
        {
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário, solicitacao.UltimaAcaoValorID);
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_Os_Campos_Da_Solicitação_De_Diária_Devem_Corresponder_Aos_Informados_Pelo_Usuário()
        {
            var solicitacaoTela = DiariaSolicitacaoPasso1Valida();
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(solicitacaoTela, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoTela.PessoaFisicaID, solicitacao.PessoaFisicaID);
            Assert.AreEqual(solicitacaoTela.TipoBeneficiarioValorID, solicitacao.TipoBeneficiarioValorID);
            Assert.AreEqual(solicitacaoTela.TipoParticipacaoValorID, solicitacao.TipoParticipacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Pendente()
        {
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PENDENTE, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico()
        {
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any());
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Válido()
        {
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any());
            Assert.True(solicitacao.Historicos.Any(h => h.TipoBeneficiarioValorID == solicitacao.TipoBeneficiarioValorID
                && h.TipoParticipacaoValorID == solicitacao.TipoParticipacaoValorID
                && h.AcaoValorID == solicitacao.UltimaAcaoValorID
                && h.Nome == solicitacao.Nome
                && h.PessoaFisicaID == solicitacao.PessoaFisicaID
                && h.SituacaoValorID == solicitacao.SituacaoValorID));
        }

        [Test]
        public void Dado_Inserir_Dados_Beneficiário_Realizado_Os_Campos_De_Cadastro_Da_Solicitação_De_Diária_Devem_Estar_Válidos()
        {
            _pessoaFisicaRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(PessoaFisica());
            _repository.Setup(_ => _.BeneficiarioPossuiSolicitacoesComBloqueiosAtivos(It.IsAny<int>())).Returns(false);

            var solicitacao = _service.InformarDadosBeneficiario(DiariaSolicitacaoPasso1Valida(), _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, solicitacao.DataCadastro.Date);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacao.UsuarioCadastroID);
        }

        private DiariaSolicitacao DiariaSolicitacaoPasso1Valida()
        {
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComPessoaFisicaID(PessoaFisica().PessoaID)
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .ComTipoBeneficiario(ETipoBeneficiario.Presidente)
                .Criar();
        }
        private PessoaFisica PessoaFisica()
        {
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .ComNome(ECargo.PRESIDENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Presidente)
                .Criar();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComColaboradorEnquadramentoFuncionalID(1574269)
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .ComSituacao(ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var colaborador = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComEnquadramentoFuncional(enquadramento)
                .AdicionarEnquadramentoFuncional(enquadramento)
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(15)
                .Criar();
            var contaBancaria = ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .Criar();
            return PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .AdicionarColaborador(colaborador)
                .ComPessoa(pessoa)
                .AdicionarContaBancaria(contaBancaria)
                .Criar();
        }
    }
}