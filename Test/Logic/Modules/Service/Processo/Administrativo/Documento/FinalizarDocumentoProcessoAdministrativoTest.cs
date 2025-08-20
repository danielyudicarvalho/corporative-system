namespace Test.Logic.Modules.Service.Processo.Administrativo.Documento
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class FinalizarDocumentoProcessoAdministrativoTest : BaseDocumentoProcessoAdministrativoTest
    {
        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Na_Base_De_Dados_Não_Deve_Permitir_Finalizar()
        {
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdministrativo = Service.Finalizar(DocumentoValido(), UsuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_Não_Esteja_Ativo_Não_Deve_Permitir_Finalizar()
        {
            var area = AreaBuilder
               .CriarUmaNovaArea()
               .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
               .ComDescricao("Área")
               .Criar();
            var processoAdministrativoNaoAtivo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.INTERROMPIDO)
                .ComAreaAtual(area)
                .Criar();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativoNaoAtivo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Em_Que_O_Usuário_Não_Tenha_Recebido_O_Processo_Não_Deve_Permitir_Finalizar()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.UsuarioRecebimentoAtualID = null;
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Que_A_Área_Atual_Não_Esteja_Nas_Áreas_Do_Usuário_Logado_Não_Deve_Permitir_Finalizar()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.AreaAtualID = UsuarioLogado.PessoaAreas.First().AreaID + 1;
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Não_Deve_Permitir_Finalizar()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdministrativo.NivelAcessos = new List<ProcessoAdmNivelAcesso>();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_Restrito_Que_O_Usuário_Logado_Não_Esteja_No_Nível_De_Acesso_Como_Ativo_Não_Deve_Permitir_Finalizar()
        {
            var nivelAcesso = ProcessoAdmNivelAcessoBuilder
                .CriarUmProcessoAdmNivelAcesso()
                .ComSituacao(ESituacao.CANCELADO)
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Restrito;
            processoAdministrativo.NivelAcessos.Add(nivelAcesso);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Que_Não_Exista_Não_Deve_Permitir_Alterar()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();
            documento.ProcessoAdmDocumentoID = 2;

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Que_Não_Esteja_Pendente_Não_Deve_Permitir_Finalizar()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            processoAdministrativo.Documentos.ToList().ForEach(x => { x.SituacaoValorID = ESituacaoProcessoAdmDocumento.ATIVO; });
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.False(documento.EhValido, documento.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_A_Situação_Do_Documento_Deve_Ser_Ativo()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documentoFinalizado.SituacaoValorID, ESituacaoProcessoAdmDocumento.ATIVO);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_A_Data_De_Atualização_Do_Documento_Deve_Estar_Preenchida()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documentoFinalizado.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_A_Data_De_Atualização_Do_Documento_Deve_Ser_O_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documentoFinalizado.DataAtualizacao.HasValue);
            Assert.AreEqual(documentoFinalizado.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_O_Usuário_De_Atualização_Do_Documento_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documentoFinalizado.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_O_Usuário_De_Atualização_Do_Documento_Deve_Ser_O_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documentoFinalizado.UsuarioAtualizacaoID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_A_Data_De_Atualização_Do_Processo_Deve_Estar_Preenchida()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_A_Data_De_Atualização_Do_Processo_Deve_Ser_O_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.DataAtualizacao.HasValue);
            Assert.AreEqual(processoAdministrativo.DataAtualizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_O_Usuário_De_Atualização_Do_Processo_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.UsuarioAtualizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_O_Usuário_De_Atualização_Do_Processo_Deve_Ser_O_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(processoAdministrativo.UsuarioAtualizacaoID, UsuarioLogado.UsuarioID);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_O_Codigo_De_Verificacao_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(!string.IsNullOrEmpty(documentoFinalizado.CodigoVerificador));
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_A_Data_De_Finalização_Do_Documento_Deve_Estar_Preenchida()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documentoFinalizado.DataFinalizacao.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_A_Data_De_Finalização_Do_Documento_Deve_Ser_O_Dia_De_Hoje()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documentoFinalizado.DataFinalizacao.HasValue);
            Assert.AreEqual(documentoFinalizado.DataFinalizacao.Value.Date, Today);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_O_Usuário_De_Finalização_Do_Documento_Deve_Estar_Preenchido()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(documentoFinalizado.UsuarioFinalizacaoID.HasValue);
        }

        [Test]
        public void Dado_Um_Documento_Após_Finalizar_O_Usuário_De_Finalização_Do_Documento_Deve_Ser_O_Usuário_Logado()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.AreEqual(documentoFinalizado.UsuarioFinalizacaoID, UsuarioLogado.UsuarioID);
        }


        [Test]
        public void Ao_Finalizar_Um_Documento_E_O_Processo_Nao_Possuir_Volume_O_Documento_Nao_Deve_Ser_Vinculado_Ao_Volume()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.False(processoAdministrativo.Volumes.Any());
            
        }

        [Test]
        public void Ao_Finalizar_Um_Documento_E_O_Processo_Possuir_Volume_O_Documento_Deve_Ser_Vinculado_Ao_Volume()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            var voloume = ProcessoAdmVolumeBuilder.CriarUmNovoVolume()
                .ComDescricao("I")
                .ComOrdem(1)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(88)
                .Criar();
            processoAdministrativo.Volumes.Add(voloume);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Volumes.Any(x=>x.Documentos.Any()));

        }

        [Test]
        public void Ao_Finalizar_Um_Documento_E_O_Processo_Possuir_Volume_Com_Maximo_De_Documentos_Vinculados_O_Documento_Finalizado_Deve_Ser_Vinculado_Ao_Novo_Volume()
        {
            var processoAdministrativo = ObterProcessoAdministrativoValido();
            var voloume = ProcessoAdmVolumeBuilder.CriarUmNovoVolume()
                .ComProcessoAdmVolumeID(5)
                .ComDescricao("I")
                .ComOrdem(1)
                .ComDataCadastro(Today)
                .ComUsuarioCadastroID(88)
                .Criar();

            for (int i = 0; i < processoAdministrativo.QuantidadeDeDocumentosPorVolume; i++)
            {
                var doc = ProcessoAdmDocumentoBuilder
                    .CriarUmNovoProcessoAdmDocumento()
                    .ComProcessoAdmDocumentoID(2 + i)
                    .ComTexto("Texto")
                    .ComTitulo($"Titulo {i}")
                    .ComProcessoAdmVolumeID(voloume.ProcessoAdmVolumeID)
                    .ComSituacao(ESituacaoProcessoAdmDocumento.ATIVO)
                    .ComAreaCadastro(AreaBuilder
                        .CriarUmaNovaArea()
                        .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                        .ComDescricao("Área Atual")
                        .Criar())
                    .Criar();

                 processoAdministrativo.Documentos.Add(doc);
                 voloume.Documentos.Add(doc);
            }


            processoAdministrativo.Volumes.Add(voloume);
            ProcessoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var documento = DocumentoValido();
            documento.ProcessoAdmDocumentoID = 1;

            documento = Service.Finalizar(documento, UsuarioLogado);
            var documentoFinalizado = processoAdministrativo.Documentos.Last(d => d.ProcessoAdmDocumentoID == documento.ProcessoAdmDocumentoID);

            Assert.True(documento.EhValido, documento.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Volumes.Any( x => x.Ordem == 2 && x.Documentos.Any(c=>c.ProcessoAdmDocumentoID == 1)));

        }


        private ProcessoAdmDocumento DocumentoValido()
        {
            return ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComProcessoAdministrativoID(1)
                .Criar();
        }
        private ProcessoAdministrativo ObterProcessoAdministrativoValido()
        {
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome("Usuário")
                .ComUsuarioID(UsuarioLogado.UsuarioID)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID(UsuarioLogado.PessoaAreas.Last().AreaID)
                .ComDescricao("Área Atual")
                .Criar();
            var documento = ProcessoAdmDocumentoBuilder
                .CriarUmNovoProcessoAdmDocumento()
                .ComProcessoAdmDocumentoID(1)
                .ComTexto("Texto")
                .ComTitulo("Titulo")
                .ComSituacao(ESituacaoProcessoAdmDocumento.PENDENTE)
                .ComAreaCadastro(areaAtual)
                .Criar();
            return ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComAreaAtual(areaAtual)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComUsuarioRecebimentoAtualID(UsuarioLogado.UsuarioID)
                .ComUsuarioAtualizacao(usuario)
                .AdicionarDocumento(documento)
                .Criar();
        }
    }
}