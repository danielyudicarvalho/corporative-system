namespace Test.Logic.Modules.Service.DividaAtiva.Administrativa
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.DividaAtiva;
    using Builders.Processo;
    using Builders.Processo.Administrativo;
    using Builders.Processo.AutoInfracao;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.DividaAtiva;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.DividaAtiva;
    using global::Domain.Logic.Entities.Processo;
    using global::Domain.Logic.Entities.Processo.Administrativo;
    using global::Domain.Logic.Entities.Processo.AutoInfracao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class AtualizarSituacaoDividaAtivaAdmServiceTest : BaseDividaAtivaAdmServiceTest
    {
        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Não_Exista_Na_Base_De_Dados_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.AtualizarSituacao(DividaAtivaAtualizarSituacao(), _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Que_Esteja_Em_Fase_Executiva_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.FaseValorID = EFaseDividaAtiva.Executiva;
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));

            dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Um_Processo_De_Dívida_Ativa_Em_Que_O_Processo_Administrativo_Não_Esteja_Ativo_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ANEXADO;
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));

            dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Em_Que_A_Situação_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = 0;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Em_Que_A_Situação_Do_Processo_De_Dívida_Seja_Excluída_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.SituacaoValorID = ESituacaoDividaAtiva.EXCLUÍDA;
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));

            dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Em_Que_O_Motivo_Não_Tenha_Sido_Informado_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.ProcessoMotivoID = null;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Em_Que_A_Justificativa_Não_Tenha_Sido_Informada_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.Descricao = string.Empty;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Em_Que_A_Situação_Seja_Devolvido_Pela_Dívida_Ativa_E_O_Tipo_Do_Processo_Da_Dívida_Ativa_Não_Seja_De_Auto_De_Infração_Não_Deve_Permitir_Atualizar_A_Situação()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.False(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_A_Situação_Da_Dívida_Ativa_Deve_Ser_A_Situação_Informada_Pelo_Usuário()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaAtualizarSituacao.SituacaoValorID, dividaAtiva.SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_A_Data_De_Atualização_Da_Dívida_Ativa_Deve_Estar_Preenchida_E_Deve_Corresponder_Ao_Dia_De_Hoje()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.DataAtualizacao.HasValue);
            Assert.AreEqual(Today, dividaAtiva.DataAtualizacao.Value.Date);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_O_Usuário_De_Atualização_Da_Dívida_Ativa_Deve_Estar_Preenchido_E_Deve_Corresponder_Ao_Usuário_Logado()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.UsuarioAtualizacaoID.HasValue);
            Assert.AreEqual(_usuarioLogado.UsuarioID, dividaAtiva.UsuarioAtualizacaoID);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_Em_Que_A_Situação_Seja_Arquivado_O_Histórico_Do_Processo_Administrativo_Deve_Conter_A_Ação_De_Atualizar_Andamento_Com_A_Descrição_Do_Motivo()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = ESituacaoDividaAtiva.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.ProcessoAdministrativo.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAdministrativo.Atualizar_o_Andamento && h.Descricao == ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA).Descricao));
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_Em_Que_A_Situação_Seja_Arquivado_A_Situação_Do_Processo_Administrativo_Deve_Ser_Arquivado_E_O_Motivo_Deve_Corresponder_Ao_Motivo_Da_Dívida_Ativa()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = ESituacaoDividaAtiva.ARQUIVADO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAdministrativo.Arquivar, dividaAtiva.ProcessoAdministrativo.UltimaAcaoValorID);
            Assert.AreEqual(dividaAtiva.ProcessoMotivoID, dividaAtiva.ProcessoAdministrativo.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_Em_Que_A_Situação_Seja_Prescrito_O_Histórico_Do_Processo_Administrativo_Deve_Conter_A_Ação_De_Atualizar_Andamento_Com_A_Descrição_Do_Motivo()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = ESituacaoDividaAtiva.PRESCRITO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.ProcessoAdministrativo.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAdministrativo.Atualizar_o_Andamento && h.Descricao == ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA).Descricao));
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_Em_Que_A_Situação_Seja_Prescrito_A_Situação_Do_Processo_Administrativo_Deve_Ser_Arquivado_E_O_Motivo_Deve_Corresponder_Ao_Motivo_Da_Dívida_Ativa()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = ESituacaoDividaAtiva.PRESCRITO;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoProcessoAdministrativo.Arquivar, dividaAtiva.ProcessoAdministrativo.UltimaAcaoValorID);
            Assert.AreEqual(dividaAtiva.ProcessoMotivoID, dividaAtiva.ProcessoAdministrativo.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_Em_Que_A_Situação_Seja_Excluída_O_Histórico_Do_Processo_Administrativo_Deve_Conter_A_Ação_De_Atualizar_Andamento_Com_A_Descrição_Do_Motivo()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = ESituacaoDividaAtiva.EXCLUÍDA;
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ATIVO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.True(dividaAtiva.ProcessoAdministrativo.Historicos.Any(h => h.AcaoValorID == EAcaoProcessoAdministrativo.Atualizar_o_Andamento && h.Descricao == ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA).Descricao));
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_Em_Que_A_Situação_Seja_Devolvido_Pela_Dívida_Ativa_A_Situação_Do_Processo_De_Auto_De_Infração_Deve_Ser_Devolvido_Pela_Dívida_Ativa_E_Os_Campos_Justificativa_E_ProcessoMotivoID_Devem_Corresponder_Ao_Motivo_Informado()
        {
            var processoMotivo = ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA);
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(159753)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA)
                .Criar();
            var dividaAtiva = DividaAtivaValida();
            dividaAtiva.TipoProcessoValorID = ETipoProcessoDividaAtiva.Auto_de_infração;
            dividaAtiva.ProcessoAutoInfracao = processoAutoInfracao;
            dividaAtiva.ProcessoAutoInfracaoID = processoAutoInfracao.ProcessoAutoInfracaoID;
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            dividaAtivaAtualizarSituacao.SituacaoValorID = ESituacaoDividaAtiva.DEVOLVIDO_PELA_DÍVIDA_ATIVA;
            dividaAtivaAtualizarSituacao.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            dividaAtivaAtualizarSituacao.Descricao = "Devolvido Pela Dívida Ativa";
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(dividaAtiva);
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoMotivo);
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ATIVO, processoMotivo));
            _processoAutoInfracaoService.Setup(_ => _.AtualizarSituacao(It.IsAny<ProcessoAutoInfracao>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAutoInfracaoDevolvidoPelaDividaAtiva(processoMotivo));

            dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA, dividaAtiva.ProcessoAutoInfracao.SituacaoValorID);
            Assert.AreEqual(processoMotivo.Descricao, dividaAtiva.ProcessoAutoInfracao.Justificativa);
            Assert.AreEqual(processoMotivo.ProcessoMotivoID, dividaAtiva.ProcessoAutoInfracao.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_O_Motivo_Da_Dívida_Ativa_Deve_Ser_A_Motivo_Informado_Pelo_Usuário()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtivaAtualizarSituacao.ProcessoMotivoID, dividaAtiva.ProcessoMotivoID);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_A_Situação_Do_Último_Histórico_Deve_Ser_A_Situação_Da_Dívida_Ativa()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.SituacaoValorID, dividaAtiva.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Dada_Uma_Atualização_Realizada_O_Motivo_Do_Último_Histórico_Deve_Ser_O_Motivo_Da_Dívida_Ativa()
        {
            var dividaAtivaAtualizarSituacao = DividaAtivaAtualizarSituacao();
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(DividaAtivaValida());
            _processoMotivoRepository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA));
            _andamentoProcessoAdministrativoService.Setup(_ => _.Atualizar(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo.ARQUIVADO, ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));
            _arquivarDesarquivarProcessoAdministrativoService.Setup(_ => _.Arquivar(It.IsAny<ProcessoAdministrativo>(), It.IsAny<UsuarioLogado>())).Returns(ProcessoAdministrativoArquivado(ProcessoMotivo(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)));

            var dividaAtiva = _service.AtualizarSituacao(dividaAtivaAtualizarSituacao, _usuarioLogado);

            Assert.True(dividaAtiva.EhValido, dividaAtiva.ObterMensagensPorExtenso());
            Assert.AreEqual(dividaAtiva.ProcessoMotivoID, dividaAtiva.Historicos.Last().ProcessoMotivoID);
        }

        private DividaAtiva DividaAtivaAtualizarSituacao()
        {
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComSituacao(ESituacaoDividaAtiva.PRESCRITO)
                .ComDescricao("Prescrito")
                .ComProcessoMotivoID(ProcessoMotivo(ESituacaoProcessoAutoInfracao.PRESCRITO).ProcessoMotivoID)
                .Criar();
        }
        private DividaAtiva DividaAtivaValida()
        {
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var usuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .ComCpf(_usuarioLogado.CPF)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico { ServicoID = 1, Descricao = "Teste" })
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComUsuarioRecebimentoAtual(usuario)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .Criar();
            return DividaAtivaBuilder
                .CriarUmaNovaDividaAtiva()
                .ComDividaAtivaID(10)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComSituacao(ESituacaoDividaAtiva.GERADO)
                .ComTipoProcesso(ETipoProcessoDividaAtiva.Anuidade)
                .ComFase(EFaseDividaAtiva.Administrativa)
                .Criar();
        }
        private ProcessoAdministrativo ProcessoAdministrativoArquivado(ProcessoMotivo processoMotivo)
        {
            var processoAdministrativo = DividaAtivaValida().ProcessoAdministrativo;
            processoAdministrativo.UltimaAcaoValorID = EAcaoProcessoAdministrativo.Arquivar;
            processoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;
            processoAdministrativo.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            processoAdministrativo.ProcessoMotivo = processoMotivo;
            var historicoAtualizarAndamento = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Atualizar_o_Andamento)
                .ComDescricao(processoMotivo.Descricao)
                .Criar();
            processoAdministrativo.Historicos.Add(historicoAtualizarAndamento);
            return processoAdministrativo;
        }
        private ProcessoAdministrativo ProcessoAdministrativoAtualizarAndamento(ESituacaoProcessoAdministrativo situacaoValorID, ProcessoMotivo processoMotivo)
        {
            var processoAdministrativo = DividaAtivaValida().ProcessoAdministrativo;
            processoAdministrativo.UltimaAcaoValorID = EAcaoProcessoAdministrativo.Atualizar_o_Andamento;
            processoAdministrativo.SituacaoValorID = situacaoValorID;
            processoAdministrativo.ProcessoMotivoID = processoMotivo.ProcessoMotivoID;
            processoAdministrativo.ProcessoMotivo = processoMotivo;
            var historicoAtualizarAndamento = ProcessoAdmHistoricoBuilder
                .CriarUmNovoProcessoAdmHistorico()
                .ComAcao(EAcaoProcessoAdministrativo.Atualizar_o_Andamento)
                .ComDescricao(processoMotivo.Descricao)
                .Criar();
            processoAdministrativo.Historicos.Add(historicoAtualizarAndamento);
            return processoAdministrativo;
        }
        private ProcessoAutoInfracao ProcessoAutoInfracaoDevolvidoPelaDividaAtiva(ProcessoMotivo processoMotivo)
        {
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(159753)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.DEVOLVIDO_PELA_DÍVIDA_ATIVA)
                .ComJustificativa(processoMotivo.Descricao)
                .ComProcessoMotivo(processoMotivo)
                .Criar();
            return processoAutoInfracao;
        }
        private ProcessoMotivo ProcessoMotivo(ESituacaoProcessoAutoInfracao situacao)
        {
            return ProcessoMotivoBuilder
                .CriarUmNovoProcessoMotivo()
                .ComProcessoMotivoID(1574)
                .AdicionarSituacaoProcessoAutoInfracao(situacao)
                .ComDescricao(situacao.Descricao())
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
        }
    }
}