using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro.Curriculo;
using Domain.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business.Logic.Cadastro.Curriculo
{
    public class IdiomaCurriculoBusiness : BaseBusiness<IdiomaCurriculo>
    {
        private IdiomaBusiness _idiomaBusiness;
        private IdiomaBusiness idiomaBusiness => _idiomaBusiness ?? (_idiomaBusiness = new IdiomaBusiness());

        public IdiomaCurriculoBusiness()
        {
        }

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public bool Validar()
        {
            return EstadoValido();
        }

        protected override bool EstadoValido()
        {
            if (Entidade.IdiomaID == 0)
            {
                AdicionarMensagem("Informe o idioma!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }
            else
            {
                EhValido = idiomaBusiness.ExisteAtivo(Entidade.IdiomaID);
                if (!EhValido)
                {
                    AdicionarMensagens(idiomaBusiness.ObterMensagens());
                    return EhValido;
                }
            }

            if (Entidade.NivelValorID == 0)
            {
                AdicionarMensagem("Informe o nível de conhecimento do idioma!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public IdiomaCurriculo Montar(int idiomaID, ENivelConhecimentoIdioma nivelValorID, DateTime dataOperacao)
        {
            var idiomaCurriculo = new IdiomaCurriculo()
            {
                IdiomaID = idiomaID,
                NivelValorID = nivelValorID,
                SituacaoValorID = ESituacaoIdiomaCurriculo.ATIVO,
                DataCadastro = dataOperacao
            };

            return idiomaCurriculo;
        }

        public void MontarExcluir(ref IdiomaCurriculo idioma, DateTime dataOperacao)
        {
            idioma.SituacaoValorID = ESituacaoIdiomaCurriculo.EXCLUÍDO;
            idioma.DataAtualizacao = dataOperacao;
        }


                        
        private bool PodeAdicionarIdioma(List<IdiomaCurriculo> lista)
        {
            if (!Validar())
                return EhValido;

            if (lista.Any(x => x.IdiomaID == Entidade.IdiomaID))
            {
                AdicionarMensagem("Esse idioma já consta na lista!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public List<IdiomaCurriculo> AdicionarIdioma(List<IdiomaCurriculo> lista, IdiomaCurriculo item)
        {
            if (lista == null)
                lista = new List<IdiomaCurriculo>();

            Entidade = item;

            if (!PodeAdicionarIdioma(lista))
                return lista;

            lista.Add(item);

            return lista;
        }
        public List<IdiomaCurriculo> RemoverIdioma(List<IdiomaCurriculo> lista, int indice)
        {
            try
            {
                if (lista == null)
                    lista = new List<IdiomaCurriculo>();

                var remover = lista[indice];
                lista.Remove(remover);
                return lista;
            }
            catch (Exception)
            {
                AdicionarMensagem("Erro ao remover idioma!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return lista;
            }
        }
    }
}