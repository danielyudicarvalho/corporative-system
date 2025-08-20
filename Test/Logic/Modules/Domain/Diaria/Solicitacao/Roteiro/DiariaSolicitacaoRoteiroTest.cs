namespace Test.Logic.Modules.Domain.Diaria.Solicitacao.Roteiro
{
    using Builders.Diaria;
    using Builders.Diaria.Solicitacao;
    using Builders.Reuniao.Agenda;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.ConstantTypes.Diaria;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Diaria.Solicitacao;
    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class DiariaSolicitacaoRoteiroTest
    {
        private readonly UsuarioLogado _usuarioLogado;

        public DiariaSolicitacaoRoteiroTest()
        {
            _usuarioLogado = new UsuarioLogado { CPF = "99999999999", Email = "teste@teste.com.br", Nome = "Teste", GrupoAcessoID = (int)EGrupoAcesso.CREA, UsuarioID = 10, PessoaID = 10 };
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Município_De_Origem_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MunicipioOrigemID = 0;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Município_De_Origem_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MunicipioOrigem = null;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Município_De_Destino_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MunicipioDestinoID = 0;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Município_De_Destino_Não_Exista_Na_Base_De_Dados_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MunicipioDestino = null;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Município_De_Destino_Seja_O_Mesmo_De_Origem_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MunicipioDestinoID = roteiro.MunicipioOrigemID;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Início_Da_Permanência_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraInicio = MinValue;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Início_Da_Permanência_Seja_Retroativo_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraInicio = Today.AddMinutes(-1);

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Final_Da_Permanência_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraFim = MinValue;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Final_Da_Permanência_Seja_Retroativo_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraFim = Today.AddMinutes(-1);

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Final_Da_Permanência_Seja_Menor_Que_O_Início_Da_Permanência_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.DataHoraFim = roteiro.DataHoraInicio.AddMinutes(-5);

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Tenha_Informado_Deslocamento_Terrestre_E_Não_Exista_Deslocamento_Terrestre_Para_O_Trecho_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.ComDeslocamentoTerrestre = true;
            roteiro.DiariaDeslocamentoTerrestreID = null;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Deslocamento_Terrestre_Não_Esteja_Ativo_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.ComDeslocamentoTerrestre = true;
            roteiro.DeslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComDiariaDeslocamentoTerrestreID(10)
                .ComSituacao(ESituacaoDiariaDeslocamentoTerrestre.CANCELADO)
                .Criar();
            roteiro.DiariaDeslocamentoTerrestreID = roteiro.DeslocamentoTerrestre.DiariaDeslocamentoTerrestreID;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Meio_De_Transporte_Não_Tenha_Sido_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MeioTransporteValorID = 0;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Meio_De_Transporte_Seja_Aéreo_E_A_Data_De_Previsão_Do_Voo_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MeioTransporteValorID = EMeioTransporte.Aéreo;
            roteiro.DataPrevisaoVoo = null;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Meio_De_Transporte_Seja_Aéreo_E_A_Data_De_Previsão_Do_Voo_Seja_Retroativa_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MeioTransporteValorID = EMeioTransporte.Aéreo;
            roteiro.DataPrevisaoVoo = Today.AddMinutes(-1);

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Meio_De_Transporte_Seja_Aéreo_E_A_Data_De_Previsão_Do_Voo_Seja_Menor_Que_O_Início_Da_Permanência_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.MeioTransporteValorID = EMeioTransporte.Aéreo;
            roteiro.DataPrevisaoVoo = roteiro.DataHoraInicio.AddMinutes(-1);

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Roteiro_Seja_De_Retorno_E_O_Local_De_Destino_Seja_Diferente_Do_Primeiro_Local_De_Origem_E_A_Justificativa_Não_Tenha_Sido_Informada_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            var municipioDestino = roteiro.MunicipioOrigem;
            municipioDestino.MunicipioID += 15;
            var roteiroRetorno = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiro.Numero + 1)
                .ComSolicitacao(roteiro.Solicitacao)
                .ComDataHoraInicio(roteiro.DataHoraFim.AddHours(1))
                .ComMunicipioOrigem(roteiro.MunicipioDestino)
                .ComDataHoraFim(roteiro.DataHoraFim.AddDays(5))
                .ComMunicipioDestino(municipioDestino)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComRetorno()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            roteiro.Solicitacao.Roteiros = new List<DiariaSolicitacaoRoteiro> { roteiro, roteiroRetorno };

            roteiroRetorno.EstadoValido();

            Assert.False(roteiroRetorno.EhValido, roteiroRetorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_A_Solicitação_Possua_Agenda_Valida_E_O_Início_Da_Permanência_Seja_Maior_Que_O_Início_Da_Reunião_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.Solicitacao.AgendaReuniao = AgendaReuniaoBuilder
                .CriarUmaNovaAgendaReuniao()
                .ComAgendaReuniaoID(1)
                .ComDataHoraInicio(Now.AddHours(1))
                .ComSituacaoValorID(ESituacaoAgendaReuniao.ATIVO)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .ComDataCadastro(Now)
                .Criar();
            roteiro.DataHoraInicio = roteiro.Solicitacao.AgendaReuniao.DataHoraInicio.AddMinutes(1);

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Informar_Roteiro_Em_Que_O_Primeiro_Retorno_Seja_De_Retorno_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.Retorno = true;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Início_Da_Permanência_Seja_Menor_Que_O_Final_Da_Permanência_Anterior_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            var roteiroRetorno = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiro.Numero + 1)
                .ComSolicitacao(roteiro.Solicitacao)
                .ComDataHoraInicio(roteiro.DataHoraFim.AddMinutes(-1))
                .ComMunicipioOrigem(roteiro.MunicipioDestino)
                .ComDataHoraFim(roteiro.DataHoraFim.AddDays(5))
                .ComMunicipioDestino(roteiro.MunicipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComRetorno()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            roteiro.Solicitacao.Roteiros = new List<DiariaSolicitacaoRoteiro> { roteiro, roteiroRetorno };

            roteiroRetorno.EstadoValido();

            Assert.False(roteiroRetorno.EhValido, roteiroRetorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Número_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.Numero = 0;

            roteiro.EstadoValido();

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_O_Intervalo_Da_Numeração_Seja_Maior_Que_Um_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            var roteiroRetorno = DiariaSolicitacaoRoteiroBuilder
                .CriarUmaNovaDiariaSolicitacaoRoteiro()
                .ComNumero(roteiro.Numero + 2)
                .ComSolicitacao(roteiro.Solicitacao)
                .ComDataHoraInicio(roteiro.DataHoraFim.AddMinutes(1))
                .ComMunicipioOrigem(roteiro.MunicipioDestino)
                .ComDataHoraFim(roteiro.DataHoraFim.AddDays(5))
                .ComMunicipioDestino(roteiro.MunicipioOrigem)
                .ComMeioTransporte(EMeioTransporte.Veículo_Oficial_do_CREA)
                .ComRetorno()
                .ComSituacao(ESituacaoDiariaSolicitacaoRoteiro.ATIVO)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(_usuarioLogado.UsuarioID)
                .Criar();
            roteiro.Solicitacao.Roteiros = new List<DiariaSolicitacaoRoteiro> { roteiro, roteiroRetorno };

            roteiroRetorno.EstadoValido();

            Assert.False(roteiroRetorno.EhValido, roteiroRetorno.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Em_Que_Atenda_A_Todas_As_Regras_De_Negócio_Não_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();

            roteiro.EstadoValido();

            Assert.True(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Cálculo_Em_Que_O_Roteiro_Não_Possua_Cálculo_De_Diária_Inteira_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.Calculos = roteiro.Calculos.Where(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Diária || c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && !c.MeiaDiaria).ToList();

            roteiro.EstadoValidoCalculo(1);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Cálculo_Em_Que_O_Roteiro_Seja_Com_Auxílio_Traslado_E_Não_Possua_Cálculo_De_Auxílio_Traslado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.AuxilioTraslado = true;
            roteiro.Calculos = roteiro.Calculos.Where(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Auxílio_Traslado).ToList();

            roteiro.EstadoValidoCalculo(1);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Cálculo_Em_Que_O_Roteiro_Seja_De_Retorno_E_Não_Possua_Cálculo_De_Meia_Diária_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.Retorno = true;
            roteiro.Calculos = roteiro.Calculos.Where(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Diária || c.EspeciePagamento.EspecieValorID == EEspeciePagamento.Diária && c.MeiaDiaria).ToList();

            roteiro.EstadoValidoCalculo(1);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Cálculo_De_Deslocamento_Terrestre_Em_Que_O_Limite_De_KM_Não_Seja_Informado_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.ComDeslocamentoTerrestre = true;
            roteiro.DeslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioOrigem(roteiro.MunicipioOrigem)
                .ComMunicipioDestino(roteiro.MunicipioDestino)
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre + 20)
                .Criar();

            roteiro.EstadoValidoCalculoDeslocamentoTerrestre(null);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dado_Estado_Valido_Cálculo_De_Deslocamento_Terrestre_Em_Que_O_Roteiro_Possua_Deslocamento_Terrestre_Com_KM_Superior_Ao_Limite_E_Não_Possua_Cálculo_De_Deslocamento_Terrestre_Deve_Retornar_Quebra_De_Regra()
        {
            var roteiro = RoteiroDiaria();
            roteiro.ComDeslocamentoTerrestre = true;
            roteiro.DeslocamentoTerrestre = DiariaDeslocamentoTerrestreBuilder
                .CriarUmaNovaDiariaDeslocamentoTerrestre()
                .ComMunicipioOrigem(roteiro.MunicipioOrigem)
                .ComMunicipioDestino(roteiro.MunicipioDestino)
                .ComQuilometro(LimiteMinimoDeslocamentoTerrestre + 20)
                .Criar();
            roteiro.Calculos = roteiro.Calculos.Where(c => c.EspeciePagamento.EspecieValorID != EEspeciePagamento.Indenização_por_quilometro_rodado).ToList();

            roteiro.EstadoValidoCalculoDeslocamentoTerrestre(LimiteMinimoDeslocamentoTerrestre);

            Assert.False(roteiro.EhValido, roteiro.ObterMensagensPorExtenso());
        }
    }
}