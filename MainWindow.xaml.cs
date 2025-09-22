using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ConvertirArchivoAB64
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnBuscarArchivo_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();            
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == true)
            {
                txtRutaArchivo.Text = openFileDialog.FileName;
            }
        }

        private void btnConvertirArchivo_Click(object sender, RoutedEventArgs e)
        {
            if (txtRutaArchivo.Text.Length > 0)
            {
                byte[] bytes = File.ReadAllBytes(txtRutaArchivo.Text);                 

                txtB64.Document.Blocks.Clear(); // Limpia contenido previo
                txtB64.Document.Blocks.Add(new Paragraph(new Run(Convert.ToBase64String(bytes))));

            }
            else
            {
                MessageBox.Show("Seleccione un archivo a convertir", "Aviso", MessageBoxButton.OK, MessageBoxImage.Warning);

            }
        }

        private void txtB64_Click(object sender, MouseButtonEventArgs e)
        {
            TextRange rango = new TextRange(txtB64.Document.ContentStart, txtB64.Document.ContentEnd);
            string textoPlano = rango.Text.Trim(); // Elimina saltos de línea innecesarios

            if (!string.IsNullOrEmpty(textoPlano))
            {
                Clipboard.SetText(textoPlano);
                MessageBox.Show("Texto copiado al portapapeles", "Copiado", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

    }
}
