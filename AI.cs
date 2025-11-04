using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System.Text.Json;

namespace PCBuilder;

/// <summary>
/// Služba pro načítání parametrů PC komponent z webových stránek a kontrolu jejich kompatibility
/// </summary>
public class ComponentService
{
    // Konstanty pro kalkulaci výkonu zdroje
    private const int ADDITIONAL_GPU_POWER_RESERVE = 50; // Wattů rezervy na každou další GPU
    private const int BASE_SYSTEM_POWER_WITHOUT_GPU = 100; // Wattů pro systém bez GPU (MB, RAM, disky, atd.)
    private const double PSU_SAFETY_MARGIN = 1.1; // 10% bezpečnostní rezerva nad požadovaným výkonem
    private const int PAGE_LOAD_DELAY_MS = 3000; // Čekání na načtení JavaScript v milisekundách
    private const int SELENIUM_TIMEOUT_SECONDS = 30; // Maximální čas pro načtení stránky

    /// <summary>
    /// Načte parametry komponenty z URL pomocí Selenium WebDriver (zvládá JavaScript)
    /// </summary>
    /// <param name="url">URL adresa produktu</param>
    /// <returns>Tuple obsahující Dictionary parametrů a debug informace</returns>
    public async Task<(Dictionary<string, string> parameters, string debugInfo)> GetParametersFromUrlWithSelenium(string url)
    {
        var parameters = new Dictionary<string, string>();
        var debugInfo = "";

        ChromeDriver? driver = null;

        try
        {
            debugInfo += $"Načítám URL: {url}\n";
            debugInfo += "Spouštím Chrome browser...\n";

            // Nastavení Chrome options
            var options = new ChromeOptions();
            options.AddArgument("--headless=new"); // Běží na pozadí (neviditelný)
            options.AddArgument("--disable-gpu");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--disable-blink-features=AutomationControlled");
            options.AddArgument("--user-agent=Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");

            // Skrytí skutečnosti, že používáme Selenium
            options.AddExcludedArgument("enable-automation");
            options.AddAdditionalOption("useAutomationExtension", false);

            // Vytvoření WebDriver s timeoutem
            driver = new ChromeDriver(options);
            driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(SELENIUM_TIMEOUT_SECONDS);

            // Skrytí webdriver vlastnosti
            driver.ExecuteScript("Object.defineProperty(navigator, 'webdriver', {get: () => undefined})");

            debugInfo += "Chrome browser spuštěn\n";
            debugInfo += "Načítám stránku...\n";

            // Načtení stránky
            driver.Navigate().GoToUrl(url);

            // Počkat na načtení stránky (můžeme počkat na konkrétní element)
            debugInfo += "Čekám na načtení obsahu...\n";
            await Task.Delay(PAGE_LOAD_DELAY_MS);

            // Získání HTML
            string html = driver.PageSource;
            debugInfo += $"Staženo {html.Length} znaků HTML\n";

            // Uložení HTML do souboru
            string workingDir = Directory.GetCurrentDirectory();
            string htmlFilePath = Path.Combine(workingDir, "alza_download.html");
            File.WriteAllText(htmlFilePath, html);
            debugInfo += $"HTML uloženo do: {htmlFilePath}\n";

            // Parsování HTML pomocí HtmlAgilityPack
            var htmlDoc = new HtmlAgilityPack.HtmlDocument();
            htmlDoc.LoadHtml(html);
            debugInfo += "HTML úspěšně naparsováno\n";

            // Hledání divů s třídou "row js-param" a data atributy
            debugInfo += "Hledám parametry pomocí data-parameter atributů...\n";
            var paramRows = htmlDoc.DocumentNode.SelectNodes("//div[contains(@class, 'row') and contains(@class, 'js-param')]");

            if (paramRows != null && paramRows.Count > 0)
            {
                debugInfo += $"Nalezeno {paramRows.Count} řádků s parametry\n";

                foreach (var row in paramRows)
                {
                    // Čteme data atributy přímo z divu
                    string parameterName = row.GetAttributeValue("data-parameter-name", "");
                    string parameterValue = row.GetAttributeValue("data-parameter-value", "");

                    if (!string.IsNullOrEmpty(parameterName) && !string.IsNullOrEmpty(parameterValue))
                    {
                        // Dekódujeme HTML entity (&nbsp;, &quot;, atd.)
                        parameterName = System.Net.WebUtility.HtmlDecode(parameterName);
                        parameterValue = System.Net.WebUtility.HtmlDecode(parameterValue);

                        parameters[parameterName] = parameterValue;
                        debugInfo += $"  - {parameterName}: {parameterValue}\n";
                    }
                }

                debugInfo += $"\nÚspěšně načteno {parameters.Count} parametrů\n";
            }
            else
            {
                debugInfo += "Nepodařilo se najít žádné parametry s třídou 'row js-param'\n";
            }

            // Uložení parametrů jako JSON
            if (parameters.Count > 0)
            {
                string jsonFilePath = Path.Combine(workingDir, "alza_parameters.json");
                var jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                };
                string jsonContent = JsonSerializer.Serialize(parameters, jsonOptions);
                File.WriteAllText(jsonFilePath, jsonContent);
                debugInfo += $"Parametry uloženy jako JSON do: {jsonFilePath}\n";
            }
        }
        catch (Exception ex)
        {
            debugInfo += $"CHYBA: {ex.Message}\n";
            debugInfo += $"Stack trace: {ex.StackTrace}";
        }
        finally
        {
            // Zavření browseru
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                debugInfo += "\nChrome browser zavřen";
            }
        }

        return (parameters, debugInfo);
    }

    /// <summary>
    /// Načte parametry komponenty z URL pomocí HttpClient (nefunguje pro stránky vyžadující JavaScript)
    /// </summary>
    /// <param name="url">URL adresa produktu</param>
    /// <returns>Tuple obsahující Dictionary parametrů a debug informace</returns>
    public async Task<(Dictionary<string, string> parameters, string debugInfo)> GetParametersFromUrl(string url)
    {
        var parameters = new Dictionary<string, string>();
        var debugInfo = "";

        try
        {
            debugInfo += $"Načítám URL: {url}\n";

            // Stažení HTML z URL
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromSeconds(30);

                // Nastavení hlaviček aby request vypadal jako z reálného prohlížeče
                httpClient.DefaultRequestHeaders.Add("User-Agent",
                    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
                httpClient.DefaultRequestHeaders.Add("Accept",
                    "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
                httpClient.DefaultRequestHeaders.Add("Accept-Language", "cs-CZ,cs;q=0.9,en;q=0.8");
                httpClient.DefaultRequestHeaders.Add("Accept-Encoding", "gzip, deflate, br");
                httpClient.DefaultRequestHeaders.Add("Referer", "https://www.alza.cz/");
                httpClient.DefaultRequestHeaders.Add("DNT", "1");
                httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
                httpClient.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");
                httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
                httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
                httpClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "same-origin");
                httpClient.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
                httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Not_A Brand\";v=\"8\", \"Chromium\";v=\"131\", \"Google Chrome\";v=\"131\"");
                httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
                httpClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
                httpClient.DefaultRequestHeaders.Add("Cache-Control", "max-age=0");

                debugInfo += "Odesílám HTTP požadavek...\n";

                // Vytvoříme HttpRequestMessage pro lepší kontrolu
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                var response = await httpClient.SendAsync(request);

                debugInfo += $"Status kód: {(int)response.StatusCode} ({response.StatusCode})\n";

                if (!response.IsSuccessStatusCode)
                {
                    debugInfo += $"CHYBA: Server vrátil {response.StatusCode}\n";
                    debugInfo += "TIP: Zkuste URL otevřít v prohlížeči a zkopírovat HTML kód ručně,\n";
                    debugInfo += "nebo použijte browser extension pro stažení dat.\n";
                    return (parameters, debugInfo);
                }

                string html = await response.Content.ReadAsStringAsync();
                debugInfo += $"Staženo {html.Length} znaků HTML\n";

                // Parsování HTML pomocí HtmlAgilityPack
                var htmlDoc = new HtmlAgilityPack.HtmlDocument();
                htmlDoc.LoadHtml(html);
                debugInfo += "HTML úspěšně naparsováno\n";

                // Najdeme element s id="parameters"
                var parametersDiv = htmlDoc.GetElementbyId("parameters");

                if (parametersDiv != null)
                {
                    debugInfo += "Element 'parameters' nalezen\n";

                    // Najdeme všechny řádky s parametry (třída "row")
                    var rows = parametersDiv.SelectNodes(".//div[contains(@class, 'row') and contains(@class, 'js-param')]");

                    if (rows != null)
                    {
                        debugInfo += $"Nalezeno {rows.Count} řádků s parametry\n";

                        foreach (var row in rows)
                        {
                            // Získáme název parametru
                            var nameNode = row.SelectSingleNode(".//div[@class='name typeName first' or contains(@class, 'name typeName first')]");
                            string parameterName = nameNode?.InnerText.Trim();

                            // Získáme hodnotu parametru
                            var valueNode = row.SelectSingleNode(".//span[@class='value']");
                            string parameterValue = valueNode?.InnerText.Trim();

                            if (!string.IsNullOrEmpty(parameterName) && !string.IsNullOrEmpty(parameterValue))
                            {
                                parameters[parameterName] = parameterValue;
                            }
                        }

                        debugInfo += $"Úspěšně načteno {parameters.Count} parametrů";
                    }
                    else
                    {
                        debugInfo += "Nenalezeny žádné řádky s parametry";
                    }
                }
                else
                {
                    debugInfo += "Element 'parameters' nenalezen!";
                }
            }
        }
        catch (Exception ex)
        {
            debugInfo += $"CHYBA: {ex.Message}\n";
            debugInfo += $"Stack trace: {ex.StackTrace}";
        }

        return (parameters, debugInfo);
    }

    /// <summary>
    /// Provede kontrolu kompatibility mezi vybranými PC komponentami
    /// </summary>
    /// <param name="cpu">Procesor (může být null)</param>
    /// <param name="motherboard">Základní deska (může být null)</param>
    /// <param name="rams">Seznam operačních pamětí</param>
    /// <param name="gpus">Seznam grafických karet</param>
    /// <param name="psu">Zdroj (může být null)</param>
    /// <returns>Výsledek kontroly kompatibility obsahující chyby a varování</returns>
    public CompatibilityResult CheckCompatibility(CPU? cpu, Motherboard? motherboard, List<RAM> rams, List<GPU> gpus, PSU? psu)
    {
        var result = new CompatibilityResult();

        Console.WriteLine("\n=== Kontrola kompatibility ===");
        Console.WriteLine($"CPU: {cpu?.Name ?? "Není nastaveno"}");
        Console.WriteLine($"Motherboard: {motherboard?.Name ?? "Není nastaveno"}");
        Console.WriteLine($"RAM: {(rams.Count > 0 ? $"{rams.Count}x RAM" : "Není nastaveno")}");
        if (rams.Count > 0)
        {
            for (int i = 0; i < rams.Count; i++)
            {
                Console.WriteLine($"  RAM #{i + 1}: {rams[i].Name}");
            }
        }
        Console.WriteLine($"GPU: {(gpus.Count > 0 ? $"{gpus.Count}x GPU" : "Není nastaveno")}");
        if (gpus.Count > 0)
        {
            for (int i = 0; i < gpus.Count; i++)
            {
                Console.WriteLine($"  GPU #{i + 1}: {gpus[i].Name}");
            }
        }
        Console.WriteLine($"PSU: {psu?.Name ?? "Není nastaveno"}");
        Console.WriteLine();

        // 1. Kontrola socketu CPU a základní desky
        if (cpu != null && motherboard != null)
        {
            Console.WriteLine($"Kontrola socketu: CPU='{cpu.Socket}' vs MB='{motherboard.Socket}'");

            if (string.IsNullOrEmpty(cpu.Socket) || string.IsNullOrEmpty(motherboard.Socket))
            {
                result.Warnings.Add("VAROVÁNÍ: Socket nebyl rozpoznán u CPU nebo základní desky");
            }
            else if (cpu.Socket != motherboard.Socket)
            {
                result.IsCompatible = false;
                result.Errors.Add($"NEKOMPATIBILNÍ: CPU socket ({cpu.Socket}) neodpovídá socketu základní desky ({motherboard.Socket})");
            }
            else
            {
                Console.WriteLine("✓ Socket je kompatibilní");
            }
        }

        // 2. Kontrola typu paměti
        if (cpu != null && motherboard != null && rams.Count > 0)
        {
            // CPU a základní deska musí podporovat stejný typ paměti
            if (!string.IsNullOrEmpty(cpu.MemoryType) && !string.IsNullOrEmpty(motherboard.MemoryType))
            {
                Console.WriteLine($"Kontrola paměti: CPU='{cpu.MemoryType}' vs MB='{motherboard.MemoryType}'");
                if (cpu.MemoryType != motherboard.MemoryType)
                {
                    result.IsCompatible = false;
                    result.Errors.Add($"NEKOMPATIBILNÍ: CPU podporuje {cpu.MemoryType}, ale základní deska podporuje {motherboard.MemoryType}");
                }
            }

            // RAM musí odpovídat typu podporovanému CPU a základní deskou
            foreach (var ram in rams)
            {
                if (!string.IsNullOrEmpty(ram.MemoryType) && !string.IsNullOrEmpty(motherboard.MemoryType))
                {
                    if (ram.MemoryType != motherboard.MemoryType)
                    {
                        result.IsCompatible = false;
                        result.Errors.Add($"NEKOMPATIBILNÍ: RAM typ ({ram.MemoryType}) neodpovídá základní desce ({motherboard.MemoryType})");
                    }
                    else
                    {
                        Console.WriteLine($"✓ RAM {ram.Name}: Typ paměti je kompatibilní");
                    }
                }
            }
        }

        // 3. Kontrola rychlosti paměti
        if (cpu != null && rams.Count > 0)
        {
            foreach (var ram in rams)
            {
                if (ram.Speed > cpu.MaxMemorySpeed && cpu.MaxMemorySpeed > 0)
                {
                    result.Warnings.Add($"VAROVÁNÍ: RAM rychlost ({ram.Speed} MHz) překračuje maximální podporovanou rychlost CPU ({cpu.MaxMemorySpeed} MHz). RAM poběží na nižší frekvenci.");
                }
            }
        }

        if (motherboard != null && rams.Count > 0)
        {
            foreach (var ram in rams)
            {
                if (ram.Speed > motherboard.MaxMemorySpeed && motherboard.MaxMemorySpeed > 0)
                {
                    result.Warnings.Add($"VAROVÁNÍ: RAM rychlost ({ram.Speed} MHz) překračuje maximální podporovanou rychlost základní desky ({motherboard.MaxMemorySpeed} MHz)");
                }
            }
        }

        // 4. Kontrola kapacity paměti
        if (motherboard != null && rams.Count > 0)
        {
            int totalModules = rams.Sum(r => r.Modules);
            int totalRAM = rams.Sum(r => r.Capacity * r.Modules);

            if (totalModules > motherboard.MemorySlots && motherboard.MemorySlots > 0)
            {
                result.IsCompatible = false;
                result.Errors.Add($"NEKOMPATIBILNÍ: Celkový počet RAM modulů ({totalModules}) překračuje počet slotů na základní desce ({motherboard.MemorySlots})");
            }

            if (totalRAM > motherboard.MaxMemoryCapacity && motherboard.MaxMemoryCapacity > 0)
            {
                result.Warnings.Add($"VAROVÁNÍ: Celková kapacita RAM ({totalRAM} GB) může překročit maximální podporovanou kapacitu základní desky ({motherboard.MaxMemoryCapacity} GB)");
            }

            Console.WriteLine($"✓ RAM: Celkem {totalModules} modulů, {totalRAM}GB");
        }

        // 5. Kontrola výkonu zdroje
        if (psu != null && gpus.Count > 0)
        {
            int requiredPower;
            string powerBreakdown = "";

            if (gpus.Count == 1)
            {
                // Pro 1 GPU použijeme doporučený výkon (zahrnuje už celý systém)
                requiredPower = gpus[0].PowerConsumption;
                Console.WriteLine($"Kalkulace zdroje: 1x GPU, doporučený výkon: {requiredPower}W");

                powerBreakdown = $"\n\nRozpis spotřeby:\n" +
                                $"• {gpus[0].Name}: {gpus[0].PowerConsumption}W (doporučený výkon zdroje - zahrnuje celý systém)\n" +
                                $"• CELKEM: {requiredPower}W";
            }
            else
            {
                // Pro více GPU: Doporučený výkon první GPU + TDP dalších GPU + 50W rezerva na každou další
                // Seřadíme GPU podle doporučeného výkonu sestupně
                var sortedGpus = gpus.OrderByDescending(g => g.PowerConsumption).ToList();
                requiredPower = sortedGpus[0].PowerConsumption; // Nejvyšší doporučený výkon (zahrnuje CPU + systém + 1 GPU)

                Console.WriteLine($"Kalkulace zdroje pro {gpus.Count}x GPU:");
                Console.WriteLine($"  - Základ (systém + nejsilnější GPU): {sortedGpus[0].PowerConsumption}W");

                powerBreakdown = $"\n\nRozpis spotřeby:\n" +
                                $"• {sortedGpus[0].Name}: {sortedGpus[0].PowerConsumption}W (doporučený výkon - zahrnuje CPU + systém + GPU)\n";

                // Přičteme TDP dalších GPU
                for (int i = 1; i < sortedGpus.Count; i++)
                {
                    int additionalPower = sortedGpus[i].TDP + ADDITIONAL_GPU_POWER_RESERVE;
                    requiredPower += additionalPower;
                    Console.WriteLine($"  - GPU #{i + 1} (TDP + rezerva): +{additionalPower}W");
                    powerBreakdown += $"• {sortedGpus[i].Name}: {sortedGpus[i].TDP}W TDP + {ADDITIONAL_GPU_POWER_RESERVE}W rezerva = {additionalPower}W\n";
                }

                Console.WriteLine($"  - CELKEM: {requiredPower}W");
                powerBreakdown += $"• CELKEM: {requiredPower}W";
            }

            if (psu.Wattage < requiredPower)
            {
                result.IsCompatible = false;
                result.Errors.Add($"NEKOMPATIBILNÍ: Výkon zdroje ({psu.Wattage}W) je nedostatečný. Požadovaný výkon: {requiredPower}W{powerBreakdown}");
            }
            else if (psu.Wattage < requiredPower * PSU_SAFETY_MARGIN)
            {
                result.Warnings.Add($"VAROVÁNÍ: Výkon zdroje ({psu.Wattage}W) je těsně nad požadovaným ({requiredPower}W). Zvažte silnější zdroj pro budoucí rozšíření.{powerBreakdown}");
            }
            else
            {
                Console.WriteLine($"✓ PSU: {psu.Wattage}W je dostatečný (požadovaný: {requiredPower}W)");
            }
        }
        else if (psu != null && cpu != null)
        {
            // Pokud není GPU, spočítáme alespoň základní spotřebu CPU + základní spotřeba systému
            int estimatedPower = cpu.TDP + BASE_SYSTEM_POWER_WITHOUT_GPU;
            string powerBreakdown = $"\n\nRozpis spotřeby:\n" +
                                   $"• {cpu.Name}: {cpu.TDP}W (TDP)\n" +
                                   $"• Ostatní komponenty: ~{BASE_SYSTEM_POWER_WITHOUT_GPU}W\n" +
                                   $"• CELKEM: {estimatedPower}W";

            if (psu.Wattage < estimatedPower)
            {
                result.Warnings.Add($"VAROVÁNÍ: Výkon zdroje ({psu.Wattage}W) může být nedostatečný. Odhadovaná spotřeba: {estimatedPower}W{powerBreakdown}");
            }
            else
            {
                Console.WriteLine($"✓ PSU: {psu.Wattage}W je dostatečný (odhadovaná spotřeba: {estimatedPower}W)");
            }
        }

        // 6. Kontrola PCIe konektorů pro GPU
        // Tuto kontrolu přeskočíme, protože Alza neuvádí počet PCIe pinů konzistentně

        // 7. Kontrola PCIe verze
        if (motherboard != null && gpus.Count > 0)
        {
            // PCIe je zpětně kompatibilní, ale můžeme varovat při downgrade
            foreach (var gpu in gpus)
            {
                if (!string.IsNullOrEmpty(gpu.PCIeVersion) && !string.IsNullOrEmpty(motherboard.PCIeVersion))
                {
                    try
                    {
                        double gpuVersion = double.Parse(gpu.PCIeVersion.Replace("PCIe ", "").Replace(".", ","));
                        double mbVersion = double.Parse(motherboard.PCIeVersion.Replace("PCIe ", "").Replace(".", ","));

                        if (gpuVersion > mbVersion)
                        {
                            result.Warnings.Add($"VAROVÁNÍ: GPU podporuje {gpu.PCIeVersion}, ale základní deska jen {motherboard.PCIeVersion}. GPU bude fungovat, ale s nižší propustností.");
                        }
                    }
                    catch { /* Ignore parsing errors */ }
                }
            }
        }

        // 8. Vytvoření shrnutí
        if (result.IsCompatible && result.Warnings.Count == 0)
        {
            result.Summary = "✓ Všechny komponenty jsou plně kompatibilní!";
        }
        else if (result.IsCompatible && result.Warnings.Count > 0)
        {
            result.Summary = $"✓ Komponenty jsou kompatibilní, ale existuje {result.Warnings.Count} varování.";
        }
        else
        {
            result.Summary = $"✗ Komponenty NEJSOU kompatibilní! Nalezeno {result.Errors.Count} kritických problémů.";
        }

        return result;
    }

    /// <summary>
    /// Parsuje parametry procesoru z Dictionary do objektu CPU
    /// </summary>
    /// <param name="parameters">Dictionary s parametry načtenými z webu</param>
    /// <param name="name">Název komponenty</param>
    /// <returns>Objekt CPU s naparsovanými parametry</returns>
    public CPU ParseCPU(Dictionary<string, string> parameters, string name = "")
    {
        var cpu = new CPU { Name = name, Parameters = parameters };

        // Parsování specifických parametrů - klíče z Alza.cz
        if (parameters.ContainsKey("Patice")) cpu.Socket = parameters["Patice"];
        if (parameters.ContainsKey("Socket")) cpu.Socket = parameters["Socket"];
        if (parameters.ContainsKey("TDP")) cpu.TDP = Utilities.ParseInt(parameters["TDP"]);
        if (parameters.ContainsKey("Příkon procesoru")) cpu.TDP = Utilities.ParseInt(parameters["Příkon procesoru"]);
        if (parameters.ContainsKey("Typ paměti")) cpu.MemoryType = parameters["Typ paměti"];
        if (parameters.ContainsKey("Maximální frekvence paměti")) cpu.MaxMemorySpeed = Utilities.ParseInt(parameters["Maximální frekvence paměti"]);
        if (parameters.ContainsKey("Maximální velikost paměti")) cpu.MaxMemoryCapacity = Utilities.ParseInt(parameters["Maximální velikost paměti"]);

        Console.WriteLine($"[ParseCPU] Socket: {cpu.Socket}, TDP: {cpu.TDP}W, Memory: {cpu.MemoryType}");
        return cpu;
    }

    /// <summary>
    /// Parsuje parametry základní desky z Dictionary do objektu Motherboard
    /// </summary>
    public Motherboard ParseMotherboard(Dictionary<string, string> parameters, string name = "")
    {
        var mb = new Motherboard { Name = name, Parameters = parameters };

        if (parameters.ContainsKey("Patice")) mb.Socket = parameters["Patice"];
        if (parameters.ContainsKey("Socket")) mb.Socket = parameters["Socket"];
        if (parameters.ContainsKey("Chipset")) mb.Chipset = parameters["Chipset"];
        if (parameters.ContainsKey("Form factor")) mb.FormFactor = parameters["Form factor"];
        if (parameters.ContainsKey("Provedení")) mb.FormFactor = parameters["Provedení"];
        if (parameters.ContainsKey("Typ paměti")) mb.MemoryType = parameters["Typ paměti"];
        if (parameters.ContainsKey("Počet slotů")) mb.MemorySlots = Utilities.ParseInt(parameters["Počet slotů"]);
        if (parameters.ContainsKey("Počet slotů RAM")) mb.MemorySlots = Utilities.ParseInt(parameters["Počet slotů RAM"]);
        if (parameters.ContainsKey("Maximální frekvence")) mb.MaxMemorySpeed = Utilities.ParseInt(parameters["Maximální frekvence"]);
        if (parameters.ContainsKey("Maximální frekvence paměti")) mb.MaxMemorySpeed = Utilities.ParseInt(parameters["Maximální frekvence paměti"]);
        if (parameters.ContainsKey("Maximální kapacita")) mb.MaxMemoryCapacity = Utilities.ParseInt(parameters["Maximální kapacita"]);
        if (parameters.ContainsKey("Maximální velikost paměti")) mb.MaxMemoryCapacity = Utilities.ParseInt(parameters["Maximální velikost paměti"]);
        if (parameters.ContainsKey("Verze PCI Express")) mb.PCIeVersion = parameters["Verze PCI Express"];

        Console.WriteLine($"[ParseMotherboard] Socket: {mb.Socket}, Chipset: {mb.Chipset}, Memory: {mb.MemoryType}");
        return mb;
    }

    /// <summary>
    /// Parsuje parametry operační paměti z Dictionary do objektu RAM
    /// </summary>
    public RAM ParseRAM(Dictionary<string, string> parameters, string name = "")
    {
        var ram = new RAM { Name = name, Parameters = parameters };

        if (parameters.ContainsKey("Typ paměti")) ram.MemoryType = parameters["Typ paměti"];
        if (parameters.ContainsKey("Frekvence")) ram.Speed = Utilities.ParseInt(parameters["Frekvence"]);
        if (parameters.ContainsKey("Frekvence paměti")) ram.Speed = Utilities.ParseInt(parameters["Frekvence paměti"]);
        if (parameters.ContainsKey("Kapacita")) ram.Capacity = Utilities.ParseInt(parameters["Kapacita"]);
        if (parameters.ContainsKey("Velikost operační paměti RAM")) ram.Capacity = Utilities.ParseInt(parameters["Velikost operační paměti RAM"]);
        if (parameters.ContainsKey("Počet modulů")) ram.Modules = Utilities.ParseInt(parameters["Počet modulů"]);
        if (parameters.ContainsKey("Počet modulů v balení")) ram.Modules = Utilities.ParseInt(parameters["Počet modulů v balení"]);
        if (parameters.ContainsKey("Napětí")) ram.Voltage = Utilities.ParseInt(parameters["Napětí"]);

        Console.WriteLine($"[ParseRAM] Type: {ram.MemoryType}, Speed: {ram.Speed}MHz, Capacity: {ram.Capacity}GB, Modules: {ram.Modules}");
        return ram;
    }

    /// <summary>
    /// Parsuje parametry grafické karty z Dictionary do objektu GPU
    /// </summary>
    public GPU ParseGPU(Dictionary<string, string> parameters, string name = "")
    {
        var gpu = new GPU { Name = name, Parameters = parameters };

        // Nejdřív načteme skutečné TDP
        if (parameters.ContainsKey("Spotřeba")) gpu.TDP = Utilities.ParseInt(parameters["Spotřeba"]);
        if (parameters.ContainsKey("TDP")) gpu.TDP = Utilities.ParseInt(parameters["TDP"]);
        if (parameters.ContainsKey("Příkon grafické karty")) gpu.TDP = Utilities.ParseInt(parameters["Příkon grafické karty"]);

        if (parameters.ContainsKey("Verze PCI Express")) gpu.PCIeVersion = parameters["Verze PCI Express"];
        if (parameters.ContainsKey("Délka")) gpu.Length = Utilities.ParseInt(parameters["Délka"]);
        if (parameters.ContainsKey("Délka grafické karty")) gpu.Length = Utilities.ParseInt(parameters["Délka grafické karty"]);

        // Doporučený výkon zdroje je důležitější - zahrnuje celý systém
        if (parameters.ContainsKey("Doporučený výkon zdroje"))
        {
            gpu.PowerConsumption = Utilities.ParseInt(parameters["Doporučený výkon zdroje"]);
        }
        else
        {
            // Pokud není doporučený výkon, použijeme TDP
            gpu.PowerConsumption = gpu.TDP;
        }

        Console.WriteLine($"[ParseGPU] Power: {gpu.PowerConsumption}W (TDP: {gpu.TDP}W), PCIe: {gpu.PCIeVersion}, Length: {gpu.Length}mm");
        return gpu;
    }

    /// <summary>
    /// Parsuje parametry zdroje z Dictionary do objektu PSU
    /// </summary>
    public PSU ParsePSU(Dictionary<string, string> parameters, string name = "")
    {
        var psu = new PSU { Name = name, Parameters = parameters };

        if (parameters.ContainsKey("Výkon")) psu.Wattage = Utilities.ParseInt(parameters["Výkon"]);
        if (parameters.ContainsKey("Výkon zdroje")) psu.Wattage = Utilities.ParseInt(parameters["Výkon zdroje"]);
        if (parameters.ContainsKey("Účinnost")) psu.Efficiency = parameters["Účinnost"];
        if (parameters.ContainsKey("Certifikace")) psu.Efficiency = parameters["Certifikace"];
        if (parameters.ContainsKey("Form factor")) psu.FormFactor = parameters["Form factor"];
        if (parameters.ContainsKey("Provedení")) psu.FormFactor = parameters["Provedení"];
        if (parameters.ContainsKey("PCIe 6-pin konektory")) psu.PCIe6PinConnectors = Utilities.ParseInt(parameters["PCIe 6-pin konektory"]);
        if (parameters.ContainsKey("PCIe 8-pin konektory")) psu.PCIe8PinConnectors = Utilities.ParseInt(parameters["PCIe 8-pin konektory"]);

        Console.WriteLine($"[ParsePSU] Wattage: {psu.Wattage}W, Efficiency: {psu.Efficiency}");
        return psu;
    }

    /// <summary>
    /// Parsuje parametry úložiště z Dictionary do objektu Storage
    /// </summary>
    public Storage ParseStorage(Dictionary<string, string> parameters, string name = "")
    {
        var storage = new Storage { Name = name, Parameters = parameters };

        if (parameters.ContainsKey("Typ")) storage.Type = parameters["Typ"];
        if (parameters.ContainsKey("Typ disku")) storage.Type = parameters["Typ disku"];
        if (parameters.ContainsKey("Kapacita")) storage.Capacity = Utilities.ParseInt(parameters["Kapacita"]);
        if (parameters.ContainsKey("Celková kapacita")) storage.Capacity = Utilities.ParseInt(parameters["Celková kapacita"]);
        if (parameters.ContainsKey("Rozhraní")) storage.Interface = parameters["Rozhraní"];
        if (parameters.ContainsKey("Připojení")) storage.Interface = parameters["Připojení"];

        Console.WriteLine($"[ParseStorage] Type: {storage.Type}, Capacity: {storage.Capacity}GB, Interface: {storage.Interface}");
        return storage;
    }
}