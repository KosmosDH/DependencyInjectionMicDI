using Microsoft.Extensions.DependencyInjection;
using System.Runtime.CompilerServices;

namespace Dependency_Injection
{
    internal class Program
    {
        interface ILogger
        {
            void Log(string message);
        }

        interface IMusic
        {
            string GetGenre();
        }

        class ConsoleLogger : ILogger
        {
            public void Log(string message)
            {
                Console.WriteLine(message);
            }
        }

        class RockMusic : IMusic
        {
            public string GetGenre() 
            {
                return "Rock";
            }
        }

        interface IMusicPlayer
        {
            public void PlayMusic();
        }

        class MusicPlayer : IMusicPlayer
        {
            private readonly ILogger _logger;
            private readonly IMusic _music;

            public MusicPlayer(ILogger logger, IMusic music)
            {
                _logger = logger;
                _music = music;
            }

            public void PlayMusic()
            {
                _logger.Log($"Playing {_music.GetGenre()} music...");
            }
        }

        static void Main(string[] args)
        {

            IServiceCollection seriveCollection = new ServiceCollection();

            seriveCollection.AddSingleton<ILogger, ConsoleLogger>();
            seriveCollection.AddSingleton<IMusic, RockMusic>();
            seriveCollection.AddSingleton<IMusicPlayer, MusicPlayer>();

            IServiceProvider serviceProvider = seriveCollection.BuildServiceProvider();

            IMusicPlayer musicPlayer = serviceProvider.GetRequiredService<IMusicPlayer>();
            musicPlayer.PlayMusic();
        }
    }
}
