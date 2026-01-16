using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FolderCleanup
{
    public class FileSizeScanner
    {
        public static string ScanAndListDirectories(string rootPath)
        {
            string resolvedPath = Environment.ExpandEnvironmentVariables(rootPath);
            // 检查根目录是否存在
            if (!Directory.Exists(resolvedPath))
            {
                return ($"错误：路径 '{resolvedPath}' 不存在。");
            }

            // 获取所有子目录并计算大小
            var directorySizes = new Dictionary<string, long>();
            var directories = Directory.GetDirectories(resolvedPath);

            foreach (var dir in directories)
            {
                try
                {
                    long size = CalculateDirectorySize(dir);
                    directorySizes.Add(dir, size);
                }
                catch (Exception)
                {
                    //ignore
                }
            }

            // 按大小降序排序并输出
            var sortedDirectories = directorySizes.OrderByDescending(kv => kv.Value);
            StringBuilder sbu = new StringBuilder();
            sbu.AppendLine($"目录大小汇总（从大到小）:");
            sbu.AppendLine("----------------------------------------");
            foreach (var item in sortedDirectories)
            {
                sbu.AppendLine($"{FormatSize(item.Value),15} : {item.Key}");
            }
            return sbu.ToString();
        }
        // 递归计算目录大小
        private static long CalculateDirectorySize(string directoryPath)
        {
            long size = 0;

            // 累加所有文件的大小
            foreach (var file in Directory.GetFiles(directoryPath))
            {
                try
                {
                    size += new FileInfo(file).Length;
                }
                catch (FileNotFoundException) { } // 忽略已删除的文件
                catch (UnauthorizedAccessException) { } // 忽略无权限文件
            }

            // 递归处理子目录
            foreach (var dir in Directory.GetDirectories(directoryPath))
            {
                try
                {
                    size += CalculateDirectorySize(dir);
                }
                catch (UnauthorizedAccessException) { } // 忽略无权限目录
            }

            return size;
        }

        // 格式化文件大小（B/KB/MB/GB）
        private static string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB" };
            int unitIndex = 0;
            double size = bytes;

            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }

            return $"{size:0.##} {units[unitIndex]}";
        }
    }
}
