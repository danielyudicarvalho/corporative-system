namespace Business.Logic.Cadastro
{
    using Architecture;
    using Commons.Log;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PJ;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.ICadastro;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public class CnaeBusiness : BaseBusiness<Cnae>
    {
        private readonly ICnaeRepository _repository;

        public CnaeBusiness()
        {
            _repository = new CnaeRepository();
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

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        public Cnae Obter(int id)
        {
            return _repository.Obter(x => x.CnaeID == id);
        }

        public IQueryable<Cnae> ObterPorDescricao(string descricao)
        {
            return _repository.ObterSomente(x => (x.Denominacao.Contains(descricao) || x.Classe.Contains(descricao)) && x.Versao.SituacaoValorID == ESituacao.ATIVO);
        }

        public void AdicionarAtividadeEconomica(AtividadeEconomicaPessoaJuridica obj, ref List<AtividadeEconomicaPessoaJuridica> lista)
        {
            try
            {
                if (lista == null)
                    lista = new List<AtividadeEconomicaPessoaJuridica>();

                if (obj == null || obj.CnaeID == 0)
                {
                    AdicionarMensagem("Informe a Atividade Econômica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                if (lista.Any(x => x.CnaeID == obj.CnaeID))
                {
                    AdicionarMensagem("Atividade já consta na lista!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                var objBanco = Obter(obj.CnaeID);
                obj.Cnae = objBanco;
                lista.Add(obj);
                EhValido = true;
                AdicionarMensagem("Atividade adicionada com sucesso!", ETipoMensagem.SUCESSO);
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível adicinoar a Atividade Econômica!", ETipoMensagem.ERRO);
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }

        public void RemoverAtividadeEconomica(AtividadeEconomicaPessoaJuridica atividadeEconomicaPessoaJuridica, ref List<AtividadeEconomicaPessoaJuridica> lista)
        {
            try
            {
                if (lista == null)
                {
                    lista = new List<AtividadeEconomicaPessoaJuridica>();
                    AdicionarMensagem("Não existe atividade cadastrada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                if (atividadeEconomicaPessoaJuridica == null || atividadeEconomicaPessoaJuridica.CnaeID == 0)
                {
                    AdicionarMensagem("Informe a Atividade Econômica!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                if (lista.All(x => x.CnaeID != atividadeEconomicaPessoaJuridica.CnaeID))
                {
                    AdicionarMensagem("Atividade não consta na lista!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                    return;
                }

                var remover = lista.First(x => x.CnaeID == atividadeEconomicaPessoaJuridica.CnaeID);
                lista.Remove(remover);
                EhValido = true;
                AdicionarMensagem("Atividade removida com sucesso!", ETipoMensagem.SUCESSO);
            }
            catch (Exception ex)
            {
                AdicionarMensagem("Não foi possível remover a Atividade Econômica!", ETipoMensagem.ERRO);
                EhValido = false;
                new NLogLogger().Error(ex);
            }
        }
    }
}