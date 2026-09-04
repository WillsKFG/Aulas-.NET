using System.Diagnostics;
int totalDeProdutos = 20000;
Stopwatch relogio = new Stopwatch();


relogio.Start();    // liga o cronometro

string relatorio = "";
for (int i = 1; i<= totalDeProdutos; i++)
{
    relatorio += $"Produto {i}\n";
}

relogio.Stop();      // desliga
Console.WriteLine($"    Com +=          : {relogio.ElapsedMilliseconds} ms");