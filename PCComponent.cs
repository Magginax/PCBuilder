// Základní třída pro PC komponenty
public class PCComponent
{
    public string Name { get; set; }
    public string Manufacturer { get; set; }
    public Dictionary<string, string> Parameters { get; set; }

    public PCComponent()
    {
        Parameters = new Dictionary<string, string>();
    }
}

// Procesor
public class CPU : PCComponent
{
    public string Socket { get; set; }
    public int TDP { get; set; }
    public string MemoryType { get; set; } // DDR4, DDR5
    public int MaxMemorySpeed { get; set; }
    public int MaxMemoryCapacity { get; set; }
}

// Základní deska
public class Motherboard : PCComponent
{
    public string Socket { get; set; }
    public string Chipset { get; set; }
    public string FormFactor { get; set; }
    public string MemoryType { get; set; } // DDR4, DDR5
    public int MemorySlots { get; set; }
    public int MaxMemorySpeed { get; set; }
    public int MaxMemoryCapacity { get; set; }
    public string PCIeVersion { get; set; }
}

// RAM paměť
public class RAM : PCComponent
{
    public string MemoryType { get; set; } // DDR4, DDR5
    public int Speed { get; set; } // MHz
    public int Capacity { get; set; } // GB
    public int Modules { get; set; } // Počet modulů
    public int Voltage { get; set; }
}

// Grafická karta
public class GPU : PCComponent
{
    public int PowerConsumption { get; set; } // TDP v W nebo doporučený výkon zdroje
    public int TDP { get; set; } // Skutečný TDP grafické karty
    public string PCIeVersion { get; set; }
    public int Length { get; set; } // mm
    public int RequiredPCIePins { get; set; } // 6-pin, 8-pin, atd.
}

// Zdroj
public class PSU : PCComponent
{
    public int Wattage { get; set; }
    public string Efficiency { get; set; } // 80+ Bronze, Gold, Platinum
    public string FormFactor { get; set; } // ATX, SFX
    public int PCIe6PinConnectors { get; set; }
    public int PCIe8PinConnectors { get; set; }
}

// Úložiště
public class Storage : PCComponent
{
    public string Type { get; set; } // SSD, HDD, NVMe
    public int Capacity { get; set; } // GB
    public string Interface { get; set; } // SATA, M.2, PCIe
}

// Výsledek kontroly kompatibility
public class CompatibilityResult
{
    public bool IsCompatible { get; set; }
    public List<string> Errors { get; set; }
    public List<string> Warnings { get; set; }
    public string Summary { get; set; }

    public CompatibilityResult()
    {
        Errors = new List<string>();
        Warnings = new List<string>();
        IsCompatible = true;
    }
}
