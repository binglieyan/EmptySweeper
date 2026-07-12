# EmptySweeper 🧹

**EmptySweeper** 是一款 Windows 桌面工具，用于扫描并批量删除系统中的空文件夹。它采用**自底向上**的后序遍历算法，一次扫描即可发现所有严格为空的目录，删除时自动向上级联处理因父目录变空而产生的新空文件夹。

## ✨ 功能特性

- **一键扫描** — 选择目标路径或驱动器，点击"开始扫描"即可递归发现所有空文件夹
- **实时预览** — 扫描过程中实时显示发现的空文件夹路径，扫描完成后可预览全部结果
- **级联删除** — 删除空文件夹后自动检查父目录，如父目录变为空则级联向上删除
- **可取消操作** — 扫描和删除过程中均可随时取消
- **驱动器快捷选择** — 下拉框直接选择系统驱动器，也可手动浏览任意路径
- **错误容错** — 无权限访问的目录会被跳过并记录原因，不会中断整体操作
- **UI 响应式** — 所有耗时操作在后台线程执行，日志批量刷新保证界面流畅

## 📋 系统要求

- Windows 10 / Windows 11
- [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/10.0)

## 🚀 快速开始

```bash
# 克隆仓库
git clone <repo-url>
cd EmptySweeper

# 构建
dotnet build

# 运行
dotnet run

# Release 模式运行
dotnet run -c Release
```

## 🖥️ 使用说明

1. **选择路径** — 从下拉框选择驱动器，或点击"浏览"按钮选择目标文件夹
2. **开始扫描** — 点击"开始扫描"按钮，程序将递归搜索所有空文件夹
3. **预览结果** — 扫描完成后，日志区域显示所有发现的空文件夹路径及总数
4. **确认删除** — 确认无误后，点击"确认删除"执行删除操作
5. **查看结果** — 日志中显示每个被删除和跳过的文件夹，以及最终统计

> ⚠️ **注意**：删除操作不可逆，建议在删除前仔细预览扫描结果。

## 🏗️ 项目结构

```
EmptySweeper/
├── Program.cs              # 应用入口
├── Form1.cs                # 主窗体逻辑（四阶段状态机）
├── Form1.Designer.cs       # 窗体设计器自动生成代码
├── EmptyFolderService.cs   # 空文件夹扫描与删除核心服务
└── EmptySweeper.csproj     # 项目文件 (.NET 10, WinForms)
```

## 🔧 技术架构

- **框架**: .NET 10 (WinForms)
- **语言**: C# 12
- **输出类型**: Windows 桌面应用 (`WinExe`)
- **异步模式**: `async/await` + `Task.Run` + `IProgress<T>`
- **取消机制**: `CancellationTokenSource` + `OperationCanceledException`

### 核心算法

**扫描** — 后序遍历（Post-order Traversal）递归扫描目录树。先处理子目录，再判断当前目录是否为空。根路径本身永远不会被包含在结果中。

**删除** — 遍历扫描结果依次删除。每次成功删除后检查父目录是否变为空，若是则继续向上级联，直到根路径为止。已被级联删除的路径会自动跳过，避免重复处理。

**空目录判定** — 严格判空：`Directory.EnumerateFileSystemEntries()` 返回零条目才算空。隐藏文件和系统文件均视为有效内容。

### 状态机

UI 通过四阶段状态机驱动：

```
Idle → Scanning → PreviewReady → Deleting → Idle
```

| 阶段 | 按钮文本 | 可取消 |
|------|---------|--------|
| Idle | 开始扫描 | - |
| Scanning | (禁用) | ✅ |
| PreviewReady | 确认删除 | - |
| Deleting | (禁用) | ✅ |

## 📄 许可

MIT License
