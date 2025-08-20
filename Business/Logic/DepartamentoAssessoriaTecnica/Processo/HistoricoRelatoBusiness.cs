namespace Business.Logic.DepartamentoAssessoriaTecnica.Processo
{
    using Architecture;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Repository.Logic.Modules.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.IDepartamentoAssessoriaTecnica;
    using System.Collections.Generic;
    using System.Linq;
    using System;
    public class HistoricoRelatoBusiness : BaseBusiness<HistoricoRelato>
    {
        private IHistoricoRelatoRepository _repository;
        private IHistoricoRelatoRepository repository => _repository ?? (_repository = new HistoricoRelatoRepository());

        public override void ConsultarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public void Obter(int id)
        {
            Entidade = repository.Obter(x => x.HistoricoRelatoID == id);
        }

        public HistoricoRelato ObterUltimoRelato(int areaResponsavelProcessoID)
        {
            return repository.ObterUltimo(x => x.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && x.AreaResponsavelProcessoID == areaResponsavelProcessoID);
        }

        public HistoricoRelato ObterUltimoHistoricoPorSituacao(int areaResponsavelProcessoID, ESituacaoHistoricoRelato situacaoHistoricoRelato)
        {
            return repository.ObterUltimo(x => x.SituacaoValorID == situacaoHistoricoRelato && x.AreaResponsavelProcessoID == areaResponsavelProcessoID);
        }

        public void ObterVisualizar(int id)
        {
            Entidade = repository.Obter(x => x.HistoricoRelatoID == id);

            if (!PodeAcessarInformacao(Entidade.AreaResponsavelProcesso.Processo.Solicitacao.PessoaID))
            {
                Entidade = null;
            }
        }

        public bool Atualizar(HistoricoRelato historico)
        {
            return repository.Atualizar(historico);
        }

        public bool Inserir(HistoricoRelato historico)
        {
            return repository.Inserir(historico);
        }

        public List<HistoricoRelato> ObterHistoricoBaixaArtLegadoDeferido()
        {
            var hist = repository.ObterSomente(x => ((x.AreaResponsavelProcesso.Processo.Solicitacao.ServicoID == (int)EServicoPF.Baixa_de_ART) ||
                                                  (x.AreaResponsavelProcesso.Processo.Solicitacao.ServicoID == (int)EServicoPF.Registro_de_Atestado && x.AreaResponsavelProcesso.Processo.Solicitacao.ComBaixaArt == true))
                                                  && x.HistoricoRelatoProximoID == null && x.AreaResponsavelProcesso.Processo.Solicitacao.Arts.Any(y => y.ArtID == null) &&
                                                 ((x.SituacaoValorID == ESituacaoHistoricoRelato.Aguardando_Aprovação_da_Câmara && x.HistoricoRelatoAnterior.AprovacaoAdReferendumID != null &&
                                                         x.HistoricoRelatoAnterior.AprovacaoAdReferendum.SituacaoValorID == ESituacaoAprovacaoAdReferendum.DEFERIR)
                                             || (x.SituacaoValorID == ESituacaoHistoricoRelato.Relato_Finalizado
                                             && x.HistoricoRelatoAnterior.RespostaRelatoCamaraID != null && x.HistoricoRelatoAnterior.RespostaRelatoCamara.SituacaoValorID == ESituacaoRelatoCamara.DEFERIDO))
                                             );

            return
                hist.Select(
                    u =>
                        u.AreaResponsavelProcesso.Historico.OrderByDescending(y => y.DataCadastro).FirstOrDefault(t => t.SituacaoValorID == ESituacaoHistoricoRelato.Relatado)).ToList();


        }


    }
}
