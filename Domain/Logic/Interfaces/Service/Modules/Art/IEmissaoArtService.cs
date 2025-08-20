namespace Domain.Logic.Interfaces.Service.Modules.Art
{
    using Architecture;
    using ConstantTypes.Art;
    using Entities.Art;
    using Entities.Autenticacao;
    using Entities.Galera;

    public interface IEmissaoArtService : IBaseService<Art>
    {
        Art ConfigurarFaixaArt(Art art);
        Art ConfigurarFaixaPagamentoArt(Art art, int criterioCobrancaID, decimal valor);
        Art ObterArtPendenteParaEmissao(int artID, UsuarioLogado usuarioLogado);
        Art InformarEmpresaContratada(Art artEdicao, UsuarioLogado usuarioLogado);
        Art EmitirArt(ETipoArt tipoArt, UsuarioLogado usuarioLogado);
        Art SubstituirArtLegado(string numeroArtLegado, UsuarioLogado usuarioLogado);
        ArtSistemaLegado ObterArtLegadoParaSubstituir(string numero, UsuarioLogado usuarioLogado);
        Art DeferirIndeferirSubstituicaoLegado(int artID, ESituacaoAnaliseSubstituicaoART situacao, string motivo, UsuarioLogado usuarioLogado);
        Art InformarTipoParticipacaoTecnicaObraServico(Art artTipoParticipacaoTecnica, UsuarioLogado usuarioLogado);
        Art InformarDadosContratante(ContratanteArt contratante, UsuarioLogado usuarioLogado);
        Art AdicionarAtividade(AtividadeTecnicaArt atividade, UsuarioLogado usuarioLogado);
        Art EditarAtividade(AtividadeTecnicaArt atividade, UsuarioLogado usuarioLogado);
        Art ExcluirAtividade(int artID, int atividadeTecnicaArtID, UsuarioLogado usuarioLogado);
        Art InformarDadosObraServico(int artID, ObraServicoArt dadosObraServico, UsuarioLogado usuarioLogado);
        Art ValidarAtividadeTecnica(int artID, UsuarioLogado usuarioLogado);
        Art InformarDeclaracoesEntidadeClasseLei(Art artDeclaracoesEntidadeClasseLeiTela, UsuarioLogado usuarioLogado);
        Art InformarDeclaracaoSubEmpreitada(Art artDeclaracaoSubEmpreitada, UsuarioLogado usuarioLogado);
        Art SalvarRascunho(int artID, UsuarioLogado usuarioLogado);
        Art InformarVinculoContratualCargoFuncao(int artID, VinculoContratual vinculoContratual, UsuarioLogado usuarioLogado);
        Art AdicionarOuEditarContratanteMultiplaMensal(ContratanteArt contratante, UsuarioLogado usuarioLogado);
        Art RemoverContratanteMultiplaMensal(int artID, int contratanteArtID, UsuarioLogado usuarioLogado);
        Art InformarContratanteMultiplaMensal(int artID, UsuarioLogado usuarioLogado);
        Art AdicionarQuantidadeAtividadeContratanteMultiplaMensal(ContratanteArt contratante, UsuarioLogado usuarioLogado);
        Art InformarQuantidadeAtividadeMultiplaMensal(int artID, UsuarioLogado usuarioLogado);
        EnderecoArt ValidarEnderecoArt(EnderecoArt endereco);
        Art ConfirmarEmissao(int artID, UsuarioLogado usuarioLogado);
        Art Substituir(int artID, UsuarioLogado usuarioLogado);
        Art ObterParaComplementar(int artID, UsuarioLogado usuarioLogado);
        Art Complementar(int artComplementadaID, Art artComplementar, UsuarioLogado usuarioLogado);
        Art ObterParaSubstituirArtComplementar(int artID, UsuarioLogado usuarioLogado);
        Art SubstituirArtComplementar(Art artTela, UsuarioLogado usuarioLogado);
        AtividadeTecnicaArt ValidarAtividadeComplementar(AtividadeTecnicaArt atividadeTecnica);
        Art Copiar(int artID, UsuarioLogado usuarioLogado);
    }
}