using System;
using System.Collections.Generic;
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
using System.IO;
using Microsoft.Data.SqlClient;
using Microsoft.Win32;
using System.Data;
using System.Diagnostics;



namespace farming
{
    /// <summary>
    /// Interaction logic for Control2.xaml
    /// </summary>
    public partial class Control2 : UserControl
    {

        SqlConnection conns = new SqlConnection(
           "Data Source=(LocalDB)\\MSSQLLocalDB;" +
           "AttachDbFilename=C:\\Users\\lab_services_student\\source\\repos\\farming\\farming\\Database1.mdf;" +
           "Integrated Security=True");

        public Control2()
        {
            InitializeComponent();
        }

        // Load all records into DataGrid
        private void BtnLoadAll_click(object sender, RoutedEventArgs e)
        {
            string query = "SELECT * FROM items";
            SqlDataAdapter adp = new SqlDataAdapter(query, conns);
            DataTable dt = new DataTable();
            adp.Fill(dt);

            D_grid.ItemsSource = dt.DefaultView;
        }

        // Update record
        private void BtnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                conns.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE items SET itemname=@name, itemprice=@price WHERE itemid=@id", conns);

                cmd.Parameters.AddWithValue("@id", txtDId.Text);
                cmd.Parameters.AddWithValue("@name", txtDName.Text);
                cmd.Parameters.AddWithValue("@price", txtDprice.Text);

                int rowcheck = cmd.ExecuteNonQuery();

                if (rowcheck > 0)
                {
                    MessageBox.Show("Record updated successfully", "Update");
                    txtDId.Clear();
                    txtDName.Clear();
                    txtDprice.Clear();
                }
                else
                {
                    MessageBox.Show("Record not updated", "Error");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Exception");
            }
            finally
            {
                conns.Close();
            }
        }

        // Open attached PDF from selected row
        private void FilePop(object sender, SelectionChangedEventArgs e)
        {
            DataRowView gridselect = D_grid.SelectedItem as DataRowView;

            if (gridselect != null)
            {
                txtDId.Text = gridselect["itemId"].ToString();
                txtDName.Text = gridselect["itemname"].ToString();
                txtDprice.Text = gridselect["itemprice"].ToString();

                if (gridselect["itempop"] != DBNull.Value)
                {
                    byte[] pdfinfo = (byte[])gridselect["itempop"];

                    // Create a temp file path with proper textbox value
                    string filepath = System.IO.Path.Combine(
    System.IO.Path.GetTempPath(),
    $"{txtDName.Text}.pdf");

                    File.WriteAllBytes(filepath, pdfinfo);

                    Process.Start(new ProcessStartInfo
                    {
                        FileName = filepath,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show($"No POP for {gridselect["itemid"]}");
                }
            }
        }
    }
}