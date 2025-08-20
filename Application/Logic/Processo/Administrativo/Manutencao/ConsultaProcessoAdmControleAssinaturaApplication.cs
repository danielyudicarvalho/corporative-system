namespace Application.Logic.Processo.Administrativo.Manutencao
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Processo.Administrativo;
    using global::AutoMapper;
    using Interfaces.Modules.Processo.Administrativo.Manutencao;
    using LinqKit;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Processo.Administrativo.Documento.Assinatura;

    public class ConsultaProcessoAdmControleAssinaturaApplication : BasePaginacaoPredicadoApplication<ConsultaAssinarDocumentoProcessoAdmViewModel, ProcessoAdmControleAssinatura>, IConsultaProcessoAdmControleAssinaturaApplication
    {
        private readonly IProcessoAdmControleAssinaturaRepository _repository;

        public ConsultaProcessoAdmControleAssinaturaApplication(IProcessoAdmControleAssinaturaRepository repository)
        {
            _repository = repository;
            QuantidadePorPagina = ELimite.CINQUENTA_POR_PAGINA.ToInt32();

        }

        public new ConsultaAssinarDocumentoProcessoAdmViewModel ConsultarPaginacao(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {

            viewModel = base.ConsultarPaginacao(viewModel, usuarioLogado);

            PrepararParametrosDaConsulta(viewModel, usuarioLogado);

            viewModel = ContarPaginacaoPredicado(viewModel, _repository);
            if (viewModel.QtdItens <= 0) return viewModel;

            viewModel.AdicionarResultadoConsulta(Mapper.Map<List<SolicitacaoPendenteDeAssinaturaViewModel>>(_repository.ObterUtlilizandoPredicadoPaginandoCrescente(Predicado, r => r.ProcessoAdmControleAssinaturaID, viewModel.InicioPesquisa, QuantidadePorPagina)));
            return viewModel;
        }

        protected override void PrepararParametrosDaConsulta(ConsultaAssinarDocumentoProcessoAdmViewModel viewModel, UsuarioLogado usuarioLogado)
        {
            Predicado = c => true;
            Predicado = Predicado.And(x => x.SituacaoValorID == ESituacao.ATIVO
                && x.Documento.SituacaoValorID == ESituacaoProcessoAdmDocumento.ATIVO
                && x.Documento.Processo.SituacaoValorID == ESituacaoProcessoAdministrativo.ATIVO
                && x.UsuarioDeveAssinarID == usuarioLogado.UsuarioID
                && !x.DataAssinatura.HasValue
                && (!x.Documento.UsuarioAssinadorID.HasValue || x.Documento.UsuarioAssinadorID == usuarioLogado.UsuarioID));

            if (viewModel == null) return;

            if (!string.IsNullOrEmpty(viewModel.NumeroProtocolo))
            {
                var numeroProtocoloSemMascara = viewModel.NumeroProtocolo.RemoveMascara();
                var soNumeros = viewModel.NumeroProtocolo.SoNumeros();
                Predicado = Predicado.And(x => x.Documento.Processo.NumeroProtocolo.Equals(viewModel.NumeroProtocolo) || x.Documento.Processo.NumeroProtocolo.Equals(soNumeros) || x.Documento.Processo.NumeroProtocolo.Equals(numeroProtocoloSemMascara));
            }

            if (viewModel.TipoAssinaturaValorID.HasValue)
                Predicado = Predicado.And(x => x.TipoAssinaturaValorID == viewModel.TipoAssinaturaValorID);


            viewModel.CpfCnpjInteressado = viewModel.CpfCnpjInteressado.RemoveMascara();
            if (!string.IsNullOrEmpty(viewModel.CpfCnpjInteressado))
                Predicado = Predicado.And(x => x.Documento.Processo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && (i.CpfCnpj.Equals(viewModel.CpfCnpjInteressado) || i.PessoaID.HasValue && i.Pessoa.CpfCnpj.Contains(viewModel.CpfCnpjInteressado))));

            if (!string.IsNullOrEmpty(viewModel.NomeInteressado))
                Predicado = Predicado.And(x => x.Documento.Processo.Interessados.Any(i => i.SituacaoValorID == ESituacao.ATIVO && (i.Nome.Contains(viewModel.NomeInteressado) || i.PessoaID.HasValue && i.Pessoa.Nome.Contains(viewModel.NomeInteressado))));

            if (!viewModel.TipoProcesso.HasValue) return;

            switch (viewModel.TipoProcesso)
            {
                case ETipoProcessoAssinarDocumentoProcessoAdm.Processo_de_Auto_de_Infração:
                    Predicado = Predicado.And(x => x.Documento.Processo.ProcessosAutoInfracao.Any());
                    break;
                case ETipoProcessoAssinarDocumentoProcessoAdm.Processo_de_Dívida_Ativa:
                    Predicado = Predicado.And(x => x.Documento.Processo.DividasAtiva.Any());
                    break;
                case ETipoProcessoAssinarDocumentoProcessoAdm.Processo_Administrativo:
                    Predicado = Predicado.And(x => !x.Documento.Processo.ProcessosAutoInfracao.Any() && !x.Documento.Processo.DividasAtiva.Any());
                    break;
                    //case ETipoProcessoAssinarDocumentoProcessoAdm.Processo_de_Solicitação_de_Diária:
                    //    break;
            }
        }

        public SolicitacaoPendenteDeAssinaturaViewModel ObterSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID)
        {
            return Mapper.Map<SolicitacaoPendenteDeAssinaturaViewModel>(_repository.ObterSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(usuarioID));
        }

        public bool ExisteSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(int usuarioID)
        {
            return _repository.ExisteSolicitacaoBloqueadaPendenteDeAssinaturaPorUsuarioID(usuarioID);
        }
    }
}