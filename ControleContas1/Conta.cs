using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace ControleContas1
{
    class Conta
    {
        private string _numero;
        private decimal _saldo;
        private Cliente _titular;
        private Agencia _agencia;

        public Conta(string numero, decimal saldoInicial, Cliente titular, Agencia agencia)
        {
            if (titular == null)
                throw new ArgumentException("A conta deve ter um titular.");

            if (agencia == null)
                throw new ArgumentException("A conta deve pertencer a uma agência.");

            if (saldoInicial <= 10)
                throw new ArgumentException("O saldo inicial deve ser superior a R$10,00.");

            _numero = numero;
            _saldo = saldoInicial;
            _titular = titular;
            _agencia = agencia;
        }

        public string Numero
        {
            get => _numero;
            set => _numero = value;
        }

        public decimal Saldo
        {
            get => _saldo;
            set
            {
                if (value >= 0)
                    _saldo = value;
                else
                    throw new ArgumentException("O saldo não pode ser negativo.");
            }
        }

        public Cliente Titular
        {
            get => _titular;
            set
            {
                if (value == null)
                    throw new ArgumentException("A conta deve ter um titular.");
                _titular = value;
            }
        }

        public Agencia Agencia
        {
            get => _agencia;
            set
            {
                if (value == null)
                    throw new ArgumentException("A conta deve pertencer a uma agência.");
                _agencia = value;
            }
        }

        public decimal Sacar(decimal valor)
        {
            decimal taxaSaque = 0.10m;
            decimal totalDebito = valor + taxaSaque;

            if (valor <= 0)
                throw new ArgumentException("O valor do saque deve ser positivo.");

            if (totalDebito > _saldo)
                throw new ArgumentException(
                    $"Saldo insuficiente. Saldo atual: {_saldo:C2}. " +
                    $"Valor necessário (saque + taxa): {totalDebito:C2}.");

            _saldo -= totalDebito;
            Console.WriteLine($"[Saque] R${valor:F2} debitado + R$0,10 de taxa. Saldo atual: {_saldo:C2}");
            return _saldo;
        }

        public void Depositar(decimal valor)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor do depósito deve ser positivo.");
            _saldo += valor;
            Console.WriteLine($"[Depósito] R${valor:F2} depositado. Saldo atual: {_saldo:C2}");
        }

        public void Transferir(decimal valor, Conta contaDestino)
        {
            if (valor <= 0)
                throw new ArgumentException("O valor da transferência deve ser positivo.");

            decimal taxaSaque = 0.10m;
            decimal totalDebito = valor + taxaSaque;

            if (totalDebito > _saldo)
                throw new ArgumentException(
                    $"Saldo insuficiente para transferência. Saldo atual: {_saldo:C2}. " +
                    $"Necessário (valor + taxa): {totalDebito:C2}.");

            _saldo -= totalDebito;
            contaDestino._saldo += valor;

            Console.WriteLine($"\n[Transferência] R${valor:F2} de conta {_numero} → conta {contaDestino.Numero} (+ R$0,10 de taxa)");
            Console.WriteLine($"  Conta {_numero} ({_titular.Nome}): {_saldo:C2}");
            Console.WriteLine($"  Conta {contaDestino.Numero} ({contaDestino.Titular.Nome}): {contaDestino.Saldo:C2}");
        }
    }
}