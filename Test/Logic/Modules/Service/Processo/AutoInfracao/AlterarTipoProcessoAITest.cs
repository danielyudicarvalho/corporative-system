using System.Linq;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Processo.Administrativo;
using Domain.Logic.ConstantTypes.Processo.AutoInfracao;
using Domain.Logic.Entities.Processo.AutoInfracao;
using Moq;
using NUnit.Framework;
using Test.Logic.Builders.Processo.Administrativo;
using Test.Logic.Builders.Processo.AutoInfracao;


namespace Test.Logic.Modules.Service.Processo.AutoInfracao
{
    [TestFixture]
    public class AlterarTipoProcessoAITest : BaseProcessoAIServiceTest
    {

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_E_Não_Encontrar_O_Processo_AI_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido,processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Cujo_Processo_Administrativo_Não_Estiver_Ativo_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Cuja_Situação_Do_Processo_Seja_JULGADO_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.SituacaoValorID = ESituacaoProcessoAutoInfracao.JULGADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Cuja_Situação_Do_Processo_Seja_RECURSO_APRESENTADO_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.SituacaoValorID = ESituacaoProcessoAutoInfracao.RECURSO_APRESENTADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Cuja_Situação_Do_Processo_Seja_ARQUIVADO_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.SituacaoValorID = ESituacaoProcessoAutoInfracao.ARQUIVADO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Cuja_Situação_Do_Processo_Seja_PRESCRITO_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.SituacaoValorID = ESituacaoProcessoAutoInfracao.PRESCRITO;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Cuja_Situação_Do_Processo_Seja_ENCAMINHAR_PARA_DÍVIDA_ATIVA_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.SituacaoValorID = ESituacaoProcessoAutoInfracao.ENCAMINHAR_PARA_DÍVIDA_ATIVA;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Cuja_Situação_Do_Processo_Seja_DÍVIDA_ATIVA_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.SituacaoValorID = ESituacaoProcessoAutoInfracao.DÍVIDA_ATIVA;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Informando_O_Mesmo_Tipo_Retornar_Quebra_De_Regra()
        {
            var processoAi = ObterProcessoValido();
            processoAi.TipoProcessoValorID = ETipoProcessoAutoInfracao.Com_Defesa;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);

            Assert.False(processo.EhValido, processo.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Verificar_Se_O_Tipo_Foi_Atualizado_Corretamente()
        {
            var processoAi = ObterProcessoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);


            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProcessoAutoInfracao.Com_Defesa, processo.TipoProcessoValorID);
        }

        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Verificar_Se_O_Usuario_De_Atualizacao_ID_Foi_Atualizado_Corretamente()
        {
            var processoAi = ObterProcessoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);


            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, processo.UsuarioAtualizacaoID);
        }


        [Test]
        public void Ao_Atualizar_O_Tipo_Do_Processo_Verificar_Se_O_Tipo_Foi_Gravado_No_Histórico()
        {
            var processoAi = ObterProcessoValido();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(processoAi);

            var processo = _service.AlterarTipoProcesso(0, ETipoProcessoAutoInfracao.Com_Defesa, _usuarioLogado);
            

            Assert.True(processo.EhValido, processo.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoProcessoAutoInfracao.Com_Defesa,processo.Historicos.Last().TipoProcessoValorID);
        }


        private ProcessoAutoInfracao ObterProcessoValido()
        {
            var interessado = ProcessoAdmInteressadoBuilder
              .CriarUmNovoProcessoAdmInteressado()
              .ComCpfCnpj(CpfCnpjInteressado)
              .ComNome($"Interessado {CpfCnpjInteressado}")
              .ComSituacao(ESituacao.ATIVO)
              .ComProcessoAdmInteressadoID(1)
              .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .AdicionarInteressado(interessado)
                .Criar();
            
            var processoAutoInfracao = ProcessoAutoInfracaoBuilder
                .CriarUmNovoProcessoAutoInfracao()
                .ComProcessoAutoInfracaoID(1)
                .ComProcessoAdministrativo(processoAdministrativo)
                .ComTipoProcessoValorID(ETipoProcessoAutoInfracao.Revel)
                .ComSituacaoValorID(ESituacaoProcessoAutoInfracao.GERADO)
                .Criar();
          
            return processoAutoInfracao;
        }

    }
}
