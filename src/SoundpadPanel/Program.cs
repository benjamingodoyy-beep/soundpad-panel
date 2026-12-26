using SoundpadConnector;

using var soundpad = new Soundpad();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
try
{
    await soundpad.ConnectAsync().WaitAsync(timeout.Token);
    var count = await soundpad.GetSoundFileCount().WaitAsync(timeout.Token);
    Console.WriteLine("Sonidos en la lista: " + count.Value);
    while (true)
    {
        Console.Write("Numero de sonido (1-10), o 0 para salir: ");
        if (!int.TryParse(Console.ReadLine(), out var n) || n == 0) break;
        using var t = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var r = await soundpad.PlaySound(n, true, true).WaitAsync(t.Token);
        Console.WriteLine(r.IsSuccessful ? "Orden enviada." : "Soundpad rechazo la orden.");
    }
}
catch (Exception e)
{
    Console.Error.WriteLine("Fallo: " + e.Message);
}
