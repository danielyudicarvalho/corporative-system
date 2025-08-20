namespace Domain.Logic.Interfaces.Repository.Modules.Art
{
    using Architecture;
    using ConstantTypes.Art;
    using Entities.Art;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public interface IArtRepository : IBaseRepositorio<Art>
    {
        bool AtualizarComExclusao(Art art);
        Art ObterPorNumero(string numero);
        Art ObterArtSubstituta(int artID);
        bool ExistePorNumeroECpf(string numero, string cpf);
        bool ExisteArtSubstituidaLegado(string numeroArt, int profissionalID);
        Art ObterPorNumeroECpf(string numero, string cpf);
        IQueryable<Art> ObterArtsParaEnvioRepositorioNacionalPorTipoEQuantidadeMaximaDeRegistros(ETipoArt tipoArt, int quantidadeDeRegistros, DateTime? dataInicial, DateTime? dataFinal, string numeroArt);
        IQueryable<Art> ObterArtsParaEnvioDoGerenciamentoRepositorioNacionalPorNumeroOuQuantidadeMaximaDeRegistros(int quantidadeDeRegistros, string numeroArt);
        IQueryable<Art> ObterBaixadasPorProfssional(int profissionalSistemaID);
        IQueryable<Art> ObterArtsComPagamentoQueNaoExecutouRotina();
        List<Art> ObterPaginacaoComSql(string sql, string ordenacao, int inicioPesquisa, int quantidadeRegistros);
        List<Art> ObterTodasCargoFuncaoPagas(string cpfCnpjContratante, string cpfProfissional, string param);
        List<int> ObterArtsComSaldoRaZeradoOuComSaldoVencido();
        IQueryable<Art> ObterValidasPorNumeroOuNomeOuCpfProfissional(string parametro);
        List<Art> ObterArtsParaGerarJsonSincronizaoMobile(int quantidadeDeRegistros, int tipoArtValorID);
    }
}