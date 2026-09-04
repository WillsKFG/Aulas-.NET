relogio.Restart();

for (int  i = 0; i < repeticoes; i++)
{
    StringBuilder construtorDeEtiqueta = new StringBuilder();
    construtorDaEtiqueta.Append(codigo);
    construtorDaEtiqueta.Append(" - ");
    construtorDaEtiqueta.Append(nome);
    etiqueta = construtorDaEtiqueta.ToString();
}

relogio.Stop();
Console.WriteLine($"    Com StringBuilder : {relogio.ElapsedMilliseconds} ms");
