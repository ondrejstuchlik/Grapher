# Vykreslování grafů do bitmap

Jednoduchý vykreslovač grafů v C# postavený na `System.Drawing`. Společná implementace je v `Grapher.cs`; každý příklad je samostatný projekt s vlastní referenční bitmapou.

## Struktura

```text
Grapher.cs
Examples/
  Example0/
    Example0.cs
    Example0.csproj
    reference_bitmap0.bmp
  ...
```

## Spuštění

Projekt vyžaduje Windows a .NET 10 SDK. Vyberte příklad a spusťte jej přímo v jeho složce:

```bash
cd Examples/Example0
dotnet run
```

Stejně lze spustit `Example1`, `Example2` nebo `Example3`. Program vytvoří `bitmap.bmp`, který lze porovnat se souborem `reference_bitmapN.bmp` ve stejné složce.

## Podpora platforem

Aktuální implementace je určená pro Windows: používá `System.Drawing.Common` a metoda `ShowImage()` spouští Průzkumníka Windows. Pokud není automatické otevření obrázku potřeba, lze volání `graph.ShowImage()` zakomentovat a ponechat pouze `SaveGraph()`.

To však samo o sobě nestačí pro Linux nebo macOS, protože `System.Drawing.Common` je v moderním .NET podporované pouze na Windows. Pro skutečně multiplatformní provoz by bylo nutné nahradit vykreslovací část například knihovnou SkiaSharp nebo ImageSharp; matematické funkce a veřejné rozhraní třídy `Graph` mohou zůstat podobné.
