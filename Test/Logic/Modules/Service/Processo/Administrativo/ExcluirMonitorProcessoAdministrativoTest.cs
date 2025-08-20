namespace Test.Logic.Modules.Service.Processo.Administrativo
{
    using Builders.Processo.Administrativo;
    using global::Domain.Logic.ConstantTypes;
    using Moq;
    using NUnit.Framework;
    using System.Linq;

    [TestFixture]
    public partial class MonitorarProcessoAdministrativoTest
    {
        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Que_Não_Informou_O_ProcessoAdministrativoID_Ao_Tentar_Excluir_Não_Deve_Permitir_A_Exclusão()
        {
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var processoAdministrativo = _service.ExcluirMonitor(monitor, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Que_Informou_Um_Monitor_Que_Não_Esteja_Na_Lista_De_Monitores_Com_A_Situação_Ativo_Ao_Tentar_Excluir_Não_Deve_Permitir_A_Exclusão()
        {
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacaoValorID(ESituacao.EXCLUÍDO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var monitorExcluir = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();

            processoAdministrativo = _service.ExcluirMonitor(monitorExcluir, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Que_Informou_Um_Monitor_Que_Esteja_Na_Lista_De_Monitores_Com_A_Situação_Ativo_Ao_Tentar_Excluir_Deve_Permitir_A_Exclusão()
        {
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var monitorExcluir = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();

            processoAdministrativo = _service.ExcluirMonitor(monitorExcluir, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Válida_Em_Que_À_Área_Atual_Do_Processo_Não_Pertença_À_Área_Do_Usuário_Logado_E_O_Monitor_A_Ser_Excluído_Não_Seja_O_Usuário_Logado_Não_Deve_Permitir_A_Exclusão()
        {
            var usuarioIDMonitorExcluir = _usuarioLogado.UsuarioID + 1;
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(usuarioIDMonitorExcluir)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID + 1)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var monitorExcluir = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(usuarioIDMonitorExcluir)
                .Criar();

            processoAdministrativo = _service.ExcluirMonitor(monitorExcluir, _usuarioLogado);

            Assert.False(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Válida_Em_Que_À_Área_Atual_Do_Processo_Não_Pertença_À_Área_Do_Usuário_Logado_E_O_Monitor_A_Ser_Excluído_Seja_O_Usuário_Logado_Deve_Permitir_A_Exclusão()
        {
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID + 1)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var monitorExcluir = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();

            processoAdministrativo = _service.ExcluirMonitor(monitorExcluir, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Válida_Em_Que_À_Área_Atual_Do_Processo_Pertença_À_Área_Do_Usuário_Logado_E_O_Monitor_A_Ser_Excluído_Seja_O_Usuário_Logado_Deve_Permitir_A_Exclusão()
        {
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var monitorExcluir = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();

            processoAdministrativo = _service.ExcluirMonitor(monitorExcluir, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Válida_Em_Que_À_Área_Atual_Do_Processo_Pertença_À_Área_Do_Usuário_Logado_E_O_Monitor_A_Ser_Excluído_Não_Seja_O_Usuário_Logado_Deve_Permitir_A_Exclusão()
        {
            var usuarioIDMonitorExcluir = _usuarioLogado.UsuarioID + 1;
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(usuarioIDMonitorExcluir)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var monitorExcluir = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(usuarioIDMonitorExcluir)
                .Criar();

            processoAdministrativo = _service.ExcluirMonitor(monitorExcluir, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Exclusão_De_Monitor_Válida_Ao_Final_Da_Operação_O_Monitor_Deve_Estar_Com_A_Situação_Excluído()
        {
            var monitor = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .AdicionarMonitor(monitor)
                .ComAreaAtualID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            _repositorioProcessoAdministrativo.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(processoAdministrativo);
            var monitorExcluir = ProcessoAdmMonitorBuilder
                .CriarUmNovoProcessoAdmMonitorBuilder()
                .ComProcessoAdministrativoID(1)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();

            processoAdministrativo = _service.ExcluirMonitor(monitorExcluir, _usuarioLogado);

            Assert.True(processoAdministrativo.EhValido, processoAdministrativo.ObterMensagensPorExtenso());
            Assert.True(processoAdministrativo.Monitores.Where(a => a.UsuarioID == monitor.UsuarioID).All(a => a.SituacaoValorID == ESituacao.EXCLUÍDO));
        }
    }
}