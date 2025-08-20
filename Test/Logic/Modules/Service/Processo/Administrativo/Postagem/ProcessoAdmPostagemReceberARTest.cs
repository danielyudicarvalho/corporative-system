namespace Test.Logic.Modules.Service.Processo.Administrativo.Postagem
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.Arquivo.Documento;
    using Builders.Cadastro.Postagem;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Cadastro.Correios;
    using global::Domain.Logic.Entities.Cadastro.Postagem;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using global::Domain.Logic.Entities.Processo.Administrativo.Postagem;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class ProcessoAdmPostagemReceberARTest : BaseProcessoAdmPostagemServiceTest
    {
        private const string nomeBancoArquivo = "bdArqTeste";

        public ProcessoAdmPostagemReceberARTest()
        {
            ConfigurarMockDocumentoProcessoAdm();
        }

        [Test]
        public void Ao_Receber_AR_E_Não_Tenha_Informado_O_ProcessoAdmPostagemID_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdmPostagem = _service.ReceberAR(0, ReceberTeste(), nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Não_Tenha_Informado_O_Anexo_E_O_Motivo_Não_Seja_AR_não_devolvido_pelos_correios_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.MotivosDevolucao = new List<int> { (int)EMotivoDevolucaoAR.Ausente };
            receber.Anexo = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Não_Tenha_Informado_O_Anexo_E_Informar_Mais_De_Um_Motivo_Com_AR_não_devolvido_pelos_correios_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.MotivosDevolucao = new List<int> { (int)EMotivoDevolucaoAR.Ausente,  (int)EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios };
            receber.Anexo = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Tenha_Informado_O_Anexo_E_O_Motivo_AR_não_devolvido_pelos_correios_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.MotivosDevolucao = new List<int> { (int)EMotivoDevolucaoAR.AR_não_devolvido_pelos_correios };
            receber.Anexo = new Anexo
            {
                Arquivo = new byte[5],
                NomeArquivo = "Ar.pdf"
            };
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Processo_Adm_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Processo_Adm_Não_Foi_Recebido_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.ProcessoAdministrativo.UsuarioRecebimentoAtualID = null;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Usuario_Logado_Não_Pertencer_A_Area_Atual_Do_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.ProcessoAdministrativo.AreaAtualID = 10000;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Usuario_Logado_Não_Esta_No_Nivel_De_Acesso_Do_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.ProcessoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            postagem.ProcessoAdministrativo.NivelAcessos.Clear();
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Interessado_Não_Esta_Ativo_No_Processo_Adm_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.ProcessoAdministrativo.Interessados.First().SituacaoValorID = ESituacao.INATIVO;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Area_Atual_Do_Processo_Adm_E_Diferente_Da_Area_Do_Cadastro_Da_Postagem_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.AreaCadastroID = 10000;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Controle_Da_Postagem_Não_Esta_Ativo_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.SituacaoValorID = ESituacaoProcessoAdmPostagem.CANCELADO;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_A_Situação_Da_Postagem_Esta_Diferente_ENVIADO_AOS_CORREIOS_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.SituacaoPostagemValorID = ESituacaoPostagem.PUBLICADO_EM_DIÁRIO_OFICIAL;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_A_O_Último_Controle_De_Postagem_Esta_Nulo_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.UltimoControlePostagem = null;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Ja_foi_Recebido_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.UltimoControlePostagem.UsuarioRecebimentoID = 5;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_O_Ja_foi_Devolvido_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            postagem.UltimoControlePostagem.UsuarioDevolucaoID = 5;
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Informar_Sua_Devolucao_E_Não_Informar_Ao_Menos_Um_Motivo_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.MotivosDevolucao.Clear();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Informar_Sua_Devolucao_E_Não_For_Possível_Obter_O_Motivo_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(x => x.ObterPorID(It.IsAny<int>()));

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Informar_Sua_Devolucao_E_Não_Informar_A_Data_Da_Devolução_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.DataDevolucao = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Informar_Sua_Devolucao_E_A_Data_Da_For_Maior_Que_Hoje_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.DataDevolucao = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Informar_Sua_Devolucao_E_A_Data_Da_Devolução_For_Menor_Que_A_Data_Da_Postagem_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.DataDevolucao = postagem.UltimoControlePostagem.DataPostagem.Value.AddDays(-1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Não_Informar_E_A_Data_Do_Recebimento_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = true;
            receber.DataRecebimento = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Informar_Uma_Data_Maior_Que_A_Atual_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = true;
            receber.DataRecebimento = Today.AddDays(1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_E_Informar_Uma_Data_Menor_Que_A_Data_Da_Postagem_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = true;
            receber.DataRecebimento = postagem.UltimoControlePostagem.DataPostagem.Value.AddDays(-1);
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Receber_Devolução_Do_AR_E_O_Motivo_Estiver_Duplicado_Retornar_Quebra_De_Regra()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = false;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()))
                .Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });

            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.False(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Receber_AR_E_Que_Atenda_Todas_Regras_do_Negócio_Retornar_Sucesso()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = true;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Receber_AR_Verifica_Se_Foi_Gravado_ProcessoAdmDocumentoID_Foi_Gravado_No_Controle_De_Postagem()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = true;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UltimoControlePostagem.ProcessoAdmDocumentoID.HasValue);
        }

        [Test]
        public void Ao_Receber_AR_Verifica_Se_Usuario_E_Data_Recebimento_Foram_Preenchidos()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = true;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UltimoControlePostagem.DataRecebimento.HasValue);
            Assert.True(processoAdmPostagem.UltimoControlePostagem.UsuarioRecebimentoID.HasValue);
        }

        [Test]
        public void Ao_Receber_Devolução_Do_AR_Verifica_Se_Usuario_E_Data_Devolucao_Foram_Preenchidos()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = false;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>()))
                .Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" }
                ).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 2, Descricao = "Teste 2"});

            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.True(processoAdmPostagem.UltimoControlePostagem.DataDevolucao.HasValue);
            Assert.True(processoAdmPostagem.UltimoControlePostagem.UsuarioDevolucaoID.HasValue);
        }

        [Test]
        public void Ao_Receber_Devolução_Do_AR_Verifica_Se_Situação_Da_Postagem_É_DEVOLVIDO_COM_MOTIVO()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = false;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.SetupSequence(_ => _.ObterPorID(It.IsAny<int>()))
                .Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" }
                ).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 2, Descricao = "Teste 2" });
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO, processoAdmPostagem.SituacaoPostagemValorID);
        }

        [Test]
        public void Ao_Receber_AR_Verifica_Se_Situação_Da_Postagem_RECEBIDO_AR()
        {
            var postagem = ProcessoAdmPostagemValido();
            var receber = ReceberTeste();
            receber.RecebeuAR = true;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(postagem);
            _motivoDevolucaoArRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(new MotivoDevolucaoAR { MotivoDevolucaoARID = 1, Descricao = "Teste" });
            _documentoService.Setup(_ => _.ObterAtivoAutomaticoPorTipoDocumento(It.IsAny<ETipoDocumentoAutomatico>())).Returns(Documento());

            var processoAdmPostagem = _service.ReceberAR(postagem.ProcessoAdmPostagemID, receber, nomeBancoArquivo, _usuarioLogado);

            Assert.True(processoAdmPostagem.EhValido, processoAdmPostagem.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoPostagem.RECEBIDO_AR, processoAdmPostagem.SituacaoPostagemValorID);
        }

        private void ConfigurarMockDocumentoProcessoAdm()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Arquivo.pdf")
                .Criar();
            var processoAdmDocumento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComAnexo(anexo)
                .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                .ComProcessoAdmDocumentoID(10)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarDocumento(processoAdmDocumento)
                .Criar();

            _documentoProcessoAdministrativoService.Setup(_ => _.AnexarDocumento(It.IsAny<ProcessoAdmDocumento>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(processoAdministrativo);
        }
        private Documento Documento()
        {
            return DocumentoBuilder
                .CriarUmNovoDocumento()
                .ComSituacao(ESituacaoDocumento.ATIVO)
                .ComDocumentoID(20)
                .ComDescricao("Documento")
                .ComTipoDocumentoAutomatico(ETipoDocumentoAutomatico.Processo_Administrativo)
                .Criar();
        }
        private ReceberAR ReceberTeste()
        {
            return new ReceberAR
            {
                ControlePostagemID = 2,
                Anexo = new Anexo
                {
                    Arquivo = new byte[5],
                    NomeArquivo = "Ar.pdf"
                },
                DataDevolucao = Today,
                DataRecebimento = Today,
                MotivosDevolucao = new List<int> { 1, 2 }
            };
        }
        private ProcessoAdmPostagem ProcessoAdmPostagemValido()
        {
            var controle = ControlePostagemBuilder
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
                .ComDataPostagem(Today.AddDays(-10))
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
                .ComAreaCadastro(area)
                .ComUltimoControlePostagem(controle)
                .ComPessoa(pessoa)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoProcessoAdmPostagem.ATIVO)
                .ComSituacaoPostagem(ESituacaoPostagem.ENVIADO_AOS_CORREIOS)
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