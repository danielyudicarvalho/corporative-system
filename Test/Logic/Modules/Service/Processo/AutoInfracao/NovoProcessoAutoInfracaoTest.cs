namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    using Builders.Fiscalizacao;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Test.Logic.Builders.Cadastro;
    using Test.Logic.Builders.Cadastro.PessoaFisica;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.PF;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes.Processo.AutoInfracao;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class NovoProcessoAutoInfracaoTest : BaseProcessoAIServiceTest
    {
        public NovoProcessoAutoInfracaoTest()
        {
            _repository.Setup(_ => _.Atualizar(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
            _repository.Setup(_ => _.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Sem_Informar_O_Processo_Retornar_Quebra_De_Regra()
        {
            var processo = _service.Novo(null, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Com_Processo_Adm_ID_Não_Cadastrado_No_Banco_De_Dados_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Com_Processo_Adm_Que_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ARQUIVADO)
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Com_Processo_Adm_Que_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .Criar();
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Com_Processo_Adm_Cujo_Usuario_Não_Pertence_A_Area_Atual_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(22)
                .ComNumeroProtocolo("4465465465")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Com_Processo_Adm_Cujo_Que_O_Nivel_De_Acesso_E_Restrito_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Restrito)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUsuarioRecebimentoAtualID(10)
                .ComNumeroProtocolo("4465465465")
                .Criar();
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Com_Processo_Adm_ID_Ja_Vinculado_A_Um_Processo_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoVinculado = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .AdicionarProcessoAutoInfracao(processoVinculado)
                .Criar();
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Sem_Informar_A_Data_De_Autuacao_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());

        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Informando_Uma_Data_De_Autuacao_Futura_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .ComDataAutuacao(Now.AddDays(1))
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Sem_Informar_A_Infracao_Penalidade_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .ComDataAutuacao(Now)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Sem_O_Fiscal_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .ComDataAutuacao(Now)
                .ComIrregularidadeFiscalizadaID(15)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Sem_O_Endereco_Do_Autuado_Retornar_Quebra_De_Regra()
        {
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .ComDataAutuacao(Now)
                .ComIrregularidadeFiscalizadaID(15)
                .ComFiscalAutuacaoID(99)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Sem_Data_De_Recebimento_Retornar_Quebra_De_Regra()
        {
            var enderco = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComBairro("Bairro")
                .ComCep("79037100")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(15)
                .ComNumero("157")
                .Criar();
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .ComDataAutuacao(Now)
                .ComIrregularidadeFiscalizadaID(15)
                .ComFiscalAutuacaoID(99)
                .ComEnderecoAutuado(enderco)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Tentar_Cadastar_Um_Novo_Processo_Sem_O_Tipo_Do_Processo_Retornar_Quebra_De_Regra()
        {
            var enderco = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComBairro("Bairro")
                .ComCep("79037100")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(15)
                .ComNumero("157")
                .Criar();
            var processoCadastro = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .ComDataAutuacao(Now)
                .ComIrregularidadeFiscalizadaID(15)
                .ComFiscalAutuacaoID(99)
                .ComEnderecoAutuado(enderco)
                .ComDataRecebimentoProcesso(Now)
                .Criar();
            var processoAdm = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .Criar();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdm);

            var processo = _service.Novo(processoCadastro, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Um_Novo_Processo_Que_Satisfaca_Todas_Regras_De_Negocio_Retornar_Sucesso()
        {
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdministrativo());
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processo = _service.Novo(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Um_Novo_Processo_Que_O_Interresado_For_Uma_Pessoa_Mas_Nao_Tiver_Endereco_De_Correspondencia_O_Endereco_Informado_Deve_Ser_Cadastrado_Para_O_Mesmo()
        {
            var processoBD = ProcessoAdministrativo();
            processoBD.Interessados.First().Pessoa.Enderecos.Clear();
            _pessoaSimplificadaService.Invocations.Clear();

            _pessoaRepository.Setup(x => x.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(true);
            
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processo = _service.Novo(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.False(_pessoaSimplificadaService.Invocations.Any());

        }


        [Test]
        public void Ao_Cadastar_Um_Novo_Processo_Que_O_Interresado_Nao_Estiver_Cadastrado_Como_Pessoa_O_Mesmo_Deve_Ser_Cadastrado_Com_Endereco_Informado()
        {
            var processoBD = ProcessoAdministrativo();
            processoBD.Interessados.First().Pessoa = null;
            _pessoaSimplificadaService.Invocations.Clear();

            _pessoaRepository.Setup(x => x.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(false);
            _pessoaSimplificadaService.Setup(x => x.NovaPF(It.IsAny<PessoaFisica>(), It.IsAny<bool>(), It.IsAny<UsuarioLogado>())).Returns((PessoaFisica)ProcessoAdministrativo().Interessados.First().Pessoa);
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processo = _service.Novo(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.True(_pessoaSimplificadaService.Invocations.Any());

        }

        [Test]
        public void Ao_Cadastar_Um_Novo_Processo_Que_O_Interresado_Nao_Estiver_Vinculado_A_Pesso_Cadastrada_Na_Base_de_Dados_Deve_Vincular_No_Interessado()
        {
            _pessoaSimplificadaService.Invocations.Clear();

            var processoBD = ProcessoAdministrativo();
            processoBD.Interessados.First().Pessoa = null;

            _pessoaRepository.Setup(x => x.ExistePessoaCadastradaComCpfOuCnpj(It.IsAny<string>())).Returns(true);
            _pessoaRepository.Setup(x => x.ObterPorCpfCnpj(It.IsAny<string>())).Returns(ProcessoAdministrativo().Interessados.First().Pessoa);
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoBD);
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processo = _service.Novo(ProcessoAutoInfracaoTela(), _usuarioLogado);

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.False(_pessoaSimplificadaService.Invocations.Any());
        }
        
        [Test]
        public void Dado_Um_Processo_De_Auto_De_Infração_Com_A_Data_De_Recebimento_Menor_Que_A_Data_De_Autuação_Não_Deve_Permitir_Gerar_O_Processo_De_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoTela();
            processoAutoInfracao.DataRecebimentoProcesso = processoAutoInfracao.DataAutuacao.AddDays(-1);
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdministrativo());
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            processoAutoInfracao = _service.Novo(processoAutoInfracao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Administração_Com_Mais_De_Um_Interessado_Ativo_Não_Deve_Permitir_Gerar_O_Processo_De_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoTela();
            var processoAdministrativo = ProcessoAdministrativo();
            processoAdministrativo.Interessados.Add(processoAdministrativo.Interessados.First());
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            processoAutoInfracao = _service.Novo(processoAutoInfracao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Administração_Com_Natureza_Digital_Não_Deve_Permitir_Gerar_O_Processo_De_Auto_De_Infração()
        {
            var processoAutoInfracao = ProcessoAutoInfracaoTela();
            var processoAdministrativo = ProcessoAdministrativo();
            processoAdministrativo.ProtocoloID = 1;
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            processoAutoInfracao = _service.Novo(processoAutoInfracao, _usuarioLogado);

            Assert.False(processoAutoInfracao.EhValido, processoAutoInfracao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Cadastar_Um_Novo_Processo_Verificar_Se_O_Histórico_Foi_Gerado_Corretamente()
        {
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdministrativo());
            _repository.Setup(x => x.Inserir(It.IsAny<ProcessoAutoInfracao>())).Returns(true);

            var processo = _service.Novo(ProcessoAutoInfracaoTela(), _usuarioLogado);
            var hist = processo.Historicos.Last();

            Assert.AreEqual(ESituacaoProcessoAutoInfracao.GERADO, processo.SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, hist.UsuarioCadastroID);
            Assert.AreEqual(processo.SituacaoValorID, hist.SituacaoValorID);
            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Uma_Geração_De_Processo_Realizada_O_Campo_DataRecebimentoProcesso_Do_Processo_De_Auto_De_Infração_Deve_Estar_Preenchido_E_Deve_Corresponder_À_Data_Informada()
        {
            var processoAutoInfracaoTela = ProcessoAutoInfracaoTela();
            _repository.Setup(x => x.ExisteProcessoAdministrativoVinculado(It.IsAny<int>())).Returns(false);
            _processoAdministrativoRepository.Setup(x => x.ObterPorID(It.IsAny<int>())).Returns(ProcessoAdministrativo);

            var processoAutoInfracao = _service.Novo(processoAutoInfracaoTela, _usuarioLogado);

            Assert.True(processoAutoInfracao.EhValido);
            Assert.True(processoAutoInfracao.DataRecebimentoProcesso.HasValue);
            Assert.AreEqual(processoAutoInfracao.DataRecebimentoProcesso.Value.Date, processoAutoInfracaoTela.DataRecebimentoProcesso);
        }

        private ProcessoAutoInfracao ProcessoAutoInfracaoTela()
        {
            var enderco = EnderecoFiscalizacaoBuilder
                .CriarUmNovoEndereco()
                .ComBairro("Bairro")
                .ComCep("79037100")
                .ComLogradouro("Logradouro")
                .ComMunicipioID(15)
                .ComNumero("157")
                .Criar();
            return ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAdministrativoID(1)
                .ComDataAutuacao(Today.AddDays(-15))
                .ComIrregularidadeFiscalizadaID(15)
                .ComFiscalAutuacaoID(99)
                .ComEnderecoAutuado(enderco)
                .ComDataRecebimentoProcesso(Today.AddDays(-10))
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Com_Defesa)
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativo()
        {
            var interessado = ProcessoAdmInteressadoBuilder
                .CriarUmNovoProcessoAdmInteressado()
                .ComCpfCnpj("18047115278")
                .ComNome("Interessado")
                .ComSituacao(ESituacao.ATIVO)
                .ComProcessoAdmInteressadoID(1)
                .ComPessoa(PessoaFisicaBuilder.CriarUmaNovaPessoaFisica()
                    .ComPessoa(PessoaBuilder.CriarUmaNovaPessoa()
                        .ComEnderecoDeCorrespondecia()
                        .ComCpfCnpj("18047115278")
                        .ComNome("Interessado")
                        .Criar())
                    .Criar())
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .ComUsuarioRecebimentoAtualID(_usuarioLogado.UsuarioID)
                .ComNumeroProtocolo("2656565656")
                .AdicionarInteressado(interessado)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Físico)
                .Criar();
        }
    }
}