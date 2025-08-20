using System;
using Test.Logic.Builders.Cadastro;

namespace Test.Logic.Modules.Domain.Art.Cub
{
    using Builders.Art;
    using Builders.Art.Cub;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Entities.Art.Cub;
    using NUnit.Framework;

    [TestFixture]
    public class ArtValidarValorDoContratoCubTest
    {
        [Test]
        public void Dada_Uma_Art_De_Cargo_Funcao_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Não_Validar()
        {
            var art = new Art { TipoArtValorID = ETipoArt.CARGO__FUNÇÃO };

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.True(art.EhValido);
        }

        [Test]
        public void Dada_Uma_Art_Multipla_Mensal_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Não_Validar()
        {
            var art = new Art { TipoArtValorID = ETipoArt.MULTIPLA_MENSAL };

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.True(art.EhValido);
        }

        [Test]
        public void Dada_Uma_Art_Obra_Servico_Sem_Contratante_Informado_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Não_Validar()
        {
            var art = new Art { TipoArtValorID = ETipoArt.OBRA_SERVIÇO };

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.True(art.EhValido);
        }

        [Test]
        public void Dada_Uma_Art_Obra_Servico_Sem_Atividades_Tecnicas_Informadas_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Não_Validar()
        {
            var obra = ObraServicoArtBuilder.CriarUmaNovaObraServico()
                .ComCustoObraValorContrato(10)
                .Criar();
            var contratante = ContratanteArtBuilder.CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComObraServico(obra).Criar();
            var art = ArtBuilder.CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarContratante(contratante)
                .Criar();

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.True(art.EhValido);
        }

        [Test]
        public void Dada_Uma_Art_Obra_Servico_Com_Atividades_Tecnicas_Informadas_Que_Não_Se_Calcula_Cub_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Não_Validar()
        {
            var obra = ObraServicoArtBuilder.CriarUmaNovaObraServico()
                .ComCustoObraValorContrato(10)
                .Criar();
            var contratante = ContratanteArtBuilder.CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComObraServico(obra).Criar();
            var atividadeTecnica = new AtividadeTecnicaArtBuilder()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(15)
                .ComAtividadeTecnicaArtID(15)
                .ComTipoObraServicoComplementoArtID(56)
                .Criar();
            var art = ArtBuilder.CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarContratante(contratante)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.True(art.EhValido);
        }

        [Test]
        public void Dada_Uma_Art_Obra_Servico_Cujo_Valor_Do_Contrato_E_Maior_Que_Valor_Minimo_Contrato_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Não_Validar()
        {
            var obra = ObraServicoArtBuilder.CriarUmaNovaObraServico()
                .ComCustoObraValorContrato(new decimal(20000.00))
                .Criar();
            var contratante = ContratanteArtBuilder.CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComObraServico(obra).Criar();
            var atividadeTecnica = new AtividadeTecnicaArtBuilder()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(15)
                .ComAtividadeTecnicaArtID(15)
                .ComTipoObraServicoComplementoArtID(56)
                .Criar();
            var art = ArtBuilder.CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarContratante(contratante)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.True(art.EhValido);
        }


        [Test]
        public void Ao_Emitir_Uma_De_Art_Obra_Servico_Cujo_Valor_Do_Contrato_E_Menor_Que_Valor_Minimo_Contrato_Mas_Possuir_Convenio_Informado_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Não_Validar()
        {
            var obra = ObraServicoArtBuilder.CriarUmaNovaObraServico()
                .ComCustoObraValorContrato(new decimal(10.10))
                .ComConvenio(ConvenioBuilder.CriarUmNovoConvenio()
                    .ComConvenioID(5)
                    .ComNumero("123456")
                    .ComSituacao(ESituacao.ATIVO)
                    .ComDataInicio(DateTime.Today)
                    .Criar())
                .Criar();
            var contratante = ContratanteArtBuilder.CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComObraServico(obra).Criar();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComSituacaoValorID(ESituacaoCubAtividadeTipoObraServicoArt.ATIVO).Criar();

            var atividadeTecnica = new AtividadeTecnicaArtBuilder()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(15)
                .ComAtividadeTecnicaArtID(15)
                .ComTipoObraServicoComplementoArtID(56)
                .ComCubAtividadeTipoObraServicoArtID(54)
                .ComCubAtividadeTipoObraServicoArt(cub)
                .ComUnidadeMedidaAtividadeArtID((int)EUnidadeAtividadeArt.METRO_QUADRADO)
                .ComQuantidade(41)
                .Criar();

            var art = ArtBuilder.CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarContratante(contratante)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.True(art.EhValido);
        }

        [Test]
        public void Dada_Uma_Art_Obra_Servico_Cujo_Valor_Do_Contrato_E_Menor_Que_Valor_MinimoDeContrato_e_A_Area_E_Maior_Que_A_Referencia_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Gerar_Quebra_De_Regra()
        {
            var obra = ObraServicoArtBuilder.CriarUmaNovaObraServico()
                .ComCustoObraValorContrato(new decimal(10.10))
                .Criar();
            var contratante = ContratanteArtBuilder.CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComObraServico(obra).Criar();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComSituacaoValorID(ESituacaoCubAtividadeTipoObraServicoArt.ATIVO).Criar();

            var atividadeTecnica = new AtividadeTecnicaArtBuilder()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(15)
                .ComAtividadeTecnicaArtID(15)
                .ComTipoObraServicoComplementoArtID(56)
                .ComCubAtividadeTipoObraServicoArtID(54)
                .ComCubAtividadeTipoObraServicoArt(cub)
                .ComUnidadeMedidaAtividadeArtID((int)EUnidadeAtividadeArt.METRO_QUADRADO)
                .ComQuantidade(41)
                .Criar();

            var art = ArtBuilder.CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarContratante(contratante)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.False(art.EhValido);
        }


        [Test]
        public void Metro_Quadrado_CONFEA_Dada_Uma_Art_Obra_Servico_Cujo_Valor_Do_Contrato_E_Menor_Que_Valor_MinimoDeContrato_e_A_Area_E_Maior_Que_A_Referencia_Ao_Invocar_O_Método_ValidarValorDoContratoCub_Gerar_Quebra_De_Regra()
        {
            var obra = ObraServicoArtBuilder.CriarUmaNovaObraServico()
                .ComCustoObraValorContrato(new decimal(10.10))
                .Criar();
            var contratante = ContratanteArtBuilder.CriarUmNovoContratante()
                .ComCpfCnpjContratante("42818463360")
                .ComNomeContratante("Teste")
                .ComObraServico(obra).Criar();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComSituacaoValorID(ESituacaoCubAtividadeTipoObraServicoArt.ATIVO).Criar();

            var atividadeTecnica = new AtividadeTecnicaArtBuilder()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(15)
                .ComAtividadeTecnicaArtID(15)
                .ComTipoObraServicoComplementoArtID(56)
                .ComCubAtividadeTipoObraServicoArtID(54)
                .ComCubAtividadeTipoObraServicoArt(cub)
                .ComUnidadeMedidaAtividadeArtID((int)EUnidadeAtividadeArt.metro_quadrado)
                .ComQuantidade(41)
                .Criar();

            var art = ArtBuilder.CriarUmaNovaArt()
                .ComTipoArt(ETipoArt.OBRA_SERVIÇO)
                .AdicionarContratante(contratante)
                .AdicionarAtividadeTecnica(atividadeTecnica)
                .Criar();

            art.ValidarValorDoContratoCub(ObterReferencia());

            Assert.False(art.EhValido, art.ObterMensagensPorExtenso());
        }

        private ReferenciaCalculoCub ObterReferencia()
        {
            return ReferenciaCalculoCubBuilder
                .CriarUmaNovaReferenciaCalculoCubBuilder()
                .ComAreaReferencia(40)
                .ComCustoUnitarioBasico(1000)
                .ComSituacaoValorID(ESituacao.ATIVO)
                .ComValorMinimoContrato(new decimal(1500.01))
                .ComReferenciaCalculoCubID(1).Criar();
        }
    }
}