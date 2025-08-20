namespace Test.Logic.Modules.Service.Diaria.Solicitacao
{
    using Builders.Administracao;
    using Builders.Cadastro;
    using Builders.Cadastro.PessoaFisica;
    using Builders.Diaria;
    using Builders.Diaria.AlcadaAprovacao;
    using Builders.Diaria.Solicitacao;
    using Builders.Financeiro;
    using Builders.GestaoPessoal.Colaborador;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Processo.Administrativo;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Cadastro.Arquivo;
    using global::Domain.Logic.Entities.Diaria;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Ao_Autorizar_A_Solicitacao_E_Não_Encontrar_Usuario_Logado_Não_Possuir_Cargo_Para_Autorizar_Retornar_Quebra_De_Regra()
        {
            var autorizador = DiariaAutorizadorBD();
            autorizador.AdicionarQuebraDeRegra("Não possui cargo para autorizar!");
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(autorizador);
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_A_Solicitacao_E_Não_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.ERRO_DE_VALIDAÇÃO), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_A_Solicitacao_E_Não_For_Possível_Anexar_Relatorio_Da_Solicitacao_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(DiariaAutorizacaoDB());
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));
            var solicitacoes = DiariasParaAutorizar();
            solicitacoes.ForEach(x => x.Anexo.AdicionarQuebraDeRegra("Não foi possível anexar"));

            var solicitacao = _service.Autorizar(solicitacoes, string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.ERRO_DE_VALIDAÇÃO), solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_A_Solicitacao_E_A_Situação_For_Diferente_De_Aguardando_Autorizacao_OU_Bloqueada_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.AGUARDANDO_APROVAÇÃO;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.False(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.False(solicitacaoBD.EhValido, solicitacaoBD.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_Bloqueada_E_Nao_Informar_A_Justificatica_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.False(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.False(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
        }
        
        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_Com_A_Situação_Bloqueada_A_Mesma_Deve_Ficar_Com_A_Situação_Gerar_Processo()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            solicitacaoBD.DiariaMotivoID = 15;
            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var tela = DiariasParaAutorizar();
            tela.ForEach(x => x.JustificativaAutorizacao = "TESTE");

            var solicitacao = _service.Autorizar(tela, string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.GERAR_PROCESSO, solicitacaoBD.SituacaoValorID);
        }

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_Com_A_Situação_Bloqueada_O_Campo_JustificativaAutorizacao_Deve_Corresponder_Ao_Informado()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            solicitacaoBD.DiariaMotivoID = 15;
            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var tela = DiariasParaAutorizar();
            tela.ForEach(x => x.JustificativaAutorizacao = "TESTE");

            var solicitacao = _service.Autorizar(tela, string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(tela.First().JustificativaAutorizacao, solicitacaoBD.JustificativaAutorizacao);
        }

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_Com_A_Situação_Bloqueada_O_Motivo_Do_Bloqueio_Deve_Ser_Limpo()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            solicitacaoBD.DiariaMotivoID = 15;
            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var tela = DiariasParaAutorizar();
            tela.ForEach(x => x.JustificativaAutorizacao = "TESTE");

            var solicitacao = _service.Autorizar(tela, string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.GERAR_PROCESSO, solicitacaoBD.SituacaoValorID);
            Assert.AreEqual(null, solicitacaoBD.DiariaMotivoID);
        }

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_Com_A_Situação_Aguardando_Autorizacao_A_Mesma_Deve_Ficar_Com_A_Situação_Gerar_Processo()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.GERAR_PROCESSO, solicitacaoBD.SituacaoValorID);
        }

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_O_Campo_UsuarioAutorizadorID_Deve_Corresponder_Ao_Do_Usuario_Logado()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacaoBD.UsuarioAutorizadorID);
        }

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_O_Campo_Data_Autorizacao_Deve_Corresponder_A_Data_Atual()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(Today, solicitacaoBD.DataAutorizacao.Value.Date);
        }


        //[Test]
        //public void Ao_Autorizar_Uma_Solicitacao_A_Mesma_Deve_Possuir_Um_Anexo_Ativo_Com_Tipo_Solicitacao_E_Tipo_De_Assinatura_Certificado_Digital_E_Usuario_Assinador_Corresponder_Ao_Usuario_Logado()
        //{
        //    var solicitacaoBD = DiariaAutorizacaoDB();
        //    _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
        //    _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
        //    _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

        //    var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

        //    Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
        //    Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
        //    Assert.AreEqual(ETipoAnexoSolicitacaoDiaria.Solicitação, solicitacaoBD.AnexosAtivos.Last().TipoAnexoValorID);
        //    Assert.AreEqual(ETipoAssinaturaDocumento.CERTIFICADO_DIGITAL, solicitacaoBD.AnexosAtivos.Last().TipoAssinaturaValorID);
        //    Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacaoBD.AnexosAtivos.Last().UsuarioDeveAssinarID);
        //    Assert.AreEqual(Today, solicitacaoBD.AnexosAtivos.Last().DataCadastro.Date);
        //}

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_A_Mesma_Deve_Possuir_Um_Anexo_Ativo_Com_Tipo_Solicitacao_E_Tipo_De_Assinatura_LOGIN_SENHA_E_Usuario_Assinador_Corresponder_Ao_Usuario_Logado()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ETipoAnexoSolicitacaoDiaria.Solicitação, solicitacaoBD.AnexosAtivos.Last().TipoAnexoValorID);
            Assert.AreEqual(ETipoAssinaturaDocumento.LOGIN__SENHA, solicitacaoBD.AnexosAtivos.Last().TipoAssinaturaValorID);
            Assert.AreEqual(_usuarioLogado.UsuarioID, solicitacaoBD.AnexosAtivos.Last().UsuarioDeveAssinarID);
            Assert.AreEqual(Today, solicitacaoBD.AnexosAtivos.Last().DataCadastro.Date);
        }



        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_O_Último_Histórico_Deve_Possuir_A_Acao_Atualiza_Situação_E_A_Situação_Gerar_Processo()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var solicitacao = _service.Autorizar(DiariasParaAutorizar(), string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Atualizar_Situação, solicitacaoBD.Historicos.Last().AcaoValorID);
            Assert.AreEqual(ESituacaoDiariaSolicitacao.GERAR_PROCESSO, solicitacaoBD.Historicos.Last().SituacaoValorID);
        }

        [Test]
        public void Ao_Autorizar_Uma_Solicitacao_Com_A_Situação_Bloqueada_Autorizacao_A_Mesma_Deve_Ficar_Com_A_Situação_Gerar_Processo()
        {
            var solicitacaoBD = DiariaAutorizacaoDB();
            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.BLOQUEADA;
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);
            _diariaAutorizadorService.Setup(x => x.VerificaSeUsuarioLogadoPodeAutorizarDiaria(It.IsAny<UsuarioLogado>())).Returns(DiariaAutorizadorBD());
            _anexoService.Setup(x => x.Inserir(It.IsAny<Anexo>(), It.IsAny<string>(), It.IsAny<UsuarioLogado>()));

            var tela = DiariasParaAutorizar();
            tela.ForEach(x=>x.JustificativaAutorizacao ="TESTE");

            var solicitacao = _service.Autorizar(tela, string.Empty, _usuarioLogado);

            Assert.True(solicitacao.ContemMensagensDoTipo(ETipoMensagem.SUCESSO), solicitacao.ObterMensagensPorExtenso());
            Assert.True(solicitacaoBD.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.GERAR_PROCESSO, solicitacaoBD.SituacaoValorID);
        }

        private DiariaAutorizador DiariaAutorizadorBD()
        {
            return DiariaAutorizadorBuilder
                .CriarUmaNovaDiariaAutorizador()
                .ComDiariaAutorizadorID(5)
                .ComCargo(CargoBuilder.CriarUmNovoCargo().ComCargoEnum(ECargo.PRESIDENTE).Criar())
                .Criar();
        }
        private List<DiariaSolicitacao> DiariasParaAutorizar()
        {
            return new List<DiariaSolicitacao>
            {
                new DiariaSolicitacao{DiariaSolicitacaoID = 1,Anexo =  new Anexo {SumarioAnexo = new SumarioAnexo {SumarioAnexoID = 5}}},
            };
        }
        private DiariaSolicitacao DiariaAutorizacaoDB()
        {
            var pessoa = PessoaBuilder
                 .CriarUmaNovaPessoa()
                 .ComCpfCnpj("99999999999")
                 .ComNome("Pessoa Física")
                 .ComPessoaID(15)
                 .Criar();
            var cargo = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.PRESIDENTE)
                .ComNome(ECargo.PRESIDENTE.Descricao())
                .ComSituacao(ESituacaoCargo.ATIVO)
                .ComTipoBeneficiarioDiaria(ETipoBeneficiario.Presidente)
                .Criar();
            var enquadramento = ColaboradorEnquadramentoFuncionalBuilder
                .CriarUmNovaColaboradorEnquadramentoFuncional()
                .ComColaboradorEnquadramentoFuncionalID(1574269)
                .ComDataInicio(Today.AddMonths(-5))
                .ComCargo(cargo)
                .ComSituacao(ESituacaoColaboradorEnquadramentoFuncional.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var colaborador = ColaboradorBuilder
                .CriarUmNovoColaborador()
                .ComEnquadramentoFuncional(enquadramento)
                .AdicionarEnquadramentoFuncional(enquadramento)
                .ComSituacao(ESituacaoColaborador.ATIVO)
                .Criar();
            var contaBancaria = ContaBancariaBuilder
                .CriarUmaNovaContaBancaria()
                .ComSituacao(ESituacaoContaBancaria.ATIVA)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarColaborador(colaborador)
                .AdicionarContaBancaria(contaBancaria)
                .Criar();
            var especiePagamentoDiariaInteiraIda = DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComValor(100)
                .ComEspecie(EEspeciePagamento.Diária)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var calculoIda = DiariaSolicitacaoRoteiroCalculoBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiroCalculo()
                .ComQuantidade(1)
                .ComValorUnitario(especiePagamentoDiariaInteiraIda.Valor)
                .ComValorTotal(decimal.Round(especiePagamentoDiariaInteiraIda.Valor * 1, 2))
                .ComEspeciePagamento(especiePagamentoDiariaInteiraIda)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiroCalculo.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var municipioOrigem = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(1)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var municipioDestino = MunicipioBuilder
                .CriarUmNovoMunicipio()
                .ComMunicipioID(2)
                .ComUnidadeFederativaID((int)EUF.MS)
                .Criar();
            var roteiroIda = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(DiariaSolicitacaoRoteiro.MenorNumeroRoteiro)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComMunicipioOrigem(municipioOrigem)
                .ComDataHoraFim(Now.AddDays(1))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .AdicionarCalculo(calculoIda)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var horaInicioVolta = roteiroIda.DataHoraFim;
            var horaFimVolta = horaInicioVolta.AddHours(2);
            var especiePagamentoMeiaDiariaVolta = DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComValor(100)
                .ComEspecie(EEspeciePagamento.Diária)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var calculoVolta = DiariaSolicitacaoRoteiroCalculoBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiroCalculo()
                .SendoMeiaDiaria()
                .ComQuantidade(new decimal(0.5))
                .ComValorUnitario(especiePagamentoMeiaDiariaVolta.Valor)
                .ComValorTotal(decimal.Round(especiePagamentoMeiaDiariaVolta.Valor * new decimal(0.5), 2))
                .ComEspeciePagamento(especiePagamentoMeiaDiariaVolta)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiroCalculo.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var roteiroVolta = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiroIda.Numero + 1)
                .ComDataHoraInicio(horaInicioVolta)
                .ComMunicipioOrigem(municipioDestino)
                .ComDataHoraFim(horaFimVolta)
                .ComMunicipioDestino(municipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .AdicionarCalculo(calculoVolta)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var cargoAprovador = CargoBuilder
                .CriarUmNovoCargo()
                .ComCargoID((int)ECargo.GERENTE)
                .ComNome(ECargo.GERENTE.Descricao())
                .Criar();
            var areaAprovador = AreaBuilder
                .CriarUmaNovaArea()
                .ComAreaID((int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS)
                .ComDescricao(EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS.Descricao())
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComOrdem(1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComCargo(cargoAprovador)
                .ComArea(areaAprovador)
                .Criar();
            var alcadaAprovacao = DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComAreaID((int)EArea.PRESIDÊNCIA)
                .ComDiariaAlcadaAprovacaoID(15)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                .ComUsuarioCadastroID(22)
                .ComDataCadastro(Now.AddDays(-6))
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .AdicionarAprovador(aprovador)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            return DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDiariaSolicitacaoID(999999999)
                .ComPessoaFisica(pessoaFisica)
                .ComNome("Pessoa Física")
                .ComTipoBeneficiario(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID)
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_AUTORIZAÇÃO)
                .ComUltimaAcao(EAcaoDiariaSolicitacao.Passo_6________Demonstrativo_da_Despesa)
                .ComDataInicioEvento(Now)
                .ComDataFimEvento(Now.AddDays(5))
                .ComValorEvento(1500)
                .ComObjetivo("Objetivo")
                .ComJustificativa("Justificativa")
                .AdicionarRoteiro(roteiroIda)
                .AdicionarRoteiro(roteiroVolta)
                .ComProtocolo(protocolo)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComAlcadaAprovacao(alcadaAprovacao)
                .Criar();

        }
    }
}