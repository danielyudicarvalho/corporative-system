namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Logic.Cadastro;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Linq;

    public class ContratanteFichaVisitaBusiness : BaseBusiness<FichaVisita>
    {
        private readonly IFichaVisitaRepository _repository;
        private readonly FichaVisitaBusiness _fichaVisitaBusiness;
        private readonly TelefoneBusiness _telefoneBusiness;
        private readonly EnderecoFiscalizacaoBusiness _enderecoFiscalizacaoBusiness;
        private readonly RestricaoBusiness _restricaoBusiness;
        private readonly ResponsavelFichaVisitaBusiness _responsavelFichaVisitaBusiness;

        public ContratanteFichaVisitaBusiness()
        {
            _repository = new FichaVisitaRepository();
            _fichaVisitaBusiness = new FichaVisitaBusiness();
            _telefoneBusiness = new TelefoneBusiness();
            _enderecoFiscalizacaoBusiness = new EnderecoFiscalizacaoBusiness();
            _restricaoBusiness = new RestricaoBusiness();
            _responsavelFichaVisitaBusiness = new ResponsavelFichaVisitaBusiness();
        }

        public void Passo2Contratante()
        {
            _fichaVisitaBusiness.PodeEditar(Entidade.FichaVisitaID); //Obter(Entidade.FichaVisitaID);
            if (!_fichaVisitaBusiness.EhValido)
            {
                AdicionarMensagens(_fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (!EstadoValido())
                return;

            var ficha = _fichaVisitaBusiness.Entidade;

            ficha.PessoaContratanteID = Entidade.PessoaContratanteID;
            ficha.CpfCnpjContratante = Entidade.CpfCnpjContratante;
            ficha.NomeContratante = Entidade.NomeContratante;
            ficha.EmailContratante = string.IsNullOrEmpty(Entidade.EmailContratante) ? null : Entidade.EmailContratante.ToLower();
            ficha.CepCaixaPostalContratante = Entidade.CepCaixaPostalContratante.RemoveMascara();
            ficha.CaixaPostalContratante = Entidade.CaixaPostalContratante;

            // atualiza as informações do responsavel caso exista
            ficha = _responsavelFichaVisitaBusiness.CarregarAtualizacaoInformacoesResponsavelIndicadoComoContratante(ficha);
            EhValido = _responsavelFichaVisitaBusiness.EhValido;
            if (!EhValido)
            {
                AdicionarMensagens(_responsavelFichaVisitaBusiness.ObterMensagens());
                return;
            }

            _fichaVisitaBusiness.Entidade = ficha;
            _fichaVisitaBusiness.AtualizarFichaVisita();

            if (_fichaVisitaBusiness.EhValido)
            {
                AdicionarMensagem("Dados do Contratante salvos com sucesso!", ETipoMensagem.SUCESSO);
                if (ficha.Responsaveis.Any(x => x.EhContratante))
                    AdicionarMensagem("Responsável indicado como contratante, na aba Responsável, também foi atualizado com sucesso!", ETipoMensagem.SUCESSO);
            }
            else
            {
                AdicionarMensagem("Não foi possível salvar os Dados do Contratante!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void InserirTelefoneContratante(int fichaVisitaID, Telefone telefone)
        {
            if (!_fichaVisitaBusiness.PodeEditar(fichaVisitaID))
            {
                AdicionarMensagens(_fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (telefone == null)
            {
                AdicionarMensagem("Informe um telefone para o Contratante!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            _fichaVisitaBusiness.Entidade.AdicionarTelefoneContratante(UsuarioLogado.UsuarioID, telefone);
            if (!_fichaVisitaBusiness.Entidade.EhValido)
            {
                AdicionarMensagens(_fichaVisitaBusiness.Entidade.ObterMensagens());
                EhValido = false;
                return;
            }

            _fichaVisitaBusiness.AtualizarFichaVisita();
            Entidade = _fichaVisitaBusiness.Entidade;

            if (_fichaVisitaBusiness.EhValido)
                AdicionarMensagem("Telefone do Contratante cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível cadastrar o Telefone do Contratante!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void RemoverTelefone(int telfoneID)
        {
            Entidade = _repository.Obter(x => x.TelefonesContratante.Any(u => u.TelefoneID == telfoneID));
            if (Entidade == null)
            {
                AdicionarMensagem("Ficha não encontrada ou Telefone já foi removido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            EhValido = _telefoneBusiness.Excluir(telfoneID, UsuarioLogado);

            if (EhValido)
                AdicionarMensagem("Telefone do Contratante removido com sucesso!", ETipoMensagem.SUCESSO);
            else
            {
                AdicionarMensagem("Não foi possível remover o Telefone do Contratante!", ETipoMensagem.ERRO);
                EhValido = false;
            }
        }

        public void InserirEnderecoContratante()
        {
            if (!Entidade.EnderecosContratante.Any())
            {
                AdicionarMensagem("Informe um Endereço para o Contratante!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
                return;
            }

            _enderecoFiscalizacaoBusiness.Entidade = Entidade.EnderecosContratante.First();
            _enderecoFiscalizacaoBusiness.InserirEnderecoFichaVisita(Entidade.FichaVisitaID);
            EhValido = _enderecoFiscalizacaoBusiness.EhValido;

            if (!EhValido)
            {
                AdicionarMensagens(_enderecoFiscalizacaoBusiness.ObterMensagens());
                return;
            }

            Entidade = _fichaVisitaBusiness.Obter(Entidade.FichaVisitaID);
            Entidade.EnderecosContratante.Add(_enderecoFiscalizacaoBusiness.Entidade);
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Endereço do Contratante cadastrado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível cadastrar o Endereço do Contratante!", ETipoMensagem.ERRO);
        }

        public void CopiarEnderecoProprietario(int fichaVisitaID)
        {
            var enderecos = _enderecoFiscalizacaoBusiness.CopiarEnderecoProprietarioParaContratante(fichaVisitaID);
            AdicionarMensagens(_enderecoFiscalizacaoBusiness.ObterMensagens());
            EhValido = _enderecoFiscalizacaoBusiness.EhValido;
            if (!EhValido || !enderecos.Any()) return;

            Entidade = _fichaVisitaBusiness.Obter(fichaVisitaID);
            Entidade.EnderecosContratante = Entidade.EnderecosContratante.Union(enderecos).ToList();
            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Endereço do proprietário copiado com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível copiar o endereço do proprietário!", ETipoMensagem.ERRO);
        }

        public void CopiarDadosDoProprietario(int fichaVisitaID)
        {
            Entidade = _fichaVisitaBusiness.Obter(fichaVisitaID);

            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Ficha não encontrada!");
                return;
            }

            Entidade.CopiarDadosDoProprietarioParaContratante(UsuarioLogado.UsuarioID);
            AdicionarMensagens(Entidade.ObterMensagens());

            if (!Entidade.EhValido)
            {
                EhValido = false;
                return;
            }

            var enderecos = _enderecoFiscalizacaoBusiness.CopiarEnderecoProprietarioParaContratante(fichaVisitaID);
            AdicionarMensagens(_enderecoFiscalizacaoBusiness.ObterMensagens());
            if (_enderecoFiscalizacaoBusiness.EhValido && enderecos.Any())
                Entidade.EnderecosContratante = Entidade.EnderecosContratante.Union(enderecos).ToList();

            EhValido = _repository.Atualizar(Entidade);

            if (EhValido)
                AdicionarMensagem("Dados do proprietário copiados com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível copiar os dados do proprietário!", ETipoMensagem.ERRO);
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
            if (!string.IsNullOrEmpty(Entidade.CaixaPostalContratante) && string.IsNullOrEmpty(Entidade.CepCaixaPostalContratante))
            {
                AdicionarMensagem("Quando informar o Número da caixa postal, o CEP é obrigatório!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(Entidade.CaixaPostalContratante) && !string.IsNullOrEmpty(Entidade.CepCaixaPostalContratante))
            {
                AdicionarMensagem("Quando informar o CEP da caixa postal, o Número é obrigatório!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!string.IsNullOrEmpty(Entidade.CaixaPostalContratante) && Entidade.CaixaPostalContratante.Length > 10)
            {
                AdicionarMensagem("O Número da caixa postal não pode conter mais do que 10 Caracteres!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            Entidade.CpfCnpjContratante = Entidade.CpfCnpjContratante.RemoveMascara();
            if (!string.IsNullOrEmpty(Entidade.CpfCnpjContratante) && !Funcoes.ValidarCpfCnpj(Entidade.CpfCnpjContratante))
            {
                AdicionarMensagem("CPF/CNPJ informado inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (!string.IsNullOrEmpty(Entidade.EmailContratante) && !Entidade.EmailContratante.ValidaEmail())
            {
                AdicionarMensagem("Email informado inválido!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            return EhValido;
        }

        public void EstadoValidoContratante(FichaVisita fichaVisita)
        {
            if (!fichaVisita.Responsaveis.Any(x => x.EhContratante))
                return;

            if (string.IsNullOrEmpty(fichaVisita.CpfCnpjContratante))
            {
                AdicionarMensagem("Aba Dados do Contratante: Informe o CPF/CNPJ do Contratante!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (string.IsNullOrEmpty(fichaVisita.NomeContratante))
            {
                AdicionarMensagem("Aba Dados do Contratante: Informe o Nome do Contratante!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            var temCaixaPostal = !string.IsNullOrEmpty(fichaVisita.CepCaixaPostalContratante) || !string.IsNullOrEmpty(fichaVisita.CaixaPostalContratante);
            var temEndereco = fichaVisita.EnderecosContratante.Any();
            if (temCaixaPostal && temEndereco)
            {
                AdicionarMensagem("Aba Dados do Contratante: Informe somente um deles: Caixa Postal ou Endereço!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
            else if (!temCaixaPostal && !temEndereco)
            {
                AdicionarMensagem("Aba Dados do Contratante: Informe o endereço! Informe somente um deles: Caixa Postal ou Endereço.", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (_restricaoBusiness.TemRestricao(ETipoRestricao.Decisão_Judicial________Impede_Fiscalização, fichaVisita.CpfCnpjContratante))
            {
                AdicionarMensagem($"O contratante {fichaVisita.CpfCnpjContratante.FormatarIeCpfCnpj()} - {fichaVisita.NomeContratante} possui restrição (Mandado de Segurança), logo a Ficha de Visita não pode ser CONCLUÍDA devendo então ser ARQUIVADA!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }

            if (_restricaoBusiness.TemRestricao(ETipoRestricao.Decisão_de_Câmara________Impede_Fiscalização, fichaVisita.CpfCnpjContratante))
            {
                AdicionarMensagem($"O contratante {fichaVisita.CpfCnpjContratante.FormatarIeCpfCnpj()} - {fichaVisita.NomeContratante} possui restrição (Decisão de Câmara), logo a Ficha de Visita não pode ser CONCLUÍDA devendo então ser ARQUIVADA!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                EhValido = false;
            }
        }

        public EnderecoFiscalizacao ObterEnderecoContratante(string cpfCnpj)
        {
            return _repository.ObterEnderecoContratante(cpfCnpj);
        }
    }
}