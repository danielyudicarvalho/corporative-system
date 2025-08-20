namespace Test.Logic.Modules.Service.Anuidade.Profissional.Reabilitacao
{
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using NUnit.Framework;
    using System;
    using System.Linq;
    using static System.DateTime;

    [TestFixture]
    public partial class GerarAnuidadeReabilitacaoRegistroTest
    {
        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Janeiro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_Integral_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Fevereiro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_11_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento);
            esperado = decimal.Round((esperado / 12) * 11, 2);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.FEVEREIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Marco_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_10_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 10);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.MARÇO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Abril_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_9_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 9);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.ABRIL, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Maio_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_8_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 8);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.MAIO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Junho_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_7_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 7);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JUNHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Julho_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_6_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 6);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JULHO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Agosto_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_5_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 5);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.AGOSTO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Setembro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_4_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 4);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.SETEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Outubro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_3_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 3);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.OUTUBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Novembro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_2_Duodecimos_Com_90_Porcento_De_Desconto()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 2);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.NOVEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dado_Um_Profissional_Superior_Solicita_Reabilitação_De_Registro_Em_Dezembro_E_Tem_Desconto_90_Porcento_Gera_Anuidade_Valor_De_1_Duodecimo()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();
            var esperado = CalcularERetornarValorDuodecimo(CalcularERetornarValorComPorcentagemDesconto(ValorAnuidadeSuperior, PorcentagemDesconto90PorCento), 1);

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.DEZEMBRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.AreEqual(esperado, titulo.ValorMenosDesconto());
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Idade()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.POR_IDADE.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Doença_Grave_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Doença_Grave()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Tempo_De_Contribuição()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .ComDataInicioDesconto(new DateTime(ExercicioCorrente, Today.Month, Today.Day))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(titulo.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Sem_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => !g.AcrescimoDecrescimoID.HasValue));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Sem_Direito_90_Porcento_Por_Doença_Grave_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => !g.AcrescimoDecrescimoID.HasValue));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Sem_Direito_90_Porcento_Por_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Não_Devem_Estar_Preenchidos()
        {
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .ComSituacao(ESituacaoProfissionalSistema.INATIVO)
                .ComEnderecoDeCorrespondencia()
                .ComTituloSuperiorDefinitivoValido()
                .Criar();

            var titulo = GerarAnuidadeProfissionalService.GerarAnuidadeReabilitacaoRegistro(profissional, ExercicioCorrente, EMes.JANEIRO, UsuarioLogado);

            Assert.True(titulo.EhValido, titulo.ObterMensagensPorExtenso());
            Assert.True(titulo.Guias.All(g => !g.AcrescimoDecrescimoID.HasValue));
        }
    }
}