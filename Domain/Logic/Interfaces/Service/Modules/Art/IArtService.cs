namespace Domain.Logic.Interfaces.Service.Modules.Art
{
    using Architecture;
    using ConstantTypes.Atendimento;
    using Entities.Art;
    using Entities.Autenticacao;
    using System.Collections.Generic;

    public interface IArtService : IBaseService<Art>
    {
        Art ObterPorNumeroEProfissionalID(string numero, int profissionalID);
        Art ObterPorNumeroECpfProfissional(string numero, string cpf);
        Art ObterPorNumero(string numero);
        Art Obter(int artID);
        Art Cancelar(Art art, UsuarioLogado usuarioLogado);
        Art ConfigurarFaixaArt(Art art);
        Art ConfigurarFaixaPagamentoArt(Art art, int criterioCobrancaID, decimal valor);
        Art Excluir(int artID, UsuarioLogado usuarioLogado);
        Art ValidarImpressaoArt(int artID, UsuarioLogado usuarioLogado, IList<int> contratantes = null);
        Art ValidarImpressaoBoleto(int artID, UsuarioLogado usuarioLogado);
        List<Art> ObterArtsCargoFuncaoInclusaoResponsavelTecnico(int pessoaJuridicaID, int profissionalID, EServicoPessoaJuridica? servicoID = null, string numero = null);
        Art BaixarPorSaldoVencidoRA(int artID, UsuarioLogado usuarioLogado);
    }
}