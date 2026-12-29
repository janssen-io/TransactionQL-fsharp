using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using TransactionQL.DesktopApp.Controls;
using TransactionQL.DesktopApp.Services;

namespace TransactionQL.DesktopApp.Tests.Views;

public class DropzoneTests
{
    [AvaloniaFact]
    public async Task DroppingFileWithSpaces_UsesLocalPath()
    {
        var directory = Directory.CreateTempSubdirectory("Bank statements ");
        var path = Path.Combine(directory.FullName, "April + May #2 %20.csv");
        var dropzone = new Dropzone();
        var window = new Window { Content = dropzone };
        try
        {
            File.WriteAllText(path, "date,amount");
            window.Show();
            using var file = await window.StorageProvider.TryGetFileFromPathAsync(path);
            Assert.NotNull(file);
            using var data = new DataTransfer();
            data.Add(DataTransferItem.CreateFile(file));

            dropzone.RaiseEvent(new DragEventArgs(DragDrop.DropEvent, data, dropzone, default, KeyModifiers.None));

            Assert.Equal(path, dropzone.FileName);
            using var reader = new StreamReader(FilesystemStreamer.Instance.Open(dropzone.FileName));
            Assert.Equal("date,amount", reader.ReadToEnd());
        }
        finally
        {
            window.Close();
            File.Delete(path);
            directory.Delete();
        }
    }
}