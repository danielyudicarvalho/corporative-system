namespace Test.Logic.Modules.Domain.Diaria.Solicitacao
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
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    public partial class DiariaSolicitacaoTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaSolicitacaoTest()
        {
            _usuarioLogado = new UsuarioLogado
            {
                CPF = "99999999999",
                Email = "teste@teste.com.br",
                Nome = "Teste",
                GrupoAcessoID = (int)EGrupoAcesso.CREA,
                UsuarioID = 10,
                PessoaID = 10,
                PessoaAreas = new List<PessoaArea> { new PessoaArea { PessoaID = 10, AreaID = (int)EArea.SETOR_DE_DESENVOLVIMENTO_DE_SISTEMAS, CargoID = (int)ECargo.PROGRAMADOR } }
            };
        }

        private DiariaSolicitacao DiariaSolicitacaoValida()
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
            var chavePix = ChavePixBuilder
                .CriarUmaNovaChavePix()
                .ComChave("email@gmail.com")
                .ComTipo(ETipoChavePix.E___mail)
                .ComSituacao(ESituacaoChavePix.ATIVA)
                .Criar();
            var pessoaFisica = PessoaFisicaBuilder
                .CriarUmaNovaPessoaFisica()
                .ComPessoa(pessoa)
                .AdicionarColaborador(colaborador)
                .AdicionarContaBancaria(contaBancaria)
                .AdicionarChavePix(chavePix)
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
            var especiePagamentoAuxilioTrasladoIda = DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComValor(50)
                .ComEspecie(EEspeciePagamento.Auxílio_Traslado)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var calculoAuxilioTrasladoIda = DiariaSolicitacaoRoteiroCalculoBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiroCalculo()
                .ComQuantidade(1)
                .ComValorUnitario(especiePagamentoAuxilioTrasladoIda.Valor)
                .ComValorTotal(decimal.Round(especiePagamentoAuxilioTrasladoIda.Valor * 1, 2))
                .ComEspeciePagamento(especiePagamentoAuxilioTrasladoIda)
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
                .AdicionarCalculo(calculoAuxilioTrasladoIda)
                .ComAuxilioTraslado()
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            var horaInicioVolta = roteiroIda.DataHoraFim;
            var horaFimVolta = horaInicioVolta.AddHours(1);
            var especiePagamentoMeiaDiariaVolta = DiariaEspeciePagamentoBuilder
                .CriarUmaNovaEspeciePagamento()
                .ComDiariaEspeciePagamentoID(1)
                .ComValor(200)
                .ComEspecie(EEspeciePagamento.Diária)
                .ComSituacao(ESituacaoDiariaEspeciePagamento.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            var calculoRetornoVolta = DiariaSolicitacaoRoteiroCalculoBuilder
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
                .ComMunicipioOrigem(roteiroIda.MunicipioDestino)
                .ComDataHoraFim(horaFimVolta)
                .ComMunicipioDestino(roteiroIda.MunicipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .AdicionarCalculo(calculoRetornoVolta)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComRetorno()
                .Criar();
            var aprovador = DiariaAlcadaAprovacaoAprovadorBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComDiariaAlcadaAprovacaoAprovadorID(1)
                .ComOrdem(1)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacaoAprovador.ATIVO)
                .ComCargoID(_usuarioLogado.PessoaAreas.Last().CargoID ?? 0)
                .ComAreaID(_usuarioLogado.PessoaAreas.Last().AreaID)
                .Criar();
            var alcadaAprovacao = DiariaAlcadaAprovacaoBuilder
                .CriarUmaNovaDiariaAlcadaAprovacao()
                .ComAreaID((int)EArea.PRESIDÊNCIA)
                .ComDiariaAlcadaAprovacaoID(15)
                .ComSituacao(ESituacaoDiariaAlcadaAprovacao.ATIVA)
                .ComUsuarioCadastroID(22)
                .AdicionarAprovador(aprovador)
                .ComDataCadastro(Now.AddDays(-6))
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .Criar();
            var protocolo = ProtocoloBuilder
                .CriarUmNovoProtocolo()
                .ComNumeroProtocolo($"{Today.Year}123456")
                .ComTipoProtocolo(ETipoProtocolo.Solicitação_Diária)
                .Criar();
            var solicitacao = DiariaSolicitacaoBuilder
                .CriarUmaNovaDiariaSolicitacao()
                .ComPessoaFisica(pessoaFisica)
                .ComNome("Pessoa Física")
                .ComTipoBeneficiario(pessoaFisica.ColaboradoresAtivos.Last().EnquadramentoFuncional.Cargo.TipoBeneficiarioDiariaValorID)
                .ComTipoParticipacao(ETipoParticipacao.Evento)
                .ComSituacao(ESituacaoDiariaSolicitacao.PENDENTE)
                .ComUltimaAcao(EAcaoDiariaSolicitacao.Passo_1________Dados_Beneficiário)
                .ComDataInicioEvento(Now)
                .ComDataFimEvento(Now.AddDays(5))
                .ComValorEvento(1500)
                .ComObjetivo("Objetivo")
                .ComJustificativa("Justificativa")
                .AdicionarRoteiro(roteiroIda)
                .AdicionarRoteiro(roteiroVolta)
                .ComProtocolo(protocolo)
                .ComOrdemAprovadorAtual(aprovador.Ordem)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComAlcadaAprovacao(alcadaAprovacao)
                .ComDataConclusao(Now)
                .Criar();

            roteiroIda.Solicitacao = solicitacao;
            roteiroVolta.Solicitacao = solicitacao;
            return solicitacao;
        }
    }
}