using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace NewsstandApp
{
    public partial class ReportsForm : Form
    {
        string reportName = "";

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void btnReport1_Click(object sender, EventArgs e)
        {
            reportName = "Customer Search";
            SqlCommand cmd = new SqlCommand("usp_Report1_CustomerSearch");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport2_Click(object sender, EventArgs e)
        {
            reportName = "Customer Subscriptions";
            SqlCommand cmd = new SqlCommand("usp_Report2_CustomerSubscriptions");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
            cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport3_Click(object sender, EventArgs e)
        {
            reportName = "Active Subscriptions";
            SqlCommand cmd = new SqlCommand("SELECT c.FirstName, c.LastName, p.Title, CONVERT(VARCHAR(10), s.EndDate, 104) AS EndDate " +
                                            "FROM Subscriptions s " +
                                            "JOIN Customers c ON c.CustomerID = s.CustomerID " +
                                            "JOIN Publications p ON p.PublicationID = s.PublicationID " +
                                            "WHERE s.Status = 'Active' AND s.EndDate >= CAST(GETDATE() AS DATE)");
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport4_Click(object sender, EventArgs e)
        {
            reportName = "Revenue";
            SqlCommand cmd = new SqlCommand("SELECT p.Title, SUM(s.TotalPrice) AS Revenue " +
                                            "FROM Subscriptions s " +
                                            "JOIN Publications p ON p.PublicationID = s.PublicationID " +
                                            "WHERE s.Status = 'Active' " +
                                            "GROUP BY p.Title");
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnReport5_Click(object sender, EventArgs e)
        {
            reportName = "Unpaid Subscriptions";
            SqlCommand cmd = new SqlCommand("SELECT c.FirstName, c.LastName, c.Phone, p.Title, s.TotalPrice " +
                                            "FROM Subscriptions s " +
                                            "JOIN Customers c ON c.CustomerID = s.CustomerID " +
                                            "JOIN Publications p ON p.PublicationID = s.PublicationID " +
                                            "WHERE s.Status = 'Active' AND s.PaymentStatus = 'Unpaid'");
            dgvReport.DataSource = Db.GetTable(cmd);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string fileName = AskFileName("Excel files (*.xlsx)|*.xlsx");
            if (fileName == "")
                return;

            try
            {
                ReportExporter.SaveExcel((DataTable)dgvReport.DataSource, fileName);
                MessageBox.Show("Report saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSavePdf_Click(object sender, EventArgs e)
        {
            string fileName = AskFileName("PDF files (*.pdf)|*.pdf");
            if (fileName == "")
                return;

            try
            {
                ReportExporter.SavePdf((DataTable)dgvReport.DataSource, reportName, fileName);
                MessageBox.Show("Report saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private string AskFileName(string filter)
        {
            if (dgvReport.DataSource == null)
            {
                MessageBox.Show("Show a report first.");
                return "";
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = filter;
            sfd.FileName = reportName;
            if (sfd.ShowDialog() != DialogResult.OK)
                return "";
            return sfd.FileName;
        }
    }
}
