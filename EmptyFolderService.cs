namespace EmptySweeper;

public record DeleteResult(int DeletedCount, List<string> Skipped);

/// <summary>
/// 扫描目录中的空文件夹并以级联方式删除。
/// 所有耗时操作均通过 Task.Run 在后台线程上运行。
/// 进度以带前缀协议的字符串形式报告：
///   "FOUND:&lt;路径&gt;" — 扫描过程中发现的空文件夹
///   "DELETED:&lt;路径&gt;" — 已成功删除的文件夹
///   "SKIP:&lt;路径&gt;|&lt;原因&gt;" — 因错误被跳过的文件夹
/// </summary>
public class EmptyFolderService
{
    /// <summary>
    /// 使用后序遍历（子节点优先于父节点）递归扫描 <paramref name="rootPath"/> 中的空子文件夹。
    /// </summary>
    /// <returns>自底向上顺序的空文件夹路径列表。</returns>
    public static async Task<IReadOnlyList<string>> ScanAsync(
        string rootPath,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        var emptyFolders = new List<string>();
        await Task.Run(() => ScanRecursive(rootPath, rootPath, emptyFolders, progress, ct), ct);
        return emptyFolders;
    }

    private static void ScanRecursive(
        string rootPath,
        string currentPath,
        List<string> results,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();

        string[] subDirs;
        try
        {
            subDirs = Directory.GetDirectories(currentPath);
        }
        catch (Exception ex)
        {
            progress?.Report($"SKIP:{currentPath}|{ex.Message}");
            return;
        }

        // 后序遍历：先处理子目录
        foreach (var subDir in subDirs)
        {
            ct.ThrowIfCancellationRequested();
            ScanRecursive(rootPath, subDir, results, progress, ct);
        }

        // 子目录处理完毕后，检查当前目录是否为空。
        // 根路径本身永远不会包含在结果中。
        if (currentPath != rootPath && IsDirectoryEmpty(currentPath))
        {
            results.Add(currentPath);
            progress?.Report($"FOUND:{currentPath}");
        }
    }

    /// <summary>
    /// 删除给定的空文件夹。每次成功删除后，检查父目录是否变为空，
    /// 并向上级联删除，直到 <paramref name="rootPath"/> 为止。
    /// </summary>
    public static async Task<DeleteResult> DeleteAsync(
        IReadOnlyList<string> emptyFolders,
        string rootPath,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        var deletedCount = 0;
        var skipped = new List<string>();

        await Task.Run(() =>
        {
            // 跟踪仍需处理的路径。
            // 如果级联删除先处理了某个路径，该路径可能会被提前移除。
            var pending = new HashSet<string>(emptyFolders);

            foreach (var path in emptyFolders)
            {
                ct.ThrowIfCancellationRequested();

                if (!pending.Contains(path))
                    continue; // 已通过子目录的级联删除被移除

                pending.Remove(path);
                DeleteOneWithCascade(path, rootPath, pending, ref deletedCount, skipped, progress, ct);
            }
        }, ct);

        return new DeleteResult(deletedCount, skipped);
    }

    private static void DeleteOneWithCascade(
        string path,
        string rootPath,
        HashSet<string> pending,
        ref int deletedCount,
        List<string> skipped,
        IProgress<string>? progress,
        CancellationToken ct)
    {
        try
        {
            Directory.Delete(path, recursive: false);
            deletedCount++;
            progress?.Report($"DELETED:{path}");

            // 向上级联：检查父目录是否变为空
            var parent = Path.GetDirectoryName(path);
            while (parent is not null
                   && parent != rootPath
                   && IsDirectoryEmpty(parent))
            {
                ct.ThrowIfCancellationRequested();

                try
                {
                    Directory.Delete(parent, recursive: false);
                    deletedCount++;
                    progress?.Report($"DELETED:{parent}");
                    pending.Remove(parent); // 防止该路径在原始列表中重复处理
                    parent = Path.GetDirectoryName(parent);
                }
                catch (Exception ex)
                {
                    skipped.Add($"{parent}|{ex.Message}");
                    progress?.Report($"SKIP:{parent}|{ex.Message}");
                    break; // 在此层级停止级联
                }
            }
        }
        catch (Exception ex)
        {
            skipped.Add($"{path}|{ex.Message}");
            progress?.Report($"SKIP:{path}|{ex.Message}");
        }
    }

    /// <summary>
    /// 当目录不包含任何文件和子目录时返回 true。
    /// 发生错误（权限不足等）时返回 false — 为安全起见，将未知状态视为非空。
    /// </summary>
    private static bool IsDirectoryEmpty(string path)
    {
        try
        {
            return !Directory.EnumerateFileSystemEntries(path).Any();
        }
        catch
        {
            return false;
        }
    }
}