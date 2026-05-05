using ControleContas1;

Banco banco = new Banco();
banco.Nome = "Banco Exemplo S.A.";
banco.Numero = 341;

Agencia agencia = new Agencia(1234, "13010-111", "(19) 3333-4444", banco);

Cliente titular1 = new Cliente();
titular1.Nome = "Ana Silva";
titular1.Cpf = "12345678901";
titular1.AnoNascimento = 1990;

Cliente titular2 = new Cliente();
titular2.Nome = "Carlos Souza";
titular2.Cpf = "98765432100";
titular2.AnoNascimento = 1985;

Conta conta1 = new Conta("1234", 1234.42m, titular1, agencia);
Conta conta2 = new Conta("654321", 2341.42m, titular2, agencia);

decimal saldoInicialTotal = conta1.Saldo + conta2.Saldo;

Console.WriteLine("=== Estado Inicial ===");
Console.WriteLine($"Conta {conta1.Numero} ({conta1.Titular.Nome}): {conta1.Saldo:C2}");
Console.WriteLine($"Conta {conta2.Numero} ({conta2.Titular.Nome}): {conta2.Saldo:C2}");
Console.WriteLine($"Saldo total das duas contas: {(conta1.Saldo + conta2.Saldo):C2}");
Console.WriteLine($"Conta com maior saldo: {(conta1.Saldo >= conta2.Saldo ? conta1.Numero : conta2.Numero)}");
Console.WriteLine($"Saldo inicial total geral: {saldoInicialTotal:C2}");

Console.WriteLine($"\nIdade de {titular1.Nome}: {titular1.IdadeEmRomano()} anos (em romano)");
Console.WriteLine($"Idade de {titular2.Nome}: {titular2.IdadeEmRomano()} anos (em romano)");

Console.WriteLine("\n=== Operações ===");
conta1.Sacar(100m);

conta2.Depositar(500m);

conta1.Transferir(200m, conta2);

Console.WriteLine("\n=== Teste de Erros ===");
try
{
    Conta contaInvalida = new Conta("9999", 50m, null, agencia);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Erro esperado: {ex.Message}");
}

try
{
    Conta contaInvalida2 = new Conta("8888", 5m, titular1, agencia);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Erro esperado: {ex.Message}");
}

try
{
    conta1.Sacar(99999m);
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Erro esperado: {ex.Message}");
}