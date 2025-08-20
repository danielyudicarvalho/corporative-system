namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.Cadastro;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;
    public class ObraServicoFichaVisitaBusiness : BaseBusiness<FichaVisita>
    {
        private readonly IFichaVisitaRepository _repository;
        private readonly FichaVisitaBusiness _fichaVisitaBusiness;
        private readonly EnderecoFiscalizacaoBusiness _enderecoFiscalizacaoBusiness;
        private readonly FichaVisitaCedulaRuralItemBusiness _cedulaRuralItemBusiness;
        private readonly ICoordenadaGeograficaRepository _coordenadaGeograficaRepository;

        public ObraServicoFichaVisitaBusiness()
        {
            _repository = new FichaVisitaRepository();
            _fichaVisitaBusiness = new FichaVisitaBusiness();
            _enderecoFiscalizacaoBusiness = new EnderecoFiscalizacaoBusiness();
            _cedulaRuralItemBusiness = new FichaVisitaCedulaRuralItemBusiness();
            _coordenadaGeograficaRepository = new CoordenadaGeograficaRepository();
        }

        public void Salvar()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Obrigatório informar os Dados da Obra/Serviço!");
                return;
            }

            if (!_fichaVisitaBusiness.PodeEditar(Entidade.FichaVisitaID))
            {
                AdicionarQuebrasDeRegra(_fichaVisitaBusiness.ObterMensagens());
                return;
            }

            _fichaVisitaBusiness.Entidade.DataVisita = Entidade.DataVisita;
            _fichaVisitaBusiness.Entidade.TipoLocalMotivoFiscalizacaoID = Entidade.TipoLocalMotivoFiscalizacaoID;
            _fichaVisitaBusiness.Entidade.EhPropriedadeRural = Entidade.EhPropriedadeRural;
            _fichaVisitaBusiness.Entidade.Observacao = Entidade.Observacao;

            using (var transacao = new TransactionScope())
            {
                AtribuirValoresPropriedadeRural(_fichaVisitaBusiness.Entidade, Entidade);
                AtribuirValoresDeAcordoComTipoLocal(_fichaVisitaBusiness.Entidade, Entidade);

                if (EhValido && _repository.Atualizar(_fichaVisitaBusiness.Entidade))
                    transacao.Complete();
                else
                    EhValido = false;
            }

            Entidade = _fichaVisitaBusiness.Entidade;
            if (EhValido)
                AdicionarMensagemDeSucesso("Dados da Obra/Serviço salvos com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível salvar os dados da Obra/Serviço!");
        }

        public void CopiarEnderecoProprietario(int fichaVisitaID)
        {
            var enderecos = _enderecoFiscalizacaoBusiness.CopiarEnderecoProprietarioParaObraServico(fichaVisitaID);
            AdicionarMensagens(_enderecoFiscalizacaoBusiness.ObterMensagens());
            EhValido = _enderecoFiscalizacaoBusiness.EhValido;
            if (!EhValido || !enderecos.Any()) return;

            Entidade = _fichaVisitaBusiness.Obter(fichaVisitaID);
            Entidade.EnderecosObraServico = Entidade.EnderecosObraServico.Union(enderecos).ToList();
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagemDeSucesso("Endereço do proprietário copiado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível copiar o endereço do proprietário!");
        }

        public void AdicionarEnderecoDadosObraServico(int fichaVisitaID, EnderecoFiscalizacao enderecoFiscalizacao)
        {
            if (enderecoFiscalizacao == null)
            {
                AdicionarQuebraDeRegra("Informe o endereço!");
                return;
            }

            _enderecoFiscalizacaoBusiness.Entidade = enderecoFiscalizacao;
            _enderecoFiscalizacaoBusiness.InserirEnderecoFichaVisita(fichaVisitaID);
            EhValido = _enderecoFiscalizacaoBusiness.EhValido;

            if (!EhValido)
            {
                AdicionarMensagens(_enderecoFiscalizacaoBusiness.ObterMensagens());
                return;
            }

            Entidade = _fichaVisitaBusiness.Obter(fichaVisitaID);
            Entidade.EnderecosObraServico.Add(_enderecoFiscalizacaoBusiness.Entidade);
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagemDeSucesso("Endereço adicionado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível adicionar o endereço!");
        }

        public override void ConsultarPaginacao()
        {
            throw new System.NotImplementedException();
        }

        protected override void PrepararParametrosDaConsulta()
        {
            throw new System.NotImplementedException();
        }

        protected override int ContarPaginacao()
        {
            throw new System.NotImplementedException();
        }

        protected override bool EstadoValido()
        {
            throw new System.NotImplementedException();
        }

        public void EstadoValidoObraServico(FichaVisita fichaVisita)
        {
            if (fichaVisita == null)
            {
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe os Dados da Obra/Serviço!");
                return;
            }

            if (!fichaVisita.DataVisita.HasValue)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe a Data da Visita!");
            else if (fichaVisita.DataVisita.Value.Date > Today)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: A Data da Visita não pode ser maior que o dia de hoje!");

            if (!fichaVisita.TipoLocalMotivoFiscalizacaoID.HasValue)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o Tipo do Local!");

            fichaVisita.ValidarPeriodoSafra();
            if (!fichaVisita.EhValido) AdicionarQuebrasDeRegra(fichaVisita.ObterMensagens());

            EstadoValidoObraServicoPropriedadeRural(fichaVisita);
            EstadoValidoObraServicoCartorio(fichaVisita);

            // validacao de endereco do dados da obra/servico, somente validar se não informar endereço da propriedade rural
            if (string.IsNullOrWhiteSpace(fichaVisita.EnderecoPropriedadeRural) && !fichaVisita.EnderecosObraServico.Any())
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe ao menos um endereço da Obra/Serviço!");

            foreach (var endereco in fichaVisita.EnderecosObraServico)
            {
                _enderecoFiscalizacaoBusiness.EhValido = true;
                _enderecoFiscalizacaoBusiness.Entidade = endereco;
                _enderecoFiscalizacaoBusiness.Validar();

                if (!_enderecoFiscalizacaoBusiness.EhValido)
                {
                    EhValido = false;
                    _enderecoFiscalizacaoBusiness.ObterMensagens().ForEach(mensagem => AdicionarMensagem($"Aba Dados da Obra/Serviço: {mensagem.Texto}", mensagem.Tipo));
                }
            }
        }

        private void AtribuirValoresPropriedadeRural(FichaVisita fichaVisitaBanco, FichaVisita fichaVisitaTela)
        {
            if (!(fichaVisitaBanco.EhPropriedadeRural ?? false))
            {
                fichaVisitaBanco.LimparCamposPropriedadeRural();
                return;
            }

            fichaVisitaBanco.EditarPropriedadeRural(fichaVisitaTela);

            if (fichaVisitaTela.CoordenadaGeograficaPropriedadeRural == null)
            {
                if (!fichaVisitaBanco.CoordenadaGeograficaPropriedadeRuralID.HasValue) return;

                _coordenadaGeograficaRepository.Remover(_coordenadaGeograficaRepository.ObterPorID(fichaVisitaBanco.CoordenadaGeograficaPropriedadeRuralID.Value));
                fichaVisitaBanco.CoordenadaGeograficaPropriedadeRuralID = null;
                return;
            }

            if (!fichaVisitaBanco.CoordenadaGeograficaPropriedadeRuralID.HasValue)
            {
                fichaVisitaBanco.CoordenadaGeograficaPropriedadeRural = fichaVisitaTela.CoordenadaGeograficaPropriedadeRural;
                return;
            }

            fichaVisitaBanco.CoordenadaGeograficaPropriedadeRural.TipoPosicaoGeograficaLatitudeValorID = fichaVisitaTela.CoordenadaGeograficaPropriedadeRural.TipoPosicaoGeograficaLatitudeValorID;
            fichaVisitaBanco.CoordenadaGeograficaPropriedadeRural.TipoPosicaoGeograficaLongitudeValorID = fichaVisitaTela.CoordenadaGeograficaPropriedadeRural.TipoPosicaoGeograficaLongitudeValorID;
            fichaVisitaBanco.CoordenadaGeograficaPropriedadeRural.Atualizar(fichaVisitaTela.CoordenadaGeograficaPropriedadeRural);
        }
        private void AtribuirValoresDeAcordoComTipoLocal(FichaVisita fichaVisitaBanco, FichaVisita fichaVisitaTela)
        {

            fichaVisitaBanco.AtribuirValoresDeAcordoComTipoLocal(fichaVisitaTela);

            if (fichaVisitaBanco.TipoLocalMotivoFiscalizacaoID == ETipoLocalObraServico.Cartório.ToInt32()) return;

            _cedulaRuralItemBusiness.UsuarioLogado = UsuarioLogado;
            fichaVisitaBanco.ItensCedulaRural.ToList().ForEach(icr =>
            {
                _cedulaRuralItemBusiness.Entidade = icr;
                _cedulaRuralItemBusiness.Remover();
                if (_cedulaRuralItemBusiness.EhValido) return;

                AdicionarQuebrasDeRegra(_cedulaRuralItemBusiness.ObterMensagens());
            });

        }
        private void EstadoValidoObraServicoPropriedadeRural(FichaVisita fichaVisita)
        {
            if (!(fichaVisita.EhPropriedadeRural ?? false)) return;

            if (string.IsNullOrWhiteSpace(fichaVisita.NomePropriedadeRural))
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o nome da propriedade rural!");

            var temEnderecoPropriedadeRural = !string.IsNullOrWhiteSpace(fichaVisita.EnderecoPropriedadeRural);
            var temEnderecoObraServico = fichaVisita.EnderecosObraServico.Any();

            if (temEnderecoPropriedadeRural && !fichaVisita.PropriedadeRuralMunicipioID.HasValue)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o município da propriedade rural!");

            if (temEnderecoPropriedadeRural && temEnderecoObraServico)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Para propriedade rural, informe somente um dos endereços: 'endereço propriedade rural' ou 'endereços obra/serviço'");
            else if (!temEnderecoPropriedadeRural && !temEnderecoObraServico)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o endereço! Para propriedade rural, informe somente um dos endereços: 'endereço propriedade rural' ou 'endereços obra/serviço'");

            fichaVisita.CoordenadaGeograficaPropriedadeRural?.EstadoValido();
            if (!fichaVisita.CoordenadaGeograficaPropriedadeRuralID.HasValue || fichaVisita.CoordenadaGeograficaPropriedadeRural.EhValido) return;

            AdicionarQuebrasDeRegra(fichaVisita.CoordenadaGeograficaPropriedadeRural.ObterMensagens());
        }
        private void EstadoValidoObraServicoCartorio(FichaVisita fichaVisita)
        {
            const decimal _valorMinimoParaCedulaRurla = 1000;

            if (fichaVisita.TipoLocalMotivoFiscalizacaoID != (int)ETipoLocalObraServico.Cartório) return;

            if (string.IsNullOrWhiteSpace(fichaVisita.CartorioNumeroCedulaRural))
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o número da cédula rural!");

            if (fichaVisita.CartorioValorCedulaRural <= 0)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o valor da cédula rural!");
            else if (fichaVisita.CartorioValorCedulaRural < _valorMinimoParaCedulaRurla)
                AdicionarQuebraDeRegra($"Aba Dados da Obra/Serviço: O valor da cédula rural não pode ser menor que {_valorMinimoParaCedulaRurla:C}!");

            if (string.IsNullOrWhiteSpace(fichaVisita.CartorioNomeLocal))
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o nome do local!");

            if (string.IsNullOrWhiteSpace(fichaVisita.CartorioNomeCartorio))
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o nome do cartório!");

            if (!fichaVisita.CartorioMunicipioID.HasValue)
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe o município do cartório!");

            if (!fichaVisita.ItensCedulaRural.Any())
            {
                AdicionarQuebraDeRegra("Aba Dados da Obra/Serviço: Informe ao menos um item da cédula rural!");
                return;
            }

            foreach (var item in fichaVisita.ItensCedulaRural)
            {
                _cedulaRuralItemBusiness.EhValido = true;
                _cedulaRuralItemBusiness.Entidade = item;
                _cedulaRuralItemBusiness.Validar();
                AdicionarMensagens(_cedulaRuralItemBusiness.ObterMensagens());

                if (EhValido) EhValido = _cedulaRuralItemBusiness.EhValido;
            }
        }
    }
}