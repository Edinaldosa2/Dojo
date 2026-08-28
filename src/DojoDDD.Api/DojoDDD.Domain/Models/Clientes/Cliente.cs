using DojoDDD.Api.DojoDDD.Domain.Common;
using System;

namespace DojoDDD.Api.DojoDDD.Domain.Models.Clientes
{
    public class Cliente
    {
        public string Id { get; private set; }
        public string Nome { get; private set; }
        public string Endereco { get; private set; }
        public int Idade { get; private set; }
        public decimal Saldo { get; private set; }

        private Cliente()
        {
        }

        public static Cliente Criar(string id, string nome, string endereco, int idade, decimal saldo)
        {
            return new Cliente
            {
                Id = Guard.TextoObrigatorio(id, nameof(id)),
                Nome = Guard.TextoObrigatorio(nome, nameof(nome)),
                Endereco = Guard.TextoOpcional(endereco),
                Idade = idade < 0 ? 0 : idade,
                Saldo = Math.Round(Guard.NaoNegativo(saldo, nameof(saldo)), 2)
            };
        }

        public void AtualizarDados(string nome, string endereco)
        {
            if (!string.IsNullOrWhiteSpace(nome))
                Nome = nome.Trim();

            if (!string.IsNullOrWhiteSpace(endereco))
                Endereco = endereco.Trim();
        }

        public bool PossuiSaldo(decimal valor)
        {
            return Saldo >= valor;
        }

        public void DebitarSaldo(decimal valor)
        {
            var debito = Math.Round(valor, 2);
            Guard.NaoNegativo(debito, nameof(valor));
            if (!PossuiSaldo(debito))
                throw new InvalidOperationException(Mensagens.SaldoInsuficiente);

            Saldo = Math.Round(Saldo - debito, 2);
        }

        public void CreditarSaldo(decimal valor)
        {
            var credito = Math.Round(valor, 2);
            Guard.NaoNegativo(credito, nameof(valor));
            Saldo = Math.Round(Saldo + credito, 2);
        }
    }
}
