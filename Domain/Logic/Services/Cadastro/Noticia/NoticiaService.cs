namespace Domain.Logic.Services.Cadastro.Noticia
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Autenticacao;
    using Entities.Cadastro.Noticia;
    using Interfaces.Repository.Modules.Autenticacao;
    using Interfaces.Repository.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Repository.Modules.Cadastro.Noticia;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Cadastro.Noticia;
    using System;
    using System.Collections.Generic;
    using System.Transactions;

    public class NoticiaService : BaseService<Noticia>, INoticiaService
    {
        private new readonly INoticiaRepository _repository;
        private readonly IPerfilRepository _perfilRepository;
        private readonly ISumarioAnexoRepository _sumarioAnexoRepository;
        private readonly IAnexoService _anexoService;

        public NoticiaService(INoticiaRepository repository, IPerfilRepository perfilRepository, IAnexoService anexoService, ISumarioAnexoRepository sumarioAnexoRepository) : base(repository)
        {
            _repository = repository;
            _perfilRepository = perfilRepository;
            _anexoService = anexoService;
            _sumarioAnexoRepository = sumarioAnexoRepository;
        }

        public void CadastrarNoticia(Noticia noticia, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            if (noticia == null) return;

            if (!noticia.EstadoValido()) return;

            noticia.DataCadastro = DateTime.Now;
            noticia.SituacaoValorID = ESituacaoNoticia.PENDENTE;
            noticia.UsuarioCadastroID = usuarioLogado.UsuarioID;

            using (var scopeNoticia = new TransactionScope())
            {
                noticia.EhValido = _repository.Inserir(noticia);

                if (noticia.EhValido)
                {
                    if (noticia.Anexo != null)
                    {
                        noticia.ConfiguraCadastroAnexo();
                        _anexoService.Inserir(noticia.Anexo, nomeBanco, usuarioLogado);
                        noticia.AdicionarMensagens(noticia.Anexo.ObterMensagens());
                        noticia.EhValido = noticia.Anexo.EhValido;
                    }

                    if (noticia.EhValido)
                    {
                        noticia.AdicionarMensagem("Nova notícia cadastrada com sucesso!", ETipoMensagem.SUCESSO);
                        scopeNoticia.Complete();
                    }
                }

                if (!noticia.EhValido)
                {
                    noticia.AdicionarQuebraDeRegra("Não foi possível cadastrar a Notícia");
                    scopeNoticia.Dispose();
                }
            }
        }

        public void AtualizarNoticia(Noticia noticia, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            if (noticia == null) return;
            if (!noticia.EstadoValido()) return;

            using (var scopeNoticia = new TransactionScope())
            {
                var noticiaBD = _repository.ObterPorID(noticia.NoticiaID);
                if (noticiaBD == null) return;

                noticiaBD.Atualizar(noticia, usuarioLogado.UsuarioID);
                noticiaBD.EhValido = _repository.Atualizar(noticiaBD);
                if (noticiaBD.EhValido)
                {
                    if (noticia.Anexo != null)
                    {
                        var sumario = _sumarioAnexoRepository.ObterAtivoPorChaveENomeTabela(noticia.NoticiaID, typeof(Noticia).FullName);
                        if (sumario != null)
                            noticiaBD.EhValido = _anexoService.Cancelar(sumario.ArquivoID, usuarioLogado).EhValido;

                        if (noticiaBD.EhValido)
                        {
                            noticia.ConfiguraCadastroAnexo();
                            _anexoService.Inserir(noticia.Anexo, nomeBanco, usuarioLogado);
                            noticiaBD.EhValido = noticia.EhValido;
                        }
                    }

                    if (noticiaBD.EhValido)
                    {
                        noticia.AdicionarMensagem("Notícia Atualizada com sucesso!", ETipoMensagem.SUCESSO);
                        scopeNoticia.Complete();
                    }
                }

                if (!noticiaBD.EhValido)
                {
                    noticia.AdicionarQuebraDeRegra("Não foi possível Atualizar a Notícia");
                    scopeNoticia.Dispose();
                }
            }
        }

        public Noticia AtivarNoticia(int noticiaID, List<int> grupos, UsuarioLogado usuarioLogado)
        {
            var noticia = _repository.ObterPorID(noticiaID);
            if (noticia == null) return ConfiguraErroNoticiaNula();

            if (grupos != null)
                foreach (var grupo in grupos)
                    foreach (var perfil in _perfilRepository.ObterPerfisComPermissaoVisualizarNoticiaPorGrupoAcesso(grupo))
                        noticia.AdicionarPerfil(perfil);


            noticia.Ativar(usuarioLogado.UsuarioID);
            if (noticia.EhValido && _repository.Atualizar(noticia))
                noticia.AdicionarMensagem("Notícia Ativada com sucesso!", ETipoMensagem.SUCESSO);
            else
                noticia.AdicionarQuebraDeRegra("Não foi possível Ativar a Notícia");

            return noticia;
        }

        public Noticia CancelarNoticia(int noticiaID, UsuarioLogado usuarioLogado)
        {
            var noticia = _repository.ObterPorID(noticiaID);
            if (noticia == null) return ConfiguraErroNoticiaNula();

            noticia.Cancelar(usuarioLogado.UsuarioID);

            if (_repository.Atualizar(noticia))
                noticia.AdicionarMensagem("Nova notícia Cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
                noticia.AdicionarQuebraDeRegra("Não foi possível Cancelar a Notícia");

            return noticia;
        }

        public Noticia RegistrarLeitura(int noticiaID, UsuarioLogado usuarioLogado)
        {
            var noticia = _repository.ObterPorID(noticiaID);
            if (noticia == null) return ConfiguraErroNoticiaNula();

            if (!noticia.UsuarioPodeLerNoticia(usuarioLogado.PerfilID))
            {
                noticia = new Noticia();
                noticia.AdicionarQuebraDeRegra("Notícia não está disponível!");
                return noticia;
            }

            if (noticia.UsuarioJaLeuNoticia(usuarioLogado.UsuarioID)) return noticia;

            noticia.RegistrarLeitura(usuarioLogado.UsuarioID);
            _repository.Atualizar(noticia);
            return noticia;
        }

        private Noticia ConfiguraErroNoticiaNula()
        {
            var noticia = new Noticia();
            noticia.AdicionarQuebraDeRegra("Informe a Notícia!");
            return noticia;
        }
    }
}