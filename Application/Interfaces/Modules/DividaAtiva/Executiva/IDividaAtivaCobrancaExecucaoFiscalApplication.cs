namespace Application.Interfaces.Modules.DividaAtiva.Executiva
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.DividaAtiva.Executiva;
    using System.Collections.Generic;
    using ViewModel.DividaAtiva.Executiva;
    using ViewModel.DividaAtiva.Executiva.Acompanhamento;
    using ViewModel.DividaAtiva.Executiva.Envio;
    using ViewModel.DividaAtiva.Executiva.MemoriaCalculoPagamento;
    using ViewModel.DividaAtiva.Executiva.Peticionamento;
    using ViewModel.DividaAtiva.Executiva.Visualizar;
    public interface IDividaAtivaCobrancaExecucaoFiscalApplication : IBaseApplication<DividaAtivaCobrancaExecucaoFiscal>
    {
        CadastrarProcessosFisicosCobrancaExecutivaViewModel CadastrarProcessoJudicial(CadastrarProcessosFisicosCobrancaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado);
        List<ResultadoConsultaDividaAtivaCDAGeradaViewModel> ObterDividasComCDAGerada(string cpfCnpj);
        VisualizarDividaAtivaCobrancaExecucaoFiscalViewModel ObterParaVisualizar(int dividaAtivaCobrancaExecucaoFiscalID);
        EnviarProcessoExecucaoFiscalViewModel EnviarProcessoParaExecucaoFiscal(EnviarProcessoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado);
        InformarDadosExecucaoFiscalViewModel ObterParaInformarDadosExecucaoFiscal(int id);
        InformarDadosExecucaoFiscalViewModel InformarDadosExecucaoFiscal(InformarDadosExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado);
        AcompanhamentoExecucaoFiscalViewModel NovoAcompanhamento(AcompanhamentoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado);
        CancelarAcompanhamentoExecucaoFiscalViewModel CancelarAcompanhamento(CancelarAcompanhamentoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado);
        InformarQuitacaoExecucaoFiscalViewModel InformarQuitacaAcao(InformarQuitacaoExecucaoFiscalViewModel viewModel, UsuarioLogado usuarioLogado);
        GerarPeticionamentoDividaAtivaExecutivaViewModel ObterParaGerarPeticionamento(int dividaAtivaCobrancaExecucaoFiscalID);
        GerarPeticionamentoDividaAtivaExecutivaViewModel GerarPeticionamento(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado);
        EmissorDeRelatorio EmitirRelatorioPeticionamento(GerarPeticionamentoDividaAtivaExecutivaViewModel viewModel);
        GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel ObterParaGerarMemoriaCalculoPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado);
        GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel GerarMemoriaCalculoPagamento(GerarMemoriaCalculoPagamentoDividaAtivaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado);
        Gerar2ViaBoletoDividaExecutivaViewModel GerarBoleto(Gerar2ViaBoletoDividaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado);
        Gerar2ViaBoletoDividaExecutivaViewModel GerarBoletoHonorariosSucumbencia(Gerar2ViaBoletoDividaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado);
        Gerar2ViaBoletoDividaExecutivaViewModel Gerar2ViaBoletoCobranca(Gerar2ViaBoletoDividaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado);
        void CancelarPagamento(int dividaAtivaCobrancaExecucaoFiscalID, UsuarioLogado usuarioLogado);
        AlterarSituacaoCobrancaExecutivaViewModel AlterarSituacao(AlterarSituacaoCobrancaExecutivaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}