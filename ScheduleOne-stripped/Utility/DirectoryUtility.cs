using System;
using System.IO;

namespace ScheduleOne.Utility;
public static class DirectoryUtility
{
    public static string EnsureDirectory(string existingRoot, string relativePath);
    public static void EnsureDirectoryFullPath(string saveRoot, string fullPath);
}