namespace TgInfrastructure.Helpers;

/// <summary> Enum utilities </summary>
public static class TgEnumUtils
{
	public static string GetLanguageAsString(TgEnumLanguage language) =>
		language switch
		{
			TgEnumLanguage.Russian => TgConstants.LocaleRuRu,
			TgEnumLanguage.English => TgConstants.LocaleEnUs,
			TgEnumLanguage.ChineseSimplified => "zh-Hans",
			TgEnumLanguage.ChineseTraditional => "zh-Hant",
			TgEnumLanguage.Spanish => "es-ES",
			TgEnumLanguage.Default => TgConstants.LocaleEnUs,
			_ => TgConstants.LocaleEnUs
        };
	
	public static string GetLanguage(string language) => GetLanguageAsString(GetLanguageAsEnum(language));

	public static TgEnumLanguage GetLanguageAsEnum(string language) =>
		Enum.GetValues<TgEnumLanguage>().FirstOrDefault(candidate =>
			string.Equals(language, candidate.ToString(), StringComparison.OrdinalIgnoreCase) ||
			(candidate != TgEnumLanguage.Default && string.Equals(language, GetLanguageAsString(candidate), StringComparison.OrdinalIgnoreCase)));
}
