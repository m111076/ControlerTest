using ControllerTest.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace ControllerTest.Services
{
    public static class ProfileService
    {
        private const string ProfileExtension =
            ".xml";

        private const string StartupFileName =
            "StartupProfile.txt";

        public static string ProfileDirectory
        {
            get
            {
                string appData =
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData);

                string directory =
                    Path.Combine(
                        appData,
                        "ControllerTest",
                        "Profiles");

                Directory.CreateDirectory(directory);

                return directory;
            }
        }

        private static string StartupFilePath
        {
            get
            {
                return Path.Combine(
                    ProfileDirectory,
                    StartupFileName);
            }
        }

        public static void Save(StepProfile profile)
        {
            if (profile == null)
                throw new ArgumentNullException(nameof(profile));

            string safeName =
                NormalizeProfileName(
                    profile.ProfileName);

            if (string.IsNullOrWhiteSpace(safeName))
            {
                throw new ArgumentException(
                    "設定檔名稱不可為空白。",
                    nameof(profile));
            }

            profile.ProfileName = safeName;
            profile.SavedAt = DateTime.Now;

            string filePath =
                GetProfilePath(safeName);

            XmlSerializer serializer =
                new XmlSerializer(
                    typeof(StepProfile));

            using (FileStream stream =
                new FileStream(
                    filePath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None))
            {
                serializer.Serialize(
                    stream,
                    profile);
            }
        }

        public static StepProfile Load(
            string profileName)
        {
            string safeName =
                NormalizeProfileName(
                    profileName);

            string filePath =
                GetProfilePath(safeName);

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    $"找不到設定檔：{safeName}",
                    filePath);
            }

            XmlSerializer serializer =
                new XmlSerializer(
                    typeof(StepProfile));

            using (FileStream stream =
                new FileStream(
                    filePath,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.Read))
            {
                return (StepProfile)
                    serializer.Deserialize(stream);
            }
        }

        public static void Delete(
            string profileName)
        {
            string safeName =
                NormalizeProfileName(
                    profileName);

            string filePath =
                GetProfilePath(safeName);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            string startupProfile =
                GetStartupProfileName();

            if (string.Equals(
                startupProfile,
                safeName,
                StringComparison.OrdinalIgnoreCase))
            {
                ClearStartupProfile();
            }
        }

        public static List<string> GetProfileNames()
        {
            Directory.CreateDirectory(
                ProfileDirectory);

            return Directory
                .GetFiles(
                    ProfileDirectory,
                    "*" + ProfileExtension)
                .Select(Path.GetFileNameWithoutExtension)
                .OrderBy(
                    name => name,
                    StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        public static void SetStartupProfile(
            string profileName)
        {
            string safeName =
                NormalizeProfileName(
                    profileName);

            string profilePath =
                GetProfilePath(safeName);

            if (!File.Exists(profilePath))
            {
                throw new FileNotFoundException(
                    $"設定檔不存在：{safeName}",
                    profilePath);
            }

            File.WriteAllText(
                StartupFilePath,
                safeName);
        }

        public static string GetStartupProfileName()
        {
            if (!File.Exists(StartupFilePath))
            {
                return null;
            }

            string profileName =
                File.ReadAllText(
                    StartupFilePath)
                .Trim();

            if (string.IsNullOrWhiteSpace(profileName))
            {
                return null;
            }

            return profileName;
        }

        public static StepProfile LoadStartupProfile()
        {
            string profileName =
                GetStartupProfileName();

            if (string.IsNullOrWhiteSpace(profileName))
            {
                return null;
            }

            string profilePath =
                GetProfilePath(profileName);

            if (!File.Exists(profilePath))
            {
                return null;
            }

            return Load(profileName);
        }

        public static void ClearStartupProfile()
        {
            if (File.Exists(StartupFilePath))
            {
                File.Delete(StartupFilePath);
            }
        }

        private static string GetProfilePath(
            string profileName)
        {
            string safeName =
                NormalizeProfileName(
                    profileName);

            return Path.Combine(
                ProfileDirectory,
                safeName + ProfileExtension);
        }

        private static string NormalizeProfileName(
            string profileName)
        {
            if (string.IsNullOrWhiteSpace(profileName))
            {
                return string.Empty;
            }

            string result =
                profileName.Trim();

            foreach (char invalidChar in
                Path.GetInvalidFileNameChars())
            {
                result =
                    result.Replace(
                        invalidChar,
                        '_');
            }

            return result;
        }
    }
}