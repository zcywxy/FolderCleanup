using System;
using System.Collections.Generic;
using System.IO;

namespace FolderCleanup
{
    public static class FolderCleanUtils
    {
        public static void CleanFolder(string folderPath)
        {
            if (string.IsNullOrWhiteSpace(folderPath))
                throw new ArgumentException("文件夹路径不能为空", nameof(folderPath));

            string resolvedPath = Environment.ExpandEnvironmentVariables(folderPath);
            ValidatePath(resolvedPath);

            try
            {
                // 尝试直接删除整个目录
                Directory.Delete(resolvedPath, true);
            }
            catch (Exception ex)
            {
                DeleteContentsIteratively(resolvedPath);
            }
        }

        private static void DeleteContentsIteratively(string rootPath)
        {
            var directoriesStack = new Stack<string>();
            var directoriesToDelete = new Stack<string>(); // 新增：用于记录待删除的目录
            directoriesStack.Push(rootPath);

            while (directoriesStack.Count > 0)
            {
                string currentDir = directoriesStack.Pop();
                directoriesToDelete.Push(currentDir); // 记录所有需要处理的目录

                // 枚举文件并删除
                foreach (var file in Directory.EnumerateFiles(currentDir))
                {
                    DeleteFile(file);
                }

                // 枚举子目录，加入栈
                foreach (var subDir in Directory.EnumerateDirectories(currentDir))
                    directoriesStack.Push(subDir);
            }

            // 从最深层的目录开始删除（后进先出）
            while (directoriesToDelete.Count > 0)
            {
                string dirToDelete = directoriesToDelete.Pop();
                if (Directory.Exists(dirToDelete)) // 检查目录是否还存在
                {
                    DeleteDirectory(dirToDelete);
                }
            }
        }


        private static void DeleteFile(string filePath)
        {
            try
            {
                File.SetAttributes(filePath, FileAttributes.Normal);
                File.Delete(filePath);
            }
            catch (Exception)
            {
                //ignore
            }
        }

        private static void DeleteDirectory(string filePath)
        {
            try
            {
                Directory.Delete(filePath, true);
            }
            catch (Exception)
            {
                //ignore
            }
        }

        private static void ValidatePath(string path)
        {
            if (!Directory.Exists(path))
                throw new FileNotFoundException($"文件夹不存在: {path}");

            if (!Path.IsPathRooted(path))
                throw new ArgumentException("路径必须为绝对路径", nameof(path));
        }

    }
}
