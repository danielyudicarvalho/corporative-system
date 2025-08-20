namespace Domain.Logic.Services.Cadastro
{
    using System.Linq;
    using Commons.Util;
    using System;
    using System.Transactions;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    public class RestricaoService : BaseService<Restricao>, IRestricaoService
    {
        private readonly IRestricaoRepository repository;
        private readonly IAnexoService anexoService;
        private readonly IValorRepository valorRepository;
        public RestricaoService(IRestricaoRepository repository, IAnexoService anexoService, IValorRepository valorRepository) : base(repository)
        {
            this.repository = repository;
            this.anexoService = anexoService;
            this.valorRepository = valorRepository;
        }
        public Restricao Inserir(Restricao restricao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            restricao.InformarUsuarioDataCadastroSituacao(usuarioLogado.UsuarioID);
            ConfigurarTipoValor(restricao);

            if (!restricao.EstadoValido()) return restricao;

            using (var scopo = new TransactionScope())
            {
                restricao.EhValido = repository.Inserir(restricao);

                if (restricao.EhValido)
                {
                    restricao.Anexo.PreencherCamposNomeChavePrimariaTabela(typeof(Restricao).FullName, restricao.RestricaoID);
                    anexoService.Inserir(restricao.Anexo, nomeBanco, usuarioLogado);

                    if (!restricao.Anexo.EhValido)
                        restricao.AdicionarQuebrasDeRegra(restricao.Anexo.ObterMensagens());
                }

                if (restricao.EhValido)
                {
                    restricao.AdicionarMensagemDeSucesso("Restrição cadastrada com sucesso.");
                    scopo.Complete();
                }
                else
                {
                    restricao.LimparMensagem(ETipoMensagem.SUCESSO);
                    restricao.AdicionarQuebraDeRegra("Não foi possível cadastrar a restrição");
                    scopo.Dispose();
                }
            }


            return restricao;
        }

        public Restricao Editar(Restricao restricao, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var restricaoBD = ObterPorID(restricao.RestricaoID);

            if (!restricaoBD.EhValido) return restricaoBD;

            ConfigurarTipoValor(restricao);

            restricaoBD.Editar(restricao, usuarioLogado.UsuarioID);

            if (!restricaoBD.EhValido || !restricaoBD.EstadoValido()) return restricaoBD;

            using (var scopo = new TransactionScope())
            {
                restricaoBD.UsuarioLogado = usuarioLogado;
                restricaoBD.EhValido = repository.Atualizar(restricaoBD);

                if (restricaoBD.EhValido && restricao.Anexo != null)
                {
                    restricao.Anexo = anexoService.Cancelar(restricaoBD.RestricaoID, typeof(Restricao).FullName, usuarioLogado);

                    if (!restricao.Anexo.EhValido)
                        restricaoBD.AdicionarQuebrasDeRegra(restricao.Anexo.ObterMensagens());
                    else
                    {
                        restricao.Anexo.PreencherCamposNomeChavePrimariaTabela(typeof(Restricao).FullName, restricao.RestricaoID);
                        anexoService.Inserir(restricao.Anexo, nomeBanco, usuarioLogado);

                        if (!restricao.Anexo.EhValido)
                            restricaoBD.AdicionarQuebrasDeRegra(restricao.Anexo.ObterMensagens());
                    }
                }

                if (restricaoBD.EhValido)
                {
                    restricaoBD.AdicionarMensagemDeSucesso("Restrição atualizada com sucesso.");
                    scopo.Complete();
                }
                else
                {
                    restricaoBD.LimparMensagem(ETipoMensagem.SUCESSO);
                    restricaoBD.AdicionarQuebraDeRegra("Não foi possível atualizar a restrição");
                    scopo.Dispose();
                }
            }


            return restricaoBD;

        }

        private void ConfigurarTipoValor(Restricao restricao)
        {
            var tipos = restricao.Tipos.Select(x => x.ValorID).ToList();
            restricao.Tipos.Clear();
            foreach (var tipo in tipos)
                restricao.Tipos.Add(valorRepository.ObterPorID(tipo));
        }

        public Restricao Finalizar(int restricaoID, DateTime dataFinal, UsuarioLogado usuarioLogado)
        {
            var restricaoBD = ObterPorID(restricaoID);

            if (!restricaoBD.EhValido) return restricaoBD;

            restricaoBD.Finalizar(dataFinal, usuarioLogado.UsuarioID);

            if (!restricaoBD.EhValido) return restricaoBD;

            restricaoBD.UsuarioLogado = usuarioLogado;

            if (repository.Atualizar(restricaoBD))
                restricaoBD.AdicionarMensagemDeSucesso("Restrição finalizada com sucesso.");
            else
                restricaoBD.AdicionarQuebraDeRegra("Não foi possível finalizar a restrição");

            return restricaoBD;

        }

        public Restricao Cancelar(int restricaoID, UsuarioLogado usuarioLogado)
        {
            var restricaoBD = ObterPorID(restricaoID);

            if (!restricaoBD.EhValido) return restricaoBD;

            restricaoBD.Cancelar(usuarioLogado.UsuarioID);

            if (!restricaoBD.EhValido) return restricaoBD;

            restricaoBD.UsuarioLogado = usuarioLogado;

            if (repository.Atualizar(restricaoBD))
                restricaoBD.AdicionarMensagemDeSucesso("Restrição cancelado com sucesso.");
            else
                restricaoBD.AdicionarQuebraDeRegra("Não foi possível cancelar a restrição!");

            return restricaoBD;
        }

        public Restricao ObterPorID(int restricaoID)
        {
            var restricao = repository.Obter(x => x.RestricaoID == restricaoID);

            if (restricao == null)
            {
                restricao = new Restricao();
                restricao.AdicionarQuebraDeRegra("Restrição não encontrada.");
            }

            return restricao;
        }
    }
}
