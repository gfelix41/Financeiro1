using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleContas1
{
    class Cliente
    {
        private string _nome;
        private string _cpf;
        private int _anoNascimento;

        public string Nome
        {
            get => _nome;
            set => _nome = value;
        }

        public string Cpf
        {
            get => _cpf;
            set
            {
                if (value.Length == 11)
                    _cpf = value;
                else
                    throw new ArgumentException("O CPF deve ter 11 dígitos (sem ponto e traço).");
            }
        }

        public int AnoNascimento
        {
            get => _anoNascimento;
            set
            {
                int anoMinimo = DateTime.Now.Year - 18;
                if (value <= anoMinimo)
                    _anoNascimento = value;
                else
                    throw new ArgumentException("O cliente deve ter mais de 18 anos.");
            }
        }

        public string IdadeEmRomano()
        {
            int idade = DateTime.Now.Year - _anoNascimento;
            return ConverterParaRomano(idade);
        }

        private static string ConverterParaRomano(int numero)
        {
            if (numero <= 0) return "N/A";

            int[] valores = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
            string[] simbolos = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

            string resultado = "";
            for (int i = 0; i < valores.Length; i++)
            {
                while (numero >= valores[i])
                {
                    resultado += simbolos[i];
                    numero -= valores[i];
                }
            }
            return resultado;
        }
    }
}