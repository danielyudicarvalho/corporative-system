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
    using global::Domain.Logic.Entities.DividaAtiva;
    using Moq;
    using NUnit.Framework;
    using System;

    public class AlterarDadosCadastraisDividaAtivaAdmFisicaTest : BaseDividaAtivaAdmFisicaTest
    {
        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_E_Não_Informar_E_Não_Encontrar_A_Dívida_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>()));

            var divida =  _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.False(divida.EhValido,divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_E_A_Pessoa_Interessada_Estiver_Nula_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();

            var dividaDb = ObterDivida();
            dividaDb.ObterInteressado().Pessoa = null;

            _repository.Setup(x => x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_Do_Tipo_Anuidade_E_A_Pessoa_Interessada_Não_Fo_Profissional_Ou_Empresa_Do_Sistema_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();

            var pessoa = PessoaBuilder.CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();

            var dividaDb = ObterDivida();
            dividaDb.ObterInteressado().Pessoa = pessoa;

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_O_Usuario_Logado_Não_Estiver_Na_Area_Da_Dívida_Ativa_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();

            var dividaDb = ObterDivida();

            var usuario = new UsuarioLogado();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, usuario);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_E_A_Dívida_Não_Estiver_Com_A_Situação_Pre_Cadastro_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .Criar();

            var dividaDb = ObterDivida();
            dividaDb.SituacaoValorID = ESituacaoDividaAtiva.GERADO;

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_E_A_Dívida_Não_Informar_O_Tipo_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComDataRecebimento(DateTime.Today)
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_E_A_Dívida_Não_Informar_A_Data_Recebimento_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_E_A_Dívida_E_Informar_A_Data_Recebimento_Maior_Que_A_Data_De_Cadastro_Retornar_Quebra_De_Regra()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(DateTime.Today.AddDays(5))
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.False(divida.EhValido, divida.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Ativa_Do_Tipo_Anuidade_Que_Atenda_Todas_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(DateTime.Today.AddDays(-1))
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
        }
      
        [Test]
        public void Ao_Atualizar_Uma_Dívida_Verifica_Se_A_Situação_E_PRÉ_CADASTRO()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(DateTime.Today.AddDays(-1))
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDividaAtiva.PRÉ_CADASTRO, divida.SituacaoValorID);
        }
        [Test]
        public void Ao_Atualizar_Uma_Dívida_Verifica_Se_A_Data_De_Recebimento_Foi_Gravada()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(DateTime.Today.AddDays(-1))
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaTela.DataRecebimento, divida.DataRecebimento);
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Verifica_Se_Último_Passo_É_Passo_1_Dados_Cadastrais()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(DateTime.Today.AddDays(-1))
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(EPassoDividaAtiva.Passo_1________Dados_Cadastrais, divida.UltimoPasso.PassoValorID);
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Verifica_Se_Usuario_De_Atualizacao_Foi_Gravada()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(DateTime.Today.AddDays(-1))
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, divida.UsuarioAtualizacaoID);
        }

        [Test]
        public void Ao_Atualizar_Uma_Dívida_Verifica_Se_Último_Passo_Foi_Gravada()
        {
            var dividaTela = DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Auto_de_infração)
                .ComDataRecebimento(DateTime.Today.AddDays(-1))
                .Criar();

            var dividaDb = ObterDivida();

            _repository.Setup(x =>x.ObterPorIDComSituacaoPreCadastro(It.IsAny<int>())).Returns(dividaDb);

            var divida = _service.AlterarDadosCadastrais(dividaTela, _usuarioLogado);

            Assert.True(divida.EhValido, divida.ObterMensagensPorExtenso());
            Assert.True(divida.UltimoPasso != null);
        }

        DividaAtiva ObterDivida()
        {

            var pessoa = PessoaBuilder.CriarUmaNovaPessoa()
                .ComCpfCnpj("65035520846")
                .ComPessoaID(5)
                .ComNome("Interessado")
                .Criar();

            var pessoaFisica = PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .Criar();

            var profissional = ProfissionalSistemaBuilder.CriarUmNovoProfissional()
                .AdicionarPessoaFisica(pessoaFisica)
                .Criar();

            var interessado = ProcessoAdmInteressadoBuilder.CriarUmNovoProcessoAdmInteressado()
                .ComPessoa(profissional)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComPessoaID(pessoa.PessoaID)
                .ComNome(pessoa.Nome)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();


            var processoAdm = ProcessoAdministrativoBuilder.CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(5)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNumeroProtocolo("1234567890")
                .AdicionarInteressado(interessado)
                .Criar();

            var passo = DividaAtivaAtualizacaoPassoBuilder.CriarUmaNovaDividaAtivaAtualizacaoPasso()
                .ComPasso(EPassoDividaAtiva.Passo_1________Dados_Cadastrais)
                .ComData(DateTime.Now)
                .ComUsuarioID(5)
                .ComDividaAtivaAtualizacaoPassoID(5)
                .ComDividaAtivaID(5)
                .Criar();

            return DividaAtivaBuilder.CriarUmaNovaDividaAtiva()
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComSituacao(ESituacaoDividaAtiva.PRÉ_CADASTRO)
                .ComDataRecebimento(DateTime.Today)
                .ComDataCadastro(DateTime.Now)
                .ComUsuarioCadastroID(5)
                .ComProcessoAdministrativoID(5)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarPasso(passo)
                .ComUltimoPasso(passo)
                .Criar();
        }
    }
}
