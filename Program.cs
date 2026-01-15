// ╔═══════════════════════════════════════════════════════════════════════════╗
// ║                            PROGRAM.CS                                     ║
// ║                     Programos įėjimo taškas                               ║
// ╚═══════════════════════════════════════════════════════════════════════════╝
//
// APRAŠYMAS:
//   Šis failas yra programos pradžia. Jis:
//   - Konfigūruoja High DPI palaikymą
//   - Nustato vizualinį stilių
//   - Paleidžia pagrindinį meniu langą
//
// PALEIDIMAS:
//   dotnet run
//
// KOMPILIAVIMAS:
//   dotnet build
//   dotnet publish -c Release
//
// ═══════════════════════════════════════════════════════════════════════════════

using Blackjack.UI;

namespace Blackjack
{
    // ═══════════════════════════════════════════════════════════════════════════
    // STATINĖ KLASĖ: PROGRAM
    // ═══════════════════════════════════════════════════════════════════════════

    /// <summary>
    /// Programos įėjimo taškas.
    /// </summary>
    internal static class Program
    {
        // ───────────────────────────────────────────────────────────────────────
        // METODAS: Main (ENTRY POINT)
        // ───────────────────────────────────────────────────────────────────────

        /// <summary>
        /// Pagrindinis metodas - programos pradžia.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // ───────────────────────────────────────────────────────────────────
            // HIGH DPI KONFIGŪRACIJA
            // ───────────────────────────────────────────────────────────────────
            // SystemAware režimas užtikrina, kad programa tinkamai atrodo
            // High DPI ekranuose (pvz., 150%, 200% scaling).
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            // ───────────────────────────────────────────────────────────────────
            // VIZUALINIS STILIUS
            // ───────────────────────────────────────────────────────────────────
            // Įjungia modernų Windows vizualinį stilių kontrolėms.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // ───────────────────────────────────────────────────────────────────
            // PROGRAMOS PALEIDIMAS
            // ───────────────────────────────────────────────────────────────────
            // Paleidžiame pagrindinį meniu langą.
            // Žaidimas vyksta tokia seka:
            // MainMenuForm → [PLAY] → GameForm → [MENU] → MainMenuForm
            Application.Run(new MainMenuForm());
        }
    }
}
