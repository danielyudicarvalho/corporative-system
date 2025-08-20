namespace Application.Interfaces.Modules.Fiscalizacao.Ficha
{
    using Application.ViewModel.Fiscalizacao.Assinatura;
    using Domain.Logic.Entities.Autenticacao;
    using System.Collections.Generic;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Auto;
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using ViewModel.Fiscalizacao.FichaVisita;
    using ViewModel.Fiscalizacao.FichaVisita.Visualizar;
    using Application.ViewModel.Fiscalizacao.FichaVisita.Analise;

    public interface IFichaVisitaApplication : IBaseApplication<FichaVisita>
    {
        bool InserirFichaMobile(VisualizarFichaVisitaViewModel fichaVisita);
        bool ExisteRelatorioPorFichaID(int fichaID);
        bool ExisteRelatorioPorResponsavel(int fichaID,string cpfCnpj);
        bool ExisteRelatorioAssinadoPorResponsavel(int fichaID, string cpfCnpj);
        EmissorDeRelatorio EmitirRelatorio(int fichaID);
        EmissorDeRelatorio EmitirRelatorioPorResponsavel(int fichaID,string cpfCnpj);
        EmissorDeRelatorio EmitirRelatorioPorResponsavel(int fichaID, int  responsavelFichaVisitaID);
        FichaVisitaViewModel EmitirRelatorioComAnexos(byte[] relatorioFicha, int id);
        List<ResultadoFichaParaGerarAutoViewModel> ObterFichasDeVisitaConcluidasQuePodemGerarAutoInfracao(int? fiscalPessoaID);
        IList<ResultadoFichaParaAssinaturaViewModel> ObterFichasAguardandoAssinaturaPorFiscalID(int fiscalPessoaID);
        ResultadoFichaParaAssinaturaViewModel ObterParaAssinaturaPorResponsavelID(int responsavelFichaVisitaID);
        AssinaturaFichaVisitaViewModel Assinar(AssinaturaFichaVisitaViewModel viewModel, string nomeBanco, UsuarioLogado usuarioLogado);
        VisualizarFichaVisitaViewModel ObterParaVisualizar(int fichaID);
        AnalisarConclusaoFichaVisitaViewModel AnalisarConclusao(AnalisarConclusaoFichaVisitaViewModel viewModel, UsuarioLogado usuarioLogado);
    }
}