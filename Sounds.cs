using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace BasicProgram3
{
    static public class MySoundPlayer
    {
        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern long mciSendString(string command, StringBuilder? buffer, int bufferSize, IntPtr hwndCallback);

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciGetErrorString(long errorCode, StringBuilder errorText, int errorTextSize);

        private const string SoundsFolder = "Sounds";

        public static void Play(string soundName, int volume = 100)
        {
            volume = Math.Clamp(volume, 0, 100);
            int mciVolume = volume * 10;

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, SoundsFolder, soundName + ".wav"); // .wav!

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Звук не найден: {filePath}");
                return;
            }

            string alias = "sound_" + Guid.NewGuid().ToString("N");

            mciSendString($"open \"{filePath}\" type waveaudio alias {alias}", null, 0, IntPtr.Zero);
            mciSendString($"setaudio {alias} volume to {mciVolume}", null, 0, IntPtr.Zero);
            mciSendString($"play {alias}", null, 0, IntPtr.Zero);
        }
    }
}