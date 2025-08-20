namespace Business.Logic.Fiscalizacao.FichaVisita
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Cadastro;
    using Domain.Logic.ConstantTypes.Fiscalizacao;
    using Domain.Logic.Entities.Cadastro;
    using Domain.Logic.Entities.Cadastro.PF.Profissional;
    using Domain.Logic.Entities.Cadastro.PJ.Empresa;
    using Domain.Logic.Entities.Fiscalizacao;
    using Domain.Logic.Entities.Fiscalizacao.FichaVisita;
    using Galera;
    using Logic.Cadastro;
    using Logic.Cadastro.EmpresaSistema;
    using Logic.Cadastro.ProfissionalSistema;
    using Repository.Logic.Modules.Art;
    using Repository.Logic.Modules.Fiscalizacao.FichaVisita;
    using Repository.Logic.Modules.IArt;
    using Repository.Logic.Modules.IFiscalizacao.FichaVisita;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Transactions;
    using static System.DateTime;

    public partial class ResponsavelFichaVisitaBusiness : BaseBusiness<ResponsavelFichaVisita>
    {
        private readonly IResponsavelFichaVisitaRepository repository;
        private readonly IArtRepository _artRepository;

        private FichaVisitaBusiness _fichaVisitaBusiness;
        protected FichaVisitaBusiness fichaVisitaBusiness => _fichaVisitaBusiness ?? (_fichaVisitaBusiness = new FichaVisitaBusiness());

        private AtividadeResponsavelFichaVisitaBusiness _atividadeResponsavelFichaVisitaBusiness;
        protected AtividadeResponsavelFichaVisitaBusiness atividadeResponsavelFichaVisitaBusiness => _atividadeResponsavelFichaVisitaBusiness ?? (_atividadeResponsavelFichaVisitaBusiness = new AtividadeResponsavelFichaVisitaBusiness());

        private ArtRrtAtividadeResponsavelFichaVisitaBusiness _artAtividadeResponsavelFichaVisitaBusiness;
        protected ArtRrtAtividadeResponsavelFichaVisitaBusiness artAtividadeResponsavelFichaVisitaBusiness => _artAtividadeResponsavelFichaVisitaBusiness ?? (_artAtividadeResponsavelFichaVisitaBusiness = new ArtRrtAtividadeResponsavelFichaVisitaBusiness());

        private PessoaBusiness _pessoaBusiness;
        protected PessoaBusiness pessoaBusiness => _pessoaBusiness ?? (_pessoaBusiness = new PessoaBusiness());

        private ArtGaleraBusiness _artGaleraBusiness;
        protected ArtGaleraBusiness artGaleraBusiness => _artGaleraBusiness ?? (_artGaleraBusiness = new ArtGaleraBusiness());

        private IrregularidadeFiscalizadaBusiness _irregularidadeFiscalizadaBusiness;
        protected IrregularidadeFiscalizadaBusiness irregularidadeFiscalizadaBusiness => _irregularidadeFiscalizadaBusiness ?? (_irregularidadeFiscalizadaBusiness = new IrregularidadeFiscalizadaBusiness());

        private EmpresaSistemaBusiness _empresaSistemaBusiness;
        protected EmpresaSistemaBusiness empresaSistemaBusiness => _empresaSistemaBusiness ?? (_empresaSistemaBusiness = new EmpresaSistemaBusiness());

        private ProfissionalSistemaBusiness _profissionalSistemaBusiness;
        protected ProfissionalSistemaBusiness profissionalSistemaBusiness => _profissionalSistemaBusiness ?? (_profissionalSistemaBusiness = new ProfissionalSistemaBusiness());

        private IrregularidadeAtividadeResponsavelFichaVisitaBusiness _irregularidadeAtividadeResponsavelFichaVisitaBusiness;
        protected IrregularidadeAtividadeResponsavelFichaVisitaBusiness irregularidadeAtividadeResponsavelFichaVisitaBusiness => _irregularidadeAtividadeResponsavelFichaVisitaBusiness ?? (_irregularidadeAtividadeResponsavelFichaVisitaBusiness = new IrregularidadeAtividadeResponsavelFichaVisitaBusiness());

        private DateTime DataOperacao;

        public ResponsavelFichaVisitaBusiness()
        {
            repository = new ResponsavelFichaVisitaRepository();
            _artRepository = new ArtRepository();
        }

        public override void ConsultarPaginacao()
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

        protected override void PrepararParametrosDaConsulta()
        {
            throw new NotImplementedException();
        }

        public ResponsavelFichaVisita Obter(int id)
        {
            return repository.Obter(x => x.ResponsavelFichaVisitaID == id);
        }

        public ResponsavelFichaVisita Obter(int fichaVisitaID, string cpfCnpjResponsavel)
        {
            cpfCnpjResponsavel = cpfCnpjResponsavel.RemoveMascara();
            return repository.Obter(x => x.FichaVisitaID == fichaVisitaID && x.CpfCnpj == cpfCnpjResponsavel);
        }

        public bool ValidaNovoResponsavelParcial()
        {
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Informe o responsável!");
                return false;
            }

            PodeAdicionarContratante(Entidade.FichaVisitaID, Entidade.ResponsavelFichaVisitaID);
            if (!EhValido) return false;

            if (Entidade.ResponsavelFichaVisitaID != 0)
            {
                if (fichaVisitaBusiness.Entidade.Responsaveis.All(x => x.ResponsavelFichaVisitaID != Entidade.ResponsavelFichaVisitaID))
                {
                    AdicionarQuebraDeRegra($"Responsável informado não pertence a ficha de visita Nº {Entidade.FichaVisitaID}!");
                    return false;
                }
            }

            if (!Entidade.TipoResponsavelValorID.HasValue)
                AdicionarQuebraDeRegra("Informe o tipo do responsável!");

            if (Entidade.TipoResponsavelValorID.HasValue && new[] { ETipoResponsavelFiscalizacao.PROFISSIONAL, ETipoResponsavelFiscalizacao.LEIGO, ETipoResponsavelFiscalizacao.EMPRESA }.Contains(Entidade.TipoResponsavelValorID.Value) && string.IsNullOrEmpty(Entidade.CpfCnpj))
                AdicionarQuebraDeRegra("Informe o CPF/CNPJ!");

            Entidade.CpfCnpj = Entidade.CpfCnpj.RemoveMascara();
            if (!string.IsNullOrEmpty(Entidade.CpfCnpj))
            {
                if (!Entidade.CpfCnpj.ValidarCpfCnpj())
                    AdicionarQuebraDeRegra("CPF/CNPJ inválido!");

                if (fichaVisitaBusiness.Entidade.Responsaveis.Any(x => x.ResponsavelFichaVisitaID != Entidade.ResponsavelFichaVisitaID && x.CpfCnpj == Entidade.CpfCnpj))
                    AdicionarQuebraDeRegra("CPF/CNPJ informado já consta na lista de responsáveis!");

                if (fichaVisitaBusiness.Entidade.CpfCnpjContratante == Entidade.CpfCnpj)
                    AdicionarQuebraDeRegra("CPF/CNPJ informado pertence ao contratante! Favor utilizar a funcionalidade: Adicionar contratante como responsável.");

                // validar se eh do sistema                    
                var pessoa = pessoaBusiness.ObterPorCpfCnpj(Entidade.CpfCnpj);
                if (pessoa is ProfissionalSistema || pessoa is EmpresaSistema)
                    AdicionarQuebraDeRegra("CPF/CNPJ informado pertence a um Profissional/Empresa do Sistema! Esses responsáveis do sistema devem ser adicionados pela funcionalidade de pesquisa!");
            }

            if (string.IsNullOrEmpty(Entidade.Nome))
                AdicionarQuebraDeRegra("Informe o Nome do Responsável!");

            if (!string.IsNullOrEmpty(Entidade.Email) && !Entidade.Email.ValidaEmail())
                AdicionarQuebraDeRegra("E-Mail inválido!");

            return EhValido;
        }

        public void SalvarNovoResponsavel()
        {
            if (!ValidaNovoResponsavelParcial()) return;

            Entidade.Nome = Entidade.Nome;
            Entidade.Email = Entidade.Email?.ToLower();

            if (Entidade.ResponsavelFichaVisitaID == 0)
                InserirNovoResponsavel();
            else
                EditarNovoResponsavel();
        }

        public ResponsavelFichaVisita Montar(int fichaVisitaID, ETipoResponsavelFiscalizacao tipo, Pessoa pessoa, DateTime dataOperacao)
        {
            var responsavel = new ResponsavelFichaVisita
            {
                FichaVisitaID = fichaVisitaID,
                Nome = pessoa.Nome,
                Email = string.IsNullOrEmpty(pessoa.Email) ? null : pessoa.Email.Trim().ToLower(),
                CpfCnpj = pessoa.CpfCnpj,
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                DataCadastro = dataOperacao,
                EhDoSistema = true,
                FoiAdicionadoComoNovo = false,
                PessoaID = pessoa.PessoaID
            };

            if (tipo == ETipoResponsavelFiscalizacao.PROFISSIONAL)
            {
                var profissional = (ProfissionalSistema)pessoa;
                responsavel.TipoResponsavelValorID = ETipoResponsavelFiscalizacao.PROFISSIONAL;
                responsavel.NumeroRegistro = profissional.NumeroRegistro;
                responsavel.UFRegistroID = profissional.UFRegistroID;
                responsavel.NumeroVisto = profissional.NumeroVisto;
            }
            else
            {
                var empresa = (EmpresaSistema)pessoa;
                responsavel.TipoResponsavelValorID = ETipoResponsavelFiscalizacao.EMPRESA;
                responsavel.NumeroRegistro = empresa.NumeroRegistro;
                responsavel.UFRegistroID = empresa.UFRegistroOrigemID == null ? EUF.MS : (EUF)empresa.UFRegistroOrigemID;
                responsavel.NumeroVisto = empresa.NumeroVisto;
                responsavel.Nome = empresa.RazaoSocial;
            }

            return responsavel;
        }

        public ResponsavelFichaVisita MontarResponsavelLeigo(int fichaVisitaID, string cpfCnpj, string nome, string email, DateTime dataOperacao, bool foiAdicionadoComoNovo, int? pessoaID)
        {
            var responsavel = new ResponsavelFichaVisita
            {
                FichaVisitaID = fichaVisitaID,
                TipoResponsavelValorID = ETipoResponsavelFiscalizacao.LEIGO,
                CpfCnpj = cpfCnpj,
                Nome = string.IsNullOrEmpty(nome) ? null : nome.Trim(),
                Email = string.IsNullOrEmpty(email) ? null : email.Trim().ToLower(),
                UsuarioCadastroID = UsuarioLogado.UsuarioID,
                DataCadastro = dataOperacao,
                EhDoSistema = false,
                FoiAdicionadoComoNovo = foiAdicionadoComoNovo,
                PessoaID = pessoaID
            };

            return responsavel;
        }

        public void Excluir(int fichaVisitaID, int responsavelFichaVisitaID)
        {
            using (var transacao = new TransactionScope())
            {
                var responsavel = Obter(responsavelFichaVisitaID);
                if (responsavel == null)
                {
                    AdicionarQuebraDeRegra("Responsável não encontrado!");
                    return;
                }

                if (!fichaVisitaBusiness.PodeEditar(fichaVisitaID))
                {
                    AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                    return;
                }

                if (responsavel.FichaVisitaID != fichaVisitaID)
                {
                    AdicionarQuebraDeRegra("Responsável não pertence a ficha de visita informada!");
                    return;
                }

                var atividades = responsavel.Atividades.Select(x => x.AtividadeResponsavelFichaVisitaID).ToList();
                foreach (var atividade in atividades)
                {
                    atividadeResponsavelFichaVisitaBusiness.Excluir(responsavel.FichaVisitaID, atividade);
                    if (!atividadeResponsavelFichaVisitaBusiness.EhValido)
                    {
                        AdicionarQuebraDeRegra("Erro ao excluir as atividades!");
                        transacao.Dispose();
                        return;
                    }
                }

                if (repository.Remover(responsavel))
                {
                    AdicionarMensagemDeSucesso("Responsável " + responsavel.ResponsavelDescricao + " removido com sucesso!");
                    transacao.Complete();
                }
                else
                {
                    transacao.Dispose();
                    AdicionarQuebraDeRegra("Não foi possível remover o Responsável!");
                }
            }
        }

        public void AdicionarResponsavelSistema(int fichaVisitaID, int pessoaID)
        {
            PodeAdicionarContratante(fichaVisitaID, 0);
            if (!EhValido) return;

            var pessoa = pessoaBusiness.Obter(pessoaID);
            if (pessoa == null)
            {
                AdicionarQuebraDeRegra("Profissional/Empresa não encontrada!");
                return;
            }

            if (!(pessoa is ProfissionalSistema || pessoa is EmpresaSistema))
            {
                AdicionarQuebraDeRegra("Pessoa informada não é Profissional/Empresa do Sistema!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                DataOperacao = Now;
                var responsavel = Montar(fichaVisitaID, pessoa is ProfissionalSistema ? ETipoResponsavelFiscalizacao.PROFISSIONAL : ETipoResponsavelFiscalizacao.EMPRESA, pessoa, DataOperacao);
                responsavel.Pessoa = pessoa;

                irregularidadeAtividadeResponsavelFichaVisitaBusiness.ConfiguraIrregularidadesAutomaticasResponsavelSistema(ref responsavel, DataOperacao);

                // precisa de transacao
                TrataIrregularidadesAutomaticasParaTerceiros(ref responsavel, pessoa);
                if (!EhValido)
                {
                    transacao.Dispose();
                    return;
                }

                // feito dessa forma, pq o InserirComProxy não esta salvando as atividades em um mesmo comando
                var atividades = responsavel.Atividades;
                responsavel.Atividades = null;

                if (!repository.InserirComProxy(responsavel))
                {
                    LimparMensagem();
                    AdicionarQuebraDeRegra("Não foi possível adicionar o Responsável!");
                    transacao.Dispose();
                    return;
                }

                if (atividades != null && atividades.Any())
                {
                    var responsavelBanco = Obter(responsavel.FichaVisitaID, responsavel.CpfCnpj);
                    foreach (var item in atividades) responsavelBanco.Atividades.Add(item);

                    if (!repository.Atualizar(responsavelBanco))
                    {
                        LimparMensagem();
                        AdicionarQuebraDeRegra("Não foi possível adicionar o Responsável!");
                        transacao.Dispose();
                        return;
                    }
                }

                transacao.Complete();
                AdicionarMensagemDeSucesso($"Responsável {responsavel.ResponsavelDescricao} adicionado com sucesso!");
            }
        }

        public void AdicionarARTeCrea(int fichaVisitaID, int artID)
        {
            PodeAdicionarContratante(fichaVisitaID, 0);
            if (!EhValido) return;

            var art = _artRepository.ObterPorID(artID);
            if (art == null)
            {
                AdicionarQuebraDeRegra("ART não encontrada!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var profissional = art.Profissional;
                var responsavel = Obter(fichaVisitaID, profissional.CpfCnpj);
                DataOperacao = Now;

                //////////////////////////////////
                // se não existir ainda, insere //
                //////////////////////////////////
                if (responsavel == null)
                {
                    var novoResponsavel = Montar(fichaVisitaID, ETipoResponsavelFiscalizacao.PROFISSIONAL, profissional, DataOperacao);
                    if (!repository.InserirComProxy(novoResponsavel))
                    {
                        AdicionarQuebraDeRegra("Erro ao salvar o responsável!");
                        transacao.Dispose();
                        return;
                    }

                    responsavel = Obter(fichaVisitaID, profissional.CpfCnpj);
                }

                ////////////////////////////////////////////////////////////////
                // prepara para editar responsavel com a nova atividade e art //
                ////////////////////////////////////////////////////////////////

                atividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
                var atividade = atividadeResponsavelFichaVisitaBusiness.Montar(DataOperacao);
                atividade.ArtsRrtsAtividadeResponsavelFichaVisita.Add(artAtividadeResponsavelFichaVisitaBusiness.Montar(art.Numero, art.ArtID));
                responsavel.Atividades.Add(atividade);

                irregularidadeAtividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
                irregularidadeAtividadeResponsavelFichaVisitaBusiness.ConfiguraIrregularidadesAutomaticasResponsavelSistema(ref responsavel, DataOperacao);

                if (repository.Atualizar(responsavel))
                {
                    AdicionarMensagemDeSucesso($"ART Nº {art.Numero} adicionada com sucesso! responsável: {responsavel.ResponsavelDescricao}!");
                    transacao.Complete();
                }
                else
                {
                    LimparMensagem();
                    AdicionarQuebraDeRegra($"Não foi possível adicionar a ART Nº {art.Numero}!");
                    transacao.Dispose();
                }
            }
        }

        public void AdicionarARTGalera(int fichaVisitaID, int artID)
        {
            PodeAdicionarContratante(fichaVisitaID, 0);
            if (!EhValido) return;

            var artGalera = artGaleraBusiness.Obter(artID);
            if (artGalera == null)
            {
                AdicionarQuebraDeRegra("ART não encontrada!");
                return;
            }

            var profissional = profissionalSistemaBusiness.Obter(artGalera.Profissional.CPF);
            if (profissional == null)
            {
                AdicionarQuebraDeRegra("Profissional não está cadastrado no sistema eCrea!");
                return;
            }

            using (var transacao = new TransactionScope())
            {
                var responsavel = Obter(fichaVisitaID, profissional.CpfCnpj);
                DataOperacao = Now;

                //////////////////////////////////
                // se não existir ainda, insere //
                //////////////////////////////////
                if (responsavel == null)
                {
                    var novoResponsavel = Montar(fichaVisitaID, ETipoResponsavelFiscalizacao.PROFISSIONAL, profissional, DataOperacao);
                    if (!repository.InserirComProxy(novoResponsavel))
                    {
                        AdicionarQuebraDeRegra("Erro ao salvar o responsável!");
                        transacao.Dispose();
                        return;
                    }

                    responsavel = Obter(fichaVisitaID, profissional.CpfCnpj);
                }

                ////////////////////////////////////////////////////////////////
                // prepara para editar responsavel com a nova atividade e art //
                ////////////////////////////////////////////////////////////////
                var atividade = atividadeResponsavelFichaVisitaBusiness.Montar(DataOperacao);
                atividade.ArtsRrtsAtividadeResponsavelFichaVisita.Add(artAtividadeResponsavelFichaVisitaBusiness.Montar(artGalera.NumeroArt));
                responsavel.Atividades.Add(atividade);

                irregularidadeAtividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
                irregularidadeAtividadeResponsavelFichaVisitaBusiness.ConfiguraIrregularidadesAutomaticasResponsavelSistema(ref responsavel, DataOperacao);
                EhValido = repository.Atualizar(responsavel);

                if (EhValido)
                {
                    AdicionarMensagemDeSucesso($"ART Nº {artGalera.NumeroArt} adicionada com sucesso! responsável: {responsavel.ResponsavelDescricao}");
                    transacao.Complete();
                }
                else
                {
                    LimparMensagem();
                    AdicionarQuebraDeRegra($"Não foi possível adicionar a ART Nº {artGalera.NumeroArt}!");
                    transacao.Dispose();
                }
            }
        }

        public void SalvarEndereco(int responsavelID, EnderecoFiscalizacao endereco)
        {
            Entidade = repository.ObterPorID(responsavelID);
            if (Entidade == null)
            {
                AdicionarQuebraDeRegra("Responsável não encontrado!");
                return;
            }

            if (endereco == null)
            {
                AdicionarQuebraDeRegra("Endereço não informado!");
                return;
            }

            if (!endereco.EstadoValido())
            {
                AdicionarQuebrasDeRegra(endereco.ObterMensagens());
                return;
            }

            if (Entidade.EnderecoFiscalizacaoID.HasValue)
                Entidade.Endereco.Atualizar(endereco);
            else
                Entidade.Endereco = endereco;

            if (repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Endereço cadastrado/atualizado com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível cadastrar/atualizar o endereço!");
        }

        public void AdicionarContratanteComoResponsavel(int fichaVisitaID)
        {
            PodeAdicionarContratante(fichaVisitaID, 0);
            if (!EhValido) return;

            AdicionarContratanteComoResponsavel();
        }

        public void SalvarObservacaoEndereco(int id, string ObservacaoEndereco)
        {
            Entidade = Obter(id);
            if (!fichaVisitaBusiness.PodeEditar(Entidade.FichaVisitaID))
            {
                AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (string.IsNullOrEmpty(ObservacaoEndereco))
            {
                AdicionarQuebraDeRegra("Informe a observação!");
                return;
            }

            Entidade.ObservacaoEndereco = ObservacaoEndereco;
            Entidade.DataAtualizacao = Now;
            Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;

            if (repository.Atualizar(Entidade))
                AdicionarMensagemDeSucesso("Observação salva com sucesso!");
            else
                AdicionarQuebraDeRegra("Não foi possível salvar a observação!");
        }

        public FichaVisita CarregarAtualizacaoInformacoesResponsavelIndicadoComoContratante(FichaVisita fichaVisita)
        {
            //esse método só atualiza se existir. não insere.

            var responsavelContratante = fichaVisita.Responsaveis.FirstOrDefault(x => x.EhContratante);

            if (responsavelContratante == null)
                return fichaVisita;

            var tipoResponsavelValorID = ETipoResponsavelFiscalizacao.LEIGO;
            var ehDoSistema = false;
            int? pessoaContratanteID = null;

            if (!string.IsNullOrEmpty(fichaVisita.CpfCnpjContratante))
            {
                if (fichaVisita.Responsaveis.Any(x => x.ResponsavelFichaVisitaID != responsavelContratante.ResponsavelFichaVisitaID && x.CpfCnpj == fichaVisita.CpfCnpjContratante))
                {
                    AdicionarQuebraDeRegra($"Existe um responsável cadastrado na Aba Responsável com esse CPF/CNPJ informado e que não está indicado como Contratante! Remova o Contratante com esse CPF/CNPJ na Aba Responsável para poder atualizar o CPF/CNPJ do Contratante na Aba Contratante!");
                    return fichaVisita;
                }

                var pessoa = pessoaBusiness.ObterPorCpfCnpj(fichaVisita.CpfCnpjContratante);
                if (pessoa != null)
                {
                    pessoaContratanteID = pessoa.PessoaID;

                    if (pessoa is ProfissionalSistema)
                    {
                        tipoResponsavelValorID = ETipoResponsavelFiscalizacao.PROFISSIONAL;
                        ehDoSistema = true;
                    }
                    else if (pessoa is EmpresaSistema)
                    {
                        tipoResponsavelValorID = ETipoResponsavelFiscalizacao.EMPRESA;
                        ehDoSistema = true;
                    }
                }
            }

            // atualiza os campos

            responsavelContratante.Nome = fichaVisita.NomeContratante;
            responsavelContratante.CpfCnpj = fichaVisita.CpfCnpjContratante;
            responsavelContratante.Email = fichaVisita.EmailContratante;
            responsavelContratante.TipoResponsavelValorID = tipoResponsavelValorID;
            responsavelContratante.EhDoSistema = ehDoSistema;
            responsavelContratante.PessoaID = pessoaContratanteID;

            return fichaVisita;
        }

        private void AdicionarContratanteComoResponsavel()
        {
            if (fichaVisitaBusiness.Entidade.Responsaveis.Any(x => x.EhContratante)) return;

            using (var transacao = new TransactionScope())
            {
                Pessoa pessoa = null;
                if (!string.IsNullOrEmpty(fichaVisitaBusiness.Entidade.CpfCnpjContratante))
                {
                    pessoa = pessoaBusiness.ObterPorCpfCnpj(fichaVisitaBusiness.Entidade.CpfCnpjContratante);
                    if (fichaVisitaBusiness.Entidade.Responsaveis.Any(x => x.CpfCnpj == fichaVisitaBusiness.Entidade.CpfCnpjContratante))
                    {
                        AdicionarMensagem($"CPF/CNPJ {fichaVisitaBusiness.Entidade.CpfCnpjContratante.FormatarIeCpfCnpj()} do Contratante já foi lançado como responsável, mas não está indicado como Contratante!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);

                        // EhValido = false; // não seta como false pq esse metodo é utilizado também ao inserir pelo botao novo responsavel // insere o resp novo e nao o resp contratante
                        // essa validacao tambem esta no ValidarEAdicionarContratanteComoResponsavel
                        // esta aqui tambem para dar msg qnd nao emitir irregularidade automatica
                        return;
                    }
                }

                DataOperacao = Now;
                ResponsavelFichaVisita responsavel;

                if (pessoa == null)
                {
                    responsavel = MontarResponsavelLeigo(fichaVisitaBusiness.Entidade.FichaVisitaID, fichaVisitaBusiness.Entidade.CpfCnpjContratante,
                        fichaVisitaBusiness.Entidade.NomeContratante, fichaVisitaBusiness.Entidade.EmailContratante, DataOperacao, false, null);
                }
                else
                {
                    if (pessoa is ProfissionalSistema)
                        responsavel = Montar(fichaVisitaBusiness.Entidade.FichaVisitaID, ETipoResponsavelFiscalizacao.PROFISSIONAL, pessoa, DataOperacao);
                    else if (pessoa is EmpresaSistema)
                        responsavel = Montar(fichaVisitaBusiness.Entidade.FichaVisitaID, ETipoResponsavelFiscalizacao.EMPRESA, pessoa, DataOperacao);
                    else
                    {
                        responsavel = MontarResponsavelLeigo(fichaVisitaBusiness.Entidade.FichaVisitaID, fichaVisitaBusiness.Entidade.CpfCnpjContratante,
                            fichaVisitaBusiness.Entidade.NomeContratante, fichaVisitaBusiness.Entidade.EmailContratante, DataOperacao, false, pessoa.PessoaID);
                    }
                }

                irregularidadeAtividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
                irregularidadeAtividadeResponsavelFichaVisitaBusiness.ConfiguraIrregularidadesAutomaticasResponsavelSistema(ref responsavel, DataOperacao);
                responsavel.EhContratante = true;

                if (fichaVisitaBusiness.Entidade.EnderecosContratante.Any())
                    responsavel.Endereco = fichaVisitaBusiness.Entidade.EnderecosContratante.Last().Clone();

                fichaVisitaBusiness.Entidade.Responsaveis.Add(responsavel);
                fichaVisitaBusiness.Entidade.DataAtualizacao = responsavel.DataCadastro;
                fichaVisitaBusiness.Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
                fichaVisitaBusiness.AtualizarFichaVisita();

                if (!fichaVisitaBusiness.EhValido)
                {
                    AdicionarQuebraDeRegra("Não foi possível adicionar o contratante como responsável!");
                    transacao.Dispose();
                    return;
                }

                if (responsavel.TipoResponsavelValorID == ETipoResponsavelFiscalizacao.EMPRESA)
                {
                    TrataIrregularidadesAutomaticasParaTerceiros(ref responsavel, pessoa); // precisa de transacao
                    if (!EhValido)
                    {
                        transacao.Dispose();
                        return;
                    }
                }

                AdicionarMensagemDeSucesso($"CONTRATANTE {responsavel.ResponsavelDescricao} adicionado como responsável com sucesso!");
                transacao.Complete();
            }
        }
        private void TrataIrregularidadesAutomaticasEmpresaSistema(ResponsavelFichaVisita responsavel, Pessoa pessoa)
        {
            var empresaSistema = pessoa as EmpresaSistema;
            var profissionaisAnuidadeAtrasada = empresaSistemaBusiness.ObterQuadroTecnicoAtivoComAnuidadeAtrasada(empresaSistema.PessoaID);

            if (profissionaisAnuidadeAtrasada == null || !profissionaisAnuidadeAtrasada.Any()) return;

            var irregularidadeAnuidadesEmAtraso = irregularidadeFiscalizadaBusiness.Obter((int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO);
            atividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            foreach (var item in profissionaisAnuidadeAtrasada)
            {
                var responsavelBanco = fichaVisitaBusiness.Entidade.Responsaveis.FirstOrDefault(x => x.CpfCnpj == item.CpfCnpj);
                if (responsavelBanco == null)
                {
                    // prepara novo responsavel
                    var novoResponsavel = Montar(responsavel.FichaVisitaID, ETipoResponsavelFiscalizacao.PROFISSIONAL, item, DataOperacao);
                    var atividade = atividadeResponsavelFichaVisitaBusiness.Montar(DataOperacao);
                    var irregularidade = irregularidadeAtividadeResponsavelFichaVisitaBusiness.Montar(irregularidadeAnuidadesEmAtraso.IrregularidadeFiscalizadaID);
                    atividade.IrregularidadesFiscalizadas.Add(irregularidade);
                    novoResponsavel.Atividades.Add(atividade);
                    fichaVisitaBusiness.Entidade.Responsaveis.Add(novoResponsavel);
                }
                else
                {
                    // atualiza a irregularidade, caso ainda nao exista
                    if (!responsavelBanco.Atividades.Any(ar => ar.IrregularidadesFiscalizadas.Any(ir => ir.IrregularidadeFiscalizadaID == (int)EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO)))
                    {
                        var atividade = atividadeResponsavelFichaVisitaBusiness.Montar(DataOperacao);
                        var irregularidade = irregularidadeAtividadeResponsavelFichaVisitaBusiness.Montar(irregularidadeAnuidadesEmAtraso.IrregularidadeFiscalizadaID);
                        atividade.IrregularidadesFiscalizadas.Add(irregularidade);
                        responsavelBanco.Atividades.Add(atividade);
                    }
                }
            }

            fichaVisitaBusiness.Entidade.DataAtualizacao = DataOperacao;
            fichaVisitaBusiness.Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            fichaVisitaBusiness.AtualizarFichaVisita();

            if (fichaVisitaBusiness.EhValido)
            {
                var msg = $"Profissionais do quadro técnico da empresa {responsavel.ResponsavelDescricao} que não estão em dia com a anuidade foram adicionados como responsável com a irregularidade {EIrregularidadeFiscalizada.ANUIDADES_EM_ATRASO.Descricao()}! Profissionais: ";
                foreach (var item in profissionaisAnuidadeAtrasada.OrderBy(x => x.Nome))
                    msg += item.CpfCnpj.FormatarCPF() + " " + item.Nome + "; ";

                AdicionarMensagem(msg, ETipoMensagem.INFORMATIVO);
            }
            else
                AdicionarQuebraDeRegra("Erro ao lançar irregularidade aos profissionais com anuidade atrasada do quadro técnico da empresa!");
        }
        private void TrataIrregularidadesAutomaticasLeigo(ref ResponsavelFichaVisita responsavel)
        {
            if (responsavel.TipoResponsavelValorID != ETipoResponsavelFiscalizacao.LEIGO) return;

            AdicionarContratanteComoResponsavel();
            if (!EhValido)
            {
                AdicionarQuebraDeRegra("Não foi possível adicionar irreguralidade automaticamente para o contratante!");
                return;
            }

            var responsavelContratante = fichaVisitaBusiness.Entidade.Responsaveis.First(x => x.EhContratante);
            var exercicioIlegalDaProfissaoLeigos = EIrregularidadeFiscalizada.EXERCÍCIO_ILEGAL_DA_PROFISSÃO__LEIGOS;
            irregularidadeAtividadeResponsavelFichaVisitaBusiness.UsuarioLogado = UsuarioLogado;
            irregularidadeAtividadeResponsavelFichaVisitaBusiness.MontarIrregularidades(ref responsavelContratante, new List<int>() { (int)exercicioIlegalDaProfissaoLeigos }, DataOperacao);

            fichaVisitaBusiness.Entidade.DataAtualizacao = responsavel.DataCadastro;
            fichaVisitaBusiness.Entidade.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            fichaVisitaBusiness.AtualizarFichaVisita();

            if (!fichaVisitaBusiness.EhValido)
                AdicionarQuebraDeRegra("Não foi possível lançar a irregularidade " + exercicioIlegalDaProfissaoLeigos.Descricao() + " para o contratante automaticamente!");
        }
        private void InserirNovoResponsavel()
        {
            // com transacao pq pode inserir contratante como responsavel para lançar as irregularidades
            using (var transacao = new TransactionScope())
            {
                DataOperacao = Now;
                Entidade.UsuarioCadastroID = UsuarioLogado.UsuarioID;
                Entidade.EhDoSistema = false;
                Entidade.FoiAdicionadoComoNovo = true;
                Entidade.DataCadastro = DataOperacao;

                var responsavel = Entidade;
                irregularidadeAtividadeResponsavelFichaVisitaBusiness.ConfiguraIrregularidadesAutomaticasResponsavelSistema(ref responsavel, DataOperacao);

                if (!repository.Inserir(Entidade))
                {
                    AdicionarQuebraDeRegra("Não foi possível cadastrar o responsável!");
                    transacao.Dispose();
                    return;
                }

                //Removida pela tarefa nº: 29482
                //TrataIrregularidadesAutomaticasParaTerceiros(ref responsavel); // precisa de transacao
                if (!EhValido)
                {
                    transacao.Dispose();
                    return;
                }

                AdicionarMensagemDeSucesso($"Responsável {Entidade.ResponsavelDescricao} cadastrado com sucesso!");
                transacao.Complete();
            }
        }
        private void TrataIrregularidadesAutomaticasParaTerceiros(ref ResponsavelFichaVisita responsavel, Pessoa pessoa = null)
        {
            if (responsavel.EhDoSistema)
            {
                //Removida pela tarefa 42996
                //if (pessoa is EmpresaSistema)
                //    TrataIrregularidadesAutomaticasEmpresaSistema(responsavel, pessoa);
            }
            else
                TrataIrregularidadesAutomaticasLeigo(ref responsavel);
        }
        private void EditarNovoResponsavel()
        {
            var responsavel = Obter(Entidade.ResponsavelFichaVisitaID);
            if (responsavel.FoiAdicionadoComoNovo)
            {
                if (responsavel.EhDoSistema)
                {
                    AdicionarQuebraDeRegra("Não é permitido editar Empresa/Profissional do Sistema!");
                    return;
                }
            }
            else
            {
                AdicionarQuebraDeRegra("Não é permitido editar Empresa/Profissional do Sistema!");
                return;
            }

            responsavel.TipoResponsavelValorID = Entidade.TipoResponsavelValorID;
            responsavel.CpfCnpj = Entidade.CpfCnpj;
            responsavel.Nome = Entidade.Nome;
            responsavel.Email = Entidade.Email;
            responsavel.NumeroRegistro = Entidade.NumeroRegistro;
            responsavel.UFRegistroID = Entidade.UFRegistroID;
            responsavel.NumeroVisto = Entidade.NumeroVisto;
            responsavel.UsuarioAtualizacaoID = UsuarioLogado.UsuarioID;
            responsavel.DataAtualizacao = Now;

            if (repository.Atualizar(responsavel))
                AdicionarMensagemDeSucesso($"Responsável {responsavel.ResponsavelDescricao} atualizado com sucesso!");
            else
                AdicionarQuebraDeRegra($"Não foi possível atualizar o Responsável {responsavel.ResponsavelDescricao}!");
        }
        private void PodeAdicionarContratante(int fichaVisitaID, int responsavelFichaVisitaID)
        {
            if (!fichaVisitaBusiness.PodeEditar(fichaVisitaID))
            {
                AdicionarQuebrasDeRegra(fichaVisitaBusiness.ObterMensagens());
                return;
            }

            if (fichaVisitaBusiness.Entidade.Responsaveis.Any() && responsavelFichaVisitaID == 0)
            {
                AdicionarQuebraDeRegra("Só é permitido adicionar um responsável!");
                return;
            }
        }
    }
}