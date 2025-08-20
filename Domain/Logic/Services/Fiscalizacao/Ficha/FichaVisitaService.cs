namespace Domain.Logic.Services.Fiscalizacao.Ficha
{
    using System.Transactions;
    using Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Ficha;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Service.Modules.Fiscalizacao.Ficha;
    using System.Collections.Generic;
    using System.Linq;
    using ConstantTypes;
    using Entities.Poco;
    using Domain.Logic.Interfaces.Repository.Modules.Administracao;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Cadastro;    

    public partial class FichaVisitaService : BaseService<FichaVisita>, IFichaVisitaService
    {
        private readonly IFichaVisitaRepository repository;
        private readonly IAnexoService anexoService;
        private readonly IConfiguracaoSistemaRepository configuracaoSistemaRepository;
        private readonly IMotivoFiscalizacaoRepository motivoFiscalizacaoRepository;
        public FichaVisitaService(IFichaVisitaRepository repository, IAnexoService anexoService, IConfiguracaoSistemaRepository configuracaoSistemaRepository, IMotivoFiscalizacaoRepository motivoFiscalizacaoRepository) : base(repository)
        {
            this.repository = repository;
            this.anexoService = anexoService;
            this.configuracaoSistemaRepository = configuracaoSistemaRepository;
            this.motivoFiscalizacaoRepository = motivoFiscalizacaoRepository;
        }

        public FichaVisita Assinar(int responsavelFichaVisitaID, Anexo anexo, List<Firma> firmas, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var ficha = repository.ObterPorResponsavelFichaVisitaID(responsavelFichaVisitaID);

            if (ficha == null)
            {
                ficha = new FichaVisita();
                ficha.AdicionarQuebraDeRegra("Ficha de visita não encontrada!");
                return ficha;
            }
            ValidarFirmasAssinatura(ficha, firmas);
            if (!ficha.EhValido) return ficha;

            using (var transacao = new TransactionScope())
            {
                anexo.PreencherCamposNomeChavePrimariaTabela(typeof(ResponsavelFichaVisita).Name, responsavelFichaVisitaID);
                anexoService.Inserir(anexo, nomeBanco, usuarioLogado);

                if (!anexo.EhValido)
                {
                    ficha.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                    return ficha;
                }

                ficha.AssinarPorResponsavel(responsavelFichaVisitaID, anexo.SumarioAnexo.SumarioAnexoID, usuarioLogado.UsuarioID);

                if (!ficha.EhValido) return ficha;

                if (repository.Atualizar(ficha))
                {
                    ficha.AdicionarMensagemDeSucesso("Assinatura realizada com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    ficha.AdicionarQuebraDeRegra("Não foi possível ralizar a assinatura!");
                    transacao.Dispose();
                }
            }

            return ficha;
        }

        private void ValidarFirmasAssinatura(FichaVisita ficha, List<Firma> firmas)
        {
            var confiugracao = configuracaoSistemaRepository.ObterConfiguracaoAtiva();

            if (confiugracao == null)
            {
                ficha.AdicionarQuebraDeRegra("Não foi possível obter as configurações!");
                return;
            }

            if (confiugracao.TipoPublicacaoEnum != ETipoPublicacao.PRODUÇÃO) return;

            if (firmas.Any(x => x.Cpf == ficha.Fiscal.CpfCnpj)) return;
            ficha.AdicionarQuebraDeRegra($"Ficha de nº {ficha.FichaVisitaID} deve conter a assinatura do fiscal {ficha.Fiscal.Nome}!");

        }

        private FichaVisita ObterFichaVisita(int fichaVisitaID)
        {

            var ficha = repository.ObterPorID(fichaVisitaID);

            if (ficha == null)
            {
                ficha = new FichaVisita();
                ficha.AdicionarQuebraDeRegra("Ficha de visita não encontrada!");
            }

            return ficha;

        }
    }
}

