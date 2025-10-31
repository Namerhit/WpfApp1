using System;

namespace WpfApp1.Models;

public class AppVersion
{
    public int Id { get; set; }
    public string VersionNumber { get; set; }
    public DateTime BuildDate { get; set; }
    public ExecutableFile Executable { get; set; }
}