namespace PCBuilder;

/// <summary>
/// Základní třída pro všechny PC komponenty
/// </summary>
public class PCComponent
{
    /// <summary>
    /// Název komponenty
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Výrobce komponenty
    /// </summary>
    public string Manufacturer { get; set; } = string.Empty;

    /// <summary>
    /// Slovník všech parametrů načtených z webu
    /// </summary>
    public Dictionary<string, string> Parameters { get; set; }

    public PCComponent()
    {
        Parameters = new Dictionary<string, string>();
    }
}

/// <summary>
/// Procesor (CPU)
/// </summary>
public class CPU : PCComponent
{
    /// <summary>
    /// Patice procesoru (např. LGA1700, AM5)
    /// </summary>
    public string Socket { get; set; } = string.Empty;

    /// <summary>
    /// Tepelný výkon (Thermal Design Power) v Wattech
    /// </summary>
    public int TDP { get; set; }

    /// <summary>
    /// Typ podporované paměti (DDR4, DDR5)
    /// </summary>
    public string MemoryType { get; set; } = string.Empty;

    /// <summary>
    /// Maximální podporovaná frekvence paměti v MHz
    /// </summary>
    public int MaxMemorySpeed { get; set; }

    /// <summary>
    /// Maximální podporovaná kapacita paměti v GB
    /// </summary>
    public int MaxMemoryCapacity { get; set; }
}

/// <summary>
/// Základní deska (Motherboard)
/// </summary>
public class Motherboard : PCComponent
{
    /// <summary>
    /// Patice pro procesor (např. LGA1700, AM5)
    /// </summary>
    public string Socket { get; set; } = string.Empty;

    /// <summary>
    /// Chipset základní desky (např. Z790, B650)
    /// </summary>
    public string Chipset { get; set; } = string.Empty;

    /// <summary>
    /// Form factor (ATX, Micro-ATX, Mini-ITX)
    /// </summary>
    public string FormFactor { get; set; } = string.Empty;

    /// <summary>
    /// Typ podporované paměti (DDR4, DDR5)
    /// </summary>
    public string MemoryType { get; set; } = string.Empty;

    /// <summary>
    /// Počet slotů pro operační paměť
    /// </summary>
    public int MemorySlots { get; set; }

    /// <summary>
    /// Maximální podporovaná frekvence paměti v MHz
    /// </summary>
    public int MaxMemorySpeed { get; set; }

    /// <summary>
    /// Maximální podporovaná kapacita paměti v GB
    /// </summary>
    public int MaxMemoryCapacity { get; set; }

    /// <summary>
    /// Verze PCIe (např. "PCIe 4.0", "PCIe 5.0")
    /// </summary>
    public string PCIeVersion { get; set; } = string.Empty;
}

/// <summary>
/// Operační paměť (RAM)
/// </summary>
public class RAM : PCComponent
{
    /// <summary>
    /// Typ paměti (DDR4, DDR5)
    /// </summary>
    public string MemoryType { get; set; } = string.Empty;

    /// <summary>
    /// Frekvence paměti v MHz
    /// </summary>
    public int Speed { get; set; }

    /// <summary>
    /// Kapacita jednoho modulu v GB
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Počet modulů v balení
    /// </summary>
    public int Modules { get; set; }

    /// <summary>
    /// Napětí v milivoltech
    /// </summary>
    public int Voltage { get; set; }
}

/// <summary>
/// Grafická karta (GPU)
/// </summary>
public class GPU : PCComponent
{
    /// <summary>
    /// Doporučený výkon zdroje v Wattech (zahrnuje celý systém)
    /// </summary>
    public int PowerConsumption { get; set; }

    /// <summary>
    /// Skutečný TDP grafické karty v Wattech
    /// </summary>
    public int TDP { get; set; }

    /// <summary>
    /// Verze PCIe (např. "PCIe 4.0", "PCIe 5.0")
    /// </summary>
    public string PCIeVersion { get; set; } = string.Empty;

    /// <summary>
    /// Délka grafické karty v milimetrech
    /// </summary>
    public int Length { get; set; }

    /// <summary>
    /// Požadovaný počet PCIe pinů (6-pin, 8-pin, atd.)
    /// </summary>
    public int RequiredPCIePins { get; set; }
}

/// <summary>
/// Zdroj (PSU - Power Supply Unit)
/// </summary>
public class PSU : PCComponent
{
    /// <summary>
    /// Výkon zdroje v Wattech
    /// </summary>
    public int Wattage { get; set; }

    /// <summary>
    /// Certifikace účinnosti (80+ Bronze, Gold, Platinum, Titanium)
    /// </summary>
    public string Efficiency { get; set; } = string.Empty;

    /// <summary>
    /// Form factor zdroje (ATX, SFX)
    /// </summary>
    public string FormFactor { get; set; } = string.Empty;

    /// <summary>
    /// Počet 6-pin PCIe konektorů
    /// </summary>
    public int PCIe6PinConnectors { get; set; }

    /// <summary>
    /// Počet 8-pin PCIe konektorů
    /// </summary>
    public int PCIe8PinConnectors { get; set; }
}

/// <summary>
/// Úložiště (Storage)
/// </summary>
public class Storage : PCComponent
{
    /// <summary>
    /// Typ úložiště (SSD, HDD, NVMe)
    /// </summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Kapacita úložiště v GB
    /// </summary>
    public int Capacity { get; set; }

    /// <summary>
    /// Rozhraní (SATA, M.2, PCIe)
    /// </summary>
    public string Interface { get; set; } = string.Empty;
}

/// <summary>
/// Výsledek kontroly kompatibility PC komponent
/// </summary>
public class CompatibilityResult
{
    /// <summary>
    /// Zda jsou komponenty kompatibilní (true = kompatibilní, false = nekomatibilní)
    /// </summary>
    public bool IsCompatible { get; set; }

    /// <summary>
    /// Seznam kritických chyb bránících kompatibilitě
    /// </summary>
    public List<string> Errors { get; set; }

    /// <summary>
    /// Seznam varování (komponenty fungují, ale s omezeními)
    /// </summary>
    public List<string> Warnings { get; set; }

    /// <summary>
    /// Textové shrnutí výsledků kontroly
    /// </summary>
    public string Summary { get; set; } = string.Empty;

    public CompatibilityResult()
    {
        Errors = new List<string>();
        Warnings = new List<string>();
        IsCompatible = true;
    }
}
