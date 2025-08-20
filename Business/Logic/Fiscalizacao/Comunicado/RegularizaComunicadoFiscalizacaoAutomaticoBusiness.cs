using System;
using System.Collections.Generic;
using System.Linq;
using Business.Architecture;
using Business.Logic.Cadastro;
using Commons.Util;
using Domain.Logic.ConstantTypes;
using Domain.Logic.ConstantTypes.Cadastro;
using Domain.Logic.ConstantTypes.Fiscalizacao;
using Domain.Logic.Entities.Cadastro.PF.Profissional;
using Domain.Logic.Entities.Cadastro.PJ.Empresa;
using Domain.Logic.Entities.Fiscalizacao.Comunicado;
using Repository.Logic.Modules.Fiscalizacao.Comunicado;
using Repository.Logic.Modules.IFiscalizacao.Comunicado;
using static System.DateTime;

namespace Business.Logic.Fiscalizacao.Comunicado
{
    public class RegularizaComunicadoFiscalizacaoAutomaticoBusiness : BaseBusiness<ComunicadoFiscalizacao>
    {
        private readonly IComunicadoFiscalizacaoRepository repository;
        private readonly HistoricoComunicadoFiscalizacaoBusiness historicoComunicadoFiscalizacaoBusiness;
        private readonly MensagemPadraoBusiness mensagemPadraoBusiness;

        private struct RegularizacaoFiscalizacao
        {
            public int ComunicadoFiscalizacaoID { get; set; }
            public string Numero { get; set; }
            public bool Regularizado { get; set; }
        }

        public RegularizaComunicadoFiscalizacaoAutomaticoBusiness()
        {
            repository = new ComunicadoFiscalizacaoRepository();
            historicoComunicadoFiscalizacaoBusiness = new HistoricoComunicadoFiscalizacaoBusiness();
            mensagemPadraoBusiness = new MensagemPadraoBusiness();
        }

        public IQueryable<ComunicadoFiscalizacao> ObterComunicadosGeradosDeAnuidadeEmAtraso()
        {
            return
                repository.ObterSomente(x =>
                                            x.SituacaoValorID == ESituacaoComunicado.GERADO &&
                                                x.IrregularidadeAtividade.IrregularidadeFiscalizadaID ==
                                                    (int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO);
        }

        public void Regularizar(string enderecoDaAplicacao)
        {

            var comunicados = ObterComunicadosGeradosDeAnuidadeEmAtraso().ToList();
            if (!comunicados.Any())
            {
                AdicionarMensagem("Não existe comunicado pendente de regularização automática!",ETipoMensagem.INFORMATIVO);
                return;
            }

            var  regularizacoes = new List<RegularizacaoFiscalizacao>();

            foreach (var comunicado in comunicados)
            {
                var pessoaID = comunicado.PessoaID;

                if(pessoaID == null) continue;

                var regularizacao = new RegularizacaoFiscalizacao
                {
                    ComunicadoFiscalizacaoID = comunicado.ComunicadoFiscalizacaoID,
                    Numero = comunicado.Protocolo.ProtocoloFormatado
                };

                if (comunicado.Pessoa is ProfissionalSistema)
                {
                    ((ProfissionalSistema)comunicado.Pessoa).EstaEmDiaComAnuidade();
                    regularizacao.Regularizado = comunicado.Pessoa.EhValido;
                }
                else
                {
                    
                    ((EmpresaSistema)comunicado.Pessoa).EstaEmDiaComAnuidade();
                    regularizacao.Regularizado = comunicado.Pessoa.EhValido;
                }

                if (regularizacao.Regularizado)
                {
                    comunicado.SituacaoValorID = ESituacaoComunicado.ARQUIVADO_AUTOMATICAMENTE;
                    comunicado.DataAtualizacao = Now;
                    comunicado.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

                    var historico = historicoComunicadoFiscalizacaoBusiness.CriarHistorico(UsuarioLogado.UsuarioID, Now,
                        EAcaoHistoricoComunicado.ARQUIVADO_AUTOMATICAMENTE, comunicado.SituacaoValorID);

                    comunicado.HistoricoComunicados.Add(historico);
                    regularizacao.Regularizado = repository.Atualizar(comunicado);

                    if (regularizacao.Regularizado && !string.IsNullOrEmpty(comunicado.Email))
                    {
                        var link = $"{enderecoDaAplicacao}/ComunicadoFiscalizacao/VisualizarPorLink/{comunicado.Numero}";
                        EnviarEmail(comunicado.Email, ETipoMensagemPadrao.Email_Comunicado_Aviso_Arquivado, mensagemPadraoBusiness, new object[] { regularizacao.Numero, link });
                    }
                }

                regularizacoes.Add(regularizacao);
            }

            if (regularizacoes.Any(x => x.Regularizado))
            {
                AdicionarMensagem($"<p> Foram arquivados { regularizacoes.Count(x => x.Regularizado) } comunicados!</p>", ETipoMensagem.SUCESSO );
                AdicionarMensagem(
                    $"<p>Nº: {string.Join("<br/>", regularizacoes.Where(x => x.Regularizado).Select(t => t.Numero))}</p><br/>",
                    ETipoMensagem.SUCESSO);
            }

            if (regularizacoes.Any(x => !x.Regularizado))
            {
                AdicionarMensagem($"<p> Não foi encontrado o pagamento da anuidade para { regularizacoes.Count(x => !x.Regularizado) } comunicados!</p>", ETipoMensagem.INFORMATIVO);
                AdicionarMensagem(
                    $"<p> Nº {string.Join("<br/>", regularizacoes.Where(x => !x.Regularizado).Select(t => t.Numero))}</p><br/>",
                    ETipoMensagem.INFORMATIVO);
            }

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
            throw new NotImplementedException();
        }
    }
}
