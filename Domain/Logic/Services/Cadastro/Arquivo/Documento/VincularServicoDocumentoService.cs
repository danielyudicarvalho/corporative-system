namespace Domain.Logic.Services.Cadastro.Arquivo.Documento
{
    using Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Commons.Util;

    public partial class DocumentoService
    {
        private readonly IServicoRepository servicoRepository;

        public Documento VincularServico(DocumentoServico servico, UsuarioLogado usuarioLogado)
        {
            var documento = EstadoValidoVincularOuDesvincularServico(servico);
            if (!documento.EhValido) return documento;

            documento.VincularServico(servico, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            documento.EhValido = repository.Atualizar(documento);

            if (documento.EhValido)
            {
                //Precisa carregar, pois a injeção de dependencia não carrega o lazy load do objeto
                documento = ObterServico(servico, documento);
                if (!documento.EhValido) return documento;

                documento.AdicionarMensagem("Serviço vinculado com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
                documento.AdicionarMensagem("Não foi possível vincular o serviço!", ETipoMensagem.ERRO);

            return documento;
        }

        public Documento DesvincularServico(DocumentoServico servico, UsuarioLogado usuarioLogado)
        {
            var documento = EstadoValidoVincularOuDesvincularServico(servico);
            if (!documento.EhValido) return documento;

            documento.DesvincularServico(servico, usuarioLogado.UsuarioID);
            if (!documento.EhValido) return documento;

            documento.EhValido = repository.Atualizar(documento);

            if (documento.EhValido)
                documento.AdicionarMensagem("Serviço desvinculado com sucesso!", ETipoMensagem.SUCESSO);
            else
                documento.AdicionarMensagem("Não foi possível desvincular o serviço!", ETipoMensagem.ERRO);

            return documento;
        }

        private Documento EstadoValidoVincularOuDesvincularServico(DocumentoServico servico)
        {
            var documento = ObterPorID(servico.DocumentoID);
            if (!documento.EhValido) return documento;

            documento.VerificaSeEstaComSituacaoDiferenteDeCancelado();
            if (!documento.EhValido) return documento;

            return documento;
        }
        private Documento ObterServico(DocumentoServico servico, Documento documento)
        {
            servico.Servico = servicoRepository.ObterPorID(servico.ServicoID);
            if (servico.Servico == null)
                documento.AdicionarQuebraDeRegra("Não foi possível obter o serviço vinculado!");

            return documento;
        }
    }
}