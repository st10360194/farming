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

namespace farming
{
    /// <summary>
    /// Interaction logic for ItemProducts.xaml
    /// </summary>
    public partial class ItemProducts : UserControl
    {

        SqlConnection con = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\lab_services_student\\source\\repos\\farming\\farming\\Database1.mdf;Integrated Security=True");

        OpenFileDialog pdfFile = new OpenFileDialog();
        public ItemProducts()
        {
          

            InitializeComponent();
        }

        private void btn_SaveItem_Click(object sender, RoutedEventArgs e)
        {
            con.Open();

            SqlCommand cmd = new SqlCommand("insert into items values(@kevin,@pamount,@remy,@ssfile) ",con);

            byte[] pdfdata = File.ReadAllBytes(pdfFile.FileName);

            cmd.Parameters.AddWithValue("@kevin",txt_itId.Text );
            cmd.Parameters.AddWithValue("@pamount", txt_itP.Text);
            cmd.Parameters.AddWithValue("@remy",txt_itNm.Text);
            cmd.Parameters.AddWithValue("@ssfile",pdfdata);

            int rowcheck = cmd.ExecuteNonQuery();

            if (rowcheck > 0)
            {

                MessageBox.Show("record inseted", "record insert");
                txt_itId.Clear();
                txt_itNm.Clear();
                txt_itP.Clear();
                txt_itPop.Clear();
            }
            else {

                MessageBox.Show("record not inserted", "record error");
            }
            con.Close();
        }

        private void btn_loadPayment_Click(object sender, RoutedEventArgs e)
        {
            pdfFile.ShowDialog();
            
            txt_itPop.Text = pdfFile.FileName;

            btn_SaveItem.Visibility = Visibility.Visible;


        }
    }
}
