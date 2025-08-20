namespace Domain.Logic.Services.Reuniao.Convocacao
{
    using Architecture;
    using Entities.Autenticacao;
    using Entities.Cadastro.Arquivo;
    using Entities.Reuniao.Convocacao;
    using Interfaces.Repository.Modules.Reuniao.Convocacao;
    using Interfaces.Service.Modules.Cadastro.Arquivo.Anexo;
    using Interfaces.Service.Modules.Reuniao.Convocacao;
    using System;
    using System.Linq;
    using System.Transactions;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Autenticacao;

    public class ParticipanteReuniaoConvocacaoService : BaseService<ReuniaoConvocacao>, IParticipanteReuniaoConvocacaoService
    {
        private new readonly IReuniaoConvocacaoRepository _repository;
        private readonly IAnexoService _anexoService;

        public ParticipanteReuniaoConvocacaoService(IReuniaoConvocacaoRepository repository, IAnexoService anexoService) : base(repository)
        {
            _repository = repository;
            _anexoService = anexoService;
        }

        public ReuniaoConvocacao RegistrarLeitura(Guid id, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorConvocadoID(id);
            if (!convocacao.EhValido) return convocacao;

            convocacao.RegistrarLeitura(id, usuarioLogado.UsuarioID);
            if (!convocacao.EhValido) return convocacao;

            if (_repository.Atualizar(convocacao))
                convocacao.AdicionarMensagemDeSucesso("Leitura registrada!");
            else
                convocacao.AdicionarQuebraDeRegra("Não foi possível registar a leitura!");

            return convocacao;
        }

        public ReuniaoConvocacao RegistrarPresenca(Guid id, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorConvocadoID(id);
            if (!convocacao.EhValido) return convocacao;

            ValidarUsuarioPodeInteragir(id, convocacao, usuarioLogado);

            if (!convocacao.EhValido) return convocacao;

            convocacao.RegistrarPresenca(id, usuarioLogado.UsuarioID);
            if (!convocacao.EhValido) return convocacao;

            if (_repository.Atualizar(convocacao))
                convocacao.AdicionarMensagemDeSucesso("Presença registrada!");
            else
                convocacao.AdicionarQuebraDeRegra("Não foi possível registar a presença!");

            return convocacao;
        }

        public ReuniaoConvocacao RegistrarAusencia(Guid id, string justificativa, Anexo anexo, string nomeBanco, UsuarioLogado usuarioLogado)
        {
            var convocacao = ObterPorConvocadoID(id);
            
            if (!convocacao.EhValido) return convocacao;

            ValidarUsuarioPodeInteragir(id,convocacao,usuarioLogado);

            if (!convocacao.EhValido) return convocacao;

            using (var transacao = new TransactionScope())
            {
                if (anexo != null)
                {
                    anexo.PreencherCamposNomeChavePrimariaTabela(typeof(ReuniaoConvocado).FullName, convocacao.ObterConvocadoPorId(id).ReuniaoConvocadoID);
                    _anexoService.Inserir(anexo, nomeBanco, usuarioLogado);
                    if (!anexo.EhValido)
                    {
                        convocacao.AdicionarQuebrasDeRegra(anexo.ObterMensagens());
                        return convocacao;
                    }
                }

                convocacao.RegistrarAusencia(id, justificativa, anexo?.SumarioAnexo, usuarioLogado.UsuarioID);
                if (!convocacao.EhValido) return convocacao;

                if (_repository.Atualizar(convocacao))
                {
                    convocacao.AdicionarMensagemDeSucesso("Ausência registrada!");
                    transacao.Complete();
                }
                else
                {
                    convocacao.AdicionarQuebraDeRegra("Não foi possível registar a ausência!");
                    transacao.Complete();
                }
            }

            return convocacao;
        }

        private ReuniaoConvocacao ObterPorConvocadoID(Guid id)
        {
            var convocacao = _repository.ObterPorConvocadoID(id);

            if (convocacao != null) return convocacao;

            convocacao = new ReuniaoConvocacao();
            convocacao.AdicionarQuebraDeRegra("Convocação não encontrada!");
            return convocacao;
        }


        private void ValidarUsuarioPodeInteragir(Guid id,ReuniaoConvocacao convocacao, UsuarioLogado usuarioLogado)
        {
            if(usuarioLogado.UsuarioID == EUsuario.SISTEMA.ToInt32()) return;


            var convocado = convocacao.ObterConvocadoPorId(id);

            if (convocado == null) 
            {
                convocacao.AdicionarQuebraDeRegra("Convocado não encontrado!");
                return;
            }

            if(usuarioLogado.EhFuncionarioDoCrea && (!convocado.PessoaFisicaID.HasValue || !convocado.PessoaFisica.Usuarios.Any())) return;

            if (convocado.PessoaFisicaID != usuarioLogado.PessoaID)
                convocacao.AdicionarQuebraDeRegra("Você não tem permissão para interagir com a convocação!");
        }


    }
}