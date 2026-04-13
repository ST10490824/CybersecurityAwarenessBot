namespace CyberSecurityAwarenessBot.Services
{
    public class ResponseService
    {
        public string GetResponse(string userInput, string userName)
        {
            string input = userInput.ToLower().Trim();

            if (string.IsNullOrWhiteSpace(input))
                return "Please enter a valid question.";

            if (input.Contains("how are you"))
                return $"I'm good, {userName}! Ready to help you stay safe online.";

            if (input.Contains("purpose"))
                return "I help you learn cybersecurity safety like phishing, passwords, and safe browsing.";

            if (input.Contains("password"))
                return "Use strong passwords with numbers, symbols, and uppercase letters.";

            if (input.Contains("phishing"))
                return "Phishing is a scam where attackers try to steal your personal info.";

            if (input.Contains("browse"))
                return "Only use HTTPS websites and avoid suspicious links.";

            if (input.Contains("scam"))
                return "Be careful of messages asking for passwords or money.";

            if (input.Contains("exit"))
                return $"Goodbye {userName}! Stay safe online.";

            return "I didn't understand that. Try asking about passwords, phishing, or browsing.";
        }
    }
}