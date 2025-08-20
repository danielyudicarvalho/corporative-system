namespace Application.Logic.Fiscalizacao.AutoInfracao
{
    using Application.Architecture;
    using Application.Interfaces.Modules.Fiscalizacao.AutoInfracao;
    using Application.ViewModel.Fiscalizacao.Auto;
    using Application.ViewModel.Postagem.DiarioOficial;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using global::AutoMapper;
    using Domain.Logic.Entities.Fiscalizacao.Auto;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;

    public class ConsultaAutoInfracaoParaPublicarDiarioOficiailApplication : BasePaginacaoPredicadoApplication<VincularAIPublicacaoDiarioOficialViewModel,AutoInfracao>, IConsultaAutoInfracaoParaPublicarDiarioOficiailApplication
    {
        private readonly IAutoInfracaoRepository repository;

        public ConsultaAutoInfracaoParaPublicarDiarioOficiailApplication(IAutoInfracaoRepository repository)
        {
            this.repository = repository;
        }

        public new VincularAIPublicacaoDiarioOficialViewModel ConsultarPaginacao(VincularAIPublicacaoDiarioOficialViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            QuantidadePorPagina = viewModel.QuantidadePorPagina;

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Autos = Mapper.Map<List<ResultadoConsultaAIViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.AutoInfracaoID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }


        protected override void PrepararParametrosDaConsulta(VincularAIPublicacaoDiarioOficialViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;

            var situacoes = new[] { ESituacaoAutoInfracao.GERADO, ESituacaoAutoInfracao.DEFESA_APRESENTADA, ESituacaoAutoInfracao.GERAR_PROCESSO };

            var situacoesPostagem = new[] { ESituacaoPostagem.DEVOLVIDO_COM_MOTIVO, ESituacaoPostagem.DEVOLVIDO_APÓS_ENTREGA };

            Predicado = Predicado.And(x => situacoes.Contains(x.SituacaoValorID) && situacoesPostagem.Contains(x.SituacaoPostagemValorID));

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocoloAI))
            {
                var numeroProtocoloSemMascara = viewModel.NumeroProtocoloAI.RemoveMascara();

                Predicado = Predicado.And(x => x.Protocolo.NumeroProtocolo == numeroProtocoloSemMascara);
            }           
        }
    }
}
