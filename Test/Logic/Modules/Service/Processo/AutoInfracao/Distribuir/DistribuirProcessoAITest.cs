namespace Test.Logic.Modules.Service.Processo.AutoInfracao.Distribuir
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Processo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class DistribuirProcessoAITest : BaseProcessoAIServiceTest
    {
        public DistribuirProcessoAITest()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Que_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            var processoAutoInfracaoID = 0;
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Cujo_Relator_Não_Exista_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .Criar();
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(0)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Cujo_Relator_Não_Pertença_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(5)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(4)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            relatorBD.PessoasAreas = new List<PessoaArea>();
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Que_A_Situacao_Do_Profissional_Relator_Nao_For_Ativo_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;

            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Que_O_Relator_Nao_For_Conselheiro_Ativo_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;

            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ENCERRADO)
                    .Criar())
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Que_O_Relator_For_Suplente_E_Conselheiro_O_Conselheiro_Efetivo_Nao_Estiver_Licenciado_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;

            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder
                    .CriarUmNovoConselheiro()
                    .ComProfissionalSistemaConselheiroID(5)
                    .ComConselheiroEfetivo(ProfissionalSistemaConselheiroBuilder
                        .CriarUmNovoConselheiro()
                        .ComProfissionalSistemaConselheiroID(6666)
                        .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                        .Criar())
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();

            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Cujo_Relator_Não_Possua_Usuario_Ativo_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            var area = AreaBuilder.CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(4)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Que_Não_Foi_Recebido_Ao_Invocar_O_Service_De_Recebimento_E_Retornar_Invalido_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(4)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .Criar();
            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            processoRecebimentoRetorno.AdicionarQuebraDeRegra("Não foi possível receber o processo ADM!");
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Cujo_Julgamento_Não_Pertence_Ao_Processo_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComAreaAtual(area)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(4)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .Criar();
            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Cujo_A_Situação_Seja_Invalida_Para_Distribuição_Deve_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComArea(area)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ARQUIVADO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAtribuirRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAtribuirRetorno);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Cujo_Processo_Administrativo_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAtribuirRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAtribuirRetorno);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_Infração_Cujo_A_Instancia_Julgadora_E_O_CONFEA_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Plenário_do_CONFEA)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAtribuirRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAtribuirRetorno);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_De_E_Não_For_Possível_Invocar_A_Service_Para_Atribuir_O_Processo_Adm_Ao_Relator_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAtribuirRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            processoAtribuirRetorno.AdicionarQuebraDeRegra("Não foi possível atribuir o processo adm!");
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAtribuirRetorno);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Que_A_Area_Do_Processo_Adm_For_Diferente_Da_Area_Da_Instancia_Julgador_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();

            var areaInstancia = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area Instancia")
                .ComAreaID(99)
                .Criar();

            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(areaInstancia)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;

            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            var processoRecebimentoRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAtribuirRetorno = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoRecebimentoRetorno);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAtribuirRetorno);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Que_Que_Esteja_Bloqueado_Para_Distribuição_Por_Outro_Usuário_Deve_Retornar_Quebra_De_Regra()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .ComUsuarioBloqueioDistribuicaoID(_usuarioLogado.UsuarioID + 1)
                .Criar();
            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Com_Bloqueio_De_Distribuição_Que_Satisfaçam_Todas_Regras_De_Negócio_Deve_Retornar_Sucesso_E_O_Campo_UsuarioBloqueioDistribuicaoID_Não_Deve_Estar_Preenchido()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .ComUsuarioBloqueioDistribuicaoID(_usuarioLogado.UsuarioID)
                .Criar();
            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.UsuarioBloqueioDistribuicaoID.HasValue);
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Que_Satisfaçam_Todas_Regras_De_Negócio_Retornar_Sucesso()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;

            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
                
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Verificar_Se_A_Situação_E_O_Histórico_Foi_Gravado()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComArea(area)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();

            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Relator")
                .ComEmail("teste@teste.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);
            var historico = processoAutoInfracao.Historicos.First();

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO, processoAutoInfracao.SituacaoValorID);
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO, historico.SituacaoValorID);
            Assert.AreEqual(EAcaoProcessoAutoInfracao.Distribuído, historico.AcaoValorID);
            Assert.AreEqual(relatorPessoaID, historico.RelatorPessoaID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, historico.UsuarioCadastroID);
        }

        [Test]
        public void Ao_Distribuir_Um_Processo_De_Auto_Verificar_Se_O_Relator_Foi_Gravado()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_RELATO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();

            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;

            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorBD = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaArea = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorBD)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorBD)
                .Criar();
            area.PessoasAreas.Add(pessoaArea);
            relatorBD.PessoasAreas = new List<PessoaArea> { pessoaArea };
            relatorBD.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorBD);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelator);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelator, _usuarioLogado);
            var relator = processoAutoInfracao.Julgamentos.First().ProcessoAIJulgamentoRelator;

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(relatorPessoaID, relator.RelatorPessoaID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, relator.UsuarioCadastroID);
        }

        [Test]
        public void Dada_Distribuição_Realizada_Com_Sucesso_De_Um_Processo_De_Auto_Que_Já_Havia_Sido_Distribuído_Anteriormente_O_Último_Julgamento_Deve_Possuir_Os_Campos_Preenchido_Com_O_Novo_Relator()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaAreaRelator = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relator)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relator)
                .Criar();
            area.PessoasAreas.Add(pessoaAreaRelator);
            relator.PessoasAreas = new List<PessoaArea> { pessoaAreaRelator };
            relator.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIJulgamentoRelator(processoAIJulgamentoRelator)
                .ComRelatorProcesso(relator)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .Criar();
            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;
            var novoRelatorPessoaID = relatorPessoaID + 1;
            var usuarioRelatorNovo = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(novoRelatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorNovo = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(novoRelatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaAreaNovo = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorNovo)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorNovo)
                .Criar();
            area.PessoasAreas.Add(pessoaAreaNovo);
            relatorNovo.PessoasAreas = new List<PessoaArea> { pessoaAreaNovo };
            relatorNovo.Usuarios = new List<Usuario> { usuarioRelatorNovo };
            var processoAIJulgamentoRelatorNovo = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(novoRelatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorNovo);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelatorNovo);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelatorNovo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.AreEqual(novoRelatorPessoaID, processoAutoInfracao.Julgamentos.Last().RelatorProcessoID);
            Assert.AreEqual(0, processoAutoInfracao.Julgamentos.Last().ProcessoAIJulgamentoRelatorID);
            Assert.AreEqual(Today, processoAutoInfracao.Julgamentos.Last().DataRecebimentoRelator);
            Assert.AreEqual(null, processoAutoInfracao.Julgamentos.Last().DataConclusaoRelator);
        }

        [Test]
        public void Dada_Distribuição_Realizada_Os_Campos_AnalistaRelatorDiligenciaImpedimentoPessoaID_E_TipoDiligenciaImpedimentoValorID_Do_Processo_Não_Devem_Estar_Preenchidos()
        {
            const int processoAutoInfracaoID = 1;
            const int relatorPessoaID = 4;
            const int areaAtualID = 5;
            const int processoAIJulgamentoID = 4;
            var area = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Area")
                .ComAreaID(areaAtualID)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNumeroProtocolo("5465464654654")
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtual(area)
                .Criar();
            var instanciaJulgadora = ProcessoAIInstanciaJulgadoraBuilder
                .CriarUmNovoProcessoAIInstanciaJulgadora()
                .ComTipoProcessoAIInstanciaJulgadora(ETipoInstanciaJulgadora.Câmara)
                .ComProcessoAIInstanciaJulgadoraID(1)
                .ComSituacao(ESituacao.ATIVO)
                .ComArea(area)
                .Criar();
            var usuarioRelator = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(relatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relator = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(relatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaAreaRelator = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relator)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relator)
                .Criar();
            area.PessoasAreas.Add(pessoaAreaRelator);
            relator.PessoasAreas = new List<PessoaArea> { pessoaAreaRelator };
            relator.Usuarios = new List<Usuario> { usuarioRelator };
            var processoAIJulgamentoRelator = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(relatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            var processoJulgamento = ProcessoAIJulgamentoBuilder
                .CriarUmNovoProcessoAIJulgamento()
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .ComProcessoAIInstanciaJulgadora(instanciaJulgadora)
                .ComSituacao(ESituacaoProcessoAIJulgamento.ATIVO)
                .ComProcessoAIJulgamentoRelator(processoAIJulgamentoRelator)
                .ComRelatorProcesso(relator)
                .Criar();
            var processoAutoInfracaoBD = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComAutoInfracaoID(processoAutoInfracaoID)
                .ComProcessoAdministrativo(processoAdm)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.AGUARDANDO_DISTRIBUIÇÃO)
                .AdicionarJulgamento(processoJulgamento)
                .ComProcessoAIJulgamentoValido(processoJulgamento)
                .ComAnalistaRelatorDiligenciaImpedimentoPessoaID(_usuarioLogado.PessoaID)
                .ComTipoDiligenciaImpedimento(ETipoDiligenciaImpedimentoProcessoAutoInfracao.Relato)
                .Criar();
            processoJulgamento.ProcessoAutoInfracao = processoAutoInfracaoBD;
            var novoRelatorPessoaID = relatorPessoaID + 1;
            var usuarioRelatorNovo = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComPessoaID(novoRelatorPessoaID)
                .ComSituacaoUsuario(ESituacao.ATIVO)
                .ComNome("Usuario Relator")
                .ComEmail("relator@relator.com")
                .Criar();
            var relatorNovo = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(novoRelatorPessoaID)
                .ComNome("Relator")
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .AdicionarConselheiro(ProfissionalSistemaConselheiroBuilder.CriarUmNovoConselheiro()
                    .ComSituacao(ESituacaoProfissionalSistemaConselheiro.ATIVO)
                    .Criar())
                .Criar();
            var pessoaAreaNovo = PessoaAreaBuilder
                .CriarUmaNovaPessoaArea()
                .ComPessoa(relatorNovo)
                .ComAreaID(areaAtualID)
                .ComCargoID((int)ECargo.CONSELHEIRO)
                .ComPessoa(relatorNovo)
                .Criar();
            area.PessoasAreas.Add(pessoaAreaNovo);
            relatorNovo.PessoasAreas = new List<PessoaArea> { pessoaAreaNovo };
            relatorNovo.Usuarios = new List<Usuario> { usuarioRelatorNovo };
            var processoAIJulgamentoRelatorNovo = ProcessoAIJulgamentoRelatorBuilder
                .CriarUmNovoProcessoAIJulgamentoRelator()
                .ComRelatorPessoaID(novoRelatorPessoaID)
                .ComProcessoAIJulgamentoID(processoAIJulgamentoID)
                .Criar();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAutoInfracaoBD);
            _repository.Setup(x => x.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _profissionalSistemaRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(relatorNovo);
            _receberProcessoAdministrativoService.Setup(x => x.Receber(It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _atribuirProcessoAdministrativoService.Setup(x => x.Atribuir(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<UsuarioLogado>())).Returns(processoAutoInfracaoBD.ProcessoAdministrativo);
            _usuarioRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(usuarioRelatorNovo);

            var processoAutoInfracao = _service.Distribuir(processoAutoInfracaoID, processoAIJulgamentoRelatorNovo, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());

            Assert.True(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
            Assert.False(processoAutoInfracao.AnalistaRelatorDiligenciaImpedimentoPessoaID.HasValue);
            Assert.False(processoAutoInfracao.TipoDiligenciaImpedimentoValorID.HasValue);
        }
    }
}