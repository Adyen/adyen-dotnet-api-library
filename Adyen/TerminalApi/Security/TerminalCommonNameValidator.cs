using System;
using System.Text.RegularExpressions;

namespace Adyen.Security
{
    public static class TerminalCommonNameValidator
    {
        private static readonly TimeSpan MatchTimeout = TimeSpan.FromMilliseconds(100);
        private static readonly Regex TerminalApiCnTest = new Regex(@"\A[a-zA-Z0-9]{3,}-[a-zA-Z0-9]{9,15}\.test\.terminal\.adyen\.com\z", RegexOptions.None, MatchTimeout);
        private static readonly Regex TerminalApiCnLive = new Regex(@"\A[a-zA-Z0-9]{3,}-[a-zA-Z0-9]{9,15}\.live\.terminal\.adyen\.com\z", RegexOptions.None, MatchTimeout);

        private const string TerminalApiLegacyTest = "legacy-terminal-certificate.test.terminal.adyen.com";
        private const string TerminalApiLegacyLive = "legacy-terminal-certificate.live.terminal.adyen.com";

        private static readonly Regex SubjectAttributePattern = new Regex("(?:^|,\\s?)([A-Z]+)=((?:\"[^\"]+\")|[^,]+)", RegexOptions.None, MatchTimeout);

        public static bool ValidateCertificate(string certificateSubject, Model.Environment environment)
        {
            try
            {
                return IsValidCommonName(GetCommonName(certificateSubject), environment);
            }
            catch (RegexMatchTimeoutException)
            {
                return false;
            }
        }

        private static string GetCommonName(string certificateSubject)
        {
            if (certificateSubject == null)
            {
                return null;
            }

            foreach (Match match in SubjectAttributePattern.Matches(certificateSubject))
            {
                if (match.Groups[1].Value == "CN")
                {
                    return match.Groups[2].Value;
                }
            }
            return null;
        }

        private static bool IsValidCommonName(string commonName, Model.Environment environment)
        {
            if (commonName == null)
            {
                return false;
            }

            switch (environment)
            {
                case Model.Environment.Live:
                    return TerminalApiCnLive.IsMatch(commonName) || commonName == TerminalApiLegacyLive;
                case Model.Environment.Test:
                    return TerminalApiCnTest.IsMatch(commonName) || commonName == TerminalApiLegacyTest;
                default:
                    return false;
            }
        }
    }
}
