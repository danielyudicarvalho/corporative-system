namespace Test.Logic.Modules.Domain.Tarefa
{
    using System.Linq;
    using Test.Logic.Builders.Autenticacao.Usuario;
    using Test.Logic.Builders.Cadastro.Arquivo;
    using Commons.Util;
    using NUnit.Framework;
    using Builders.Administracao;
    using Test.Logic.Builders.Tarefa;
    using System.Collections.Generic;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Autenticacao;
    using global::Domain.Logic.Entities.Administracao;
    using global::Domain.Logic.Entities.Autenticacao;
    using global::Domain.Logic.Entities.Tarefa;
    using static System.DateTime;

    [TestFixture]
    public partial class TarefaTest
    {
        private readonly UsuarioLogado usuarioLogado = new UsuarioLogado
        {
            UsuarioID = 10,
            PessoaID = 10,
            Nome = "Usuário",
            CPF = "99999999999",
            GrupoAcessoID = (int)EGrupoAcesso.CREA,
            GrupoAcessoPerfilID = (int)EGrupoPerfil.ADM,
            PerfilID = (int)EPerfil.ADMINISTRADOR,
            PessoaAreas = new List<PessoaArea>
            {
                new PessoaArea { PessoaID = 10, AreaID = (int)EArea.ASSESSORIA_DE_RELACIONAMENTO, DataInicio = Today}
            }
        };
        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_Servico_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Servico = null;

            Assert.False(tarefa.EstadoValido(),tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Nao_Possuir_Horas_De_Previsao_De_Atendimento_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Servico.HoraPrevistaAtendimento = 0;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_ServicoID_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.ServicoID = 0;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_AreaOrigemID_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.AreaOrigemID = 0;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_AreaDestinoID_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.AreaDestinoID = 0;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_Descricao_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Descricao = null;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_PrioridadeValorID_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.PrioridadeValorID = 0;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_DataAbertura_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.DataAbertura = MinValue;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_DataAbertura_For_Futura_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.DataAbertura = Today.AddDays(1);

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_DataPrevisaoAtendimento_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.DataPrevisaoAtendimento = MinValue;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_DataPrevisaoAtendimento_For_Menor_Que_Data_De_Abertura_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.DataPrevisaoAtendimento = tarefa.DataAbertura.AddDays(-1);

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_SituacaoValorID_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.SituacaoValorID = 0;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_DataCadastro_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.DataCadastro = MinValue;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Campo_UsuarioCadastroID_Nao_Estiver_Preenchido_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.UsuarioCadastroID = 0;

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_Nao_Possuir_Nenhum_Apontamento_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Apontamentos.Clear();

            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Autorizacao_Do_Gerente_E_Nao_Possuir_Nenhum_Apontamento_Com_Situacao_AGUARDANDO_APROVAÇÃO_Para_O_Usuario_Com_O_Carago_De_Gerente_Na_Area_De_Destino_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Servico.Aprovadores.Add(new ServicoAprovador(1,ECargo.GERENTE.ToInt32(),1,1));
            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Autorizacao_Do_Presidente_E_Nao_Possuir_Nenhum_Apontamento_Com_Situacao_AGUARDANDO_APROVAÇÃO_Para_O_Usuario_Com_O_Carago_De_Presidente_Na_Area_Da_Presidencia_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Servico.Aprovadores.Add(new ServicoAprovador(1, ECargo.PRESIDENTE.ToInt32(), 1, 1));
            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Autorizacao_Do_Superitendente_E_Nao_Possuir_Nenhum_Apontamento_Com_Situacao_AGUARDANDO_APROVAÇÃO_Para_O_Usuario_Com_O_Carago_De_Superitendente_Na_Area_Da_Superintendencia_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Servico.Aprovadores.Add(new ServicoAprovador(1, ECargo.SUPERINTENDENTE.ToInt32(), 1, 1));
            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Anexo_E_Nao_Possuir_Nenhum_Anexo_Retornar_Quebra_De_Regara()
        {
            var tarefa = TarefaValida();
            tarefa.Servico.AnexoObrigatorio = true;
            Assert.False(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Validao_Que_Satisfaca_Todas_As_Regras_Do_Negocio_Retornar_Sucesso()
        {
            var tarefa = TarefaValida();

            Assert.True(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Anexo_O_Mesmo_Deve_Possuir_Um_Anexo()
        {
            var tarefa = TarefaValida();
            tarefa.Servico.AnexoObrigatorio = true;
            tarefa.Anexos.Add(AnexoBuilder.CriarUmNovoAnexo().ComArquivo(new byte[5]).Criar());

            Assert.True(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }


        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Autorizacao_Do_Gerente_A_Mesma_Deve_Possuir_Um_Apontamento_Com_Situacao_AGUARDANDO_APROVAÇÃO_Para_O_Usuario_Com_O_Carago_De_Gerente_Na_Area_De_Destino_Sucesso()
        {
            var tarefa = TarefaValida(true);

            tarefa.Servico.Aprovadores.First(x => x.CargoID == ECargo.PRESIDENTE.ToInt32()).SituacaoValorID = ESituacaoServicoAprovador.CANCELADO;
            tarefa.Servico.Aprovadores.First(x => x.CargoID == ECargo.SUPERINTENDENTE.ToInt32()).SituacaoValorID = ESituacaoServicoAprovador.CANCELADO;

            tarefa.Apontamentos.Add(ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComSituacaoAcao(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .ComUsuario(UsuarioBuilder.CriarUmNovoUsuario()
                    .ComUsuarioID(99)
                    .AdicionarPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                        .ComDataInicio(Today)
                        .ComAreaID(tarefa.AreaDestinoID)
                        .ComCargoID(ECargo.GERENTE.ToInt32())
                        .Criar()).Criar())
                .Criar());

            Assert.True(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Autorizacao_Do_Presidente_A_Mesma_Deve_Possuir_Um_Apontamento_Com_Situacao_AGUARDANDO_APROVAÇÃO_Para_O_Usuario_Com_O_Carago_De_Presidente_Na_Area_Da_Presidencia_Sucesso()
        {
            var tarefa = TarefaValida(true);

            tarefa.Servico.Aprovadores.First(x => x.CargoID == ECargo.GERENTE.ToInt32()).SituacaoValorID = ESituacaoServicoAprovador.CANCELADO;
            tarefa.Servico.Aprovadores.First(x => x.CargoID == ECargo.SUPERINTENDENTE.ToInt32()).SituacaoValorID = ESituacaoServicoAprovador.CANCELADO;
            tarefa.Apontamentos.Add(ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComSituacaoAcao(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .ComUsuario(UsuarioBuilder.CriarUmNovoUsuario()
                    .ComUsuarioID(99)
                    .AdicionarPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                        .ComDataInicio(Today)
                        .ComAreaID(EArea.PRESIDÊNCIA.ToInt32())
                        .ComCargoID(ECargo.PRESIDENTE.ToInt32())
                        .Criar()).Criar())
                .Criar());

            Assert.True(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }

        [Test]
        public void Ao_Invocar_O_Estado_Validao_E_O_Servico_Exige_Autorizacao_Do_SUPERINTENDENTE_A_Mesma_Deve_Possuir_Um_Apontamento_Com_Situacao_AGUARDANDO_APROVAÇÃO_Para_O_Usuario_Com_O_Carago_De_SUPERINTENDENTE_Na_Area_Da_SUPERINTENDÊNCIA_Sucesso()
        {
            var tarefa = TarefaValida(true);

            tarefa.Servico.Aprovadores.First(x => x.CargoID == ECargo.PRESIDENTE.ToInt32()).SituacaoValorID = ESituacaoServicoAprovador.CANCELADO;
            tarefa.Servico.Aprovadores.First(x => x.CargoID == ECargo.GERENTE.ToInt32()).SituacaoValorID = ESituacaoServicoAprovador.CANCELADO;
            tarefa.Apontamentos.Add(ApontamentoBuilder
                .CriarUmNovoApontamento()
                .ComSituacaoAcao(ESituacaoAcaoApontamento.AGUARDANDO_APROVAÇÃO)
                .ComSituacaoApontamento(ESituacao.PENDENTE)
                .ComUsuario(UsuarioBuilder.CriarUmNovoUsuario()
                    .ComUsuarioID(99)
                    .AdicionarPessoaArea(PessoaAreaBuilder.CriarUmaNovaPessoaArea()
                        .ComDataInicio(Today)
                        .ComAreaID(EArea.SUPERINTENDÊNCIA.ToInt32())
                        .ComCargoID(ECargo.SUPERINTENDENTE.ToInt32())
                        .Criar()).Criar())
                .Criar());

            Assert.True(tarefa.EstadoValido(), tarefa.ObterMensagensPorExtenso());
        }


        private Tarefa TarefaValida(bool comAprovadores = false)
        {
            var servico = comAprovadores
                ? ServicoBuilder
                    .CriarUmNovoServico()
                    .ComServicoID(48)
                    .ComAreaID(6)
                    .ComHoraPrevistaAtendimento(5)
                    .ComSituacao(ESituacao.ATIVO)
                    .ComAprovacaoGerente()
                    .ComAprovacaoSuperitendente()
                    .ComAprovacaoPresidente()
                    .Criar()
                : ServicoBuilder
                    .CriarUmNovoServico()
                    .ComServicoID(48)
                    .ComAreaID(6)
                    .ComHoraPrevistaAtendimento(5)
                    .ComSituacao(ESituacao.ATIVO)
                    .Criar();


            return TarefaBuilder
                .CriarUmaNovaTarefa()
                .ComServico(servico)
                .ComAreaOrigemID(5)
                .ComAreaDestinoID(6)
                .ComDescricao("Teste")
                .ComPrioridade(EPrioridade.BAIXA)
                .ComDataAbertura(Today)
                .ComDataPrevisaoAtendimento(Today.AddDays(2))
                .ComSituacao(ESituacaoTarefa.ATIVA)
                .ComDataCadastro(Now)
                .ComUsuarioCadastroID(9)
                .AdicionarApontamento(ApontamentoBuilder
                    .CriarUmNovoApontamento()
                    .ComSituacaoAcao(ESituacaoAcaoApontamento.PENDENTE)
                    .ComSituacaoApontamento(ESituacao.PENDENTE)
                    .Criar())
                .Criar();
        }
    }
}