using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ControleContas1
{
    class Banco
    {
        private string _nome;
        private int _numero;

        public string Nome
        {
            get => _nome;
            set => _nome = value;
        }

        public int Numero
        {
            get => _numero;
            set => _numero = value;
        }
    }
}