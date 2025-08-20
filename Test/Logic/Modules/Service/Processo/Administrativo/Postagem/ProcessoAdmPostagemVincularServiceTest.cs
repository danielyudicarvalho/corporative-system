namespace Test.Logic.Modules.Service.Processo.Administrativo.Postagem
{
    using Builders.Cadastro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using Moq;
    using NUnit.Framework;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmPostagemVincularServiceTest : BaseProcessoAdmPostagemServiceTest
    {
        [Test]
        public void Dado_Um_Processo_Adm_Interessado_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Vincular_Controle_De_Postagem()
        {
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(Pessoa());

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Adm_Interessado_Em_Que_O_Interessado_Não_Esteja_Cadastrado_No_ECrea_Não_Deve_Permitir_Vincular_Controle_De_Postagem()
        {
            var processoAdmInteressado = ProcessoAdmInteressadoValido();
            processoAdmInteressado.Pessoa = null;
            processoAdmInteressado.PessoaID = null;
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>()));

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        //[Test]
        //public void Dado_Um_Processo_Adm_Interessado_Em_Que_O_Interessado_Já_Possua_Vínculo_De_Controle_De_Postagem_Ativo_Não_Deve_Permitir_Vincular_Controle_De_Postagem()
        //{
        //    var processoAdmInteressado = ProcessoAdmInteressadoValido();
        //    var processoAdmPostagemVinculado = ProcessoAdmPostagemBuilder
        //        .CriarUmNovoProcessoAdmPostagem()
        //        .ComPessoa(processoAdmInteressado.Pessoa)
        //        .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
        //        .Criar();
        //    processoAdmInteressado.ProcessoAdministrativo.ControleDePostagens.Add(processoAdmPostagemVinculado);
        //    _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
        //    _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(processoAdmInteressado.Pessoa);

        //    var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

        //    Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        //}

        [Test]
        public void Dado_Um_Vínculo_De_Controle_De_Postagem_Realizado_O_Campo_SituaçãoValorID_Deve_Ser_Ativo()
        {
            var processoAdmInteressado = ProcessoAdmInteressadoValido();
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(processoAdmInteressado.Pessoa);

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAdmPostagem.ATIVO, processoAdmPostagem.SituacaoValorID);
        }

        [Test]
        public void Dado_Um_Vínculo_De_Controle_De_Postagem_Realizado_O_Campo_UsuarioCadastroID_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var processoAdmInteressado = ProcessoAdmInteressadoValido();
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(processoAdmInteressado.Pessoa);

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAdmPostagem.UsuarioCadastroID);
        }

        [Test]
        public void Dado_Um_Vínculo_De_Controle_De_Postagem_Realizado_O_Campo_DataCadastro_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var processoAdmInteressado = ProcessoAdmInteressadoValido();
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(processoAdmInteressado.Pessoa);

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, processoAdmPostagem.DataCadastro.Date);
        }

        [Test]
        public void Dado_Um_Vínculo_De_Controle_De_Postagem_Realizado_O_Campo_PessoaID_Deve_Corresponder_Ao_Campo_PessoaID_Do_Interessado()
        {
            var processoAdmInteressado = ProcessoAdmInteressadoValido();
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(processoAdmInteressado.Pessoa);

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdmInteressado.PessoaID, processoAdmPostagem.PessoaID);
        }

        [Test]
        public void Dado_Um_Vínculo_De_Controle_De_Postagem_Realizado_O_Campo_ProcessoAdministrativoID_Deve_Corresponder_Ao_Campo_ProcessoAdministrativoID_Do_Interessado()
        {
            var processoAdmInteressado = ProcessoAdmInteressadoValido();
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(processoAdmInteressado.Pessoa);

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdmInteressado.ProcessoAdministrativoID, processoAdmPostagem.ProcessoAdministrativoID);
        }

        [Test]
        public void Dado_Um_Vínculo_De_Controle_De_Postagem_Realizado_O_Campo_AreaCadastroID_Deve_Corresponder_Ao_Campo_AreaAtualID_Do_ProcessoAdministrativo()
        {
            var processoAdmInteressado = ProcessoAdmInteressadoValido();
            _processoAdmInteressadoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmInteressado);
            _pessoaRepository.Setup(_ => _.ObterPorCpfCnpj(It.IsAny<string>())).Returns(processoAdmInteressado.Pessoa);

            var processoAdmPostagem = _service.VincularControlePostagem(1, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdmInteressado.ProcessoAdministrativo.AreaAtualID, processoAdmPostagem.AreaCadastroID);
        }

        private ProcessoAdmInteressado ProcessoAdmInteressadoValido()
        {
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var pessoa = Pessoa();
            return ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(159)
                .ComPessoa(pessoa)
                .ComNome(pessoa.Nome)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
        }
        private Pessoa Pessoa()
        {
            return PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("76686842630")
                .ComNome("Interessado")
                .ComPessoaID(105)
                .ComSituacao(ESituacaoPessoa.ATIVO)
                .Criar();
        }
    }
}