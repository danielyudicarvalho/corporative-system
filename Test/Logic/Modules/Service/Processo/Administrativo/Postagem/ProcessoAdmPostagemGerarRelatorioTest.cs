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
    using global::Domain.Logic.Entities.Cadastro.Correios;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmPostagemGerarRelatorioTest : BaseProcessoAdmPostagemServiceTest
    {
        [Test]
        public void Ao_Gerar_Relatorio_E_O_Usuário_Logado_Não_Pertencer_A_Área_Informada_Retornar_Quebra_De_Regra()
        {
            var vinculos = new List<int>();
            var areaID = 100;

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, Now, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_Não_Informar_Os_Ids_Dos_Vinculos_De_Postagem_Retornar_Quebra_De_Regra()
        {
            var vinculos = new List<int>();
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, Now, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_Os_Ids_Dos_Vinculos_De_Postagem_Não_Forem_Da_Área_Informada_Retornar_Quebra_De_Regra()
        {
            var vinculos = new List<int> { 1 };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { ProcessoAdmPostagemValido() };
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_Não_Tiver_Convenio_Ativo_Dos_Correios_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { ProcessoAdmPostagemValido() };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo());
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_A_Data_Da_Postagem_For_Invalida_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { ProcessoAdmPostagemValido() };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, MinValue, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_A_Data_Da_Postagem_For_Menor_Que_A_Maior_Data_Limite_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { ProcessoAdmPostagemValido() };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite).AddDays(-1), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_A_Data_Da_Postagem_For_Maior_Que_O_Dia_De_Hoje_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { ProcessoAdmPostagemValido() };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, Today.AddDays(1), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_A_Area_Atual_Do_Processo_Adm_É_Diferente_Da_Area_Da_Postagem_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.AreaCadastroID = 1000;
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_A_Situação_Da_Postagem_Não_For_Ativa_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.SituacaoValorID = ESituacaoProcessoAdmPostagem.CANCELADO;
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_O_Último_Controle_De_Postagem_Estiver_Nulo_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.UltimoControlePostagem = null;
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_A_Situação_Da_Postagem_For_Diferente_De_INFORMADO_IDENTIFICAÇÃO_AR_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.SituacaoPostagemValorID = ESituacaoPostagem.ENVIADO_AOS_CORREIOS;
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_O_Numero_AR_Estiver_Invalido_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.UltimoControlePostagem.NumeroAR = "123546";
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_A_Data_Da_Postagem_Já_Estiver_Preenchdida_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.UltimoControlePostagem.DataPostagem = Now;
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_O_Usuário_Da_Postagem_Já_Estiver_Preenchdida_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.UltimoControlePostagem.UsuarioPostagemID = 1;
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_E_O_Controle_De_Postagem_Já_Estiver_Vinculado_Ao_Um_Relatório_Retornar_Quebra_De_Regra()
        {
            var processoValido = ProcessoAdmPostagemValido();
            processoValido.UltimoControlePostagem.RelatorioPostagemID = 1;
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_Que_Atenda_A_Todas_As_Regras_Do_Negócio_Retornar_Sucesso()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);
            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<ProcessoAdmPostagem>>())).Returns(true);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_A_Situação_Da_Postagem_Deve_Ser_ENVIADO_AOS_CORREIOS()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);
            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<ProcessoAdmPostagem>>())).Returns(true);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.AreEqual(ESituacaoPostagem.ENVIADO_AOS_CORREIOS, processoValido.SituacaoPostagemValorID);
            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_A_Data_Da_Postagem_Deve_Estar_Preenchida()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);
            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<ProcessoAdmPostagem>>())).Returns(true);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.True(processoValido.UltimoControlePostagem.DataPostagem.HasValue);
            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Gerar_Relatorio_O_UsuarioPostagemID_Deve_Estar_Preenchido()
        {
            var processoValido = ProcessoAdmPostagemValido();
            var vinculos = new List<int> { processoValido.ProcessoAdmPostagemID };
            var areaID = _usuarioLogado.PessoaAreas.First().AreaID;
            var retorno = new List<ProcessoAdmPostagem> { processoValido };
            _convenioCorreiosRepository.Setup(x => x.ObterConvenioAtivo()).Returns(new ConvenioCorreios { ConvenioCorreiosID = 1 });
            _repository.Setup(x => x.ObterParaGerarRelatorioPostagemPorAreaEUsuarioCadastroDocumentoADM(It.IsAny<int>(),It.IsAny<int?>())).Returns(retorno.AsQueryable);
            _repository.Setup(x => x.AtualizarTodos(It.IsAny<List<ProcessoAdmPostagem>>())).Returns(true);

            var processoAdmPostagem = _service.GerarRelatorioPostagem(vinculos, areaID, retorno.Max(c => c.DataLimite), _usuarioLogado);

            Assert.True(processoValido.UltimoControlePostagem.UsuarioPostagemID.HasValue);
            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        private ProcessoAdmPostagem ProcessoAdmPostagemValido()
        {
            var controlePostagem = ControlePostagemBuilder
                .CriarUmNovoControlePostagem()
                .ComDataCadastroAR(Today)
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
                .ComProcessoAdmPostagemID(10)
                .ComAreaCadastro(area)
                .ComPessoa(pessoa)
                .ComDataLimite(Today.AddDays(-10))
                .ComUltimoControlePostagem(controlePostagem)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.INFORMADO_IDENTIFICAÇÃO_AR)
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