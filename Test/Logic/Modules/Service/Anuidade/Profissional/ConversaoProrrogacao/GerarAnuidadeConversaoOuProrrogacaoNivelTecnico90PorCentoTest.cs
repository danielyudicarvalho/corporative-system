using Domain.Logic.ConstantTypes.Cadastro;

namespace Test.Logic.Modules.Service.Anuidade.Profissional.ConversaoProrrogacao
{
    using Builders.Administracao;
    using Builders.Cadastro.PessoaFisica.ProfissionalSistema;
    using Builders.Cadastro.PessoaJuridica;
    using Builders.Cadastro.PessoaJuridica.EmpresaSistema;
    using Commons.Util;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Administracao;
    using global::Domain.Logic.ConstantTypes.Anuidade;
    using global::Domain.Logic.ConstantTypes.Financeiro;
    using global::Domain.Logic.Entities.Cadastro.PJ;
    using global::Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Moq;
    using NUnit.Framework;
    using System;
    using System.Linq;

    public partial class GerarAnuidadeConversaoOuProrrogacaoNivelTecnicoTest
    {
        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Idade_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Idade()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoDefinitivoValidoESuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComDataInicioDesconto(new DateTime(2000, 1, 1))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_IDADE)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 1, 1);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.POR_IDADE.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Doença_Grave_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Doença_Grave()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoDefinitivoValidoESuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComDataInicioDesconto(new DateTime(2000, 1, 1))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 1, 1);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.PORTADOR_DE_DOENÇA_GRAVE.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Porcento_Por_Tempo_De_Contribuição_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Por_Tempo_De_Contribuição()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoDefinitivoValidoESuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComDataInicioDesconto(new DateTime(2000, 1, 1))
                .ComTipoDataDeDesconto(ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO)
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 1, 1);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_por_idade__tempo_contribuição__doença_grave && g.Descricao == ETipoDataDeDescontoProfissional.POR_TEMPO_DE_CONTRIBUIÇÃO.Descricao()));
        }

        [Test]
        public void Dada_Geração_De_Anuidade_Realizada_De_Um_Profissional_Com_Direito_90_Por_Ser_Sócio_Eirele_O_Campo_AcrescimoDecrescimoID_Das_Guias_Devem_Estar_Preenchidos_E_Devem_Corresponder_Ao_Acréscimo_De_Desconto_Empresário_Individual()
        {
            ConfigurarCriterioCobrancaMock(ValorAnuidadeSuperior, ExercicioCorrente);
            var profissional = ProfissionalSistemaBuilder
                .CriarUmNovoProfissional()
                .ComTituloTecnicoDefinitivoValidoESuperiorProvisorioVencido()
                .ComEnderecoDeCorrespondencia()
                .ComPessoaID(UsuarioLogado.PessoaID)
                .Criar();
            var empresaSistema = EmpresaSistemaBuilder
                .CriarUmaNovaEmpresa()
                .ComPessoaID(159)
                .ComPontuacao(EmpresaSistema.PontuacaoEmpresaNormal)
                .ComTipoEmpresa(ETipoEmpresa.Empresa_Privada___Empresa_do_Sistema_CREA__CONFEA)
                .ComTipoEmpresaSistema(ETipoEmpresaSistema.REGISTRO_NORMAL)
                .ComNaturezaJuridicaID((int)new NaturezaJuridica().ObterNaturezasEireli().First())
                .ComAnuidadeDoExercicioQuitada(ExercicioCorrente, ValorAnuidadeSuperior)
                .Criar();
            var quadroTecnico = QuadroTecnicoBuilder
                .CriarUmNovoQuadroTecnico()
                .ComProfissionalSistema(profissional)
                .ComEmpresaSistema(empresaSistema)
                .ComSituacao(ESituacao.ATIVO)
                .Criar();
            var componenteEmpresa = ComponenteEmpresaBuilder
                .CriarUmNovoComponenteEmpresa()
                .ComProfissionalSistema(quadroTecnico.ProfissionalSistema)
                .ComSituacao(ESituacaoComponenteEmpresa.ATIVO)
                .Criar();
            componenteEmpresa.PessoaJuridica = empresaSistema;
            empresaSistema.Componentes.Add(componenteEmpresa);
            profissional.Empresas.Add(quadroTecnico);
            var configuracaoModulo = ConfiguracaoModuloBuilder
                .CriarUmaNovaConfiguracaoModulo()
                .ComInteiro(ExercicioCorrente)
                .Criar();
            var tituloConversao = profissional.Titulos.Last(t => t.DataFim.HasValue);
            var data = new DateTime(ExercicioCorrente, 1, 1);
            configuracaoModuloRepository.Setup(_ => _.ObterConfiguracaoAtivaPorTipo(It.IsAny<ETipoConfiguracaoModulo>())).Returns(configuracaoModulo);

            var anuidade = GerarAnuidadeProfissionalService.GerarAnuidadeConversaoDeTitulo(profissional, tituloConversao, data, data.Year, (EMes)data.Month, UsuarioLogado);

            Assert.True(anuidade.EhValido, anuidade.ObterMensagensPorExtenso());
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimoID.HasValue));
            Assert.True(anuidade.Guias.All(g => g.AcrescimoDecrescimo.AcrescimoDecrescimoValorID == EAcrescimoDecrescimo.Desconto_empresário_individual && g.Descricao == ETipoDescontoAnuidade.Empresário_individual.Descricao()));
        }
    }
}