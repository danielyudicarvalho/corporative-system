using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Business.Architecture;
using Business.Logic.Administracao;
using Commons.Util;
using Domain.Logic.Entities.Cadastro;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Administracao;
using LinqKit;
using Repository.Logic.Modules.Cadastro;
using Repository.Logic.Modules.ICadastro;

namespace Business.Logic.Cadastro
{
    public class EnqueteBusiness : BaseBusiness<Enquete>
    {
        private readonly IEnqueteRepository repository;
        private Expression<Func<Enquete, bool>> predicado;
        public IQueryable<Enquete> Enquetes { get; set; }

        private List<EnqueteResposta> enqueteRespostas;
        public List<EnqueteResposta> EnqueteRespostas
        {
            get { return enqueteRespostas ?? (enqueteRespostas = new List<EnqueteResposta>()); }
            set { enqueteRespostas = value; }
        }
        

        public EnqueteBusiness()
        {
            repository = new EnqueteRepository(); 
        }

        public void Inserir()
        {
            if (!EstadoValido()) return;

            Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
            Entidade.DataCadastro = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoEnquete.PENDENTE;

            if (repository.Inserir(Entidade))
                AdicionarMensagem("Enquete cadastrada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar a Enquete", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Editar()
        {
            if (!EstadoValido()) return;

            var g = repository.Obter(x => x.EnqueteID == Entidade.EnqueteID);

            if (g == null)
            {
                AdicionarMensagem("Enquete não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (g.SituacaoValorID != ESituacaoEnquete.PENDENTE)
            {
                AdicionarMensagem("Enquete não pode ser editada pois não está pendente.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioCadastroID = g.UsuarioCadastroID;
            Entidade.DataCadastro = g.DataCadastro;
            Entidade.SituacaoValorID = g.SituacaoValorID;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Enquete editada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível editar a Enquete!", ETipoMensagem.ERRO);
                EhValido = false;
            }

        }

        public void Ativar(int id)
        {
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Enquete não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (Entidade.SituacaoValorID != ESituacaoEnquete.PENDENTE)
            {
                AdicionarMensagem("Enquete não está pendente.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoEnquete.ATIVO;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Enquete ativada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível ativar a Enquete!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }


        public void Cancelar(int id)
        {
            Entidade = Obter(id);

            if (Entidade == null)
            {
                AdicionarMensagem("Enquete não encontrada.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            Entidade.DataAtualizacao = DateTime.Now;
            Entidade.SituacaoValorID = ESituacaoEnquete.CANCELADO;

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Enquete cancelada com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cancelar a Enquete!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void Responder(int id)
        {
            Entidade = Obter(id);
            if (Entidade == null)
            {
                AdicionarMensagem("Enquete não encontrada",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            if (!ValidarRespostas()) return;

            foreach (var resp in EnqueteRespostas)
            {
                resp.UsuarioID = UsuarioLogado.UsuarioID;   
                resp.Data = DateTime.Now;
                Entidade.RespostasEnquete.Add(resp);
            }

            if (repository.Atualizar(Entidade))
                AdicionarMensagem("Resposta salva com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível salvar a sua resposta!", ETipoMensagem.ERRO);
                EhValido = false;
            }


        }

        private bool ValidarRespostas()
        {
            if (Entidade.Pergunta.EhObrigatoria && !EnqueteRespostas.Any())
            {
                AdicionarMensagem("Informe ao menos uma resposta!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (EnqueteRespostas.Any())
            {
                foreach (var resposta in EnqueteRespostas)
                {
                    var rp = Entidade.Pergunta.Respostas.First(x => x.RespostaID == resposta.RespostaID);
                    if (rp != null && rp.EhDiscursiva && string.IsNullOrEmpty(resposta.RespostaDiscursiva))
                    {
                        AdicionarMensagem("Informe sua resposta.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EhValido = false;
                    }
                }
            }
            else
            {
                EnqueteRespostas.Add(new EnqueteResposta());
            }

            return EhValido;
        }

        public Enquete ObterEnqueteParaUsuarioLogado()
        {

            if (UsuarioLogado == null) return null;

            predicado = PredicateBuilder.New<Enquete>();
            predicado = c => true;

            bool executaConsulta = false;
            var perfilID =
                UsuarioLogado.GrupoAcessos.First(x => x.GrupoAcessoPerfilID == UsuarioLogado.GrupoAcessoPerfilID)
                    .PerfilID;

            if (perfilID == (int) EPerfil.PROFISSIONAL_DO_SISTEMA)
            {
                predicado = predicado.And(x => x.EhProfissional);
                executaConsulta = true;
            }

            if (UsuarioLogado.EhFuncionarioDoCrea && new PessoaAreaBusiness().PessoaEstaLotadaNoCREA(UsuarioLogado.PessoaID))
            {
                predicado = predicado.And(x => x.EhCrea);
                executaConsulta = true;
            }

            if (perfilID == (int)EPerfil.EMPRESA_DO_SISTEMA && UsuarioLogado.PessoaJuridicaID.HasValue)
            {
                predicado = predicado.And(x => x.EhEmpresa);
                executaConsulta = true;
            }

            if (executaConsulta)
            {
               predicado = predicado.And(x => x.SituacaoValorID == ESituacaoEnquete.ATIVO
                                              && !x.RespostasEnquete.Any(j=>j.UsuarioID == UsuarioLogado.UsuarioID)
                                               && x.DataInicio <= DateTime.Today
                                               && (x.DataFinal == null || x.DataFinal >= DateTime.Today));


                return repository.ObterSomenteComPredicado(predicado).FirstOrDefault();
            }

            return null;
        }

        public bool ExisteEnqueteParaUsuarioLogado()
        {
            if (UsuarioLogado == null) return false;

            predicado = PredicateBuilder.New<Enquete>();
            predicado = c => true;

            bool executaConsulta = false;
            var perfilID =
                UsuarioLogado.GrupoAcessos.First(x => x.GrupoAcessoPerfilID == UsuarioLogado.GrupoAcessoPerfilID)
                    .PerfilID;

            if (perfilID == (int)EPerfil.PROFISSIONAL_DO_SISTEMA)
            {
                predicado = predicado.And(x => x.EhProfissional);
                executaConsulta = true;
            }

            if (UsuarioLogado.EhFuncionarioDoCrea && new PessoaAreaBusiness().PessoaEstaLotadaNoCREA(UsuarioLogado.PessoaID))
            {
                predicado = predicado.And(x => x.EhCrea);
                executaConsulta = true;
            }

            if (perfilID == (int)EPerfil.EMPRESA_DO_SISTEMA && UsuarioLogado.PessoaJuridicaID.HasValue)
            {
                predicado = predicado.And(x => x.EhEmpresa);
                executaConsulta = true;
            }

            if (executaConsulta)
            {
                predicado = predicado.And(x => x.SituacaoValorID == ESituacaoEnquete.ATIVO
                                               && !x.RespostasEnquete.Any(j => j.UsuarioID == UsuarioLogado.UsuarioID)
                                                && x.DataInicio <= DateTime.Today
                                                && (x.DataFinal == null || x.DataFinal >= DateTime.Today));


                return repository.ContarUtilizandoPredicado(predicado) > 0;
            }

            return false;
        }


        public IQueryable<Enquete> ObterEnquetesAtivasValidas()
        {
            return repository.ObterSomente(x => x.SituacaoValorID == ESituacaoEnquete.ATIVO
                                                && x.DataInicio <= DateTime.Today
                                                && (x.DataFinal == null || x.DataFinal >= DateTime.Today));
        }


      

        public Enquete Obter(int id)
        {
            return repository.Obter(x => x.EnqueteID == id);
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
                Enquetes = repository.ObterUtlilizandoPredicadoPaginandoCrescente(predicado, r => r.Descricao, inicioPesquisa, (int)ELimite.MAXIMO_POR_PAGINA);
            }
        }

        protected override int ContarPaginacao()
        {
            return repository.ContarUtilizandoPredicado(predicado);
        }

        protected override void PrepararParametrosDaConsulta()
        {
            predicado = PredicateBuilder.New<Enquete>();
            predicado = c => true;
            if (!string.IsNullOrEmpty(Entidade.Descricao))
                predicado = predicado.And(e => e.Descricao.Contains(Entidade.Descricao));

            if (Entidade.SituacaoValorID != 0)
                predicado = predicado.And(e => e.SituacaoValorID == Entidade.SituacaoValorID);

            if(Entidade.EhCrea)
                predicado = predicado.And(e => e.EhCrea == Entidade.EhCrea);

            if (Entidade.EhEmpresa)
                predicado = predicado.And(e => e.EhEmpresa == Entidade.EhEmpresa);

            if (Entidade.EhProfissional)
                predicado = predicado.And(e => e.EhProfissional == Entidade.EhProfissional);


            if (Entidade.DataInicio != new DateTime())
                predicado = predicado.And(e => e.DataInicio >= Entidade.DataInicio);

            if (Entidade.DataFinal.HasValue)
            {
                var df = Entidade.DataFinal.Value.AddDays(1);
                predicado = predicado.And(e => e.DataFinal < df);
            }

        }

        protected override bool EstadoValido()
        {
            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a descrição.",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.DataInicio == new DateTime())
            {
                AdicionarMensagem("Informe a data de início.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!Entidade.EhCrea && !Entidade.EhEmpresa && !Entidade.EhProfissional)
            {
                AdicionarMensagem("Informe ao menos um alvo.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.PerguntaID == 0)
            {
                AdicionarMensagem("Informe a pergunta.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else
            {
                var perguntaBusiness  = new PerguntaBusiness();
                var p = perguntaBusiness.Obter(Entidade.PerguntaID);
                if (p.SituacaoValorID != ESituacao.ATIVO)
                {
                    AdicionarMensagem("A pergunta não está ativa.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                if (p.Respostas.All(x => x.SituacaoValorID != ESituacao.ATIVO))
                {
                    AdicionarMensagem("A pergunta não possui nenhuma resposta ativa.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }

            return EhValido;
        }
    }
}
