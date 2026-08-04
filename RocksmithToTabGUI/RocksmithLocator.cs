/// Taken and adapted from RSTabExplorer: https://github.com/andulv/RSTabExplorer
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Win32;
using System.Text.RegularExpressions;
using System.IO;
using System.Runtime.Versioning;

namespace RocksmithToTabGUI
{
    public static class RocksmithLocator
	{
        /// <summary>
        /// Retrieves the Steam main installation folder from the registry
        /// </summary>
        [SupportedOSPlatform("windows")]
        public static string SteamFolder()
        {
            RegistryKey steamKey = Registry.LocalMachine.OpenSubKey("Software\\Valve\\Steam")
                ?? Registry.LocalMachine.OpenSubKey("Software\\Wow6432Node\\Valve\\Steam");
            return steamKey?.GetValue("InstallPath")?.ToString();
        }


        /// <summary>
        /// Retrieves a list of Steam library folders on this computer.
        /// </summary>
        [SupportedOSPlatform("windows")]
        public static List<string> SteamLibraryFolders()
        {
        	List<string> folders = new List<string>();

            try
            {
                string steamFolder = SteamFolder();
                folders.Add(steamFolder);

                // the list of additional steam libraries can be found in the config.vdf file
                string configFile = Path.Combine(steamFolder, "config", "config.vdf");
                Regex regex = new Regex("BaseInstallFolder[^\"]*\"\\s*\"([^\"]*)\"");
                using (StreamReader reader = new StreamReader(configFile))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        Match match = regex.Match(line);
                        if (match.Success)
                        {
                            folders.Add(Regex.Unescape(match.Groups[1].Value));
                        }
                    }
                }
            }
            catch (Exception)
            {
                // if there's any error in getting the Steam directory, ignore it for now.
            }

            return folders;
        }


        [SupportedOSPlatform("windows")]
        public static string Rocksmith2014FolderFromUbisoftKey()
        {
            RegistryKey ubiKey = Registry.LocalMachine.OpenSubKey(@"Software\Ubisoft\Rocksmith2014") ?? Registry.LocalMachine.OpenSubKey(@"Software\Wow6432Node\Ubisoft\Rocksmith2014");
            return ubiKey?.GetValue("installdir")?.ToString();
        }


        /// <summary>
        /// Returns the location of the Rocksmith 2014 folder on Windows platforms.
        /// </summary>
        public static string Rocksmith2014Folder()
        {
            if (OperatingSystem.IsWindows())
            {
                // on Windows, get a list of the Steam library folders and check each of them
                // for Rocksmith 2014
                var appFolders = SteamLibraryFolders().Select(x => x + "\\SteamApps\\common");
                foreach (var folder in appFolders)
                {
                    try
                    {
                        var matches = Directory.GetDirectories(folder, "Rocksmith2014");
                        if (matches.Length >= 1)
                        {
                            return matches[0];
                        }
                    }
                    catch (DirectoryNotFoundException)
                    {
                        //continue;
                    }

                }

                // Couldn't find folder, attempt another method
                try
                {
                    return Rocksmith2014FolderFromUbisoftKey();
                }
                catch (Exception)
                {
                    // out of luck, did not find the install path
                    return null;
                }
            }

            if (OperatingSystem.IsMacOS() || OperatingSystem.IsLinux())
            {
                // on Mac, Steam normally installs its games in ~/Library/Application Support/Steam
                string homeDir = Environment.GetEnvironmentVariable("HOME") ?? string.Empty;
                string rocksmithPathGuess = Path.Combine(homeDir, "Library", "Application Support", "Steam", "SteamApps", "common", "Rocksmith2014");
                if (Directory.Exists(rocksmithPathGuess))
                    return rocksmithPathGuess;
                else
                    return null;  // can we do something more clever here?
            }

            Console.WriteLine("Don't recognize this platform...");
            // platform not supported
            return null;
        }
    }
}
