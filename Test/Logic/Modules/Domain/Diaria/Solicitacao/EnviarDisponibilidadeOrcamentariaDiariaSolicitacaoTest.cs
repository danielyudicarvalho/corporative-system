namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
{
    using Builders.Administracao;
    using Builders.Autenticacao.Usuario;
    using Builders.Cadastro;
    using Builders.Cadastro.Arquivo;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoTest
    {
        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Em_Que_A_Situação_Da_Solicitação_De_Diária_Não_Seja_Aguardando_Disponibilidade_Orçamentária_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_CORREÇÃO;

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Em_Que_O_Meio_De_Transporte_Seja_Aéreo_E_Não_Possua_Configuração_Ativa_De_Limite_Data_Previsão_Voo_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().MeioTransporteValorID = EMeioTransporte.Aéreo;
            var configuracoes = ConfiguracoesModuloDiaria().Where(c => c.TipoValorID != ETipoConfiguracaoModulo.Limite_data_previsão_voo).ToList();

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), configuracoes, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Em_Que_Não_Possua_Configuração_Ativa_De_Limite_Início_Permanência_Solicitação_Deve_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var configuracoes = ConfiguracoesModuloDiaria().Where(c => c.TipoValorID != ETipoConfiguracaoModulo.Limite_início_permanência_solicitação).ToList();

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), configuracoes, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Demonstrativo_De_Despesa_Ativos()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DisponibilidadesOrcamentariasAtivas.Any());
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Demonstrativo_De_Despesa_Valido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();

            solicitacao.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.DisponibilidadesOrcamentariasAtivas.Any(x => x.SolicitacaoAnexo.TipoAssinaturaValorID == disponibilidadeOrcamentariaTela.SolicitacaoAnexo.TipoAssinaturaValorID
                && x.SolicitacaoAnexo.UsuarioDeveAssinarID == disponibilidadeOrcamentariaTela.SolicitacaoAnexo.UsuarioDeveAssinarID
                && x.SolicitacaoAnexo.TipoAnexoValorID == ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária
                && x.SolicitacaoAnexo.Ordem == DiariaSolicitacaoDisponibilidadeOrcamentaria.OrdemAnexo
                && x.PossuiDisponibilidade == disponibilidadeOrcamentariaTela.PossuiDisponibilidade
                && x.DiariaMotivoRejeicaoID == disponibilidadeOrcamentariaTela.DiariaMotivoRejeicaoID
                && x.Observacao == disponibilidadeOrcamentariaTela.Observacao));
        }

        [Test]
        public void Ao_Enviar_Disponibilidade_E_Não_Possuir_Configuracao_De_Limite_início_permanência_solicitação_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(9);

            var configuracaoes = ConfiguracoesModuloDiaria();

            configuracaoes.Remove(configuracaoes.First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação));

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(),configuracaoes, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Disponibilidade_E_Não_Possuir_Motivos_De_Bloqueio_Da_Configuracao_De_Limite_início_permanência_solicitação_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(9);

            var configuracaoes = ConfiguracoesModuloDiaria();

            configuracaoes.First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação).MotivosDiaria.Clear();

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), configuracaoes, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Enviar_Disponibilidade_E_Não_Possuir_Configuracao_De_Limite_data_previsão_voo_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(9);

            var configuracaoes = ConfiguracoesModuloDiaria();

            configuracaoes.Remove(configuracaoes.First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo));

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), configuracaoes, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Enviar_Disponibilidade_E_Não_Possuir_Motivos_De_Bloqueio_Da_Configuracao_De_Limite_data_previsão_voo_Retornar_Quebra_De_Regra()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(9);

            var configuracaoes = ConfiguracoesModuloDiaria();

            configuracaoes.First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo).MotivosDiaria.Clear();

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), configuracaoes, _usuarioLogado.UsuarioID);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_Em_Que_A_Data_De_Início_Da_Permanência_Seja_Menor_Que_10_Dias_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Bloqueada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(9);

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.BLOQUEADA, solicitacao.SituacaoValorID);
            Assert.AreEqual(ConfiguracoesModuloDiaria().First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação).MotivosDiariaAtivos.First().DiariaMotivoID, solicitacao.DiariaMotivoBloqueioID);
        }


        [Test]
        public void Ao_Enviar_Disponibilidade_Orçamentária_Realizado_Em_Que_A_Data_De_Início_Da_Permanência_Igual_A_10_Dias_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Autorizacao()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(10);

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO, solicitacao.SituacaoValorID);
            Assert.AreNotEqual(ConfiguracoesModuloDiaria().First(x => x.TipoValorID == ETipoConfiguracaoModulo.Limite_início_permanência_solicitação).MotivosDiariaAtivos.First().DiariaMotivoID, solicitacao.DiariaMotivoBloqueioID);
        }


        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_Em_Que_O_Meio_De_Transporte_Seja_Aéreo_E_A_Data_De_Início_Do_Voo_Seja_Menor_Que_15_Dias_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Bloqueada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            solicitacao.Roteiros.First().MeioTransporteValorID = EMeioTransporte.Aéreo;
            solicitacao.Roteiros.First().DataHoraInicio = Now.AddDays(14);

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.BLOQUEADA, solicitacao.SituacaoValorID);
            Assert.AreEqual(ConfiguracoesModuloDiaria().First(x=>x.TipoValorID == ETipoConfiguracaoModulo.Limite_data_previsão_voo).MotivosDiariaAtivos.First().DiariaMotivoID, solicitacao.DiariaMotivoBloqueioID);
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_Em_Que_Tenha_Sido_Informado_Não_Possuir_Disponibilidade_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Bloqueada()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();
            disponibilidadeOrcamentariaTela.PossuiDisponibilidade = false;
            disponibilidadeOrcamentariaTela.DiariaMotivoRejeicao = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComDiariaMotivoID(1)
                .ComTipoMotivo(ETipoDiariaMotivo.Rejeitar_disponibilidade_orçamentária)
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .Criar();
            disponibilidadeOrcamentariaTela.DiariaMotivoRejeicaoID = disponibilidadeOrcamentariaTela.DiariaMotivoRejeicao.DiariaMotivoID;

            solicitacao.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.BLOQUEADA, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Situação_Da_Solicitação_De_Diária_Deve_Ser_Aguardando_Autorização()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();

            solicitacao.EnviarDisponibilidadeOrcamentaria(DisponibilidadeOrcamentariaTela(), ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Dado_Enviar_Disponibilidade_Orçamentária_Realizado_A_Solicitação_De_Diária_Deve_Possuir_Histórico_Valido()
        {
            var solicitacao = DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria();
            var disponibilidadeOrcamentariaTela = DisponibilidadeOrcamentariaTela();

            solicitacao.EnviarDisponibilidadeOrcamentaria(disponibilidadeOrcamentariaTela, ConfiguracoesModuloDiaria(), _usuarioLogado.UsuarioID);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacao.Historicos.Any(x => x.AcaoValorID == EAcaoDiariaSolicitacao.Atualizar_Situação && x.SituacaoValorID == solicitacao.SituacaoValorID));
        }

        private DiariaSolicitacaoDisponibilidadeOrcamentaria DisponibilidadeOrcamentariaTela()
        {
            var anexo = AnexoBuilder
                .CriarUmNovoAnexo()
                .ComArquivo(new byte[10])
                .ComNomeArquivo("Anexo.pdf")
                .ComSumarioAnexo(new SumarioAnexo {SumarioAnexoID =  55})
                .Criar();
            var usuarioAssinatura = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComNome(_usuarioLogado.Nome)
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .AdicionarPessoaArea(_usuarioLogado.PessoaAreas.First())
                .Criar();
            var sumarioAnexo = DiariaSolicitacaoAnexoBuilder
                .CriarUmaNovaDiariaSolicitacaoAnexo()
                .ComSumarioAnexoID(15)
                .ComoTipoAnexoSolicitacaoDiaria(ETipoAnexoSolicitacaoDiaria.Disponiblidade_Orçamentária)
                .ComOrdem(2)
                .ComTipoAssinaturaDocumento(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL)
                .ComUsuarioDeveAssinar(usuarioAssinatura)
                .ComAnexo(anexo)
                .Criar();
            return DiariaSolicitacaoDisponibilidadeOrcamentariaBuilder
                .CriarUmaNovaDiariaSolicitacaoDisponibilidadeOrcamentaria()
                .ComSolicitacaoAnexo(sumarioAnexo)
                .PossuindoDisponibilidade()
                .Criar();
        }
        private DiariaSolicitacao DiariaSolicitacaoValidaParaEnviarDisponibilidadeOrcamentaria()
        {
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var usuarioCadastro = UsuarioBuilder
                .CriarUmNovoUsuario()
                .ComUsuarioID(_usuarioLogado.UsuarioID)
                .Criar();
            var pessoa = PessoaBuilder
                .CriarUmaNovaPessoa()
                .ComCpfCnpj("99999999999")
                .ComNome("Pessoa Física")
                .ComPessoaID(_usuarioLogado.PessoaID)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .ComUsuario()
                .Criar();
            var dataInicioPermanencia = Now.AddDays(20);
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(dataInicioPermanencia)
                .ComMunicipioOrigemID(1)
                .ComDataHoraFim(dataInicioPermanencia.AddDays(2))
                .ComMunicipioDestinoID(2)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA)
                .ComPessoaFisica(pessoaFisica)
                .ComProtocolo(protocolo)
                .AdicionarRoteiro(roteiroIda)
                .ComDataConclusao(Today)
                .ComUsuarioCadastro(usuarioCadastro)
                .Criar();
        }
        private List<ConfiguracaoModulo> ConfiguracoesModuloDiaria()
        {

            var motivo = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Bloqueio_solicitação_com_prazo_inferior_a_dez_dias)
                .ComDescricao("Bloqueio_solicitação_com_prazo_inferior_a_dez_dias")
                .ComDiariaMotivoID(12)
                .Criar();
            var configuracao10DiasSolicitacao = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(10)
                .ComTipo(ETipoConfiguracaoModulo.Limite_início_permanência_solicitação)
                .AdicionarMotivo(motivo)
                .Criar();
            var motivo2 = DiariaMotivoBuilder
                .CriarUmaNovaDiariaMotivo()
                .ComSituacao(ESituacaoDiariaMotivo.ATIVO)
                .ComTipoMotivo(ETipoDiariaMotivo.Bloqueio_solicitação_trecho_com_passagem_área_com_prazo_inferior_a_quinze_dias)
                .ComDescricao("Bloqueio_solicitação_trecho_com_passagem_área_com_prazo_inferior_a_quinze_dias")
                .ComDiariaMotivoID(13)
                .Criar();
            var configuracao15DiasPrevisaoVoo = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(15)
                .ComTipo(ETipoConfiguracaoModulo.Limite_data_previsão_voo)
                .AdicionarMotivo(motivo2)
                .Criar();

            return new List<ConfiguracaoModulo> { configuracao10DiasSolicitacao, configuracao15DiasPrevisaoVoo };
        }
    }
}