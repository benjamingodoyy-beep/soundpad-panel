using SoundpadConnector;

using var soundpad = new Soundpad();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
try
{
    await soundpad.ConnectAsync().WaitAsync(timeout.Token);
    var count = await soundpad.GetSoundFileCount().WaitAsync(timeout.Token);
    Console.WriteLine("Sonidos en la lista: " + count.Value);
    Console.WriteLine("Pulsa Enter para reproducir el sonido 1.");
    Console.ReadLine();
    var r = await soundpad.PlaySound(1, true, true).WaitAsync(timeout.Token);
    Console.WriteLine(r.IsSuccessful ? "Orden enviada." : "Soundpad rechazo la orden.");
}
catch (Exception e)
{
    Console.Error.WriteLine("Fallo: " + e.Message);
}
Console.WriteLine("Pulsa Enter para salir.");
Console.ReadLine();
