namespace Domain.Logic.Services.Postagem
{
    using Domain.Architecture;
    using Domain.Logic.Entities.Autenticacao;
    using Domain.Logic.Entities.Cadastro.Arquivo;
    using Domain.Logic.Entities.Postagem;
    using Domain.Logic.Interfaces.Repository.Modules.Fiscalizacao.Auto;
    using Domain.Logic.Interfaces.Repository.Modules.Postagem;
    using Domain.Logic.Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Domain.Logic.Interfaces.Service.Modules.Postagem;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;

    public class PublicacaoDiarioOficialService : BaseService<PublicacaoDiarioOficial>, IPublicacaoDiarioOficialService
    {
        private readonly IPublicacaoDiarioOficialRepository repository;
        private readonly IAnexoService anexoService;
        private readonly IAutoInfracaoRepository autoInfracaoRepository;

        public PublicacaoDiarioOficialService(IPublicacaoDiarioOficialRepository repository, IAnexoService anexoService, IAutoInfracaoRepository autoInfracaoRepository) : base(repository) 
        {
            this.repository = repository;
            this.anexoService = anexoService;
            this.autoInfracaoRepository = autoInfracaoRepository;
        }

        public PublicacaoDiarioOficial Inserir(PublicacaoDiarioOficial publicacaoDiarioOficial, Anexo anexoPublicacao, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {
            publicacaoDiarioOficial = new PublicacaoDiarioOficial(publicacaoDiarioOficial, usuarioLogado.UsuarioID);
            
            if(!publicacaoDiarioOficial.EstadoValido())
                return publicacaoDiarioOficial;


            using (var ts = new TransactionScope())
            {

                if (repository.Inserir(publicacaoDiarioOficial))
                    publicacaoDiarioOficial = SalvarAnexoPublicacao(publicacaoDiarioOficial, anexoPublicacao, nomeDoBancoArquivoAtivo, usuarioLogado);
                else
                    publicacaoDiarioOficial.AdicionarQuebraDeRegra("Não foi possível inserir a publicação em diário oficial!");

                if (publicacaoDiarioOficial.EhValido)
                {
                    publicacaoDiarioOficial.AdicionarMensagemDeSucesso("Publicação em diário oficial salva com sucesso!");
                    ts.Complete();
                }
                else
                    ts.Dispose();
            }

            return publicacaoDiarioOficial;
        }

        public PublicacaoDiarioOficial ObterParaVincularAutoDeInfracao(int publicacaoDiarioOficialID)
        {
            var publicacao = repository.ObterPorID(publicacaoDiarioOficialID);
            if (publicacao == null)
            {
                publicacao = new PublicacaoDiarioOficial();
                publicacao.AdicionarQuebraDeRegra("Publicação em diário oficial não encontrada!");
                return publicacao;
            }

            publicacao.VerificaSePodeVincularAutoDeInfracao();

            return publicacao;
        }

        public PublicacaoDiarioOficial VincularAutoDeInfracao(int publicacaoDiarioOficialID, List<int> autosIDs, UsuarioLogado usuarioLogado)
        {
            var publicacao = ObterParaVincularAutoDeInfracao(publicacaoDiarioOficialID);

            if(!publicacao.EhValido) return publicacao;

            if(autosIDs == null || !autosIDs.Any())
            {
                publicacao.AdicionarQuebraDeRegra("Informe ao menos um auto de infração!");
                return publicacao; 
            }

            foreach (var id in autosIDs)
            {
                var auto = autoInfracaoRepository.ObterPorID(id);

                if (auto == null) 
                {
                    publicacao.AdicionarQuebraDeRegra("Auto de infração não encontrado!");
                    return publicacao;
                }

                publicacao.AdicionarAutoDeInfracao(auto, usuarioLogado.UsuarioID);
            }

            if(!publicacao.EhValido) return publicacao;

            if (repository.Atualizar(publicacao))
                publicacao.AdicionarMensagemDeSucesso("Auto(s) de infração vinculado(s) com sucesso!");
            else
                publicacao.AdicionarQuebraDeRegra("Não foi possível vincular o(s) auto(s) de infração!");


            return publicacao;
        }

        private PublicacaoDiarioOficial SalvarAnexoPublicacao(PublicacaoDiarioOficial publicacaoDiarioOficial, Anexo anexo, string nomeDoBancoArquivoAtivo, UsuarioLogado usuarioLogado)
        {

            if (anexo.Arquivo == null || anexo.Arquivo.Length <= 0) 
            {
                publicacaoDiarioOficial.AdicionarQuebraDeRegra("Informe o anexo da publicação!");
                return publicacaoDiarioOficial;
            }

            anexo.PreencherCamposNomeChavePrimariaTabela(typeof(PublicacaoDiarioOficial).FullName, publicacaoDiarioOficial.PublicacaoDiarioOficialID);
            anexoService.Inserir(anexo, nomeDoBancoArquivoAtivo, usuarioLogado);

            if (anexo.EhValido)
            {
                publicacaoDiarioOficial.SumarioAnexoID = anexo.SumarioAnexo.SumarioAnexoID;
                publicacaoDiarioOficial.EhValido = repository.Atualizar(publicacaoDiarioOficial);
                return publicacaoDiarioOficial;
            }
            
            publicacaoDiarioOficial.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
            return publicacaoDiarioOficial;
        }
    }
}
