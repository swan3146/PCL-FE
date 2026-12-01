using Microsoft.Win32;

namespace MeloongCore.Wpf;

public static class Dialogs {

    public static string? SaveFile(string title, string defaultFileName = "", string? defaultDirectory = null, IEnumerable<(string Extension, string Display)>? filter = null) {
        if (System.Windows.Application.Current?.Dispatcher is { } saveDispatcher && !saveDispatcher.CheckAccess()) {
            return saveDispatcher.Invoke(() => SaveFile(title, defaultFileName, defaultDirectory, filter));
        }
        var filters = filter?.ToList();
        var dialog = new SaveFileDialog {
            AddExtension = true,
            Title = title,
            FileName = defaultFileName
        };
        if (!string.IsNullOrEmpty(defaultDirectory) && DirectoryUtils.Exists(defaultDirectory!)) dialog.InitialDirectory = PathUtils.ToShortPath(defaultDirectory!);
        if (filters is not null) {
            dialog.Filter = filters.Select(f => $"{f.Display}(*.{f.Extension})|*.{f.Extension}").Join("|");
        }

        Logger.Info($"保存弹窗：{dialog.Title}（FileName={dialog.FileName}, InitialDirectory={dialog.InitialDirectory}, Filter={dialog.Filter}）");
        var saveOwner = System.Windows.Application.Current?.MainWindow;
        var saveShown = saveOwner is { IsLoaded: true } ? dialog.ShowDialog(saveOwner) : dialog.ShowDialog();
        if (saveShown != true) return null;

        var result = dialog.FileName;
        Logger.Info($"保存弹窗返回：{result}");
        if (!result.Contains(Path.DirectorySeparatorChar)) return null;

        if (filters != null && !string.IsNullOrEmpty(result) && !filters.Any(f => result.EndsWithF("." + f.Extension, true))) {
            result += "." + filters[dialog.FilterIndex - 1].Extension;
            Logger.Warn($"选择文件的返回无扩展名，将会手动添加，修改后为：{result}");
        }
        return result;
    }

    public static List<string> SelectFile(string title, bool multiselect, string? defaultDirectory = null, OneOf<IEnumerable<(string[] Extensions, string Display)>, string>? filter = null) {
        if (System.Windows.Application.Current?.Dispatcher is { } selectDispatcher && !selectDispatcher.CheckAccess()) {
            return selectDispatcher.Invoke(() => SelectFile(title, multiselect, defaultDirectory, filter));
        }
        var dialog = new OpenFileDialog {
            AddExtension = true,
            CheckFileExists = true,
            Multiselect = multiselect,
            Title = title,
            ValidateNames = true
        };
        if (!string.IsNullOrEmpty(defaultDirectory) && DirectoryUtils.Exists(defaultDirectory!)) dialog.InitialDirectory = PathUtils.ToShortPath(defaultDirectory!);
        if (filter is not null) {
            if (filter.Value.Is<string>()) {
                dialog.Filter = filter.Value.As<string>();
            } else {
                dialog.Filter = filter.Value.As<IEnumerable<(string[] Extensions, string Display)>>().Select(f => {
                    var exts = string.Join(";", f.Extensions.Select(e => $"*.{e}"));
                    return $"{f.Display}({exts})|{exts}";
                }).Join("|");
            }
        }

        Logger.Info($"选择文件弹窗：{dialog.Title}（Multiselect={dialog.Multiselect}, InitialDirectory={dialog.InitialDirectory}, Filter={dialog.Filter}）");
        var selectOwner = System.Windows.Application.Current?.MainWindow;
        var selectShown = selectOwner is { IsLoaded: true } ? dialog.ShowDialog(selectOwner) : dialog.ShowDialog();
        if (selectShown != true) return [];

        var results = dialog.FileNames.Where(f => f.Contains(Path.DirectorySeparatorChar)).ToList();
        Logger.Info($"选择文件弹窗返回：{results.Join(",")}");
        return results;
    }

    public static List<string> SelectFolder(string title, bool multiselect, string? defaultDirectory = null) {
        if (System.Windows.Application.Current?.Dispatcher is { } folderDispatcher && !folderDispatcher.CheckAccess()) {
            return folderDispatcher.Invoke(() => SelectFolder(title, multiselect, defaultDirectory));
        }
        var dialog = new Ookii.Dialogs.Wpf.VistaFolderBrowserDialog {
            ShowNewFolderButton = true,
            Description = title,
            Multiselect = multiselect,
            UseDescriptionForTitle = true
        };
        if (!string.IsNullOrEmpty(defaultDirectory) && DirectoryUtils.Exists(defaultDirectory!)) dialog.SelectedPath = defaultDirectory;

        Logger.Info($"选择文件夹弹窗：{dialog.Description}（Multiselect={dialog.Multiselect}, SelectedPath={dialog.SelectedPath}）");
        var folderOwner = System.Windows.Application.Current?.MainWindow;
        var folderShown = folderOwner is { IsLoaded: true } ? dialog.ShowDialog(folderOwner) : dialog.ShowDialog();
        if (folderShown != true) return [];

        var results = dialog.SelectedPaths.Where(f => f.Contains(Path.DirectorySeparatorChar)).Select(PathUtils.AddSlashSuffix).ToList();
        Logger.Info($"选择文件夹弹窗返回：{results.Join(",")}");
        return results;
    }

}
