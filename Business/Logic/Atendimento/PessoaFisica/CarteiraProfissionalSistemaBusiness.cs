namespace Business.Logic.Atendimento.PessoaFisica
{
    using Architecture;
    using Commons.Util;
    using Domain.Logic.ConstantTypes.Atendimento;
    using Domain.Logic.Entities.Atendimento;
    using Repository.Logic.Modules.Atendimento;
    using Repository.Logic.Modules.IAtendimento;
    using System;
    using System.Linq;
    using static System.DateTime;

    public class CarteiraProfissionalSistemaBusiness : BaseBusiness<Processo>
    {
        private IProcessoRepository _repository;
        private IProcessoRepository repository => _repository ?? (_repository = new ProcessoRepository());

        public CarteiraProfissionalSistema CarteiraProfissionalSistema { get; set; }

        public CarteiraProfissionalSistemaBusiness() { }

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

        public Processo ObterProcesso(int processoID)
        {
            return repository.Obter(p => p.ProcessoID == processoID);
        }

        public void SalvarConfeccao()
        {
            Processo processo;
            if (!EstadoValidoCarteiraProfissional(out processo))
                return;

            if (CarteiraProfissionalSistema.DataConfeccao == MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data da Confecção!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (CarteiraProfissionalSistema.DataConfeccao > Today)
            {
                EhValido = false;
                AdicionarMensagem("A Data da Confecção não pode representar data futura!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (CarteiraProfissionalSistema.DataConfeccao.Date < processo.DataCadastro.Date)
            {
                EhValido = false;
                AdicionarMensagem("A Data da Confecção não pode ser menor que a data de criação do processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            processo.CarteiraProfissionalSistema = processo.CarteiraProfissionalSistema ?? new CarteiraProfissionalSistema();
            processo.CarteiraProfissionalSistema.DataConfeccao = CarteiraProfissionalSistema.DataConfeccao;
            processo.CarteiraProfissionalSistema.UsuarioConfeccaoID = UsuarioLogado.UsuarioID;
            EhValido = repository.Atualizar(processo);

            if (EhValido)
                AdicionarMensagem("Data da Confeção salva com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível salvar a Data da Confeção!", ETipoMensagem.ERRO);
        }

        public void SalvarEntrega()
        {
            Processo processo;
            if (!EstadoValidoCarteiraProfissional(out processo))
                return;

            if (!CarteiraProfissionalSistema.DataEntrega.HasValue || CarteiraProfissionalSistema.DataEntrega == DateTime.MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data da Entrega!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (CarteiraProfissionalSistema.DataEntrega > Today)
            {
                EhValido = false;
                AdicionarMensagem("A Data da Entrega não pode representar data futura!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (processo.CarteiraProfissionalSistema.DataEnvioInspetoria.HasValue && CarteiraProfissionalSistema.DataEntrega.Value.Date < processo.CarteiraProfissionalSistema.DataEnvioInspetoria.Value.Date)
            {
                EhValido = false;
                AdicionarMensagem($"A Data da Entrega não pode ser menor que a Data de Envio '{processo.CarteiraProfissionalSistema.DataEnvioInspetoria.Value.ToShortDateString()}' para a Inspetoria!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (CarteiraProfissionalSistema.DataEntrega.Value.Date < processo.CarteiraProfissionalSistema.DataConfeccao.Date)
            {
                EhValido = false;
                AdicionarMensagem($"A Data da Entrega não pode ser menor que a Data da Confecção '{processo.CarteiraProfissionalSistema.DataConfeccao.ToShortDateString()}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }
            processo.CarteiraProfissionalSistema.DataEntrega = CarteiraProfissionalSistema.DataEntrega;
            processo.CarteiraProfissionalSistema.UsuarioEntregaID = UsuarioLogado.UsuarioID;
            EhValido = repository.Atualizar(processo);

            if (EhValido)
                AdicionarMensagem("Data da Entrega salva com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível salvar a Data da Entrega!", ETipoMensagem.ERRO);
        }

        public void SalvarEnvio()
        {
            
            Processo processo;
            if (!EstadoValidoCarteiraProfissional(out processo))
                return;

            if (!CarteiraProfissionalSistema.DataEnvioInspetoria.HasValue || CarteiraProfissionalSistema.DataEnvioInspetoria == DateTime.MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data de Envio!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (CarteiraProfissionalSistema.DataEnvioInspetoria > Today)
            {
                EhValido = false;
                AdicionarMensagem("A Data de Envio não pode representar data futura!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (!CarteiraProfissionalSistema.MunicipioInspetoriaID.HasValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Inspetoria!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (processo.CarteiraProfissionalSistema == null || processo.CarteiraProfissionalSistema.DataConfeccao == DateTime.MinValue)
            {
                EhValido = false;
                AdicionarMensagem("A data de confecção não foi informada!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }


            if (CarteiraProfissionalSistema.DataEnvioInspetoria.Value.Date < processo.CarteiraProfissionalSistema.DataConfeccao.Date)
            {
                EhValido = false;
                AdicionarMensagem($"A Data de Envio não pode ser menor que a Data da Confecção '{processo.CarteiraProfissionalSistema.DataConfeccao.ToShortDateString()}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }
            processo.CarteiraProfissionalSistema.DataEnvioInspetoria = CarteiraProfissionalSistema.DataEnvioInspetoria;
            processo.CarteiraProfissionalSistema.MunicipioInspetoriaID = CarteiraProfissionalSistema.MunicipioInspetoriaID;
            processo.CarteiraProfissionalSistema.UsuarioEnvioInspetoriaID = UsuarioLogado.UsuarioID;
            EhValido = repository.Atualizar(processo);

            if (EhValido)
                AdicionarMensagem("Data de Envio e Inspetoria salvas com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível realizar a operação!", ETipoMensagem.ERRO);
        }

        public void SalvarDevolucao()
        {
            Processo processo;
            if (!EstadoValidoCarteiraProfissional(out processo))
                return;

            if (!CarteiraProfissionalSistema.DataDevolucao.HasValue || CarteiraProfissionalSistema.DataDevolucao == MinValue)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Data da Devolução!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (CarteiraProfissionalSistema.DataDevolucao > Today)
            {
                EhValido = false;
                AdicionarMensagem("A Data da Devolução não pode representar data futura!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }

            if (CarteiraProfissionalSistema.DataDevolucao.Value.Date < processo.CarteiraProfissionalSistema.DataEntrega.Value.Date)
            {
                EhValido = false;
                AdicionarMensagem($"A Data da Devolução não pode ser menor que a Data de Entrega '{processo.CarteiraProfissionalSistema.DataEntrega.Value.ToShortDateString()}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return;
            }
            processo.CarteiraProfissionalSistema.DataDevolucao = CarteiraProfissionalSistema.DataDevolucao;
            processo.CarteiraProfissionalSistema.UsuarioDevolucaoID = UsuarioLogado.UsuarioID;
            EhValido = repository.Atualizar(processo);

            if (EhValido)
                AdicionarMensagem("Data da Entrega salva com sucesso!", ETipoMensagem.SUCESSO);
            else
                AdicionarMensagem("Não foi possível salvar a Data da Entrega!", ETipoMensagem.ERRO);
        }

        private bool EstadoValidoCarteiraProfissional(out Processo processo)
        {
            processo = null;
            if (CarteiraProfissionalSistema == null)
            {
                EhValido = false;
                AdicionarMensagem("Informe a Carteira!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido;
            }

            if (CarteiraProfissionalSistema.ProcessoID == 0)
            {
                EhValido = false;
                AdicionarMensagem("Informe o Processo!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido;
            }

            processo = repository.Obter(p => p.ProcessoID == CarteiraProfissionalSistema.ProcessoID);
            if (processo == null)
            {
                EhValido = false;
                AdicionarMensagem("Processo não encontrado!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido;
            }

            var servicos = new[]
            {
                EServicoPF.Registro,
                EServicoPF.Registro_Definitivo__________Diplomados_no_exterior,
                EServicoPF.Conversão_de_Registro_Provisório_para_Registro_Definitivo,
                EServicoPF.Expedição_2ª_Via_da_Carteira_,
                EServicoPF.Expedição_2ª_Via_da_Carteira_____alteração_de_dados_________,
                EServicoPF.Expedição_2ª_Via_da_Carteira_____extravio_________,
                EServicoPF.Expedição_2ª_Via_da_Carteira_____validade_________,
                EServicoPF.Inclusão_de_Novo_Título,
                EServicoPF.Prorrogação_da_Validade_de_Registro_Provisório,
                EServicoPF.Anotação_de_Curso,
                EServicoPF.Recadastramento,
                EServicoPF.Reabilitação_do_Registro_Definitivo_____validade_________
            };
            if (!servicos.Contains((EServicoPF)processo.Solicitacao.ServicoID))
            {
                EhValido = false;
                AdicionarMensagem($"Não é possível gerar carteira para os serviços que não sejam do tipo '{string.Join(",", servicos.Select(s => s.Descricao()))}'!", ETipoMensagem.ERRO_DE_VALIDAÇÃO);
                return EhValido;
            }

            return EhValido;
        }
    }
}