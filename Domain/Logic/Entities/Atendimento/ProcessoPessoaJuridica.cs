namespace Domain.Logic.Entities.Atendimento
{
    using System.Collections.Generic;
    using DepartamentoAssessoriaTecnica;    
    using System;
    using System.Linq;
    using ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PJ;
    using Domain.Logic.Entities.Galera;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;

    public class ProcessoPessoaJuridica : Processo
    {
        public ProcessoPessoaJuridica()
        {
        }

        public ProcessoPessoaJuridica(Solicitacao solicitacao, int usuarioID):base(usuarioID)
        {
            ProcessoID = solicitacao.SolicitacaoID;
            ResponsaveisTecnicoProcessoPessoaJuridica = solicitacao.SolicitacaoPessoaJuridica.ResponsaveisTecnicos
                .Select(rt => new ResponsavelTecnicoProcessoPessoaJuridica(rt, usuarioID)).ToList();

            solicitacao.Arts.Select(item => new ArtProcessoPessoaJuridica(item, usuarioID)).ToList().ForEach(art => Arts.Add(art));

        }

        public DateTime? DataValidadeVisto { get; set; }
        public string Restricao { get; set; }


        public void GerarCertidaoDeferimento(ETipoCertidaoPJ tipoCertidaoPJ, List<Art.Art> arts, List<ArtSistemaLegado> artsLegado, int usuarioID) 
        { 
            var certidao = new CertidaoPessoaJuridica(ProcessoID,(EmpresaSistema)Solicitacao.Pessoa,arts,artsLegado, tipoCertidaoPJ,usuarioID);

            if (!certidao.EstadoValido())
            {
                AdicionarQuebrasDeRegra(certidao.ObterMensagens());
                return;
            }
            certidao.Caos.ToList().ForEach(cao =>
            {
                cao.Art = null;
                cao.Contratantes.ToList().ForEach(c =>  c.ContratanteArt = null);
                cao.EmpresaContratada = null;
                cao.CertidaoPessoaJuridica = null;
            });
            CertidoesPJ.Add(certidao);
        }

        public virtual ICollection<ArtProcessoPessoaJuridica> Arts { get; set; } = new List<ArtProcessoPessoaJuridica>();

        public IEnumerable<ArtProcessoPessoaJuridica> ArtsValidas => Arts.Where(x => x.SituacaoValorID == ESituacaoArtProcessoPessoaJuridica.ATIVA);

        public virtual ICollection<ResponsavelTecnicoProcessoPessoaJuridica> ResponsaveisTecnicoProcessoPessoaJuridica { get; set; } = new List<ResponsavelTecnicoProcessoPessoaJuridica>();

        public IEnumerable<ResponsavelTecnicoProcessoPessoaJuridica> ResponsaveisTecnicoProcessoPessoaJuridicaValidos => ResponsaveisTecnicoProcessoPessoaJuridica.Where(x => x.SituacaoValorID == ESituacaoResponsavelTecnicoProcessoPessoaJuridica.ATIVO);
    }
}
