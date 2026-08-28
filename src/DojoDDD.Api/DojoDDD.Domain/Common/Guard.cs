using System;

namespace DojoDDD.Api.DojoDDD.Domain.Common
{
    public static class Guard
    {
        public static string TextoObrigatorio(string valor, string nome)
        {
            if (string.IsNullOrWhiteSpace(valor))
                throw new ArgumentException($"{nome} é obrigatório.", nome);

            return valor.Trim();
        }

        public static string TextoOpcional(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? valor : valor.Trim();
        }

        public static int Positivo(int valor, string nome)
        {
            if (valor <= 0)
                throw new ArgumentOutOfRangeException(nome, $"{nome} deve ser maior que zero.");

            return valor;
        }

        public static decimal NaoNegativo(decimal valor, string nome)
        {
            if (valor < 0)
                throw new ArgumentOutOfRangeException(nome, $"{nome} não pode ser negativo.");

            return valor;
        }
    }
}
