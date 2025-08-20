namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using LinqKit;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Transactions;

    public class ConvenioBusiness : BaseBusiness<Convenio>
    {
        private readonly IConvenioRepository repository;
        private AnexoBusiness anexoBusiness;
        private Expression<Func<Convenio, bool>> predicado;

        public IQueryable<Convenio> Convenios { get; set; }

        public ConvenioBusiness()
        {
            repository = new ConvenioRepository();
        }

        public override void ConsultarPaginacao()
        {
            PrepararParametrosDaConsulta();

            QtdtItens = ContarPaginacao();
            QtdPaginas = (QtdtItens > (int)ELimite.MAXIMO_POR_PAGINA ? (QtdtItens / (int)ELimite.MAXIMO_POR_PAGINA) : 0);

            if ((QtdtItens % (int)ELimite.MAXIMO_POR_PAGINA) > 0)
                QtdPaginas++;
            if (QtdtItens > 0)
            {
                int inicioPesquisa = (PaginaAtual > 0) ? (PaginaAtual - 1) * (int)ELimite.MAXIMO_POR_PAGINA : 0;
                Convenios = repository.ObterUtlilizandoPredicadoPaginandoDecrescente(predicado, r => r.ConvenioID, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Convenio>();
            predicado = c => true;
            if (Entidade.DataInicio != new DateTime())
                predicado = predicado.And(e => e.DataInicio >= Entidade.DataInicio);

            if (Entidade.DataFinal != null)
            {
                var data = Entidade.DataFinal.Value.AddDays(1);
                predicado = predicado.And(e => e.DataFinal == null || e.DataFinal < data);
            }

            if (Entidade.ConvenioID != 0)
                predicado = predicado.And(e => e.ConvenioID == Entidade.ConvenioID);

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if (!string.IsNullOrEmpty(Entidade.Numero))
                predicado = predicado.And(e => e.Numero.Contains(Entidade.Numero));

            if (!string.IsNullOrEmpty(Entidade.Observacao))
                predicado = predicado.And(e => e.Observacao.Contains(Entidade.Observacao));


            if (Entidade.TipoAcaoInstitucionalValorID != 0)
                predicado = predicado.And(e => e.TipoAcaoInstitucionalValorID == Entidade.TipoAcaoInstitucionalValorID);


            if (!string.IsNullOrEmpty(Entidade.Pessoa?.CpfCnpj))
            {
                var cpfCnpj = Entidade.Pessoa.CpfCnpj.RemoveMascara();
                predicado = predicado.And(e => e.Pessoa.CpfCnpj == cpfCnpj);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        public void Editar(string nomeBanco)
        {
            var convenio = repository.Obter(x => x.ConvenioID == Entidade.ConvenioID);

            if (convenio == null)
            {
                AdicionarMensagem("Convênio não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }
            convenio.VerificaSePodeEditar();
            if (!convenio.EhValido)
            {
                AdicionarMensagens(convenio.ObterMensagens());
                EhValido = false;
                return;
            }

            if (!EstadoValido()) return;

            using (var transacao = new TransactionScope())
            {
                Entidade.SituacaoValorID = convenio.SituacaoValorID;
                Entidade.DataCadastro = convenio.DataCadastro;
                Entidade.UsuarioCadastroID = convenio.UsuarioCadastroID;
                Entidade.DataAtualizacao = DateTime.Now;
                Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                Entidade.UsuarioLogado = UsuarioLogado;

                EhValido = repository.Atualizar(Entidade);
                if (Entidade.Anexo != null)
                {

                    anexoBusiness = new AnexoBusiness { UsuarioLogado = UsuarioLogado };
                    anexoBusiness.Cancelar(Entidade.ConvenioID, Entidade.ObterNomeCompleto());
                    Entidade.Anexo.NomeTabela = Entidade.ObterNomeCompleto();
                    Entidade.Anexo.ChavePrimariaTabela = Entidade.ConvenioID;
                    anexoBusiness.Entidade = Entidade.Anexo;
                    anexoBusiness.Inserir(nomeBanco);
                    EhValido = anexoBusiness.EhValido;
                }


                if (EhValido)
                {
                    AdicionarMensagem("Convênio atualizado com sucesso.", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível atualizar o convênio", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    transacao.Dispose();
                }
            }

        }

        public void Inserir(string nomeBanco)
        {
            if (!EstadoValido()) return;

            Entidade.InformarSituacaoUsuarioDataCadastro(UsuarioLogado.UsuarioID);

            using (var transacao = new TransactionScope())
            {
                EhValido = repository.Inserir(Entidade);

                if (EhValido)
                {
                    Entidade.Anexo.NomeTabela = Entidade.ObterNomeCompleto();
                    Entidade.Anexo.ChavePrimariaTabela = Entidade.ConvenioID;
                    anexoBusiness = new AnexoBusiness { Entidade = Entidade.Anexo, UsuarioLogado = UsuarioLogado };
                    anexoBusiness.Inserir(nomeBanco);
                    EhValido = anexoBusiness.EhValido;
                }
                if (EhValido)
                {
                    AdicionarMensagem("Convênio cadastrado com sucesso.", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível cadastrar o convênio", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    transacao.Dispose();
                }

            }
        }

        public void Cancelar()
        {
            using (var transacao = new TransactionScope())
            {
                Obter(Entidade.ConvenioID);

                if (!EhValido) return;


                Entidade.VerificaSeEstaComSituacao(ESituacao.ATIVO);

                if (!Entidade.EhValido)
                {
                    AdicionarMensagens(Entidade.ObterMensagens());
                    return;

                }
                Entidade.Cancelar(UsuarioLogado.UsuarioID);
                Entidade.UsuarioLogado = UsuarioLogado;
                EhValido = repository.Atualizar(Entidade);

                if (EhValido)
                {
                    anexoBusiness = new AnexoBusiness { UsuarioLogado = UsuarioLogado };
                    anexoBusiness.Cancelar(Entidade.ConvenioID, Entidade.ObterNomeCompleto());
                    EhValido = anexoBusiness.EhValido;
                }

                if (EhValido)
                {
                    AdicionarMensagem("Convênio cancelado com sucesso.", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível cancelar o convênio.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    transacao.Dispose();
                }
            }
        }

        public void Finalizar(DateTime dataFinal)
        {

            Obter(Entidade.ConvenioID);

            if (!EhValido) return;

            Entidade.VerificaSeEstaComSituacao(ESituacao.ATIVO);

            if (!Entidade.EhValido)
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                return;

            }

            Entidade.Finalizar(dataFinal, UsuarioLogado.UsuarioID);
            if (!Entidade.ValidarFinalizar())
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                EhValido = false;
                return;
            }

            Entidade.UsuarioLogado = UsuarioLogado;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Convênio finalizado com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível finalizar o convênio.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.ConvenioID == id);

            if (Entidade == null)
            {
                AdicionarMensagem("Convênio não encontrado.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }

        protected override bool EstadoValido()
        {
            if (!Entidade.EstadoValido())
            {
                AdicionarMensagens(Entidade.ObterMensagens());
                EhValido = false;
            }

            return EhValido;

        }
    }
}