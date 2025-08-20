namespace Test.Logic.Modules.Service.Anuidade.Cobranca
{
    using Builders.Administracao;
    using Builders.Anuidade.Cobranca;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Processo.Administrativo;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Anuidade.Cobranca;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public class EncaminharParaDividaAnuidadeCobrancaTest : BaseAnuidadeCobrancaTest
    {
        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_A_Mesma_Nao_Existir_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>()));

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_A_Situacao_Da_Mesma_Nao_For_Gerada_Retornar_Quebra_De_Regra()
        {

            var cobrancaBD = AnuidadeCobrancaValida();
            cobrancaBD.SituacaoValorID = ESituacaoAnuidadeCobranca.EM_DÍVIDA_ATIVA;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_O_Profissional_Quitou_Alguma_Anuidade_Retornar_Quebra_De_Regra()
        {

            var cobrancaBD = AnuidadeCobrancaValida();
            foreach (var anuidadeProfissionalParcela in cobrancaBD.ProfissionalSistema.AnuidadesProfissional.First().Parcelas)
            {
                anuidadeProfissionalParcela.DataPagamento = Today;
                anuidadeProfissionalParcela.ValorPago = 20;
            }

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_Possui_Parcela_Que_Nao_Esta_Vencida_Retornar_Quebra_De_Regra()
        {

            var cobrancaBD = AnuidadeCobrancaValida();


            cobrancaBD.ProfissionalSistema.AnuidadesProfissional.ToList().ForEach(a=>a.Parcelas.ToList().ForEach(p=>p.DataVencimento = Today.AddDays(1)));

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_Para_Um_Profissional_Que_Possui_Restricao_Decisão_judicial_impede_inscrição__cobrança_em_dívida_ativa_Retornar_Quebra_De_Regra()
        {

            var cobrancaBD = AnuidadeCobrancaValida();

            cobrancaBD.ProfissionalSistema.Restricoes.Add(RestricaoBuilder.CriarUmaNovaRestricao().ComSituacao(ESituacaoRestricao.ATIVO).ComTipoRestricao(ETipoRestricao.Decisão_judicial________impede_inscrição__cobrança_em_dívida_ativa).Criar());

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_O_Processo_Adm_Nao_Esta_Ativo_Retornar_Quebra_De_Regra()
        {

            var cobrancaBD = AnuidadeCobrancaValida();

            cobrancaBD.ProcessoAdministrativo.SituacaoValorID = ESituacaoProcessoAdministrativo.ARQUIVADO;

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_O_Usuario_Logado_Nao_Pertence_A_Area_Atual_Do_Processo_Retornar_Quebra_De_Regra()
        {

            var cobrancaBD = AnuidadeCobrancaValida();

            cobrancaBD.ProcessoAdministrativo.AreaAtualID = EArea.ASSESSORIA_DE_RELACIONAMENTO.ToInt32();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_O_Profissional_Nao_Eh_O_Interressado_Do_Processo_Retornar_Quebra_De_Regra()
        {

            var cobrancaBD = AnuidadeCobrancaValida();

            cobrancaBD.ProcessoAdministrativo.InteressadosAtivos.First().CpfCnpj = "83134538504";

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.False(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
        }



        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_A_Situacao_De_Mesma_Deve_Ser_Encaminhar_Para_Divida()
        {

            var cobrancaBD = AnuidadeCobrancaValida();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA,anuidadeCobranca.SituacaoValorID);
        }


        [Test]
        public void Ao_Encaminhar_Uma_Cobranca_Para_Divida_E_A_Mesma_Deve_Possuir_Um_Historico_Encaminhar_Para_Divida()
        {

            var cobrancaBD = AnuidadeCobrancaValida();

            _repository.Setup(_ => _.ObterPorID(It.IsAny<int>())).Returns(cobrancaBD);

            var anuidadeCobranca = _service.EncaminharParaDivida(1, _usuarioLogado);

            Assert.True(anuidadeCobranca.EhValido, anuidadeCobranca.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoAnuidadeCobranca.ENCAMINHAR_PARA_DÍVIDA_ATIVA, anuidadeCobranca.Historicos.Last().SituacaoValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, anuidadeCobranca.Historicos.Last().UsuarioID);
            Assert.AreEqual(Today, anuidadeCobranca.Historicos.Last().Data.Date);
        }



        private AnuidadeCobranca AnuidadeCobrancaValida()
        {
            var profissionalSistema = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(_usuarioLogado.PessoaID)
                .ComNome("Profissional")
                .ComCpf(_usuarioLogado.CPF)
                .ComSituacao(ESituacaoProfissionalSistema.ATIVO)
                .ComDuasAnuidadesEmAberto(500, Today.Year - 1, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .ComAnuidadeDoExercicioEmAberto(500, Today.Year, ETipoCriterioCobrancaAnuidadeProfissional.Anuidade_PF________Nível_Superior)
                .Criar();
            var areaAtual = AreaBuilder
                .CriarUmaNovaArea()
                .ComDescricao("Área Atual")
                .ComAreaID(_usuarioLogado.PessoaAreas.First().AreaID)
                .Criar();
            var atribuidoAoUsuario = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .ComNome(_usuarioLogado.Nome)
                .Criar();
            var processoAdministrativo = ProcessoAdministrativoBuilder
                .CriarUmNovoProcessoAdministrativo()
                .ComProcessoAdministrativoID(1)
                .ComServico(new Servico
                    {ServicoID = (int) EServico.Processo_de_Cobrança_de_Anuidade, Descricao = "Teste"})
                .ComSituacao(ESituacaoProcessoAdministrativo.ATIVO)
                .ComNivelAcesso(ENivelAcessoProcessoAdministrativo.Público________Interno)
                .ComNaturezaProcessoAdministrativo(ENaturezaProcessoAdministrativo.Digital)
                .ComAreaAtual(areaAtual)
                .ComAreaOrigem(areaAtual)
                .ComAssunto("Assunto")
                .ComUltimaAcao(EAcaoProcessoAdministrativo.Novo)
                .ComAtribuidoAoUsuario(atribuidoAoUsuario)
                .ComUsuarioRecebimentoAtual(atribuidoAoUsuario)
                .AdicionarInteressado(ProcessoAdmInteressadoBuilder
                    .CriarUmNovoProcessoAdmInteressado()
                    .ComSituacao(ESituacao.ATIVO)
                    .ComCpfCnpj(profissionalSistema.Cpf)
                    .ComNome(profissionalSistema.Nome)
                    .ComEmail(profissionalSistema.Email)
                    .ComPessoaID(profissionalSistema.PessoaID)
                    .Criar())
                .Criar();
            var anuidadeCobrancaExercicio1 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(147)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 2)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobrancaExercicio2 = AnuidadeCobrancaExercicioBuilder
                .CriarUmaNovaAnuidadeCobrancaExercicio()
                .ComAnuidadeCobrancaExercicioID(148)
                .ComAnuidadeCobrancaID(10)
                .ComExercicio(Today.Year - 1)
                .ComSituacao(ESituacaoAnuidadeCobrancaExercicio.ATIVO)
                .Criar();
            var anuidadeCobranca = AnuidadeCobrancaBuilder
                .CriarUmaNovaAnuidadeCobranca()
                .ComAnuidadeCobrancaID(10)
                .ComSituacaoValorID(ESituacaoAnuidadeCobranca.GERADA)
                .ComProfissionalSistema(profissionalSistema)
                .ComProcessoAdministrativo(processoAdministrativo)
                .AdicionarExercicio(anuidadeCobrancaExercicio1)
                .AdicionarExercicio(anuidadeCobrancaExercicio2)
                .Criar();
            anuidadeCobrancaExercicio1.AnuidadeCobranca = anuidadeCobranca;
            anuidadeCobrancaExercicio2.AnuidadeCobranca = anuidadeCobranca;
            return anuidadeCobranca;
        }
    }
}
