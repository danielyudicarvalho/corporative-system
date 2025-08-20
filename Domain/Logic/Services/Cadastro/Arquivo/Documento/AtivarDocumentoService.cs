namespace Domain.Logic.Services.Cadastro.Arquivo.Documento
{
    using Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Autenticacao;
    using Commons.Util;

    public partial class DocumentoService
    {
        public Documento Ativar(int documentoID, UsuarioLogado usuarioLogado)
        {
            var documento = EstadoValidoAtivar(documentoID);
            if (!documento.EhValido) return documento;

            documento.Ativar(usuarioLogado.UsuarioID);

            documento.EhValido = repository.Atualizar(documento);
            if (documento.EhValido)
                documento.AdicionarMensagem($"O Documento {documento.Descricao} foi ativado com sucesso!", ETipoMensagem.SUCESSO);
            else
                documento.AdicionarMensagem($"Não foi possível ativar o Documento {documento.Descricao}!", ETipoMensagem.ERRO);

            return documento;
        }

        private Documento EstadoValidoAtivar(int documentoID)
        {
            var documento = ObterPorID(documentoID);
            if (!documento.EhValido) return documento;

            documento.VerificaSePodeSerAtivado();

            return documento;
        }
    }
}