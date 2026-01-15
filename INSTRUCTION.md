# 🎰 BLACKJACK - PROJEKTO INSTRUKCIJA

## 📋 TURINYS

1. [Projekto apžvalga](#projekto-apžvalga)
2. [Greita nuoroda](#greita-nuoroda)
3. [Failų struktūra](#failų-struktūra)
4. [Klasių diagrama](#klasių-diagrama)
5. [Žaidimo eiga](#žaidimo-eiga)
6. [Failų skaitymo tvarka](#failų-skaitymo-tvarka)
7. [Konfigūracijos keitimas](#konfigūracijos-keitimas)
8. [Testavimo scenarijai](#testavimo-scenarijai)
9. [Spalvų schema](#spalvų-schema)
10. [Troubleshooting](#troubleshooting)
11. [Version History](#version-history)

---

## 📖 PROJEKTO APŽVALGA

**Blackjack** - tai Windows Forms žaidimas, sukurtas C# kalba, naudojant .NET 8.0 framework.

### Pagrindinės funkcijos:
- 6 kaladžių batas (312 kortos)
- 3:2 Blackjack išmoka
- Insurance (draudimas) kai dalintojas rodo Ace
- Split funkcija porai
- Cash Out (50% statymo grąžinimas)
- Cutting card mechanizmas
- Kortų skaičiuoklis (card counter)

### Technologijos:
- **Kalba:** C# 12
- **Framework:** .NET 8.0
- **UI:** Windows Forms
- **Grafika:** GDI+ (System.Drawing)

---

## ⚡ GREITA NUORODA

### Penetration (Cutting Card) keitimas:
```
Failas: Constants/GameSettings.cs
Eilutė: ~47
Konstanta: PENETRATION

Reikšmės:
  0.15 = 15% (greitam testavimui)
  0.75 = 75% (standartinis)
```

### Pradinio balanso keitimas:
```
Failas: Constants/GameSettings.cs
Eilutė: ~57
Konstanta: STARTING_BALANCE = 100m
```

### Minimalaus statymo keitimas:
```
Failas: Constants/GameSettings.cs
Eilutė: ~63
Konstanta: MINIMUM_BET = 5m
```

### Blackjack išmokos keitimas:
```
Failas: Constants/GameSettings.cs
Eilutė: ~73
Konstanta: BLACKJACK_PAYOUT = 2.5m (3:2)
```

---

## 📁 FAILŲ STRUKTŪRA

```
Blackjack/
│
├── Program.cs                    # Įėjimo taškas
├── Blackjack.csproj             # Projekto konfigūracija
├── INSTRUCTION.md               # Ši instrukcija
│
├── Constants/                    # Konstantos
│   ├── GameSettings.cs          # Žaidimo nustatymai
│   └── ColorScheme.cs           # Spalvų paletė
│
├── Core/                         # Žaidimo logika
│   ├── Card.cs                  # Kortos klasė (Suit, Rank enum)
│   ├── Hand.cs                  # Rankos klasė
│   ├── Shoe.cs                  # Kortų batas
│   ├── Player.cs                # Žaidėjo klasė
│   ├── Dealer.cs                # Dalintojo klasė
│   └── GameController.cs        # Pagrindinis valdiklis
│
├── Controls/                     # Custom UI kontrolės
│   ├── VegasMenuButton.cs       # Meniu mygtukas
│   ├── GradientButton.cs        # Gradient mygtukas
│   ├── ChipButton.cs            # Žetono mygtukas
│   ├── CardPanel.cs             # Kortos vizualizacija
│   └── ShoePanel.cs             # Bato vizualizacija
│
└── UI/                           # Vartotojo sąsaja
    ├── MainMenuForm.cs          # Pagrindinis meniu
    ├── GameForm.cs              # Žaidimo langas (partial)
    ├── GameForm.UI.cs           # UI inicializacija
    ├── GameForm.Logic.cs        # Žaidimo logika
    └── GameForm.Animation.cs    # Piešimas ir animacijos
```

---

## 🏗️ KLASIŲ DIAGRAMA

```
┌─────────────────┐
│  GameController │ ◄── Pagrindinis žaidimo valdiklis
├─────────────────┤
│ + Shoe          │───────┐
│ + Player        │───┐   │
│ + Dealer        │─┐ │   │
│ + State         │ │ │   │
│ + Message       │ │ │   │
└─────────────────┘ │ │   │
                    │ │   │
    ┌───────────────┘ │   │
    ▼                 │   │
┌─────────┐           │   │
│ Dealer  │           │   │
├─────────┤           │   │
│ + Hand  │──┐        │   │
└─────────┘  │        │   │
             │   ┌────┘   │
             │   ▼        │
             │ ┌────────┐ │
             │ │ Player │ │
             │ ├────────┤ │
             │ │ + Hand │─┤
             │ │ +Split │─┤
             │ │+Balance│ │
             │ └────────┘ │
             │            │
             ▼            ▼
         ┌──────┐    ┌──────┐
         │ Hand │    │ Shoe │
         ├──────┤    ├──────┤
         │+Cards│◄───│+Cards│
         └──────┘    └──────┘
              │
              ▼
         ┌──────┐
         │ Card │
         ├──────┤
         │+ Suit│
         │+ Rank│
         └──────┘
```

---

## 🎮 ŽAIDIMO EIGA

### Tekstinė diagrama:

```
┌─────────────────────────────────────────────────────────────────┐
│                         PRADŽIA                                  │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│  1. BETTING - Žaidėjas stato žetonus                            │
│     • Pasirinkti žetoną ($5, $10, $20, $50, $100)               │
│     • Paspausti DEAL                                            │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│  2. DEALING - Dalinamos 4 kortos                                │
│     • Žaidėjas gauna 2 atviras kortas                          │
│     • Dalintojas gauna 1 atvirą + 1 uždengtą                   │
└─────────────────────────────────────────────────────────────────┘
                              │
              ┌───────────────┴───────────────┐
              ▼                               ▼
┌─────────────────────────┐     ┌─────────────────────────┐
│ Dalintojas rodo ACE?    │     │ Dalintojas nerodo ACE   │
│                         │     │                         │
│ → INSURANCE OFFERED     │     │ → PLAYER TURN           │
└─────────────────────────┘     └─────────────────────────┘
              │                               │
              ▼                               │
┌─────────────────────────┐                   │
│ Žaidėjas pasirenka:     │                   │
│ • YES - ima insurance   │                   │
│ • NO - atsisako         │                   │
└─────────────────────────┘                   │
              │                               │
              └───────────────┬───────────────┘
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│  3. PLAYER TURN - Žaidėjo veiksmai                              │
│                                                                  │
│  ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌─────────┐ ┌──────────┐  │
│  │   HIT   │ │  STAND  │ │ DOUBLE  │ │  SPLIT  │ │ CASH OUT │  │
│  │  Imti   │ │  Likti  │ │Dvigubint│ │ Dalinti │ │ Pasiduoti│  │
│  │ kortą   │ │         │ │ statymą │ │  porą   │ │   50%    │  │
│  └─────────┘ └─────────┘ └─────────┘ └─────────┘ └──────────┘  │
│                                                                  │
│  * DOUBLE galimas tik su 2 kortomis, ne po split               │
│  * SPLIT galimas tik su pora                                    │
│  * CASH OUT galimas po hit                                      │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│  4. DEALER TURN - Dalintojo ėjimas                              │
│     • Atskleidžia hole card                                     │
│     • Ima kortas kol < 17                                       │
│     • Stovi kai >= 17                                           │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────────┐
│  5. ROUND END - Rezultatas                                      │
│     • BLACKJACK: 3:2 išmoka                                     │
│     • WIN: 1:1 išmoka                                           │
│     • PUSH: Statymas grąžinamas                                 │
│     • LOSE: Statymas prarandamas                                │
└─────────────────────────────────────────────────────────────────┘
                              │
                              ▼
                    [ NEW ROUND arba GAME OVER ]
```

---

## 📚 FAILŲ SKAITYMO TVARKA

Rekomenduojama failų peržiūros seka norint suprasti projektą:

### 1. Konstantos (pradėti čia!)
| Failas | Tikslas |
|--------|---------|
| `Constants/GameSettings.cs` | Visi žaidimo parametrai |
| `Constants/ColorScheme.cs` | Spalvų paletė |

### 2. Core logika (žaidimo variklis)
| Failas | Tikslas |
|--------|---------|
| `Core/Card.cs` | Korta: Suit, Rank enum, GetValue() |
| `Core/Hand.cs` | Ranka: kortų kolekcija, GetValue(), IsBust() |
| `Core/Shoe.cs` | Batas: 6 kaladės, DrawCard(), cutting card |
| `Core/Player.cs` | Žaidėjas: balansas, statymai, split |
| `Core/Dealer.cs` | Dalintojas: ShouldDraw() AI |
| `Core/GameController.cs` | Visų komponentų koordinatorius |

### 3. Controls (UI komponentai)
| Failas | Tikslas |
|--------|---------|
| `Controls/CardPanel.cs` | Kortos vizualizacija |
| `Controls/ChipButton.cs` | Žetono mygtukas |
| `Controls/ShoePanel.cs` | Bato vizualizacija |
| `Controls/VegasMenuButton.cs` | Meniu mygtukas |
| `Controls/GradientButton.cs` | Gradient mygtukas |

### 4. UI (vartotojo sąsaja)
| Failas | Tikslas |
|--------|---------|
| `UI/MainMenuForm.cs` | Pagrindinis meniu |
| `UI/GameForm.cs` | Laukai ir konstruktorius |
| `UI/GameForm.UI.cs` | UI inicializacija |
| `UI/GameForm.Logic.cs` | Event handlers |
| `UI/GameForm.Animation.cs` | Piešimas |

### 5. Įėjimo taškas
| Failas | Tikslas |
|--------|---------|
| `Program.cs` | Main() metodas |

---

## ⚙️ KONFIGŪRACIJOS KEITIMAS

### Noriu pakeisti PENETRATION (cutting card poziciją):
```csharp
// Failas: Constants/GameSettings.cs
// Rasti eilutę:
public const double PENETRATION = 0.15;

// Pakeisti į norimą reikšmę:
// 0.15 = 15% (labai greitas testavimas)
// 0.50 = 50% (vidutinis)
// 0.75 = 75% (standartinis kazino)
// 0.85 = 85% (gilus penetration)
```

### Noriu pakeisti PRADINĮ BALANSĄ:
```csharp
// Failas: Constants/GameSettings.cs
// Rasti eilutę:
public const decimal STARTING_BALANCE = 100m;

// Pakeisti į norimą sumą:
public const decimal STARTING_BALANCE = 500m;
```

### Noriu pakeisti BLACKJACK IŠMOKĄ:
```csharp
// Failas: Constants/GameSettings.cs
// Rasti eilutę:
public const decimal BLACKJACK_PAYOUT = 2.5m;  // 3:2

// Pakeisti į 6:5 (mažiau palankų žaidėjui):
public const decimal BLACKJACK_PAYOUT = 2.2m;
```

### Noriu pridėti naują ŽETONO NOMINALĄ:
```csharp
// Failas: Constants/GameSettings.cs
// Rasti eilutę:
public static readonly int[] CHIP_VALUES = { 5, 10, 20, 50, 100 };

// Pridėti naują nominalą:
public static readonly int[] CHIP_VALUES = { 5, 10, 20, 50, 100, 500 };

// PASTABA: Taip pat reikia pridėti spalvą ColorScheme.cs
// ir atnaujinti CreateChipButtons() GameForm.UI.cs faile.
```

---

## 🧪 TESTAVIMO SCENARIJAI

### 1. Blackjack testavimas
```
1. Nustatyti mažą PENETRATION (0.15)
2. Pradėti žaidimą
3. Žaisti kol gausite Ace + 10-vertės kortą
4. Tikrinti: ar išmoka 3:2? (pvz., $10 → $25)
```

### 2. Split testavimas
```
1. Žaisti kol gausite porą (pvz., 8-8)
2. Paspausti SPLIT
3. Tikrinti:
   - Ar abi rankos rodomos atskirai?
   - Ar balansas sumažėjo dvigubu statymu?
   - Ar galima HIT/STAND kiekvienai rankai?
```

### 3. Insurance testavimas
```
1. Žaisti kol dalintojas parodys Ace
2. Tikrinti ar pasirodo INSURANCE popup
3. Pasirinkti YES
4. Tikrinti:
   - Jei dalintojas turi BJ: ar insurance moka 2:1?
   - Jei dalintojas neturi BJ: ar insurance prarandamas?
```

### 4. Cutting Card testavimas
```
1. Nustatyti PENETRATION = 0.15 (47 kortos)
2. Pradėti žaidimą
3. Žaisti ~10 raundų
4. Tikrinti ar pasirodo "Cutting card has been drawn" popup
5. Tikrinti ar batas maišomas po raundo
```

### 5. Bust testavimas
```
1. Gauti ranką su didelė verte (pvz., 15)
2. Spausti HIT kol bust (>21)
3. Tikrinti:
   - Ar rodoma "BUST" žinutė?
   - Ar statymas prarandamas iškart?
   - Ar dalintojas nerodo hole card (be reikalo)?
```

---

## 🎨 SPALVŲ SCHEMA

Visos spalvos apibrėžtos `Constants/ColorScheme.cs`:

### Stalo spalvos
| Spalva | RGB | Naudojimas |
|--------|-----|------------|
| TableGreen | (20, 85, 50) | Pagrindinis fonas |
| DarkGreen | (15, 55, 35) | Viršutinė panelė |
| MediumGreen | (25, 90, 55) | Mygtukai |

### Akcentų spalvos
| Spalva | RGB | Naudojimas |
|--------|-----|------------|
| GoldColor | (255, 200, 50) | Antraštės, rėmeliai |
| RedColor | (180, 50, 50) | Klaidos, pralaimėjimai |
| WinGreen | (40, 160, 80) | Laimėjimai, patvirtinimai |

### Mygtukų spalvos
| Mygtukas | RGB | Klasė |
|----------|-----|-------|
| HIT | (40, 120, 180) | Mėlyna |
| STAND | (180, 50, 50) | Raudona |
| DOUBLE | (140, 80, 180) | Violetinė |
| SPLIT | (220, 140, 40) | Oranžinė |
| CASH OUT | (100, 100, 100) | Pilka |

### Žetonų spalvos
| Nominalas | RGB | Spalva |
|-----------|-----|--------|
| $5 | (200, 50, 50) | Raudona |
| $10 | (50, 100, 180) | Mėlyna |
| $20 | (50, 150, 80) | Žalia |
| $50 | (220, 140, 40) | Oranžinė |
| $100 | (30, 30, 30) | Juoda |

---

## 🔧 TROUBLESHOOTING

### Problema: Žaidimas nepasileidžia
```
Sprendimas:
1. Patikrinti ar įdiegtas .NET 8.0 SDK
   > dotnet --version

2. Perkompiliuoti projektą
   > dotnet clean
   > dotnet build

3. Patikrinti klaidas Output lange
```

### Problema: UI elementai per maži/dideli
```
Sprendimas:
1. High DPI nustatymai valdomi Program.cs:
   Application.SetHighDpiMode(HighDpiMode.SystemAware);

2. MainMenuForm naudoja scale koeficientą:
   this.scale = this.DeviceDpi / 96f;
```

### Problema: Kortos nepiešiamos
```
Sprendimas:
1. Patikrinti ar CardPanel.cs turi teisingą dydį:
   this.Size = new Size(120, 168);

2. Patikrinti ar OnPaint metodas kviečiamas:
   - DoubleBuffered = true
   - BackColor = Color.Transparent
```

### Problema: Cutting card neveikia
```
Sprendimas:
1. Patikrinti PENETRATION reikšmę GameSettings.cs
2. Patikrinti Shoe.DrawCard() metodą
3. Patikrinti GameController.CheckCuttingCard()
```

### Problema: Split neveikia
```
Sprendimas:
1. Patikrinti ar kortos sudaro porą:
   - Hand.CanSplit() → Card.IsPairWith()
   
2. Patikrinti ar pakanka balanso:
   - Player.CurrentBet <= Player.Balance
```

### Problema: Warnings kompiliuojant
```
Sprendimas:
Projektas sukurtas su tikslu "0 warnings".
Jei matote warnings, patikrinkite:
1. Nullable reference types (?)
2. IDE0017, IDE0090 - object initialization
3. CA1854 - TryGetValue vietoj ContainsKey
```

---

## 📜 VERSION HISTORY

| Versija | Data | Aprašymas |
|---------|------|-----------|
| 1.0.0 | 2025-12 | Pradinė versija |
| | | |
| | | |
| | | |
| | | |

---

## 📞 AUTORIUS

**Edgaras Mitkus**  
© 2025

---

*Ši instrukcija yra projekto dalis ir turi būti atnaujinama kartu su kodo pakeitimais.*
