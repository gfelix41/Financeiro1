using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleContas1
{
    class Agencia
    {
        private int _numero;
        private string _cep;
        private string _telefone;
        private Banco _banco;

        public int Numero
        {
            get => _numero;
            set => _numero = value;
        }

        public string Cep
        {
            get => _cep;
            set => _cep = value;
        }

        public string Telefone
        {
            get => _telefone;
            set => _telefone = value;
        }

        public Banco Banco
        {
            get => _banco;
            set
            {
                if (value == null)
                    throw new ArgumentException("A agência deve pertencer a um banco.");
                _banco = value;
            }
        }

        public Agencia(int numero, string cep, string telefone, Banco banco)
        {
            Numero = numero;
            Cep = cep;
            Telefone = telefone;
            Banco = banco;
        }
    }
}