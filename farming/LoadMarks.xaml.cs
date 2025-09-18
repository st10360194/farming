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
using Microsoft.Data.SqlClient;
using System.IO;
using System.Data;


namespace farming
{
    /// <summary>
    /// Interaction logic for LoadMarks.xaml
    /// </summary>
    public partial class LoadMarks : UserControl
    {
        SqlConnection cn = new SqlConnection("Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\lab_services_student\\source\\repos\\farming\\farming\\Database2.mdf;Integrated Security=True");
        public LoadMarks()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            cn.Open();

            String flPath = @"C:\Users\lab_services_student\Pictures\marks.txt";

            if (File.Exists(flPath))
            {
                String[] stdRows = File.ReadAllLines(flPath);
                foreach (String flRec in stdRows)
                {

                    String[] stdColumns = flRec.Split(",");

                    MessageBoxResult rs = MessageBox.Show($"Do you want to save this insert{stdColumns[0]} ? ", "Insert ?", MessageBoxButton.YesNo);

                    if (rs == MessageBoxResult.Yes)
                    {
                        SqlCommand cm = new SqlCommand("insert into Student_Info values (@a,@b,@c,@d,@e,@f)", cn);

                        int tot = Convert.ToInt16(stdColumns[3]) + Convert.ToInt16(stdColumns[4]);

                        int avg = tot / 2;


                        cm.Parameters.AddWithValue("@a", stdColumns[0]);
                        cm.Parameters.AddWithValue("@b", stdColumns[1]);
                        cm.Parameters.AddWithValue("@c", stdColumns[3]);
                        cm.Parameters.AddWithValue("@d", stdColumns[4]);

                        cm.Parameters.AddWithValue("@e", tot);

                        cm.Parameters.AddWithValue("F", avg);

                        MessageBox.Show($"{stdColumns[0]} , {stdColumns[1]} , {stdColumns[2]},");

                        int rowcheck = cm.ExecuteNonQuery();

                        if (rowcheck > 0)
                        {

                            MessageBox.Show("record inserted", "record insert");

                        }
                        else
                        {

                            MessageBox.Show("record not inserted", "record error");
                        }

                    }
                    else
                    {

                        MessageBox.Show($"record {stdColumns[0]} not inserted");

                    }
                }






            }
            else
            {

                MessageBox.Show("no such file ");
            }

            cn.Close();
        }

        private void btnViewStd_Click(object sender, RoutedEventArgs e)
        {
            string query = "SELECT * FROM Student_Info";
            SqlDataAdapter adp = new SqlDataAdapter(query, cn);
            DataTable dt = new DataTable();
            adp.Fill(dt);

            DDS1.ItemsSource = dt.DefaultView;
        }

        private void btnResults_Click(object sender, RoutedEventArgs e)
        {
            cn.Open();
            String query = "select * from Student_Info";
            String FileName = "\"C:\\Users\\lab_services_student\\Pictures\\studentmarks11.txt\"";
            SqlCommand cmd = new SqlCommand(query, cn);

            SqlDataReader dr = cmd.ExecuteReader();

            using (StreamWriter wr = new StreamWriter(FileName))
            {
                wr.WriteLine("student number,student name, average,results");





                while (dr.Read())
                {

                    int stdav = Convert.ToInt16(dr["avgs"].ToString);
                    String stdrs = null;

                    if (stdav >= 75 && stdav <= 100)
                    {
                        stdrs = "distinction";

                    }
                    else if (stdav >= 50 && stdav <= 75)
                    {

                        stdrs = "pass";
                    }
                    else
                    {

                        stdrs = "fail";
                    }

                    wr.WriteLine($"{dr["stdid"]},{dr["stName"]},{dr["Averages"]},{dr["Totals"]}");


                }
                cn.Close();
            }
        }
    }
}