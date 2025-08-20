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
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using Moq;
    using NUnit.Framework;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoServiceTest
    {
        [Test]
        public void Ao_Copiar_A_Solicitacao_E_Não_Encontrar_Na_Base_De_Dados_Retornar_Quebra_De_Regra()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>()));

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Copiar_A_Solicitacao_E_A_Mesma_Estiver_Cancelada_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = ObterDiariaBD();

            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.CANCELADA;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Copiar_A_Solicitacao_E_A_Mesma_Estiver_Pendente_Retornar_Quebra_De_Regra()
        {
            var solicitacaoBD = ObterDiariaBD();

            solicitacaoBD.SituacaoValorID = ESituacaoDiariaSolicitacao.PENDENTE;

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.False(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Copiar_A_Solicitacao_O_Último_Passo_Deve_Ser_Passo_1_Dados_Beneficiário()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaCopiaBD());

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário, solicitacao.UltimaAcaoValorID);
            Assert.AreEqual(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário, solicitacao.Historicos.Last().AcaoValorID);
        }

        [Test]
        public void Ao_Copiar_A_Solicitacao_A_Mesma_Deve_Ficar_Pendente()
        {
            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(ObterDiariaCopiaBD());

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(ESituacaoDiariaSolicitacao.PENDENTE, solicitacao.SituacaoValorID);
        }

        [Test]
        public void Ao_Copiar_A_Solicitacao_O_ID_Da_Solicitacao_Original_Deve_Corresponder_Ao_DiariaSolicitacaoCopiaID_Na_Copia()
        {
            var solicitacaoBD = ObterDiariaCopiaBD();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoBD.DiariaSolicitacaoID, solicitacao.DiariaSolicitacaoOrigemCopiaID);
        }

        [Test]
        public void Ao_Copiar_A_Solicitacao_Os_Campos_Devem_Corresponder_A_Solicitacao_Original()
        {
            var solicitacaoBD = ObterDiariaCopiaBD();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoBD.PessoaFisicaID, solicitacao.PessoaFisicaID);
            Assert.AreEqual(solicitacaoBD.PessoaFisica, solicitacao.PessoaFisica);
            Assert.AreEqual(solicitacaoBD.Nome, solicitacao.Nome);
            Assert.AreEqual(solicitacaoBD.TipoBeneficiarioValorID, solicitacao.TipoBeneficiarioValorID);
            Assert.AreEqual(solicitacaoBD.TipoParticipacaoValorID, solicitacao.TipoParticipacaoValorID);
            Assert.AreEqual(solicitacaoBD.DataInicioEvento, solicitacao.DataInicioEvento);
            Assert.AreEqual(solicitacaoBD.DataFimEvento, solicitacao.DataFimEvento);
            Assert.AreEqual(solicitacaoBD.ValorEventoPagoCrea, solicitacao.ValorEventoPagoCrea);
            Assert.AreEqual(solicitacaoBD.ValorEvento, solicitacao.ValorEvento);
            Assert.AreEqual(solicitacaoBD.AgendaReuniaoID, solicitacao.AgendaReuniaoID);
            Assert.AreEqual(solicitacaoBD.Objetivo, solicitacao.Objetivo);
            Assert.AreEqual(solicitacaoBD.Justificativa, solicitacao.Justificativa);
            Assert.AreEqual(solicitacaoBD.DiariaAlcadaAprovacaoID, solicitacao.DiariaAlcadaAprovacaoID);
            Assert.AreEqual(solicitacaoBD.OrdemAprovadorAtual, solicitacao.OrdemAprovadorAtual);
            Assert.AreEqual(solicitacaoBD.DiariaAutorizadorID, solicitacao.DiariaAutorizadorID);
        }

        [Test]
        public void Ao_Copiar_A_Solicitacao_Os_Roteiros_Devem_Corresponder()
        {
            var solicitacaoBD = ObterDiariaCopiaBD();

            _repository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(solicitacaoBD);

            var solicitacao = _service.Copiar(0, _usuarioLogado);

            Assert.True(solicitacao.EhValido, solicitacao.ObterMensagensPorExtenso());
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.Count(), solicitacao.RoteirosValidos.Count());
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().Numero, solicitacao.RoteirosValidos.First().Numero);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().DataPrevisaoVoo, solicitacao.RoteirosValidos.First().DataPrevisaoVoo);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().DataHoraInicio, solicitacao.RoteirosValidos.First().DataHoraInicio);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().MunicipioOrigemID, solicitacao.RoteirosValidos.First().MunicipioOrigemID);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().DataHoraFim, solicitacao.RoteirosValidos.First().DataHoraFim);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().MunicipioDestinoID, solicitacao.RoteirosValidos.First().MunicipioDestinoID);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().ComDeslocamentoTerrestre, solicitacao.RoteirosValidos.First().ComDeslocamentoTerrestre);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().DiariaDeslocamentoTerrestreID, solicitacao.RoteirosValidos.First().DiariaDeslocamentoTerrestreID);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().MeioTransporteValorID, solicitacao.RoteirosValidos.First().MeioTransporteValorID);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().Justificativa, solicitacao.RoteirosValidos.First().Justificativa);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().AuxilioTraslado, solicitacao.RoteirosValidos.First().AuxilioTraslado);
            Assert.AreEqual(solicitacaoBD.RoteirosAtivos.First().Retorno, solicitacao.RoteirosValidos.First().Retorno);
        }

        private DiariaSolicitacao ObterDiariaCopiaBD()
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
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComDiariaSolicitacaoID(999999999)
                .ComPessoaFisica(pessoaFisica)
                .ComNome("Pessoa Física")
                .ComTipoBeneficiario(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID)
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .ComSituacao(ESituacaoDiariaSolicitacao.AGUARDANDO_DISPONIBILIDADE_ORÇAMENTÁRIA)
                .ComUltimaAcao(EAcaoDiariaSolicitacao.Passo_5________Alçada_de_Aprovação)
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

            roteiroIda.Solicitacao = solicitacao;
            roteiroVolta.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}