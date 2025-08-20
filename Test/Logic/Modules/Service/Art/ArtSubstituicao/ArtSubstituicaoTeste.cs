using System.Collections.Generic;
using System.Linq;

namespace Test.Logic.Modules.Service.Art.ArtSubstituicao
{
    using Builders.Art;
    using global::Domain.Logic.ConstantTypes;
    using global::Domain.Logic.ConstantTypes.Art;
    using global::Domain.Logic.ConstantTypes.Cadastro;
    using global::Domain.Logic.Entities.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Art;
    using global::Domain.Logic.Interfaces.Service.Modules.Financeiro;
    using global::Domain.Logic.Services.Art;
    using global::Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Moq;
    public partial class ArtSubstituicaoTeste : BaseServiceTest
    {
        private readonly IArtSubstituicaoService _service;
        private readonly Mock<IArtSubstituicaoRepository> _repositorio;
        private readonly Mock<ITituloFinanceiroArtService> _tituloFinanceiroArtService;
        private readonly Mock<IConfiguracaoModuloRepository> configuracaoModuloRepository;

        public ArtSubstituicaoTeste()
        {
            _repositorio = new Mock<IArtSubstituicaoRepository>();
            _tituloFinanceiroArtService = new Mock<ITituloFinanceiroArtService>();
            configuracaoModuloRepository = new Mock<IConfiguracaoModuloRepository>();
            var repositorioArtMotivoIndeferimentoSubstituicao = new Mock<IArtMotivoIndeferimentoSubstituicaoRepository>();

            ConfigurarMock(repositorioArtMotivoIndeferimentoSubstituicao);

            _service = new ArtSubstituicaoService(_repositorio.Object, repositorioArtMotivoIndeferimentoSubstituicao.Object, _tituloFinanceiroArtService.Object,configuracaoModuloRepository.Object);
        }

        private Art CriarUmaArtSubstituida(ETipoArt tipoArt, bool comDadosDiferentes)
        {
            var artAtiva = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(1)
                .ComNumero("123456")
                .ComTipoArt(tipoArt)
                .ComFaixaPagamento(1)
                .ComSituacao(ESituacaoART.ATIVA)
                .Criar();
            var artSubstituta = ArtBuilder
                .CriarUmaNovaArt()
                .ComArtID(2)
                .ComNumero("1234567")
                .ComTipoArt(tipoArt)
                .ComSituacao(ESituacaoART.PENDENTE)
                .ComArtSubstituida(artAtiva)
                .Criar();
            var contratante = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(1)
                .ComCpfCnpjContratante("99999999999")
                .ComNomeContratante("Nome Contratante")
                .ComOrdem(1)
                .ComTipoContratante(ETipoContratante.PESSOA_FÍSICA)
                .Criar();
            var endereco = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComMunicipioID(1)
                .ComBairro("bairro")
                .ComCep("cep")
                .ComCidade("cidade")
                .ComComplemento("complemento")
                .ComEnderecoArtID(1)
                .ComEstado("estado")
                .ComLogradouro("logradouro")
                .ComNumero("123")
                .ComPaisID((int)EPais.Brasil)
                .Criar();
            var contratanteDiferente = ContratanteArtBuilder
                .CriarUmNovoContratante()
                .ComContratanteArtID(2)
                .ComCpfCnpjContratante("19999999999")
                .ComNomeContratante("Nome Contratante Diferente")
                .ComOrdem(2)
                .ComTipoContratante(ETipoContratante.PESSOA_FÍSICA_ESTRANGEIRA)
                .ComContratanteSubstituido(contratante)
                .Criar();
            var enderecoDiferente = EnderecoArtBuilder
                .CriarUmNovoEndereco()
                .ComMunicipioID(1)
                .ComBairro("Bairro diferente")
                .ComCep("Cep diferente")
                .ComCidade("Cidade diferente")
                .ComComplemento("Complemento diferente")
                .ComEnderecoArtID(1)
                .ComEstado("Estado diferente")
                .ComLogradouro("Logradouro diferente")
                .ComNumero("1234")
                .ComPaisID((int)EPais.Brasil)
                .Criar();

            switch (tipoArt)
            {
                case ETipoArt.OBRA_SERVIÇO:
                    contratante.ObraServicoArt = new ObraServicoArt();
                    contratante.ObraServicoArt.Enderecos.Add(endereco);
                    contratante.ObraServicoArt.Enderecos.Add(enderecoDiferente);
                    artAtiva.Contratantes.Add(contratante);

                    if (!comDadosDiferentes)
                        artSubstituta.Contratantes.Add(contratante);
                    else
                    {
                        contratanteDiferente.ObraServicoArt = new ObraServicoArt();
                        contratanteDiferente.ObraServicoArt.Enderecos.Add(enderecoDiferente);
                        artSubstituta.Contratantes.Add(contratanteDiferente);
                    }
                    break;
                case ETipoArt.MULTIPLA_MENSAL:
                    contratante.ObraServicoArtMultiplaMensal = new ObraServicoArtMultiplaMensal();
                    contratante.EnderecoArt = endereco;
                    artAtiva.Contratantes.Add(contratante);

                    if (!comDadosDiferentes)
                        artSubstituta.Contratantes.Add(contratante);
                    else
                    {
                        contratanteDiferente.ObraServicoArtMultiplaMensal = new ObraServicoArtMultiplaMensal();
                        contratanteDiferente.EnderecoArt = enderecoDiferente;
                        artSubstituta.Contratantes.Add(contratanteDiferente);
                    }
                    break;
                case ETipoArt.CARGO__FUNÇÃO:
                    contratante.VinculoContratual = new VinculoContratual();
                    contratante.EnderecoArt = endereco;
                    artAtiva.Contratantes.Add(contratante);

                    if (!comDadosDiferentes)
                        artSubstituta.Contratantes.Add(contratante);
                    else
                    {
                        contratanteDiferente.VinculoContratual = new VinculoContratual();
                        contratanteDiferente.EnderecoArt = enderecoDiferente;
                        artSubstituta.Contratantes.Add(contratanteDiferente);
                    }
                    break;
            }

            return artSubstituta;
        }
        private void ConfigurarMock(Mock<IArtMotivoIndeferimentoSubstituicaoRepository> repositorioArtMotivoIndeferimentoSubstituicao)
        {
            var motivo = ArtMotivoIndeferimentoSubstituicaoBuilder
                .CriarUmNovoMotivoIndeferimentoSubstituicao()
                .ComDescricao("Motivo 1")
                .ComSituacao(ESituacao.ATIVO)
                .ComArtMotivoIndeferimentoSubstituicaoID(1)
                .Criar();

            _repositorio.Setup(_ => _.Inserir(It.IsAny<ArtSubstituicao>())).Returns(true);
            _repositorio.Setup(_ => _.Atualizar(It.IsAny<ArtSubstituicao>())).Returns(true);
            repositorioArtMotivoIndeferimentoSubstituicao.Setup(_ => _.ObterPorIds(It.IsAny<IList<int>>())).Returns(new List<ArtMotivoIndeferimentoSubstituicao> {motivo}.AsQueryable());
        }
    }
}