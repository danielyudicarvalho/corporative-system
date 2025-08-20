namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo8
{
    using Builders.Cadastro;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DividaAtivaAdmFisicaPasso8ServiceTest
    {
        [Test]
        public void Ao_SalvarPasso8_E_A_Pessoa_Interessada_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaDb = DividaAtiva();
            dividaDb.ObterInteressado().Pessoa = null;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            var divida = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_A_Dívida_Ativa_Do_Tipo_Anuidade_E_A_Pessoa_Interessada_Não_Fo_Profissional_Ou_Empresa_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var dividaDb = DividaAtiva();
            dividaDb.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            dividaDb.ObterInteressado().Pessoa = pessoa;
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            var divida = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Usuario_Logado_Não_Estiver_Na_Area_Da_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaDb = DividaAtiva();
            var usuario = new UsuarioLogado();
            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            var divida = _service.SalvarPasso8(1, usuario);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Possua_Mais_De_Um_Interessado_Ativo_Não_Deve_Permitir_Salvar_Passo8()
        {
            var dividaAtiva = DividaAtiva();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(40)
                .ComSituacao(ESituacao.ATIVO)
                .ComNome("Interessado 2")
                .ComCpfCnpj("67268801548")
                .Criar();
            dividaAtiva.ProcessoAdministrativo.Interessados.Add(interessado);
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _profissionalSistemaRepository.Setup(_ => _.ExistePorCpf(It.IsAny<string>())).Returns(false);
            _empresaSistemaRepository.Setup(_ => _.ExistePorCnpj(It.IsAny<string>())).Returns(false);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Dívida_Ativa_De_Anuidade_Em_Que_O_Interessado_Não_Seja_Profissional_Ou_Empresa_Do_Sistema_Não_Deve_Permitir_Salvar_Passo8()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ObterInteressado().Pessoa = pessoa;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_O_ProcessoAdministrativoID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.ProcessoAdministrativoID = 0;
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Anuidade;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_O_TipoProcessoValorID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.TipoProcessoValorID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_DataRecebimento_For_Igual_A_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DataRecebimento = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_DataRecebimento_For_Maior_Que_A_Data_De_Cadastro_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DataCadastro = Today.AddDays(-1);
            dividaAtiva.DataRecebimento = Today;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_SituacaoValorID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.SituacaoValorID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_UsuarioCadastroID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.UsuarioCadastroID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_DataCadastro_For_Igual_A_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.DataCadastro = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Passar_E_Invocar_O_Método_VerificaSePodeConcluir_E_Não_Tiver_Nenhum_Passo_Informado_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.Passos.Clear();
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_Último_Passo_O_Usuario_UsuarioID_For_Menor_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.Passos.Last().UsuarioID = -1;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_Último_Passo_E_O_PassoValorID_For_Igual_A_Zero_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.Passos.Last().PassoValorID = 0;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_SalvarPasso8_E_Invocar_O_Método_VerificaSePodeConcluir_E_Último_Passo_O_Campo_Data_For_MinValue_Retornar_Quebra_De_Regra()
        {
            var dividaAtiva = DividaAtiva();
            dividaAtiva.Passos.Last().Data = MinValue;
            _repository.Setup(_ => _.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaAtiva);
            _repository.Setup(_ => _.NumeroCDAJaFoiUtilizado(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _profissionalSistemaRepository.Setup(_ => _.ObterPorCpf(It.IsAny<string>())).Returns(ProfissionalSistema);

            dividaAtiva = _service.SalvarPasso8(1, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }
    }
}