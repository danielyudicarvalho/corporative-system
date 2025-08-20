namespace Application.Interfaces.Modules.Fiscalizacao.DefesaRecurso
{
    using Architecture;
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.DefesaRecurso;
    using System.Collections.Generic;
    using ViewModel.Art;

    public interface IDefesaRecursoApplication : IBaseApplication<DefesaRecurso>, IRelatorioApplication<Relatorio>
    {
        bool PodeApresentarDefesa(Protocolo protocolo, string numero);
        void ApresentarDefesaRecurso(Protocolo protocolo, string nomeDoBancoArquivoAtivo, string enderecoDaAplicacao, UsuarioLogado usuarioLogado);
        List<Anexo> ObterAnexosPorDefesaRecurso(int defesaRecursoID);
        List<ResultadoPesquisaARTViewModel> ObterArts(int defesaRecursoID);
    }
}