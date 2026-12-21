using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Adyen.Test
{
    [TestClass]
    public class TerminalCommonNameValidatorTest
    {
        [TestMethod]
        public void Given_LongSubject_When_ValidationTimesOut_Then_RejectsCertificate()
        {
            const string commonName = ", CN=P400-123456789.live.terminal.adyen.com";
            const string attribute = ", 2.5.4.11=A";
            Assert.IsTrue(Security.TerminalCommonNameValidator.ValidateCertificate("O=Mock" + attribute + commonName, Model.Environment.Live));

            // Numeric attribute names keep the search for the valid CN within a single match timeout.
            var subject = new StringBuilder("O=Mock");
            for (int i = 0; i < 4_000_000; i++)
            {
                subject.Append(attribute);
            }
            var input = subject.Append(commonName).ToString();

            var timer = Stopwatch.StartNew();
            var valid = Security.TerminalCommonNameValidator.ValidateCertificate(input, Model.Environment.Live);
            timer.Stop();

            Assert.IsFalse(valid);
            Assert.IsTrue(timer.ElapsedMilliseconds >= 90 && timer.ElapsedMilliseconds <= 250,
                $"Expected a timeout around 100 ms, got {timer.ElapsedMilliseconds} ms.");
        }

        [TestMethod]
        public void TerminalCertificateCommonNameTest()
        {
            foreach (var terminalCNValidationParameter in GetTerminalCNValidationParameters())
            {
                bool result = Security.TerminalCommonNameValidator.ValidateCertificate(terminalCNValidationParameter.CommonName, terminalCNValidationParameter.Environment);
                Assert.AreEqual(terminalCNValidationParameter.TestSuccess, result, terminalCNValidationParameter.CommonName);
            }
        }

        private List<TerminalCNValidationParameters> GetTerminalCNValidationParameters()
        {
            return new List<TerminalCNValidationParameters>
            {
                        // Valid CNs and environment
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=legacy-terminal-certificate.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, true ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=legacy-terminal-certificate.live.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Live, true ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-123456789.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, true ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-123456789.live.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Live, true ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=S1E-000150123456789.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, true ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=S1E-000150123456789.live.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Live, true ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-12345678AB.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, true ),
                        new TerminalCNValidationParameters  ( "CN=P400-123456789.live.terminal.adyen.com", Model.Environment.Live, true ),
                       // Wrong environment
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=legacy-terminal-certificate.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-123456789.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=legacy-terminal-certificate.live.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-123456789.live.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=S1E-000150123456789.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=S1E-000150123456789.live.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                       
                        // Invalid CN
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=wrong-terminal-certificate.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=legacyy-terminal-certificate.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=legacy-terminaal-certificate.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=legacy-terminal-certificatee.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400.123456789.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400123456789.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P4-123456789.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-ABC.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-123.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=P400-.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=-123.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=www.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=ANY, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=S1E-0001501234567891.test.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false ),
                        new TerminalCNValidationParameters  ( "EMAILADDRESS=mock@adyen.com, CN=S1E-0001501234567891.live.terminal.adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Live, false ),

                        // Terminal name embedded in a longer CN
                        new TerminalCNValidationParameters  ( "CN=p400-123456789.live.terminal.adyen.com.attacker.example, O=Attacker", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "CN=attacker.example.p400-123456789.live.terminal.adyen.com, O=Attacker", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "CN=legacy-terminal-certificate.live.terminal.adyen.com.attacker.example", Model.Environment.Live, false ),

                        // Malformed or ambiguous subjects
                        new TerminalCNValidationParameters  ( "CN=\"attacker.example, CN=P400-123456789.live.terminal.adyen.com\"", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "O=\"x, CN=P400-123456789.live.terminal.adyen.com\"", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "malformed", Model.Environment.Live, false ),
                        new TerminalCNValidationParameters  ( "", Model.Environment.Live, false ),
                     
                        // Missing CN
                        new TerminalCNValidationParameters( "EMAILADDRESS=mock@adyen.com, OU=Mock, O=Mock, L=Mock, ST=MO, C=MO", Model.Environment.Test, false )
            };
        }
    }

    internal class TerminalCNValidationParameters
    {
        public string CommonName { get; set; }
        public bool TestSuccess { get; set; }
        public Model.Environment Environment { get; set; }

        public TerminalCNValidationParameters(string commonName, Model.Environment environment, bool testSuccess)
        {
            CommonName = commonName;
            TestSuccess = testSuccess;
            Environment = environment;
        }
    }
}
