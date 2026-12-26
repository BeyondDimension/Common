namespace System;

public static partial class StringExtensions
{
    /// <summary>
    /// Determines whether a string is a valid, strict single email address (blocks DisplayName &lt;email&gt; bypasses).
    /// </summary>
    /// <param name="str">The string to test.</param>
    /// <returns><c>true</c> for a valid single email address; otherwise, <c>false</c>.</returns>
    public static bool IsEmail(this string? str)
    {
        if (string.IsNullOrWhiteSpace(str))
            return false;

        // 1. 严格禁止首尾空格及中间出现尖括号、引号、逗号、分号、空白字符（彻底拦截 Name<email> 构造）
        if (str.Length > 254 || str.IndexOfAny(['<', '>', '"', '\'', ',', ';', ' ', '\t', '\r', '\n']) >= 0)
            return false;

        // 2. 结合 .NET 原生 MailAddress 解析核对，确保不存在任何 DisplayName 且地址完全一致
        if (!System.Net.Mail.MailAddress.TryCreate(str, out var mailAddress)
            || !string.IsNullOrEmpty(mailAddress.DisplayName)
            || !string.Equals(mailAddress.Address, str, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        // 3. 加上 ^ 和 $ 首尾锚点，并支持大小写字母（原正则仅匹配小写 a-z，若传入大写字母需忽略大小写）
#if NET7_0_OR_GREATER
        return StrictEmailRegex().IsMatch(str);
#else
        return Regex.IsMatch(str, StrictEmailRegexPattern, RegexOptions.IgnoreCase);
#endif
    }

#if NET7_0_OR_GREATER
    [GeneratedRegex(@"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$", RegexOptions.IgnoreCase)]
    private static partial Regex StrictEmailRegex();
#else
    internal const string StrictEmailRegexPattern = @"^[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$";
#endif
}
