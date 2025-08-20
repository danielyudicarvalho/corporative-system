using System;
using System.Collections.Generic;
using System.Linq;
using System.Transactions;
using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro.RenovacaoTerco;
using Domain.Logic.ConstantTypes;
using Repository.Logic.Modules.Cadastro;
using Repository.Logic.Modules.ICadastro;

namespace Business.Logic.Cadastro
{
    public class EntidadeClasseModalidadeBusiness : BaseBusiness<EntidadeClasseModalidade>
    {
        private readonly IEntidadeClasseModalidadeRepository repository;

        public EntidadeClasseModalidadeBusiness()
        {
            repository = new EntidadeClasseModalidadeRepository();
        }

        public IQueryable<EntidadeClasseModalidade> Obter(int pessoaJuridicaID)
        {
            return repository.ObterSomente(x => x.PessoaJuridicaID == pessoaJuridicaID);
        }

        public bool Existe(int pessoaJuridicaID, EModalidadeCurso modalidadeCurso)
        {
            return
                repository.Existe(
                    x => x.PessoaJuridicaID == pessoaJuridicaID && x.ModalidadeCursoValorID == modalidadeCurso);
        }

        public EntidadeClasseModalidade ObterEntidadeModalidadeAtiva(int pessoaJuridicaID,
            EModalidadeCurso modalidadeCurso)
        {
            return
                repository.Obter(
                    x =>
                        x.PessoaJuridicaID == pessoaJuridicaID && x.ModalidadeCursoValorID == modalidadeCurso &&
                        x.SituacaoValorID == ESituacao.ATIVO);
        }

        public void Associar(int pessoaJuridicaID, List<int> modalidades)
        {
            modalidades  =  modalidades ?? new List<int>();
            var entidadeModalidades = Obter(pessoaJuridicaID);

            using (var transacao = new TransactionScope())
            {
                foreach (var mod in modalidades)
                {
                    //se tiver ativo continua 
                    if(entidadeModalidades.Any(t=>t.ModalidadeCursoValorID == (EModalidadeCurso)mod && t.SituacaoValorID == ESituacao.ATIVO))
                        continue;

                    // insere
                    EhValido = repository.Inserir(CriarModalidade(pessoaJuridicaID, (EModalidadeCurso)mod));
                    if (!EhValido)
                        break;
                }
                if (EhValido && entidadeModalidades.Any())
                {
                    //cancela
                    foreach (var entidadeModalidade in entidadeModalidades.Where(x=>x.SituacaoValorID == ESituacao.ATIVO && !modalidades.Contains((int)x.ModalidadeCursoValorID)))
                        if(!Cancelar(entidadeModalidade)) break;
                }

                if (EhValido)
                {
                    AdicionarMensagem("Modalidade(s) associada(s) a Entidade de Classe com sucesso!", ETipoMensagem.SUCESSO);
                    transacao.Complete();
                }
                else
                {
                    AdicionarMensagem("Não foi possível associar a(s) Modalidade(s) a Entidade de Classe!", ETipoMensagem.ERRO);
                    transacao.Dispose();
                }
            }
        }

        private bool Cancelar(EntidadeClasseModalidade entidadeModalidade)
        {
           
            entidadeModalidade.SituacaoValorID = ESituacao.CANCELADO;
            entidadeModalidade.DataAtualizacao = DateTime.Now;
            entidadeModalidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            entidadeModalidade.UsuarioLogado = UsuarioLogado;

            EhValido = repository.Atualizar(entidadeModalidade);

            return EhValido;
        }

        private EntidadeClasseModalidade CriarModalidade(int pessoaJuridicaID, EModalidadeCurso modalidadeCurso)
        {
            return new EntidadeClasseModalidade
            {
                PessoaJuridicaID = pessoaJuridicaID,
                ModalidadeCursoValorID = modalidadeCurso,
                SituacaoValorID = ESituacao.ATIVO,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                DataCadastro = DateTime.Now
            };
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            if (Entidade.PessoaJuridicaID == 0)
            {
                AdicionarMensagem("Informe a Entidade de Classe!",ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.ModalidadeCursoValorID == 0)
            {
                AdicionarMensagem("Informe a Modalidade para a Entidade de Classe!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }
    }
}
