using Domain.Logic.ConstantTypes.Art;
using Domain.Logic.Entities.Art.Cub;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.Interfaces.Repository.Modules.Art;
using Domain.Logic.Interfaces.Repository.Modules.Art.Cub;
using Domain.Logic.Interfaces.Service.Modules.Art;
using Domain.Logic.Services.Art;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using Test.Logic.Builders.Art;
using Test.Logic.Builders.Art.Cub;

namespace Test.Logic.Modules.Service.Art.Cub
{
    [TestFixture]
    public class CubAtividadeTipoObraServicoArtTest
    {
        private readonly Mock<ICubAtividadeTipoObraServicoArtRepository> _cubRepository;
        private readonly Mock<IAtividadeArtRepository> _atividadeRepository;
        private readonly ICubAtividadeTipoObraServicoArtService _service;
        private readonly UsuarioLogado _usuarioLogado = new UsuarioLogado { UsuarioID = 45, CPF = "42462163808", Nome = "Teste" };

        public CubAtividadeTipoObraServicoArtTest()
        {
            _cubRepository = new Mock<ICubAtividadeTipoObraServicoArtRepository>();

            _atividadeRepository = new Mock<IAtividadeArtRepository>();

            _service = new CubAtividadeTipoObraServicoArtService(_cubRepository.Object, _atividadeRepository.Object);

        }

        [Test]
        public void Dada_Uma_Lista_Vazia_Ao_Associar_A_Atividade_A_Obra_Serivco_Retornar_Erro()
        {
            var cubAtividade = _service.InserirLista(null, _usuarioLogado);
            Assert.False(cubAtividade.EhValido, cubAtividade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dada_Uma_Lista_Com_Um_Item_Sem_AtividadeArtID_Ao_Associar_A_Atividade_A_Obra_Serivco_Retornar_Erro()
        {
            var lista = new List<CubAtividadeTipoObraServicoArt>();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComCubAtividadeTipoObraServicoArtID(15);
            lista.Add(cub.Criar());

            var cubAtividade = _service.InserirLista(lista, _usuarioLogado);
            Assert.False(cubAtividade.EhValido, cubAtividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Lista_Com_Um_Item_Sem_TipoObraServicoArtID_Ao_Associar_A_Atividade_A_Obra_Serivco_Retornar_Erro()
        {
            var lista = new List<CubAtividadeTipoObraServicoArt>();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComAtividadeArtID(15);
            lista.Add(cub.Criar());

            var cubAtividade = _service.InserirLista(lista, _usuarioLogado);
            Assert.False(cubAtividade.EhValido, cubAtividade.ObterMensagensPorExtenso());
        }


        [Test]
        public void Dada_Uma_Lista_Com_Um_Item_Com_Atividade_Que_Não_Pertence_A_ObraServico_Ao_Associar_A_Atividade_A_Obra_Serivco_Retornar_Erro()
        {
            var lista = new List<CubAtividadeTipoObraServicoArt>();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(154);

            var atividade = AtividadeArtBuilder.CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(45)
                .ComTiposArt(new Valor { ValorID = (int)ETipoArt.CARGO__FUNÇÃO }).Criar();

            _atividadeRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(atividade);

            lista.Add(cub.Criar());

            var cubAtividade = _service.InserirLista(lista, _usuarioLogado);
            Assert.False(cubAtividade.EhValido, cubAtividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Lista_Com_Um_Item_Com_Atividade_Que_Ja_Foi_Associada_Ao_Associar_A_Atividade_A_Obra_Serivco_Retornar_Erro()
        {
            var lista = new List<CubAtividadeTipoObraServicoArt>();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(154);

            var atividade = AtividadeArtBuilder.CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(45)
                .ComTiposArt(new Valor { ValorID = (int)ETipoArt.CARGO__FUNÇÃO }).Criar();

            _atividadeRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(atividade);

            _cubRepository.Setup(x =>
                    x.ExisteAssociacaoAtivaParaAtividadeObraServico(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>()))
                .Returns(true);

            lista.Add(cub.Criar());

            var cubAtividade = _service.InserirLista(lista, _usuarioLogado);
            Assert.False(cubAtividade.EhValido, cubAtividade.ObterMensagensPorExtenso());
        }

        [Test]
        public void Dada_Uma_Lista_Com_Um_Item_Com_Atividade_Ao_Associar_Atividade_A_Obra_Serivco_Retornar_Sucesso()
        {
            var lista = new List<CubAtividadeTipoObraServicoArt>();
            var cub = CubAtividadeTipoObraServicoArtBuilder.CriarUmNovoCubAtividadeObraServico()
                .ComAtividadeArtID(15)
                .ComTipoObraServicoArtID(154);

            var atividade = AtividadeArtBuilder.CriarUmaNovaAtividadeArt()
                .ComAtividadeArtID(45)
                .ComTiposArt(new Valor { ValorID = (int)ETipoArt.CARGO__FUNÇÃO }).Criar();

            _atividadeRepository.Setup(x => x.ObterPorID(It.IsAny<object>())).Returns(atividade);

            _cubRepository.Setup(x =>
                    x.ExisteAssociacaoAtivaParaAtividadeObraServico(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int?>()))
                .Returns(false);

            lista.Add(cub.Criar());

            var cubAtividade = _service.InserirLista(lista, _usuarioLogado);
            Assert.False(cubAtividade.EhValido, cubAtividade.ObterMensagensPorExtenso());
        }
    }
}