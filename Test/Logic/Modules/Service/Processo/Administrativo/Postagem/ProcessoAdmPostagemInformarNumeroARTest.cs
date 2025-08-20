namespace Test.Logic.Modules.Service.Processo.Administrativo.Postagem
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Postagem;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Postagem;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmPostagemInformarNumeroARTest : BaseProcessoAdmPostagemServiceTest
    {
        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Não_Tenha_Informado_O_Controle_De_Postagem_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdmPostagem = _service.InformarNumeroAR(null, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Não_Tenha_Informado_O_Campo_ProcessoAdmPostagemID_Retornar_Quebra_De_Regra()
        {
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_O_Número_Já_Foi_Utilizdado_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComNumeroAR("JU216902564BR")
                .ComControlePostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(true);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Processo_Adm_Postagem_Em_Que_A_Situação_Não_Seja_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.SituacaoValorID = ESituacaoProcessoAdmPostagem.CANCELADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComProcessoAdmPostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Processo_Adm_Postagem_Em_Que_A_Situação_Do_Processo_Administrativo_Não_Seja_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComProcessoAdmPostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Processo_Adm_Postagem_Em_Que_A_Área_Atual_Do_Processo_Administrativo_Não_Pertença_A_Área_Do_Usuário_Logado_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.AreaAtual.AreaID = processoAdmPostagem.ProcessoAdministrativo.AreaAtual.AreaID + 1;
            processoAdmPostagem.ProcessoAdministrativo.AreaAtualID = processoAdmPostagem.ProcessoAdministrativo.AreaAtual.AreaID;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComProcessoAdmPostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Processo_Adm_Postagem_Em_Que_O_Processo_Administrativo_Não_Tenha_Sido_Recebido_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.UsuarioRecebimentoAtual = null;
            processoAdmPostagem.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComProcessoAdmPostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Processo_Adm_Postagem_Em_Que_O_Interessado_Do_Processo_Administrativo_Não_Esteja_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.ProcessoAdministrativo.Interessados.ToList().ForEach(i => i.SituacaoValorID = ESituacao.CANCELADO);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComProcessoAdmPostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Processo_Adm_Postagem_Em_Que_O_Usuário_Logado_Não_Esteja_Lotado_Na_Area_De_Cadastro_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.AreaCadastroID = 1000;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComProcessoAdmPostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_E_Processo_Adm_Postagem_Em_Que_O_Campo_SituaçãoPostagemValorID_Seja_Enviado_Aos_Correios_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.UltimoControlePostagemID = 10;
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.ENVIADO_AOS_CORREIOS;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComProcessoAdmPostagemID(processoAdmPostagem.ProcessoAdmPostagemID)
                .Criar();

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_E_Não_Informar_Numero_Do_AR_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.NumeroAR = string.Empty;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_E_Não_Informar_Endereco_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.Cep = string.Empty;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_E_Informar_Endereço_De_Caixa_Postal_Com_Logradouro_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.CaixaPostal = "123456";
            controle.Logradouro = "Logradouro";
            controle.Numero = string.Empty;
            controle.Bairro = string.Empty;
            controle.Complemento = string.Empty;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_E_Informar_Endereço_De_Caixa_Postal_Com_Bairro_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.CaixaPostal = "123456";
            controle.Logradouro = string.Empty;
            controle.Numero = string.Empty;
            controle.Bairro = "Bairro";
            controle.Complemento = string.Empty;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_E_Informar_Endereço_De_Caixa_Postal_Com_Número_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.CaixaPostal = "123456";
            controle.Logradouro = string.Empty;
            controle.Numero = "12345";
            controle.Bairro = string.Empty;
            controle.Complemento = string.Empty;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_E_Informar_Endereço_De_Caixa_Postal_Com_Complemento_Retornar_Quebra_De_Regra()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.CaixaPostal = "123456";
            controle.Logradouro = string.Empty;
            controle.Numero = string.Empty;
            controle.Bairro = string.Empty;
            controle.Complemento = "Complemento";

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_Que_Satisfaçam_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_Com_A_Situação_Da_Postagem_NÃO_POSTADO_Retornar_Sucesso()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.NÃO_POSTADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_Com_A_Situação_Da_Postagem_DEVOLVIDO_COM_MOTIVO_Retornar_Sucesso()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_Com_A_Situação_Da_Postagem_INFORMADO_IDENTIFICAÇÃO_AR_Retornar_Sucesso()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_Com_A_Situação_Da_Postagem_PUBLICADO_EM_DIÁRIO_OFICIAL_Retornar_Sucesso()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            processoAdmPostagem.SituacaoPostagemValorID = ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_A_Situação_Da_Postagem_Deve_Ser_INFORMADO_IDENTIFICAÇÃO_AR()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR, processoAdmPostagem.SituacaoPostagemValorID);
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_O_Nome_No_Controle_De_Postagem_Deve_Ser_O_Mesmo_Do_Vinculo()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdmPostagem.Pessoa.Nome, processoAdmPostagem.UltimoControlePostagem.Nome);
        }

        [Test]
        public void Ao_Informar_Numero_Do_AR_No_Processo_Adm_Postagem_O_Nome_No_Controle_De_Postagem_O_UsuarioCadastroARID_Deve_Ser_O_Mesmo_Do_Usuario_Logado()
        {
            var processoAdmPostagem = ProcessoAdmPostagemValido();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdmPostagem);
            _controlePostagemRepository.Setup(x => x.NumeroARJaFoiUtilizado(It.IsAny<string>())).Returns(false);
            var controle = ControleTeste();
            controle.ProcessoAdmPostagemID = processoAdmPostagem.ProcessoAdmPostagemID;

            processoAdmPostagem = _service.InformarNumeroAR(controle, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, processoAdmPostagem.UltimoControlePostagem.UsuarioCadastroARID);
        }

        private ControlePostagem ControleTeste()
        {
            return ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(Now)
                .ComUsuarioCadastroID(5)
                .ComCep("79037100")
                .ComBairro("Bairro")
                .ComNome("José")
                .ComNumero("150")
                .ComMunicipioID(150)
                .ComLogradouro("Logradouro")
                .ComNumeroAR("JT158504897BR")
                .ComBairro("Bairro")
                .ComUsuarioCadastroID(15)
                .ComComplemento("Complemento")
                .Criar();
        }
        private ProcessoAdmPostagem ProcessoAdmPostagemValido()
        {
            var pessoa = Pessoa();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área")
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .Criar();
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComProcessoAdmInteressadoID(159)
                .ComPessoa(pessoa)
                .ComNome(pessoa.Nome)
                .ComCpfCnpj(pessoa.CpfCnpj)
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdministrativo(processoAdministrativo)
                .Criar();
            processoAdministrativo.Interessados.Add(interessado);
            return ProcessoAdmPostagemBuilder
                .CriarUmNovoProcessoAdmPostagem()
                .ComAreaCadastro(area)
                .ComDataLimite(Today)
                .ComPessoa(pessoa)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.NÃO_POSTADO)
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