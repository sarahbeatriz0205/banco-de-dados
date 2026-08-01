// Incrementação e decrementação
using System;

public class Incremento {
  int value = 1;
  value++;
  Console.WriteLine("First: " + value);

  // Recupera o valor de "value" e mostra numa f-string (cadeia de caracteres), mas não mostra o valor depois da incrementação
  // O valor foi incrementado depois de recuperado e mostrado na f-string
  Console.WriteLine($"Second: {value++}");

  // Mostra o valor que foi incrementado na linha 12
  Console.WriteLine("Third: " + value);

  // Incrementa o valor e mostra na f-string (altera a ordem que foi feita na linha 12
  Console.WriteLine($"Fourth: {++value}");
}