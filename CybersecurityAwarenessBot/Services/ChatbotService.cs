using CyberSecurityAwarenessBot.Models;
using CyberSecurityAwarenessBot.UI;

namespace CyberSecurityAwarenessBot.Services
{
    public class ChatbotService
    {
        private ResponseService _responseService = new ResponseService();

        public void StartChat(UserProfile user)
        {
            while (true)
            {
                ConsoleUI.WriteUserPrompt($"{user.Name}: ");
                string input = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(input))
                {
                    ConsoleUI.WriteError("Invalid input.");
                    continue;
                }

                string response = _responseService.GetResponse(input, user.Name);
                ConsoleUI.WriteBotMessage(response);

                if (input.ToLower().Trim() == "exit")
                    break;
            }
        }
    }
}