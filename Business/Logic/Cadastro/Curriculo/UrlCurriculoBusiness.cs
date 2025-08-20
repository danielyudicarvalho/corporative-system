using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro.Curriculo;
using Domain.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Business.Logic.Cadastro.Curriculo
{
    public class UrlCurriculoBusiness : BaseBusiness<Domain.Logic.Entities.Cadastro.Curriculo.UrlCurriculo>
    {
        //private ICurriculoRepository _repository;
        //private ICurriculoRepository repository => _repository ?? (_repository = new CurriculoRepository());

        //public IQueryable<AAAAA> AAAAAA { get; set; }

        public UrlCurriculoBusiness()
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
            if (string.IsNullOrEmpty(Entidade.Url))
            {
                AdicionarMensagem("Informe a URL!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            //Uri uriResult;
            //bool resultado = Uri.TryCreate(Entidade.Url, UriKind.RelativeOrAbsolute, out uriResult);
            //if (!resultado)
            //{
            //    AdicionarMensagem("URL inválida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
            //    return EhValido = false;
            //}

            string pattern = @"^(http|https|ftp|)\://|[a-zA-Z0-9\-\.]+\.[a-zA-Z](:[a-zA-Z0-9]*)?/?([a-zA-Z0-9\-\._\?\,\'/\\\+&amp;%\$#\=~])*[^\.\,\)\(\s]$";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Entidade.Url))
            {
                AdicionarMensagem("URL inválida!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public UrlCurriculo Montar(string url, DateTime dataOperacao)
        {
            var obj = new UrlCurriculo()
            {
                Url = url,
                SituacaoValorID = ESituacaoUrlCurriculo.ATIVO,
                DataCadastro = dataOperacao
            };

            return obj;
        }

        public void MontarExcluir(ref UrlCurriculo url, DateTime dataOperacao)
        {
            url.SituacaoValorID = ESituacaoUrlCurriculo.EXCLUÍDO;
            url.DataAtualizacao = dataOperacao;
        }

        private bool PodeAdicionarURL(List<UrlCurriculo> lista)
        {
            if (!Validar())
                return EhValido;

            if (lista.Any(x => x.Url == Entidade.Url))
            {
                AdicionarMensagem("URL já consta na lista!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public List<UrlCurriculo> AdicionarUrl(List<UrlCurriculo> lista, UrlCurriculo item)
        {
            if (lista == null)
                lista = new List<UrlCurriculo>();

            Entidade = item;

            if (!PodeAdicionarURL(lista))
                return lista;

            lista.Add(item);

            return lista;
        }

        public List<UrlCurriculo> Remover(List<UrlCurriculo> lista, int indice)
        {
            try
            {
                if (lista == null)
                    lista = new List<UrlCurriculo>();

                var remover = lista[indice];
                lista.Remove(remover);
                return lista;
            }
            catch (Exception)
            {
                AdicionarMensagem("Erro ao remover URL!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return lista;
            }           
        }
    }
}