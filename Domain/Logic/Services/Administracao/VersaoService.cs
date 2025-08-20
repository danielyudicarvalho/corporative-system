namespace Domain.Logic.Services.Administracao
{
    using Architecture;
    using Commons.Util;
    using ConstantTypes;
    using Entities.Administracao;
    using Entities.Autenticacao;
    using Interfaces.Repository.Modules.Administracao;
    using Interfaces.Service.Modules.Administracao;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using System.Transactions;

    public class VersaoService : BaseService<Versao>, IVersaoService
    {
        private new readonly IVersaoRepository _repository;
        private readonly IAnexoService _anexoService;

        public VersaoService(IVersaoRepository repository, IAnexoService anexoService) : base(repository)
        {
            _repository = repository;
            _anexoService = anexoService;
        }

        public void Inserir(Versao versao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            using (var scopeVersao = new TransactionScope())
            {
                if (!versao.EstadoValido()) return;

                versao.ConfigurarCadastro(usuarioLogado.UsuarioID);

                versao.EhValido = _repository.Inserir(versao);
                if (versao.EhValido)
                {
                    if (versao.Anexo != null)
                    {
                        versao.ConfiguraCadastroAnexo();
                        _anexoService.Inserir(versao.Anexo, nomeBanco, usuarioLogado);

                        if (!versao.Anexo.EhValido)
                        {
                            versao.AdicionarMensagens(versao.Anexo.ObterMensagens());
                            versao.EhValido = false;
                        }
                    }
                }

                if (versao.EhValido)
                {
                    versao.AdicionarMensagem("Versão cadastrada com sucesso.", ETipoMensagem.SUCESSO);
                    scopeVersao.Complete();
                }
                else
                {
                    versao.AdicionarMensagem("Não foi possível cadastrar a versão.", ETipoMensagem.ERRO);
                    versao.EhValido = false;
                    scopeVersao.Dispose();
                }
            }
        }

        public void Editar(Versao entidade, UsuarioLogado usuarioLogado)
        {
            var versao = _repository.Obter(x => x.VersaoID == entidade.VersaoID);

            if (versao == null)
            {
                entidade.AdicionarMensagem("Versão não encontrada.", ETipoMensagem.ERRO);
                entidade.EhValido = false;
                return;
            }

            entidade.ConfiguraEdicao(versao, usuarioLogado.UsuarioID);

            if (_repository.Atualizar(entidade))
                entidade.AdicionarMensagem("Versão atualizada com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                entidade.AdicionarMensagem("Não foi possível atualizar a versão.", ETipoMensagem.ERRO);
                entidade.EhValido = false;
            }
        }

        public void AtivaInativa(Versao entidade, UsuarioLogado usuarioLogado)
        {
            var versao = _repository.Obter(x => x.VersaoID == entidade.VersaoID);
            if (versao == null)
            {
                entidade.AdicionarMensagem("Versão não encontrada.", ETipoMensagem.ERRO);
                entidade.EhValido = false;
                return;
            }

            versao.AtivaInativa(usuarioLogado.UsuarioID);

            var msg = versao.SituacaoValorID == ESituacao.ATIVO ? "Versão foi ativada com sucesso." : "Versão inativada com sucesso.";

            if (_repository.Atualizar(versao))
                entidade.AdicionarMensagem(msg, ETipoMensagem.SUCESSO);
            else
            {
                entidade.AdicionarMensagem("Não foi possível alterar a situação da versão.", ETipoMensagem.ERRO);
                entidade.EhValido = false;
            }
        }

        public bool AplicativoPodeTransmitir(string versao)
        {
            return _repository.ExisteVersaoMobile(versao);
        }

        public bool AplicativoPodeSincronizar(string versao)
        {
            var versaoAtiva = _repository.ObterVersaoMobileAtiva();

            return versaoAtiva != null && versaoAtiva.NomeVersao.Equals(versao);
        }
    }
}