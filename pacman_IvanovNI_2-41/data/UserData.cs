using System;
using System.IO;

namespace pacman_IvanovNI_2_41
{
    public class UserData
    {
        public int BestStandardTime { get; set; } = 0;
        public int BestStandardScore { get; set; } = 0;
        public int BestSurvivalTime { get; set; } = 0;
        public int BestSurvivalScore { get; set; } = 0;
        public int PlayTimeSeconds { get; set; } = 0;

        private readonly string filePath = "userdata.dat";

        public void Save()
        {
            using var stream = new FileStream(filePath, FileMode.Create);
            using var writer = new BinaryWriter(stream);

            writer.Write(BestStandardTime);
            writer.Write(BestStandardScore);
            writer.Write(BestSurvivalTime);
            writer.Write(BestSurvivalScore);
            writer.Write(PlayTimeSeconds);
        }

        public void Load()
        {
            if (!File.Exists(filePath)) return;

            try
            {
                using var stream = new FileStream(filePath, FileMode.Open);
                using var reader = new BinaryReader(stream);

                BestStandardTime = reader.ReadInt32();
                BestStandardScore = reader.ReadInt32();
                BestSurvivalTime = reader.ReadInt32();
                BestSurvivalScore = reader.ReadInt32();
                PlayTimeSeconds = reader.ReadInt32();
            }
            catch
            {
                // В случае повреждённого файла — сброс
                BestStandardTime = 0;
                BestStandardScore = 0;
                BestSurvivalTime = 0;
                BestSurvivalScore = 0;
                PlayTimeSeconds = 0;
            }
        }

        public static string FormatTime(int seconds)
        {
            return $"{seconds / 3600:D2}:{(seconds % 3600) / 60:D2}:{seconds % 60:D2}";
        }
    }
}
