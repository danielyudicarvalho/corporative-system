namespace Domain.Logic.Services.Reuniao.Incumbencia
{
    using System;
    using System.Collections.Generic;
    using System.Transactions;
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Processo.Administrativo;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Service.Modules.Processo.Administrativo;
    using Domain.Logic.Interfaces.Repository.Modules.Reuniao.Votacao;
    using Domain.Logic.Interfaces.Repository.Modules.Cadastro.PessoaJuridica;
    using Domain.Logic.Interfaces.Service.Modules.Reuniao.Incumbencia;
    using Domain.Logic.ConstantTypes.Administracao;
    using Domain.Logic.ConstantTypes.Cadastro.Arquivo;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo;
    using Commons.Util.PDF;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Processo.Administrativo.Documento;
    using Entities.Reuniao.Votacao;
    public partial class IncumbenciaReuniaoService : BaseService<Reuniao>, IIncumbenciaReuniaoService
    {
        private readonly IReuniaoRepository repository;
        private readonly INovoProcessoAdministrativoService processoAdmService;
        private readonly IServicoRepository servicoRepository;
        private readonly IPessoaJuridicaRepository pessoaJuridicaRepository;
        private readonly IDocumentoProcessoAdministrativoService documentoProcessoAdmService;
        private readonly IDocumentoService documentoService;
        public IncumbenciaReuniaoService(IReuniaoRepository repository, INovoProcessoAdministrativoService processoAdmService, IServicoRepository servicoRepository, IPessoaJuridicaRepository pessoaJuridicaRepository, IDocumentoProcessoAdministrativoService documentoProcessoAdmService, IDocumentoService documentoService) : base(repository)
        {
            this.repository = repository;
            this.processoAdmService = processoAdmService;
            this.servicoRepository = servicoRepository;
            this.pessoaJuridicaRepository = pessoaJuridicaRepository;
            this.documentoProcessoAdmService = documentoProcessoAdmService;
            this.documentoService = documentoService;
        }

        public Reuniao ObterPorCodigo(Guid codigo)
        {
            var reuniao = repository.ObterPorCodigo(codigo);
            if (reuniao != null) return reuniao;

            reuniao = new Entities.Reuniao.Votacao.Reuniao();
            reuniao.AdicionarQuebraDeRegra("Não foi possível localizar a reunião!");
            return reuniao;
        }

        public Reuniao GerarProcessoAdministrativo(Guid codigo, DocumentoPdf relatorioPauta, DocumentoPdf relatorioListaPresenca, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            var reuniao = ObterPorCodigo(codigo);

            if (!reuniao.EhValido) return reuniao;

            reuniao.VerificaSePodeInformarProcessoAdministrativo();

            if (!reuniao.EhValido) return reuniao;


            var documento = documentoService.ObterAtivoAutomaticoPorServicoIDTipoDocumento(EServico.Reunião.ToInt32(), ETipoDocumentoAutomatico.Processo_Administrativo);
            if (!documento.EhValido)
            {
                reuniao.AdicionarQuebrasDeRegra(documento.ObterMensagens());
                return reuniao;
            }

            using (var scope = new TransactionScope())
            {
                var processoAdm = processoAdmService.Novo(ConfigurarProcessoAdministrativo(reuniao, usuarioLogado),
                    usuarioLogado);

                if (!processoAdm.EhValido)
                {
                    reuniao.AdicionarQuebrasDeRegra(processoAdm.ObterMensagens());
                    return reuniao;
                }

                reuniao.InformarProcessoAdministrativo(processoAdm.ProcessoAdministrativoID, usuarioLogado.UsuarioID);

                if (!reuniao.EhValido) return reuniao;


                reuniao = AnexarConvocacao(reuniao,documento.DocumentoID, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!reuniao.EhValido)
                {
                    reuniao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return reuniao;
                }

                reuniao = AnexarPauta(relatorioPauta, reuniao, documento.DocumentoID, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!reuniao.EhValido)
                {
                    reuniao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return reuniao;
                }
                reuniao = AnexarListaDePresenca(relatorioListaPresenca, reuniao, documento.DocumentoID, nomeDoBancoArquivoAtivo, usuarioLogado);
                if (!reuniao.EhValido)
                {
                    reuniao.LimparMensagem(ETipoMensagem.SUCESSO);
                    return reuniao;
                }

                if (repository.Atualizar(reuniao))
                {
                    reuniao.AdicionarMensagemDeSucesso($"Processo {processoAdm.NumeroProtocoloFormatado} gerado com sucesso!");
                    scope.Complete();
                }
                else
                    reuniao.AdicionarQuebraDeRegra("Não foi possível gerar o processo administrativo!");
            }

            return reuniao;
        }


        private Reuniao AnexarConvocacao(Reuniao reuniao, int documentoID, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (reuniao.Pauta.ConvocacaoValida == null)
            {
                reuniao.AdicionarQuebraDeRegra("A convocação da reunião não foi informado!");
                return reuniao;
            }

            var processoAdmDocumentoRecurso = new ProcessoAdmDocumento(reuniao.ProcessoAdministrativoID ?? 0, "Convocação", documentoID, new Anexo { Arquivo = reuniao.Pauta.ConvocacaoValida.Texto.HtmlParaPdf("ecrea.creams.org.br"), NomeArquivo = "Convocação.pdf" });
            reuniao.ProcessoAdministrativo = documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!reuniao.ProcessoAdministrativo.EhValido)
                reuniao.AdicionarQuebrasDeRegra(reuniao.ProcessoAdministrativo.ObterMensagens());

            return reuniao;
        }


        private Reuniao AnexarPauta(DocumentoPdf relatorioPauta, Reuniao reuniao, int documentoID, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (relatorioPauta.Arquivo == null)
            {
                reuniao.AdicionarQuebraDeRegra("O relatório da Pauta não foi informado!");
                return reuniao;
            }

            var processoAdmDocumentoRecurso = new ProcessoAdmDocumento(reuniao.ProcessoAdministrativoID ?? 0, reuniao.Pauta.ObterAssunto(), documentoID, new Anexo { Arquivo = relatorioPauta.Arquivo, NomeArquivo = "Pauta.pdf" });
            reuniao.ProcessoAdministrativo = documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!reuniao.ProcessoAdministrativo.EhValido)
                reuniao.AdicionarQuebrasDeRegra(reuniao.ProcessoAdministrativo.ObterMensagens());

            return reuniao;
        }

        private Reuniao AnexarListaDePresenca(DocumentoPdf relatorioListaPresenca, Reuniao reuniao, int documentoID, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            if (relatorioListaPresenca.Arquivo == null)
            {
                //reuniao.AdicionarQuebraDeRegra("O relatório da Lista de Presença não foi informado!");
                return reuniao;
            }

            var processoAdmDocumentoRecurso = new ProcessoAdmDocumento(reuniao.ProcessoAdministrativoID ?? 0, "Lista de Presença", documentoID, new Anexo { Arquivo = relatorioListaPresenca.Arquivo, NomeArquivo = "Lista de presença.pdf" });
            reuniao.ProcessoAdministrativo = documentoProcessoAdmService.AnexarDocumento(processoAdmDocumentoRecurso, nomeDoBancoArquivoAtivo, usuarioLogado);
            if (!reuniao.ProcessoAdministrativo.EhValido)
                reuniao.AdicionarQuebrasDeRegra(reuniao.ProcessoAdministrativo.ObterMensagens());

            return reuniao;
        }

        private ProcessoAdministrativo ConfigurarProcessoAdministrativo(Reuniao reuniao, UsuarioLogado usuarioLogado)
        {
            return new ProcessoAdministrativo
            {
                NivelAcessoValorID = ENivelAcessoProcessoAdministrativo.Público________Interno,
                Assunto = $"{reuniao.Pauta.ObterAssunto()}",
                AreaAtualID = reuniao.Pauta.ObterAreaID(),
                AreaInteressadaID = reuniao.Pauta.ObterAreaID(),
                AreaOrigemID = reuniao.Pauta.ObterAreaID(),
                NaturezaProcessoAdministrativo = ENaturezaProcessoAdministrativo.Digital,
                ServicoID = servicoRepository.ObterPorDescricaoEAreaDeProcessoAdministrativo("reunião", reuniao.Pauta.ObterAreaID())?.ServicoID ?? 0,
                UsuarioRecebimentoAtualID = usuarioLogado.UsuarioID,
                Interessados = new List<ProcessoAdmInteressado>
                {
                    new ProcessoAdmInteressado (pessoaJuridicaRepository.ObterPorID(EPessoaRestritaECREA.CREA.ToInt32()))
                }
            };
        }
    }
}
