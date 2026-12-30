// Window texts. Portuguese when Windows is in Portuguese, English for every other language.
using System.Globalization;

public static class Texts
{
    public static bool Portuguese = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "pt";
    static string T(string en, string pt) { return Portuguese ? pt : en; }

    public static string Screen { get { return T("Main monitor: ", "Monitor principal: "); } }
    public static string ScreenUnknown { get { return T("could not read the resolution", "não consegui ler a resolução"); } }
    public static string NotWide { get { return T("This monitor is not ultrawide, so the mod would change only the enemies and menus.", "Este monitor não é ultrawide, então o mod só mudaria os inimigos e os menus."); } }
    public static string Format { get { return T("Format:", "Formato:"); } }
    public static string Auto { get { return T("Automatic", "Automático"); } }
    public static string Enemies { get { return T("Enemies:", "Inimigos:"); } }
    public static string[] Levels { get { return Portuguese ? new[] { "Normais", "Mais agressivos", "Brutais" } : new[] { "Normal", "More aggressive", "Brutal" }; } }
    public static string[] LevelNotes
    {
        get
        {
            return Portuguese
                ? new[] { "Comportamento original. Só notam você de mais longe, por causa da tela larga.", "Decidem mais rápido, hesitam menos e atacam mais.", "O mais difícil: reação quase imediata e tiros de mais longe." }
                : new[] { "Original behaviour. They only notice you from farther away, to match the wide screen.", "They decide faster, hesitate less and attack more.", "The hardest: almost instant reactions and shots from farther away." };
        }
    }
    public static string Game { get { return T("Game folder: ", "Pasta do jogo: "); } }
    public static string GameMissing { get { return T("not found. Click Choose folder.", "não encontrada. Clique em Escolher pasta."); } }
    public static string Choose { get { return T("Choose folder...", "Escolher pasta..."); } }
    public static string ChooseHelp { get { return T("Choose the Diablo II Resurrected folder, the one with D2R.exe", "Escolha a pasta Diablo II Resurrected, a que tem o D2R.exe"); } }
    public static string WrongFolder { get { return T("D2R.exe is not in that folder.", "O D2R.exe não está nessa pasta."); } }
    public static string Warning { get { return T("Play ONLY with an OFFLINE character. Using mods online can get your Battle.net account suspended or banned.", "Jogue SOMENTE com um personagem OFFLINE. Usar mods online pode suspender ou banir sua conta Battle.net."); } }
    public static string Play { get { return T("Play", "Jogar"); } }
    public static string Close { get { return T("Close", "Fechar"); } }
    public static string Remove { get { return T("Remove mod", "Remover mod"); } }
    public static string RemoveAsk { get { return T("Remove the mod files from the game folder? Your characters are kept.", "Remover os arquivos do mod da pasta do jogo? Seus personagens continuam guardados."); } }
    public static string Removed { get { return T("Mod removed.", "Mod removido."); } }
    public static string Language { get { return T("Português", "English"); } }
    public static string Building { get { return T("Preparing the mod from your game files...", "Preparando o mod com os arquivos do seu jogo..."); } }
    public static string Running { get { return T("Diablo II: Resurrected is open. Close it first.", "O Diablo II: Resurrected está aberto. Feche-o primeiro."); } }
    public static string NoSteam { get { return T("Steam was not found. This mod works with the Steam version of the game.", "Não encontrei a Steam. Este mod funciona com a versão Steam do jogo."); } }
    public static string OtherBuild { get { return T("Your game version is different from the one this mod was tested with (3.4.95041). The mod was prepared, but something may look wrong. Play anyway?", "A versão do seu jogo é diferente da testada com este mod (3.4.95041). O mod foi preparado, mas algo pode aparecer errado. Jogar mesmo assim?"); } }
    public static string Unsupported { get { return T("This version of the game is not supported by the mod, so nothing was installed.", "Esta versão do jogo não é compatível com o mod, então nada foi instalado."); } }
    public static string NoAccess { get { return T("Windows did not allow writing to the game folder.", "O Windows não permitiu gravar na pasta do jogo."); } }
    public static string Failed { get { return T("It didn't work.", "Não deu certo."); } }
}
