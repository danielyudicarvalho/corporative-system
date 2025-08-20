namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Logic.Cadastro;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Linq;

    public class ProprietarioFichaVisitaBusiness : BaseBusiness<FichaVisita>
    {
        private readonly FichaVisitaBusiness _fichaVisitaBusiness;
        private readonly TelefoneBusiness _telefoneBusiness;
        private readonly EnderecoFiscalizacaoBusiness _enderecoFiscalizacaoBusiness;
        private readonly IFichaVisitaRepository _repository;

        public ProprietarioFichaVisitaBusiness()
        {
            _fichaVisitaBusiness = new FichaVisitaBusiness();
            _telefoneBusiness = new TelefoneBusiness();
            _enderecoFiscalizacaoBusiness = new EnderecoFiscalizacaoBusiness();
            _repository = new FichaVisitaRepository();
        }

        public void Passo1Proprietario()
        {

            if (!_fichaVisitaBusiness.PodeEditar(Entidade.FichaVisitaID))
            {
                AdicionarMensagens(_fichaVisitaBusiness.ObterMensagens());
                EhValido = false;
                return;
            }

            if (!EstadoValido()) return;

            _fichaVisitaBusiness.Entidade.PessoaProprietarioID = Entidade.PessoaProprietarioID;
            _fichaVisitaBusiness.Entidade.CpfCnpjProprietario = Entidade.CpfCnpjProprietario;
            _fichaVisitaBusiness.Entidade.NomeProprietario = Entidade.NomeProprietario;
            _fichaVisitaBusiness.Entidade.Email = Entidade.Email;
            _fichaVisitaBusiness.Entidade.CepCaixaPostalProprietario = Entidade.CepCaixaPostalProprietario.RemoveMascara();
            _fichaVisitaBusiness.Entidade.CaixaPostalProprietario = Entidade.CaixaPostalProprietario;

            _fichaVisitaBusiness.AtualizarFichaVisita();

            Entidade = _fichaVisitaBusiness.Entidade;

            if (_fichaVisitaBusiness.EhValido)
                AdicionarMensagem("Dados do Proprietário salvos com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível salvar os Dados do Proprietário!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void InserirTelefoneProprietario(int fichaVisitaID, Telefone telefone)
        {
            if (!_fichaVisitaBusiness.PodeEditar(fichaVisitaID))
            {
                AdicionarMensagens(_fichaVisitaBusiness.ObterMensagens());
                EhValido = false;
                return;
            }

            if (telefone == null)
            {
                AdicionarMensagem("Informe um telefone para o Proprietário!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            _fichaVisitaBusiness.Entidade.AdicionarTelefoneProprietario(UsuarioLogado.UsuarioID, telefone);
            if (!_fichaVisitaBusiness.Entidade.EhValido)
            {
                AdicionarMensagens(_fichaVisitaBusiness.Entidade.ObterMensagens());
                EhValido = false;
                return;
            }

            _fichaVisitaBusiness.AtualizarFichaVisita();
            Entidade = _fichaVisitaBusiness.Entidade;

            if (_fichaVisitaBusiness.EhValido)
                AdicionarMensagem("Telefone do Proprietário cadastrado com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o Telefone do Proprietário!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void RemoverTelefone(int telfoneID)
        {
            Entidade = _repository.Obter(x => x.TelefonesProprietario.Any(u => u.TelefoneID == telfoneID));
            if (Entidade == null)
            {
                AdicionarMensagem("Ficha não encontrada ou Telefone já foi removido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            EhValido = _telefoneBusiness.Excluir(telfoneID, UsuarioLogado);

            if (EhValido)
                AdicionarMensagem("Telefone do Proprietário removido com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível remover o Telefone do Proprietário!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void InserirEnderecoProprietario()
        {
            if (!Entidade.EnderecosProprietario.Any())
            {
                AdicionarMensagem("Informe um Endereço para o Proprietário!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            _enderecoFiscalizacaoBusiness.Entidade = Entidade.EnderecosProprietario.First();
            _enderecoFiscalizacaoBusiness.Validar();

            if (!_enderecoFiscalizacaoBusiness.EhValido)
            {
                EhValido = false;
                AdicionarMensagens(_enderecoFiscalizacaoBusiness.ObterMensagens());
                return;
            }

            if (!_fichaVisitaBusiness.PodeEditar(Entidade.FichaVisitaID))
            {
                AdicionarMensagens(_fichaVisitaBusiness.ObterMensagens());
                EhValido = false;
                return;
            }

            _fichaVisitaBusiness.Entidade.EnderecosProprietario.Add(_enderecoFiscalizacaoBusiness.Entidade);
            _fichaVisitaBusiness.AtualizarFichaVisita();

            if (_fichaVisitaBusiness.EhValido)
                AdicionarMensagem("Endereço do Proprietário cadastrado com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o Endereço do Proprietário!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void RemoverEnderecoProprietario(int enderecoFichaVisitaID)
        {
            Entidade = _repository.Obter(x => x.EnderecosProprietario.Any(u => u.EnderecoFiscalizacaoID == enderecoFichaVisitaID));
            if (Entidade == null)
            {
                AdicionarMensagem("Ficha não encontrada ou Endereço já foi removido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            _enderecoFiscalizacaoBusiness.Entidade =
                Entidade.EnderecosProprietario.First(x => x.EnderecoFiscalizacaoID == enderecoFichaVisitaID);
            _enderecoFiscalizacaoBusiness.Remover();

            EhValido = _enderecoFiscalizacaoBusiness.EhValido;

            if (EhValido)
                AdicionarMensagem("Endereço do Proprietário removido com sucesso.", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível remover o Endereço do Proprietário!", ETipoMensagem.ERRO);
                EhValido = false;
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
            if (!string.IsNullOrEmpty(Entidade.CaixaPostalProprietario) && string.IsNullOrEmpty(Entidade.CepCaixaPostalProprietario))
            {
                AdicionarMensagem("Quando informar o Número da caixa postal, o CEP é obrigatório!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.CaixaPostalProprietario) && !string.IsNullOrEmpty(Entidade.CepCaixaPostalProprietario))
            {
                AdicionarMensagem("Quando informar o CEP da caixa postal, o Número é obrigatório!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!string.IsNullOrEmpty(Entidade.CaixaPostalProprietario) && Entidade.CaixaPostalProprietario.Length > 10)
            {
                AdicionarMensagem("O Número da caixa postal não pode conter mais do que 10 Caracteres!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            Entidade.CpfCnpjProprietario = Entidade.CpfCnpjProprietario.RemoveMascara();
            if (!string.IsNullOrEmpty(Entidade.CpfCnpjProprietario) && !Funcoes.ValidarCpfCnpj(Entidade.CpfCnpjProprietario))
            {
                AdicionarMensagem("CPF/CNPJ informado inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!string.IsNullOrEmpty(Entidade.Email) && !Entidade.Email.ValidaEmail())
            {
                AdicionarMensagem("Email informado inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public void EstadoValidoProprietario(FichaVisita fichaVisita)
        {
            if (string.IsNullOrEmpty(fichaVisita.NomeProprietario))
            {
                AdicionarMensagem("Aba Dados do Proprietário: Informe o Nome do Proprietário!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            var temCaixaPostal = !string.IsNullOrEmpty(fichaVisita.CepCaixaPostalProprietario) || !string.IsNullOrEmpty(fichaVisita.CaixaPostalProprietario);
            var temEndereco = fichaVisita.EnderecosProprietario.Any();

            if (temCaixaPostal)
            {
                if (!string.IsNullOrEmpty(fichaVisita.CaixaPostalProprietario) && string.IsNullOrEmpty(fichaVisita.CepCaixaPostalProprietario))
                {
                    AdicionarMensagem("Aba Dados do Proprietário:Quando informar o Número da caixa postal, o CEP é obrigatório!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }

                if (string.IsNullOrEmpty(fichaVisita.CaixaPostalProprietario) && !string.IsNullOrEmpty(fichaVisita.CepCaixaPostalProprietario))
                {
                    AdicionarMensagem("Aba Dados do Proprietário:Quando informar o CEP da caixa postal, o Número é obrigatório!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                    EhValido = false;
                }
            }

            if (temCaixaPostal && temEndereco)
            {
                AdicionarMensagem("Aba Dados do Proprietário: Informe somente um deles: Caixa Postal ou Endereço!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else if (!temCaixaPostal && !temEndereco)
            {
                AdicionarMensagem("Aba Dados do Proprietário: Informe o endereço! Informe somente um deles: Caixa Postal ou Endereço.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }

        public void CopiarDadosDoContratante(int fichaVisitaID)
        {
            Entidade = _fichaVisitaBusiness.Obter(fichaVisitaID);

            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Ficha não encontrada!");
                return;
            }

            Entidade.CopiarDadosDoContratanteParaProprietario(UsuarioLogado.UsuarioID);
            AdicionarMensagens(Entidade.ObterMensagens());

            if (!Entidade.EhValido)
            {
                EhValido = false;
                return;
            }

            var enderecos = _enderecoFiscalizacaoBusiness.CopiarEnderecoContratanteParaProprietario(fichaVisitaID);
            AdicionarMensagens(_enderecoFiscalizacaoBusiness.ObterMensagens());
            if (_enderecoFiscalizacaoBusiness.EhValido && enderecos.Any())
                Entidade.EnderecosProprietario = Entidade.EnderecosProprietario.Union(enderecos).ToList();

            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Dados do contratante copiados com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível copiar os dados do contratante!", ETipoMensagem.ERRO);
        }

        public EnderecoFiscalizacao ObterEnderecoProprietario(string cpfCnpj)
        {
            return _repository.ObterEnderecoProprietario(cpfCnpj);
        }
    }
}