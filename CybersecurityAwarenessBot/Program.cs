using CyberSecurityAwarenessBot.Models;
using CyberSecurityAwarenessBot.Services;
using CyberSecurityAwarenessBot.UI;

namespace CyberSecurityAwarenessBot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Cybersecurity Awareness Bot";

            ConsoleUI.DisplayHeader();
            AudioPlayer.PlayOpening("Assets/Opening.wav");

            UserProfile user = new UserProfile();
            ChatbotService chatbot = new ChatbotService();

            ConsoleUI.WriteBotMessage("Hello! Welcome to the Cybersecurity Awareness Bot.");

            ConsoleUI.WriteBotMessage("What is your name?");
            string? nameInput = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(nameInput))
            {
                ConsoleUI.WriteError("Name cannot be empty. Please enter your name:");
                nameInput = Console.ReadLine();
            }

            user.Name = nameInput.Trim();

            ConsoleUI.WriteSuccess($"Nice to meet you, {user.Name}!");

            chatbot.StartChat(user);
        }
    }
}