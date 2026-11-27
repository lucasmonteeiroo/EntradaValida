Console.WriteLine("--- Validação de Número ---\n");

int numeroDigitado = -1;

while (numeroDigitado < 0 || numeroDigitado > 9)
{
    Console.Write("Insira um número de 1 a 9 (digite 0 para sair)...: ");
    numeroDigitado = Convert.ToInt32(Console.ReadLine());
}

if (numeroDigitado == 0)
{
    Console.WriteLine("\nVocê optou por encerrar a operação.");
}
else
{
    Console.WriteLine($"\nValor informado: {numeroDigitado}");
}

Console.WriteLine("\nObrigado pela participação!");
