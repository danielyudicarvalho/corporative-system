namespace Domain.Logic.Services.Cadastro.Arquivo.Documento
{
    using Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Autenticacao;
    using Commons.Util;

    public partial class DocumentoService
    {
        public Documento Cancelar(int documentoID, UsuarioLogado usuarioLogado)
        {
            var documento = EstadoValidoCancelar(documentoID);
            if (!documento.EhValido) return documento;

            documento.Cancelar(usuarioLogado.UsuarioID);

            documento.EhValido = repository.Atualizar(documento);
            if (documento.EhValido)
                documento.AdicionarMensagem($"O Documento {documento.Descricao} foi cancelado com sucesso!", ETipoMensagem.SUCESSO);
            else
                documento.AdicionarMensagem($"Não foi possível cancelar o Documento {documento.Descricao}!", ETipoMensagem.ERRO);

            return documento;
        }

        private Documento EstadoValidoCancelar(int documentoID)
        {
            var documento = ObterPorID(documentoID);
            if (!documento.EhValido) return documento;

            documento.VerificaSePodeSerCancelado();

            return documento;
        }
    }
}