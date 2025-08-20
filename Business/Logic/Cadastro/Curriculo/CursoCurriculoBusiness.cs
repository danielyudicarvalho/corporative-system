using Business.Architecture;
using Commons.Util;
using Domain.Logic.Entities.Cadastro.Curriculo;
using Domain.Logic.ConstantTypes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Business.Logic.Cadastro.Curriculo
{
    public class CursoCurriculoBusiness : BaseBusiness<CursoCurriculo>
    {
        public CursoCurriculoBusiness()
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
            if (string.IsNullOrEmpty(Entidade.Descricao))
            {
                AdicionarMensagem("Informe a descrição!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.AnoInicio <= 0)
            {
                AdicionarMensagem("Informe o ano de início!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }
            else if (Entidade.AnoInicio <= 1900)
            {
                AdicionarMensagem("Ano de início inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }
            else if (Entidade.AnoInicio > DateTime.Today.Year)
            {
                AdicionarMensagem("Ano de início não pode ser um ano futuro! Adicione apenas os cursos que tenha cursado ou esteja cursando!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            if (Entidade.AnoTermino.HasValue)
            {
                if (Entidade.AnoTermino <= 1900)
                {
                    AdicionarMensagem("Ano de término inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }

                if (Entidade.AnoInicio > Entidade.AnoTermino.Value)
                {
                    AdicionarMensagem("Ano de término não pode ser anterior ao ano de início!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }

                if (Entidade.AnoTermino.Value > DateTime.Today.Year)
                {
                    AdicionarMensagem("Ano de término não pode ser ano futuro! Caso ainda não tenha finalizado, mantenha em branco!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    return EhValido = false;
                }
            }

            return EhValido;
        }

        public CursoCurriculo Montar(string descricao, int anoInicio, int? anoTermino, DateTime dataOperacao)
        {
            var curso = new CursoCurriculo()
            {
                Descricao = descricao,
                AnoInicio = anoInicio,
                AnoTermino = anoTermino,
                SituacaoValorID = ESituacaoCursoCurriculo.ATIVO,
                DataCadastro = dataOperacao
            };

            return curso;
        }

        public void MontarExcluir(ref CursoCurriculo curso, DateTime dataOperacao)
        {
            curso.SituacaoValorID = ESituacaoCursoCurriculo.EXCLUÍDO;
            curso.DataAtualizacao = dataOperacao;            
        }

        private bool PodeAdicionarCurso(List<CursoCurriculo> lista)
        {
            if (!Validar())
                return EhValido;

            if (lista.Any(x => x.Descricao == Entidade.Descricao))
            {
                AdicionarMensagem("Esse curso já consta na lista!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido = false;
            }

            return EhValido;
        }

        public List<CursoCurriculo> AdicionarCurso(List<CursoCurriculo> lista, CursoCurriculo item)
        {
            if (lista == null)
                lista = new List<CursoCurriculo>();

            Entidade = item;

            if (!PodeAdicionarCurso(lista))
                return lista;

            lista.Add(item);

            return lista;
        }
        public List<CursoCurriculo> RemoverCurso(List<CursoCurriculo> lista, int indice)
        {
            try
            {
                if (lista == null)
                    lista = new List<CursoCurriculo>();

                var remover = lista[indice];
                lista.Remove(remover);
                return lista;
            }
            catch (Exception)
            {
                AdicionarMensagem("Erro ao remover curso!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return lista;
            }
        }

    }
}