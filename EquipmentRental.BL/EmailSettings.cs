using System.Text.Json;

namespace EquipmentRental.BL;

/// <summary>
/// Gmail settings kept in email_settings.json.
/// </summary>
public class EmailSettings
{
    public bool Enabled { get; set; } = false;
    public string GmailAddress { get; set; } = "";
    public string AppPassword { get; set; } = "";
    public string DisplayName { get; set; } = "Equipment Rental";

    public bool IsConfigured =>
        Enabled &&
        !string.IsNullOrWhiteSpace(GmailAddress) &&
        !string.IsNullOrWhiteSpace(AppPassword);

    private static readonly JsonSerializerOptions Options =
        new() { WriteIndented = true };

    public static EmailSettings Load(string path)
    {
        try
        {
            if (!File.Exists(path))
            {
                var template = new EmailSettings();
                var folder = Path.GetDirectoryName(path);

                if (!string.IsNullOrEmpty(folder))
                    Directory.CreateDirectory(folder);

                File.WriteAllText(
                    path,
                    JsonSerializer.Serialize(template, Options));

                return template;
            }

            return JsonSerializer.Deserialize<EmailSettings>(
                File.ReadAllText(path), Options)
                ?? new EmailSettings();
        }
        catch
        {
            return new EmailSettings();
        }
    }
}