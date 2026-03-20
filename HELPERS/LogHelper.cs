using System.Text.Json;

public static class LogHelper
{
    private static string logFile = "Logs/usuarios_log.txt";

    public static void RegistrarUsuario(object usuario)
    {
        try
        {
            if (!File.Exists(logFile))
            {
                File.Create(logFile).Close();
            }

            var json = JsonSerializer.Serialize(usuario);

            File.AppendAllText(logFile, json + Environment.NewLine);
        }
        catch (Exception ex)
        {
            Console.WriteLine("APInueva_autenticacion_mediante_JSON_Web_Tokensr escribiendo log: " + ex.Message);
        }
    }

    public static List<string> LeerLogs()
    {
        if (!File.Exists(logFile))
        {
            return new List<string>();
        }

        return File.ReadAllLines(logFile).ToList();
    }
}