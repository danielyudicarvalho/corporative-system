using Application.Architecture;
using Application.Interfaces.Modules.Postagem.DiarioOficial;
using Application.ViewModel.Postagem.DiarioOficial.Manutencao;
using AutoMapper;
using Domain.Logic.Entities.Autenticacao;
using Domain.Logic.Interfaces.Repository.Modules.Postagem;
using System.Collections.Generic;
using System.Linq;
using Domain.Logic.Entities.Postagem;
using LinqKit;
using Commons.Util;

namespace Application.Logic.Postagem.DiarioOficial
{
    public class ConsultaPublicacaoDiarioOficialApplication : BasePaginacaoPredicadoApplication<ConsultaPublicacaoDiarioOficialViewModel,PublicacaoDiarioOficial>, IConsultaPublicacaoDiarioOficialApplication
    {
        private readonly IPublicacaoDiarioOficialRepository repository;

        public ConsultaPublicacaoDiarioOficialApplication(IPublicacaoDiarioOficialRepository repository)
        {
            this.repository = repository;
        }

        public new ConsultaPublicacaoDiarioOficialViewModel ConsultarPaginacao(ConsultaPublicacaoDiarioOficialViewModel viewModel, UsuarioLogado usuarioLogado)
        {

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.Publicacoes = Mapper.Map<List<ResultadoConsultaPublicacaoDiarioOficialViewModel>>(repository.ObterUtlilizandoPredicadoPaginandoDecrescente(Predicado, r => r.PublicacaoDiarioOficialID, viewModel.InicioPesquisa, QuantidadePorPagina));
            return viewModel;
        }


        protected override void PrepararParametrosDaConsulta(ConsultaPublicacaoDiarioOficialViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;            

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocoloAI))
            {
                var numeroProtocoloSemMascara = viewModel.NumeroProtocoloAI.RemoveMascara();
                
                Predicado = Predicado.And(x => x.AutosDeInfracao.Any(a=>a.Protocolo.NumeroProtocolo == numeroProtocoloSemMascara));
            }

            if (viewModel.TipoDocumentoValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoDocumentoValorID == viewModel.TipoDocumentoValorID);

            if (viewModel.TipoPublicacaoDiarioOficialValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoPublicacaoDiarioOficialValorID == viewModel.TipoPublicacaoDiarioOficialValorID);

            if (viewModel.DataPublicacao.HasValue)
                Predicado = Predicado.And(x => x.DataPublicacao == viewModel.DataPublicacao);

            if (viewModel.Secao.HasValue)
                Predicado = Predicado.And(x => x.Secao == viewModel.Secao);

            if (viewModel.Edicao.HasValue)
                Predicado = Predicado.And(x => x.Edicao == viewModel.Edicao);

            if (viewModel.Pagina.HasValue)
                Predicado = Predicado.And(x => x.Pagina == viewModel.Pagina);

        }

    }
}
