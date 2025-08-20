namespace Business.Logic.Atendimento.Certidao.PF
{
    using Architecture;
    using Art;
    using Cadastro.ProfissionalSistema;
    using Commons.Util;
    using Domain.Logic.ConstantTypes;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Art;
    using Domain.Logic.Entities.Atendimento;
    using Domain.Logic.Entities.Atendimento.Certidao.PF;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.DepartamentoAssessoriaTecnica;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.Galera;
    using Repository.Logic.Modules.IArt;
    using Repository.Logic.Modules.IAtendimento;
    using Repository.Logic.Modules.IGalera;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;

    public class CertidaoPessoaFisicaBusiness : BaseBusiness<CertidaoPessoaFisica>
    {
        private ICertidaoPessoaFisicaRepository _repository;
        private ICertidaoPessoaFisicaRepository repository => _repository ?? (_repository = new CertidaoPessoaFisicaRepository());

        private SolicitacaoBusiness _solicitacaoBusiness;
        private SolicitacaoBusiness solicitacaoBusiness => _solicitacaoBusiness ?? (_solicitacaoBusiness = new SolicitacaoBusiness());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        private ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private ArtBusiness _artBusiness;
        private ArtBusiness artBusiness => _artBusiness ?? (_artBusiness = new ArtBusiness());

        private readonly IArtRepository _artRepository;
        private readonly IArtGaleraRepository artGaleraRepository;

        public CertidaoPessoaFisicaBusiness()
        {
            _artRepository = new ArtRepository();
            artGaleraRepository = new ArtGaleraRepository();
        }

        public CertidaoPessoaFisica ObterPorChave(string id)
        {
            var guid = new Guid(id);
            return repository.Obter(x => x.Numero == guid);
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
            if (Entidade.TipoCertidaoPFValorID == 0)
            {
                AdicionarMensagem("Informe o tipo da certidão.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.ProfissionalPessoaID == 0)
            {
                AdicionarMensagem("Informe o Profissional do Sistema.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.Nome))
            {
                AdicionarMensagem("Informe o Nome do Profissional do Sistema.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            if (string.IsNullOrEmpty(Entidade.RG))
            {
                AdicionarMensagem("Informe o RG do Profissional do Sistema.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (Entidade.UFRgID == 0)
            {
                AdicionarMensagem("Informe a UF da RG do Profissional do Sistema.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.Titulo) || !Entidade.Titulos.Any())
            {
                AdicionarMensagem("Informe o(s) Título(s) do Profissional do Sistema.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.Endereco))
            {
                AdicionarMensagem("Informe o Endereço do Profissional do Sistema.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            switch (Entidade.TipoCertidaoPFValorID)
            {
                case ETipoCertidaoPF.Registro_de_Pessoa_Física:
                    profissionalSistemaBusiness.UsuarioLogado = UsuarioLogado;
                    profissionalSistemaBusiness.ObterEValidar(Entidade.ProfissionalPessoaID);
                    EhValido = profissionalSistemaBusiness.EhValido;
                    if (!EhValido)
                        AdicionarMensagens(profissionalSistemaBusiness.ObterMensagens());
                    break;
                case ETipoCertidaoPF.Acervo_Técnico_sem_registro:
                case ETipoCertidaoPF.Acervo_Técnico_com_registro:
                    if (!Entidade.Cats.Any())
                    {
                        AdicionarMensagem("Informe a(s) ART(s) que compõem a CAT!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                        EhValido = false;
                    }
                    break;
                case ETipoCertidaoPF.Georreferenciamento:
                    var profissional = new ProfissionalSistemaBusiness().Obter(Entidade.ProfissionalPessoaID);
                    if (!profissional.TitulosValidos.Any(t => t.PossuiGeorreferenciamento))
                    {
                        EhValido = false;
                        AdicionarMensagem($"{(profissional.TipoSexoID == ETipoSexo.MASCULINO ? "O" : "A")} Profissional {profissional.Nome} não possui atribuição de Georreferenciamento, se deseja está atribuição solicite uma revisão de atribuição junto ao CREA-MS!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    }
                    break;
                case ETipoCertidaoPF.Ética:
                    break;
            }

            return EhValido;
        }

        public void FazerAlteracoesDeferimento(Processo processo)
        {
            var ppf = (ProcessoPessoaFisica)processo;
            var profissional = new ProfissionalSistemaBusiness().Obter(processo.Solicitacao.PessoaID);
            if (profissional == null)
            {
                EhValido = false;
                AdicionarMensagem("Profissional não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            switch ((EServicoPF)processo.Solicitacao.ServicoID)
            {
                case EServicoPF.Baixa_de_ART:
                case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                case EServicoPF.Registro_de_Atestado:
                case EServicoPF.Registro_de_ART_a_Posteriori:
                   
                    var arts = ppf.ArtsValidas.Where(x =>  processo.AreasResponsaveisAtivas.Any(ar => ar.Historico.Any(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado
                       && h.Relato.SituacaoRelatoValorID == ESituacaoRelato.DEFERIDO
                       && h.HistoricoRelatoID == ar.Historico.Last(hr => hr.SituacaoValorID == ESituacaoHistoricoRelato.Relatado).HistoricoRelatoID
                       && h.Relato.RelatoPessoaFisica.Itens.Any(rpi => rpi.NumeroArt == x.NumeroArt && (!rpi.SituacaoValorID.HasValue || rpi.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.DEFERIR)))
                   ));


                    if (arts.Any())
                    {
                        //TFS 3243
                        //profissional.VerificaSePodeEmitirCertidaoSemValidarEstadoValidoDoTitulo();
                        profissional.VerificaSePodeEmitirCertidaoSemValidarEstadoValidoDoTituloSemValidarAnuidade();
                        if (!profissional.EhValido)
                        {
                            EhValido = false;
                            AdicionarMensagens(profissional.ObterMensagens());
                            return;
                        }

                        Entidade = new CertidaoPessoaFisica
                        {
                            ProfissionalSistema = profissional,
                            ProcessoID = processo.ProcessoID,
                            TipoCertidaoPFValorID = ETipoCertidaoPF.Acervo_Técnico_com_registro
                        };

                        ExecutarRotinaArtEcrea(processo,arts);
                        ExecutarRotinaArtLegado(processo, profissional, arts);


                        Entidade.ConfigurarParaEmissaoDeCAT(UsuarioLogado.UsuarioID);
                        Entidade.ProfissionalSistema = null;
                        Entidade.Cats.ToList().ForEach(cat =>
                        {
                            cat.Art = null;
                            cat.Contratantes.ToList().ForEach(c => c.ContratanteArt = null);
                        });
                        Entidade.SituacaoValorID = ESituacaoCertidaoPessoaFisica.PENDENTE;
                        Entidade.EstadoValido();
                        if (!Entidade.EhValido)
                        {
                            EhValido = false;
                            AdicionarMensagens(Entidade.ObterMensagens());
                            return;
                        }

                        EhValido = repository.Inserir(Entidade);
                        if (EhValido)
                            AdicionarMensagem("Registro de Atestado gerado com sucesso!", ETipoMensagem.SUCESSO);
                        else
                            AdicionarMensagem("Não foi possível gerar o Registro de Atestado!", ETipoMensagem.ERRO);
                    }

                    var servicos = new[] { EServicoPF.Registro_de_Atestado.ToInt32(), EServicoPF.Baixa_de_ART.ToInt32(), EServicoPF.Baixa_de_ART_com_Registro_de_Atestado.ToInt32() };

                    if (EhValido && !processo.Solicitacao.Titulos.Any(t => t.SituacaoValorID == ESituacaoTitulo.ATIVO && servicos.Contains(t.ServicoID ?? 0) &&  servicos.Contains(processo.Solicitacao.ServicoID)))
                    {
                        solicitacaoBusiness.UsuarioLogado = UsuarioLogado;
                        solicitacaoBusiness.GerarTituloSolicitacao(processo, (int)EServicoPF.Registro_de_Atestado);
                        EhValido = solicitacaoBusiness.EhValido;
                        AdicionarMensagens(solicitacaoBusiness.ObterMensagens());
                    }
                    break;
                default:
                    EhValido = false;
                    AdicionarMensagem($"Servico {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} não configurado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    break;
            }
        }

        private void ExecutarRotinaArtEcrea(Processo processo, IEnumerable<ArtProcessoPessoaFisica> arts) {
          
            foreach (var art in arts.Where(a=>a.ArtID.HasValue))
            {
                var artDB = _artRepository.ObterPorNumero(art.NumeroArt);
                if (artDB == null) continue;

                //Início da regra inclusa através da tarefa nº 43407
                if (!artDB.DataBaixa.HasValue)
                {
                    artDB.Baixar(UsuarioLogado.UsuarioID);
                    artBusiness.UsuarioLogado = UsuarioLogado;
                    artBusiness.Entidade = artDB;
                    artBusiness.Atualizar();
                    if (!artBusiness.EhValido)
                    {
                        EhValido = false;
                        AdicionarMensagens(artBusiness.ObterMensagens());
                        return;
                    }
                }
                //Fim da regra inclusa através da tarefa nº 43407

                var restricao = string.Empty;
                foreach (var area in processo.AreasResponsaveisAtivas)
                {
                    var relato = area.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.Relato.SituacaoRelatoValorID == ESituacaoRelato.DEFERIDO).Relato;
                    restricao += relato.RelatoPessoaFisica.Itens.Where(x => (!x.SituacaoValorID.HasValue || x.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.DEFERIR) && x.NumeroArt == artDB.Numero).Select(u => u.Restricao).LastOrDefault();
                }

                Entidade.Cats.Add(new CertidaoAcervoTecnico(artDB, restricao));
            }            
        }

        private void ExecutarRotinaArtLegado(Processo processo,ProfissionalSistema profissional, IEnumerable<ArtProcessoPessoaFisica> arts)
        {

            foreach (var art in arts.Where(a => !a.ArtID.HasValue))
            {
                var artDB = artGaleraRepository.ObterArtsPorNumeroPorCpfProfissional(art.NumeroArt,profissional.Cpf).LastOrDefault(t=>t.SituacaoValorID == ESituacaoART.BAIXADA || t.SituacaoValorID == ESituacaoART.ATIVA);// .ObterPorNumero(art.NumeroArt);
                if (artDB == null) continue;

                //Início da regra inclusa através da tarefa nº 43407
                if (artDB.SituacaoValorID == ESituacaoART.ATIVA)
                {
                    artDB.Baixar();

                    if (artDB.EhValido)
                        artDB.EhValido = artGaleraRepository.Atualizar(artDB);
                    
                    if (!artDB.EhValido)                    {
                        
                        AdicionarQuebraDeRegra($"Não foi possível ralizar a baixa da ART nª {artDB.NumeroArt}");
                        return;
                    }
                }
                //Fim da regra inclusa através da tarefa nº 43407

                var restricao = string.Empty;
                foreach (var area in processo.AreasResponsaveisAtivas)
                {
                    var relato = area.Historico.Last(h => h.SituacaoValorID == ESituacaoHistoricoRelato.Relatado && h.Relato.SituacaoRelatoValorID == ESituacaoRelato.DEFERIDO).Relato;
                    restricao += relato.RelatoPessoaFisica.Itens.Where(x => (!x.SituacaoValorID.HasValue || x.SituacaoValorID == ESituacaoRelatoPessoaFisicaItem.DEFERIR) && x.NumeroArt == artDB.NumeroArt).Select(u => u.Restricao).LastOrDefault();
                }

                Entidade.Cats.Add(new CertidaoAcervoTecnico(artDB, restricao));
            }
        }


        public void DesfazerAlteracoesDeferimento(Processo processo)
        {
            var now = DateTime.Now;
            switch ((EServicoPF)processo.Solicitacao.ServicoID)
            {
                case EServicoPF.Baixa_de_ART:
                case EServicoPF.Baixa_de_ART_com_Registro_de_Atestado:
                case EServicoPF.Registro_de_Atestado:
                case EServicoPF.Registro_de_ART_a_Posteriori:
                    var certidao = repository.Obter(x => x.ProcessoID == processo.ProcessoID);
                    if (certidao != null)
                    {
                        certidao.SituacaoValorID = ESituacaoCertidaoPessoaFisica.CANCELADA;
                        certidao.DataAtualizacao = now;

                        EhValido = repository.Atualizar(certidao);
                        if (EhValido)
                            AdicionarMensagem($"O Registro de Atestado Nº {certidao.CertidaoPessoaFisicaID.ToString().PadLeft(13, '0')} foi desfeito com sucesso!", ETipoMensagem.SUCESSO);
                        else
                        {
                            LimparMensagem(ETipoMensagem.SUCESSO);
                            AdicionarMensagem("Não foi possível desfazer o Registro de Atestado!", ETipoMensagem.ERRO);
                        }
                    }
                    break;
                default:
                    EhValido = false;
                    AdicionarMensagem($"Servico {((EServicoPF)processo.Solicitacao.ServicoID).Descricao()} não configurado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    break;
            }
        }

        public bool ExisteRegistroAtestadoComART(int artID)
        {
            return repository.Existe(x => x.Cats.Any(c => c.ArtID == artID));
        }

    }
}