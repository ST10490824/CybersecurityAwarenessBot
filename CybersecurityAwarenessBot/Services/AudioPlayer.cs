using System;
using System.IO;

namespace CyberSecurityAwarenessBot.Services
{
    public static class AudioPlayer
    {
        public static void PlayGreeting(string filePath)
        {
            try
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, filePath);

                if (File.Exists(fullPath))
                {
                    Console.WriteLine("[Voice greeting loaded successfully]");
                    Console.WriteLine("[Audio file detected: " + fullPath + "]");
                    Console.WriteLine("[NOTE: Audio playback not supported in current build environment]");
                }
                else
                {
                    Console.WriteLine("Audio file not found: " + fullPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Audio error: " + ex.Message);
            }
        }
    }
}