namespace Application.Logic.Anuidade.BaixaAnuidadeOutroCrea
{
    using Architecture;
    using Domain.Logic.ConstantTypes.Financeiro;
    using Domain.Logic.Entities.Anuidade.BaixaAnuidadeOutroCrea;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Interfaces.Service.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using global::AutoMapper;
    using Interfaces.Modules.Anuidade.BaixaAnuidadeOutroCrea;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using ViewModel.Anuidade.BaixaAnuidadeOutroCrea;

    public class SolicitacaoBaixaAnuidadeApplication : BaseApplication<SolicitacaoBaixaAnuidade>, ISolicitacaoBaixaAnuidadeApplication
    {
        private readonly ISolicitacaoBaixaAnuidadeService _service;
        private readonly IAprovarSolicitacaoBaixaAnuidadeService _aprovarSolicitacaoBaixaAnuidadeService;

        public SolicitacaoBaixaAnuidadeApplication(ISolicitacaoBaixaAnuidadeService service, IAprovarSolicitacaoBaixaAnuidadeService aprovarSolicitacaoBaixaAnuidadeService)
        {
            _service = service;
            _aprovarSolicitacaoBaixaAnuidadeService = aprovarSolicitacaoBaixaAnuidadeService;
        }

        public List<SolicitacaoBaixaAnuidadeParcelaViewModel> MontarParcelas(int quantidadeDeParcelas, DateTime dataDoPrimeiroVencimento, UsuarioLogado usuarioLogado)
        {
            return _service.MontarParcelas(quantidadeDeParcelas, dataDoPrimeiroVencimento, usuarioLogado).Select(Mapper.Map<SolicitacaoBaixaAnuidadeParcelaViewModel>).ToList();
        }

        public void Obter(int solicitacaoBaixaAnuidadeID)
        {
            Entidade = _service.Obter(solicitacaoBaixaAnuidadeID);
        }

        public void PodeRealizarSolicitacao(ProfissionalSistema profissionalSistema, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.PodeRealizarSolicitacao(profissionalSistema);
        }

        public void Inserir(InserirSolicitacaoBaixaAnuidadeViewModel vm, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.Inserir(Mapper.Map<SolicitacaoBaixaAnuidade>(vm), nomeDoBancoArquivoAtivo, usuarioLogado);
        }

        public int ObterQuantidadeMaximaDeParcelas(ETipoCriterioCobrancaAnuidade tipoCriterioCobrancaAnuidade)
        {
            return _service.ObterQuantidadeMaximaDeParcelas(tipoCriterioCobrancaAnuidade);
        }

        public void PodeInformarPagamentoParcela(UsuarioLogado usuarioLogado)
        {
            Entidade = _service.PodeInformarPagamentoParcela(Entidade);
        }

        public void InformarPagamentoParcela(InformarPagamentoParcelaViewModel vm, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            Entidade = _service.InformarPagamentoParcela(Mapper.Map<SolicitacaoBaixaAnuidade>(vm), nomeDoBancoArquivoAtivo, usuarioLogado);
        }

        public void PodeDeferirOuIndeferirParcelasDaSolicitacao(UsuarioLogado usuarioLogado)
        {
            Entidade = _aprovarSolicitacaoBaixaAnuidadeService.PodeDeferirOuIndeferirParcelasDaSolicitacao(Entidade, usuarioLogado);
        }

        public void DeferirOuIndeferirParcelasDaSolicitacao(AprovarSolicitacaoBaixaAnuidadeViewModel vm, UsuarioLogado usuarioLogado)
        {
            Entidade = _aprovarSolicitacaoBaixaAnuidadeService.DeferirOuIndeferirParcelasDaSolicitacao(Mapper.Map<SolicitacaoBaixaAnuidade>(vm), usuarioLogado);
        }
    }
}