using System.Windows;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using System.IO;
using System.Windows.Controls;
using System.Windows.Input;


namespace CursorColorChangerUI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{

    [DllImport("user32.dll", SetLastError = true)]

    private static extern bool SystemParametersInfo(uint actionId, uint extraNumber, IntPtr extraData, uint broadcastFlags);
    private const uint SPI_SETCURSORS = 0x0057;
    private const uint SPIF_UPDATEINIFILE = 0x01;
    private const uint SPIF_SENDCHANGE = 0x02;

    private string _selectedCursorFile = "mint.cur";

    public record CursorOptions(string Name, string Color, string Filename, bool IsDefault = false);



    public MainWindow()
    {
        InitializeComponent();


        SwatchList.ItemsSource = new List<CursorOptions>
        {
            new("Mint", "#D3FFFF", "mint.cur"),
new("Deep Mint", "#7EDBCB", "deep-mint.cur"),
new("Deep Orange", "#DC9C7E", "deep-orange.cur"),
new("Purple", "#DC7ED1", "purple.cur"),
            new("Blue Black","#0000FF", "blue-black.cur" )
        };
    }

    private void Apply(object sender, RoutedEventArgs e)
    {
        string baseFolder = AppDomain.CurrentDomain.BaseDirectory;
        string basePath = Path.Combine(baseFolder, "Assets", _selectedCursorFile);

        if (!File.Exists(basePath))
        {
            MessageBox.Show("File path doesn't exist " + basePath);

            return;
        }


        Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Cursors", "IBeam", basePath);

        SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
    }
    private void Reverse(object sender, RoutedEventArgs e)
    {
        Registry.SetValue(@"HKEY_CURRENT_USER\Control Panel\Cursors", "IBeam", "");
        SystemParametersInfo(SPI_SETCURSORS, 0, IntPtr.Zero, SPIF_UPDATEINIFILE | SPIF_SENDCHANGE);
    }


    private void ColorSwatch_Click(object sender, RoutedEventArgs e)
    {
        if (sender is RadioButton clickedBtn && clickedBtn.DataContext is CursorOptions options)
        {
            _selectedCursorFile = options.Filename;
            SelectedLabel.Text = $"Selected: {options.Name}";
        }
    }
}

