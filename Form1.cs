namespace PCBuilder;

/// <summary>
/// Hlavní formulář aplikace PC Builder
/// </summary>
public partial class Form1 : Form
{
    private readonly ComponentService _componentService;

    // Uložené komponenty
    private CPU? cpu = null;
    private Motherboard? motherboard = null;
    private List<RAM> rams = new List<RAM>();
    private List<GPU> gpus = new List<GPU>();
    private PSU? psu = null;
    private List<Storage> storages = new List<Storage>();

    public Form1()
    {
        InitializeComponent();
        _componentService = new ComponentService();
    }

    /// <summary>
    /// Wrapper pro async obsluhu kliknutí - volá se z event handleru
    /// </summary>
    public async void button1_Click(object sender, EventArgs e)
    {
        await Button1_ClickAsync(sender, e);
    }

    /// <summary>
    /// Async obsluha kliknutí na tlačítko "Načíst komponentu"
    /// </summary>
    private async Task Button1_ClickAsync(object sender, EventArgs e)
    {
        string url = textBox1.Text?.Trim() ?? string.Empty;

        // Validace URL
        if (string.IsNullOrWhiteSpace(url))
        {
            MessageBox.Show("Prosím zadejte URL adresu komponenty!", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!Utilities.IsValidUrl(url))
        {
            MessageBox.Show("Zadaná URL adresa není platná!\n\nPříklad správné URL:\nhttps://www.alza.cz/intel-core-i7-13700k-d7219031.htm",
                "Neplatná URL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (!Utilities.IsSupportedShop(url))
        {
            MessageBox.Show("Tato URL není z podporovaného e-shopu!\n\nAktuálně podporované e-shopy:\n• alza.cz",
                "Nepodporovaný e-shop", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Zkontrolujeme, zda je vybrán typ komponenty
        string componentType = GetSelectedComponentType();
        if (string.IsNullOrEmpty(componentType))
        {
            MessageBox.Show("Prosím vyberte typ komponenty!", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Zakážeme tlačítko během načítání
        button1.Enabled = false;

        try
        {
            Console.WriteLine($"\n=== Načítání komponenty: {componentType} ===");
            Console.WriteLine($"URL: {url}");

            // Získáme parametry i debug informace pomocí Selenium
            var (parameters, debugInfo) = await _componentService.GetParametersFromUrlWithSelenium(url);

            // Vypíšeme debug informace do konzole
            Console.WriteLine(debugInfo);

            // Uložíme komponentu podle typu
            if (parameters.Count > 0)
            {
                SaveComponent(componentType, parameters, url);

                Console.WriteLine($"\n✓ Úspěšně uloženo {parameters.Count} parametrů jako: {componentType}");

                // Aktualizujeme zobrazení uložených komponent
                UpdateComponentsDisplay();
            }
            else
            {
                Console.WriteLine("✗ Žádné parametry nenalezeny");
                MessageBox.Show("Žádné parametry nenalezeny", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n✗ CHYBA: {ex.Message}");
            Console.WriteLine($"Stack trace: {ex.StackTrace}");
            MessageBox.Show($"Chyba při načítání: {ex.Message}", "Chyba", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // Znovu povolíme tlačítko
            button1.Enabled = true;
        }
    }

    /// <summary>
    /// Zjistí vybraný typ komponenty z radio buttonů
    /// </summary>
    /// <returns>Název vybraného typu komponenty nebo prázdný řetězec</returns>
    private string GetSelectedComponentType()
    {
        if (radioButton1.Checked) return "Základní deska";
        if (radioButton2.Checked) return "Procesor";
        if (radioButton3.Checked) return "Zdroj";
        if (radioButton4.Checked) return "Grafická karta";
        if (radioButton5.Checked) return "Operační paměť";
        if (radioButton6.Checked) return "Uložiště";
        if (radioButton7.Checked) return "Chladič procesoru";
        if (radioButton8.Checked) return "Skříň";
        return "";
    }

    /// <summary>
    /// Uloží načtenou komponentu do příslušné proměnné podle typu
    /// </summary>
    /// <param name="componentType">Typ komponenty</param>
    /// <param name="parameters">Dictionary s parametry komponenty</param>
    /// <param name="url">URL adresa produktu</param>
    private void SaveComponent(string componentType, Dictionary<string, string> parameters, string url)
    {
        // Získáme název produktu z URL nebo parametrů
        string productName = url.Split('/').LastOrDefault() ?? "Neznámý produkt";

        switch (componentType)
        {
            case "Procesor":
                if (cpu != null)
                {
                    var result = MessageBox.Show(
                        $"Procesor je již uložen: {cpu.Name}\n\nChcete jej přepsat?",
                        "Komponenta již existuje",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                        return;
                }
                cpu = _componentService.ParseCPU(parameters, productName);
                break;

            case "Základní deska":
                if (motherboard != null)
                {
                    var result = MessageBox.Show(
                        $"Základní deska je již uložena: {motherboard.Name}\n\nChcete ji přepsat?",
                        "Komponenta již existuje",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                        return;
                }
                motherboard = _componentService.ParseMotherboard(parameters, productName);
                break;

            case "Operační paměť":
                if (rams.Count > 0)
                {
                    string ramList = string.Join("\n", rams.Select((r, i) => $"{i + 1}. {r.Name}"));
                    var result = MessageBox.Show(
                        $"Operační paměť je již uložena:\n{ramList}\n\nChcete přepsat nebo přidat další RAM?",
                        "Komponenta již existuje",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Cancel)
                        return;

                    if (result == DialogResult.Yes) // Přepsat vše
                    {
                        rams.Clear();
                    }
                    // DialogResult.No znamená přidat další
                }
                rams.Add(_componentService.ParseRAM(parameters, productName));
                Console.WriteLine($"Celkem RAM: {rams.Count}");
                break;

            case "Grafická karta":
                if (gpus.Count > 0)
                {
                    string gpuList = string.Join("\n", gpus.Select((g, i) => $"{i + 1}. {g.Name}"));
                    var result = MessageBox.Show(
                        $"Grafické karty jsou již uloženy:\n{gpuList}\n\nChcete přepsat nebo přidat další GPU?",
                        "Komponenta již existuje",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Cancel)
                        return;

                    if (result == DialogResult.Yes) // Přepsat vše
                    {
                        gpus.Clear();
                    }
                    // DialogResult.No znamená přidat další
                }
                gpus.Add(_componentService.ParseGPU(parameters, productName));
                Console.WriteLine($"Celkem GPU: {gpus.Count}");
                break;

            case "Zdroj":
                if (psu != null)
                {
                    var result = MessageBox.Show(
                        $"Zdroj je již uložen: {psu.Name}\n\nChcete jej přepsat?",
                        "Komponenta již existuje",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (result == DialogResult.No)
                        return;
                }
                psu = _componentService.ParsePSU(parameters, productName);
                break;

            case "Uložiště":
                if (storages.Count > 0)
                {
                    string storageList = string.Join("\n", storages.Select((s, i) => $"{i + 1}. {s.Name}"));
                    var result = MessageBox.Show(
                        $"Úložiště je již uloženo:\n{storageList}\n\nChcete přepsat nebo přidat další disk?",
                        "Komponenta již existuje",
                        MessageBoxButtons.YesNoCancel,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Cancel)
                        return;

                    if (result == DialogResult.Yes) // Přepsat vše
                    {
                        storages.Clear();
                    }
                    // DialogResult.No znamená přidat další
                }
                storages.Add(_componentService.ParseStorage(parameters, productName));
                Console.WriteLine($"Celkem úložišť: {storages.Count}");
                break;
        }
    }

    /// <summary>
    /// Aktualizuje zobrazení uložených komponent v UI
    /// </summary>
    private void UpdateComponentsDisplay()
    {
        // Vyprázdníme tableLayoutPanel
        tableLayoutPanel1.Controls.Clear();
        tableLayoutPanel1.RowStyles.Clear();
        tableLayoutPanel1.RowCount = 0;

        int row = 0;

        // Přidáme řádky pro každou uloženou komponentu s jejími parametry
        if (cpu != null)
        {
            AddComponentWithParameters("CPU", cpu.Name, cpu.Parameters, ref row);
        }
        if (motherboard != null)
        {
            AddComponentWithParameters("Základní deska", motherboard.Name, motherboard.Parameters, ref row);
        }
        for (int i = 0; i < rams.Count; i++)
        {
            AddComponentWithParameters($"RAM #{i + 1}", rams[i].Name, rams[i].Parameters, ref row);
        }
        for (int i = 0; i < gpus.Count; i++)
        {
            AddComponentWithParameters($"GPU #{i + 1}", gpus[i].Name, gpus[i].Parameters, ref row);
        }
        if (psu != null)
        {
            AddComponentWithParameters("Zdroj", psu.Name, psu.Parameters, ref row);
        }
        for (int i = 0; i < storages.Count; i++)
        {
            AddComponentWithParameters($"Úložiště #{i + 1}", storages[i].Name, storages[i].Parameters, ref row);
        }

        tableLayoutPanel1.RowCount = row;
    }

    /// <summary>
    /// Přidá komponentu s jejími parametry do tableLayoutPanel
    /// </summary>
    /// <param name="type">Typ komponenty (např. "CPU", "GPU")</param>
    /// <param name="name">Název komponenty</param>
    /// <param name="parameters">Dictionary s parametry</param>
    /// <param name="row">Číslo řádku v tabulce (předáváno referencí)</param>
    private void AddComponentWithParameters(string type, string name, Dictionary<string, string> parameters, ref int row)
    {
        // Přidáme hlavičku komponenty
        tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var labelType = new Label
        {
            Text = type + ":",
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Margin = new Padding(0, 10, 0, 5)
        };

        var labelName = new Label
        {
            Text = name,
            AutoSize = true,
            Font = new Font(Font, FontStyle.Bold),
            Margin = new Padding(0, 10, 0, 5)
        };

        tableLayoutPanel1.Controls.Add(labelType, 0, row);
        tableLayoutPanel1.Controls.Add(labelName, 1, row);
        row++;

        // Přidáme všechny parametry
        foreach (var param in parameters)
        {
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var labelParamName = new Label
            {
                Text = "  " + param.Key + ":",
                AutoSize = true,
                ForeColor = Color.Gray,
                Margin = new Padding(10, 2, 0, 2)
            };

            var labelParamValue = new Label
            {
                Text = param.Value,
                AutoSize = true,
                Margin = new Padding(0, 2, 0, 2)
            };

            tableLayoutPanel1.Controls.Add(labelParamName, 0, row);
            tableLayoutPanel1.Controls.Add(labelParamValue, 1, row);
            row++;
        }
    }

    /// <summary>
    /// Obsluha kliknutí na tlačítko "Zkontrolovat kompatibilitu"
    /// </summary>
    public void CheckCompatibilityButton_Click(object sender, EventArgs e)
    {
        var result = _componentService.CheckCompatibility(cpu, motherboard, rams, gpus, psu);

        string message = result.Summary + "\n\n";

        if (result.Errors.Count > 0)
        {
            message += "CHYBY:\n";
            foreach (var error in result.Errors)
            {
                message += "• " + error + "\n";
            }
            message += "\n";
        }

        if (result.Warnings.Count > 0)
        {
            message += "VAROVÁNÍ:\n";
            foreach (var warning in result.Warnings)
            {
                message += "• " + warning + "\n";
            }
        }

        if (result.Errors.Count == 0 && result.Warnings.Count == 0)
        {
            message += "Všechny komponenty jsou plně kompatibilní!";
        }

        MessageBox.Show(message, "Výsledek kontroly kompatibility",
            MessageBoxButtons.OK,
            result.IsCompatible ? MessageBoxIcon.Information : MessageBoxIcon.Error);
    }

    /// <summary>
    /// Obsluha načtení formuláře - inicializuje úvodní text
    /// </summary>
    private void Form1_Load(object sender, EventArgs e)
    {
        label3.Text =
            "Tento program vám pomůže ověřit, zda jsou vybrané PC komponenty vzájemně kompatibilní.\n" +
            "Jak na to? Stačí vložit URL komponenty z alza.cz, program automaticky načte její parametry.\n" +
            "Poté můžete zkontrolovat, jestli spolu jednotlivé komponenty opravdu fungují.\n" +
            "Například zadáte URL procesoru s paticí AMD5 a URL základní desky s paticí AMD5 – program vám potvrdí, že jsou kompatibilní.";
    }
}

