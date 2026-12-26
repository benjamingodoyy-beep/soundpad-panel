using SoundpadConnector;

using var soundpad = new Soundpad();
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
try
{
    await soundpad.ConnectAsync().WaitAsync(timeout.Token);
    var version = await soundpad.GetVersion().WaitAsync(timeout.Token);
    if (!version.IsSuccessful) throw new InvalidOperationException(version.ErrorMessage);
    Console.WriteLine("Conectado. Version de la API: " + version.Value);
}
catch (Exception e)
{
    Console.Error.WriteLine("No se pudo conectar: " + e.Message);
}
Console.WriteLine("Pulsa Enter para salir.");
Console.ReadLine();
