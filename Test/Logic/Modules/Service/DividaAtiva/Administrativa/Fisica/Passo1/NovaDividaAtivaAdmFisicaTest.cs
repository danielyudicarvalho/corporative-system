namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa.Fisica.Passo1
{
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.DividaAtiva;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.Entities.Autenticacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    public class NovaDividaAtivaAdmFisicaTest : BaseDividaAtivaAdmFisicaTest
    {
        private const string _processo = "123456/2018";
        private const int _pessoaID = 5;

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_E_Não_Informar_O_Numero_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var divida = _service.Nova(null, null, 0, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_E_O_Numero_Do_Processo_Ja_Estiver_Cadastrado_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(true);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(null, _processo, 0, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_E_A_PessoaID_Informada_Não_For_Encontrada_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(null, _processo, _pessoaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_Do_Tipo_Anuidade_E_A_Pessoa_Não_For_Empresa_Ou_Profissional_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_Do_Tipo_Anuidade_E_Não_Informar_A_Data_Recebimento_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissional);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_E_A_Data_Recebimento_For_Maior_Que_Atual_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today.AddDays(2))
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_Do_Tipo_Anuidade_E_O_Usuário_Logado_Não_Pertencer_A_Área_Da_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComDataRecebimento(Today)
                .Criar();
            var usuario = new UsuarioLogado();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissional);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, usuario);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_E_Não_Informar_O_Tipo_Da_Dívida_Retornar_Quebra_De_Regra()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDataRecebimento(Today)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Ativa_Do_Tipo_Anuidade_Que_Atenda_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComDataRecebimento(Today)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(profissional);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Verifica_Se_O_ProcessoAdm_Foi_Gravado()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.ProcessoAdministrativoID > 0);
        }

        [Test]
        public void Dado_Cadastrar_Dívida_Ativa_Em_Que_O_Número_Do_Processo_Pertença_A_Uma_Dívida_Ativa_Excluída_O_ProcessoAdm_Da_Dívida_Ativa_Deve_Ser_O_Mesmo_Da_Dívida_Ativa_Cancelada()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(159753)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .Criar();
            var dividaAtivaCancelada = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComSituacao(ESituacaoDividaAtiva.EXCLUÍDA)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>())).Returns(dividaAtivaCancelada);

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaCancelada.ProcessoAdministrativoID, divida.ProcessoAdministrativoID);
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Verifica_Se_A_Situação_E_PRÉ_CADASTRO()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.PRÉ_CADASTRO, divida.SituacaoValorID);
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Verifica_Se_A_Data_De_Recebimento_Foi_Gravada()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaTela.DataRecebimento, divida.DataRecebimento);
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Verifica_Se_Último_Passo_É_Passo_1_Dados_Cadastrais()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoDividaAtiva.Passo_1________Dados_Cadastrais, divida.Passos.Last().PassoValorID);
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Verifica_Se_Usuario_De_Cadastro_Foi_Gravada()
        {
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, divida.UsuarioCadastroID);
        }

        [Test]
        public void Ao_Cadastrar_Uma_Nova_Dívida_Verifica_Se_Último_Passo_Foi_Gravada()
        {
            var dividaTela = DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(Today)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("03738635513")
                .ComPessoaID(5)
                .ComNome("José Teste")
                .Criar();
            _repository.Setup(x => x.ExisteDividaParaOProcessoAdm(It.IsAny<string>())).Returns(false);
            _pessoaRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(pessoa);
            _repository.Setup(_ => _.ObterPorNumeroProtocolo(It.IsAny<string>()));

            var divida = _service.Nova(dividaTela, _processo, _pessoaID, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.UltimaDividaAtivaAtualizacaoPassoID.HasValue);
        }
    }
}