namespace Domain.Logic.Interfaces.Service.Modules.Anuidade.Empresa
{
    using Architecture;
    using ConstantTypes;
    using ConstantTypes.Financeiro;
    using Entities.Anuidade;
    using Entities.Autenticacao;
    using Entities.Cadastro.PJ.Empresa;
    using Entities.Financeiro;
    using Entities.Galera.Financeiro;
    using System;
    using System.Collections.Generic;

    public interface IAnuidadeEmpresaService : IBaseService<AnuidadeEmpresa>
    {
        void InserirPorTitulo(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeEParcelas(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        void InserirDivida(EmpresaSistema empresa, int exercicio, UsuarioLogado usuarioLogado);
        AnuidadeEmpresa ObterPorID(int anuidadeEmpresaID);
        AnuidadeEmpresa Cancelar(int anuidadeEmpresaID, UsuarioLogado usuarioLogado);
        AnuidadeEmpresa BaixarManual(int tituloID, int numeroParcela, DateTime dataPagamento, decimal valorPago, UsuarioLogado usuarioLogado);
        AnuidadeEmpresa Prescrever(int anuidadeEmpresaID, UsuarioLogado usuarioLogado);
        void InserirAnuidadeEmAbertoSistemaLegado(Titulo titulo, int ano, List<int> anos, List<BoletoGaleraPoco> boletos);
        List<AnuidadeEmpresa> MontarAnuidades(Titulo titulo, ETipoAnuidade tipoAnuidade, UsuarioLogado usuarioLogado);
        Titulo MontarDivida(EmpresaSistema empresaSistema, int ano, UsuarioLogado usuarioLogado);
        Titulo MontarDivida(Titulo titulo, int ano, UsuarioLogado usuarioLogado);
        Titulo MontarDividaProporcional(EmpresaSistema empresaSistema, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        Titulo MontarDividaProporcional(Titulo titulo, ETipoAnuidade tipoAnuidade, int ano, EMes eMesRegistro, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado);
        void AtualizarParaNovoBoleto(AnuidadeEmpresaParcela anuidadeEmpresaParcela, UsuarioLogado usuarioLogado);
        void InserirParcelasDeAnuidade(Titulo titulo, UsuarioLogado usuarioLogado);
        AnuidadeEmpresa AtualizarAnuidadeParcelaBaixadaAutomatica(int empresaSistemaID, UsuarioLogado usuarioLogado);
        void AtualizarAnuidadeParcelaBaixadaAutomatica(Action<int, bool, string> processamentoAnuidadeParcelaEmpresa, UsuarioLogado usuarioLogado);
    }
}