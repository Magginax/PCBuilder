# PC Builder

PC Builder je desktopová aplikace pro kontrolu kompatibility PC komponent vytvořená v C# s Windows Forms. Aplikace automaticky stahuje parametry komponent z webových stránek (např. Alza.cz) pomocí Selenium a kontroluje jejich vzájemnou kompatibilitu.

## Funkce

- **Automatické načítání parametrů**: Stahuje parametry komponent přímo z URL pomocí Selenium WebDriver
- **Podpora více typů komponent**:
  - Procesory (CPU)
  - Základní desky (Motherboard)
  - Operační paměti (RAM) - podpora více modulů
  - Grafické karty (GPU) - podpora více karet
  - Zdroje (PSU)
  - Úložiště (Storage) - podpora více disků
  - Chladiče procesoru
  - Skříně

- **Kontrola kompatibility**:
  - Socket CPU a základní desky
  - Typ paměti (DDR4/DDR5)
  - Rychlost a kapacita paměti
  - Výkon zdroje s detailním rozpisem spotřeby
  - PCIe verze
  - Počet slotů RAM

## Požadavky

- .NET 9.0 nebo vyšší
- Windows Forms
- Chrome browser (pro Selenium WebDriver)

### NuGet balíčky

```xml
<PackageReference Include="HtmlAgilityPack" Version="1.12.4" />
<PackageReference Include="Selenium.WebDriver" Version="4.27.0" />
<PackageReference Include="Selenium.WebDriver.ChromeDriver" Version="131.0.6778.8700" />
```

## Instalace

1. Naklonujte repozitář
2. Otevřete `PCBuilder.sln` ve Visual Studio
3. Obnovte NuGet balíčky
4. Sestavte a spusťte projekt

## Použití

1. **Výběr typu komponenty**: Vyberte typ komponenty pomocí radio buttonů (Procesor, Základní deska, atd.)
2. **Zadání URL**: Vložte URL produktu z podporovaného e-shopu (např. Alza.cz)
3. **Načtení**: Klikněte na tlačítko pro načtení parametrů
4. **Opakování**: Přidejte další komponenty podle potřeby
5. **Kontrola kompatibility**: Klikněte na tlačítko "Zkontrolovat kompatibilitu"

### Příklad použití

```
1. Vyberte "Procesor"
2. Vložte: https://www.alza.cz/intel-core-i7-13700k-d7219031.htm
3. Načtěte parametry
4. Vyberte "Základní deska"
5. Vložte URL základní desky
6. Zkontrolujte kompatibilitu
```

## Výpočet výkonu zdroje

Aplikace používá inteligentní systém pro výpočet požadovaného výkonu zdroje:

### Pro 1 GPU:
- Používá "Doporučený výkon zdroje" z parametrů GPU
- Tento parametr již zahrnuje spotřebu CPU + GPU + ostatních komponent

### Pro více GPU:
- Základ: Doporučený výkon nejsilnější GPU
- + TDP každé další GPU
- + 50W rezerva na každou další GPU

### Bez GPU:
- TDP procesoru + 100W pro ostatní komponenty

### Konstanty pro výpočet

Všechny hodnoty lze snadno upravit v `ComponentService.cs`:

```csharp
private const int ADDITIONAL_GPU_POWER_RESERVE = 50;      // Rezerva na další GPU (W)
private const int BASE_SYSTEM_POWER_WITHOUT_GPU = 100;    // Základní spotřeba systému (W)
private const double PSU_SAFETY_MARGIN = 1.1;             // 10% bezpečnostní rezerva
private const int PAGE_LOAD_DELAY_MS = 3000;              // Čekání na načtení stránky (ms)
```

## Struktura projektu

```
PCBuilder/
├── AI.cs (ComponentService)  # Logika pro načítání a parsování dat, kontrola kompatibility
├── PCComponent.cs            # Definice tříd pro komponenty (CPU, GPU, RAM, atd.)
├── Form1.cs                  # Hlavní formulář aplikace
├── Form1.Designer.cs         # Vygenerovaný kód pro UI
├── Program.cs                # Entry point aplikace
└── Utilities.cs              # Pomocné funkce
```

## Kontroly kompatibility

Aplikace provádí následující kontroly:

### 1. Socket CPU a základní desky
- ✓ Musí se shodovat (např. LGA1700, AM5)

### 2. Typ paměti
- ✓ CPU, základní deska a RAM musí podporovat stejný typ (DDR4/DDR5)

### 3. Rychlost paměti
- ⚠ Varování pokud RAM překračuje max. rychlost CPU/MB

### 4. Kapacita paměti
- ✗ Chyba pokud počet modulů překračuje počet slotů
- ⚠ Varování pokud celková kapacita překračuje maximum

### 5. Výkon zdroje
- ✗ Chyba pokud je výkon nedostatečný
- ⚠ Varování pokud je výkon těsně nad požadovaným (méně než 10% rezerva)
- Zobrazuje detailní rozpis spotřeby jednotlivých komponent

### 6. PCIe verze
- ⚠ Varování při downgrade (GPU má vyšší verzi než MB)

## Příklad výstupu kontroly

```
VAROVÁNÍ: Výkon zdroje (850W) je těsně nad požadovaným (800W).
Zvažte silnější zdroj pro budoucí rozšíření.

Rozpis spotřeby:
• GeForce RTX 4090: 750W (doporučený výkon - zahrnuje CPU + systém + GPU)
• GeForce RTX 4060: 120W TDP + 50W rezerva = 170W
• CELKEM: 920W
```

## Debug a logování

Aplikace loguje všechny operace do konzole:
- Načítání parametrů z URL
- Parsování jednotlivých komponent
- Kalkulace výkonu zdroje
- Výsledky kontrol kompatibility

Selenium také ukládá stažené HTML a JSON soubory do pracovního adresáře:
- `alza_download.html` - Stažený HTML kód stránky
- `alza_parameters.json` - Extrahované parametry

## Známá omezení

- Aplikace je optimalizována pro Alza.cz
- Vyžaduje spuštěný Chrome browser
- Kontrola PCIe konektorů není implementována (nekonzistentní data)
- Selenium běží v headless módu (neviditelný browser)

## Budoucí vylepšení

- Podpora více e-shopů
- Export konfigurace do souboru
- Import/export kompatibilních sestav
- Databáze kompatibilních komponent
- Doporučení alternativních komponent
- Kontrola rozměrů (GPU do skříně, chladič na MB)

## Licence

Tento projekt je vytvořen pro vzdělávací účely.

## Autor

Jakub

---

## Nedávné vylepšení (2025-11-04)

### Zlepšení kvality kódu
- ✅ **Opraveno pojmenování**: Proměnná `ai` přejmenována na `_componentService` (AI technologie není použita)
- ✅ **Opraveno async/await**: Správná implementace async event handlerů
- ✅ **Odstraněn duplicitní kód**: Metoda `ParseInt` byla v projektu duplicitně
- ✅ **Přidána validace vstupu**: Kontrola URL adres a podporovaných e-shopů
- ✅ **Přidán timeout pro Selenium**: 30 sekund pro načtení stránky

### Dokumentace
- ✅ **XML dokumentační komentáře** přidány ke všem veřejným metodám a třídám
- ✅ **Vytvořena komplexní dokumentace** projektu (viz PROJECT_REVIEW.md)

### Bezpečnost
- ✅ **Validace URL**: Kontrola formátu a whitelistu podporovaných domén
- ✅ **Lepší error handling**: Uživatelsky přívětivé chybové hlášky

### Více informací
Detailní přehled všech vylepšení a doporučení naleznete v souboru `PROJECT_REVIEW.md`.

---

## Poznámky pro vývojáře

### Přidání nového typu komponenty

1. Vytvořte novou třídu v `PCComponent.cs` děděním z `PCComponent`
2. Přidejte parsing metodu do `ComponentService.cs` (např. `ParseCooler`)
3. Přidejte případ do `SaveComponent` v `Form1.cs`
4. Přidejte kontroly do `CheckCompatibility` v `ComponentService.cs`
5. Přidejte radio button do formuláře

### Úprava parsing logiky

Parametry se načítají z HTML atributů `data-parameter-name` a `data-parameter-value`:

```csharp
string parameterName = row.GetAttributeValue("data-parameter-name", "");
string parameterValue = row.GetAttributeValue("data-parameter-value", "");
```

Pro přidání nového parametru stačí přidat kontrolu v příslušné `Parse*` metodě:

```csharp
if (parameters.ContainsKey("Nový parametr"))
    component.Property = ParseInt(parameters["Nový parametr"]);
```
