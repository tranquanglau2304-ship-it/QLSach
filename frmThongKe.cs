using System;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

namespace QLSach
{
    public partial class frmThongKe : Form
    {
        public frmThongKe()
        {
            InitializeComponent();
        }

        private void frmThongKe_Load(object sender, EventArgs e)
        {
            var data = Db.Query(@"
                SELECT s.NamXB, s.MaSach, s.TenSach, l.TenLoai
                FROM Sach s JOIN LoaiSach l ON s.MaLoai = l.MaLoai
                ORDER BY s.NamXB DESC");

            reportViewer1.LocalReport.ReportEmbeddedResource = "QLSach.rptSach.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetSach", data));
            reportViewer1.RefreshReport();
        }

        private void btnBack_Click(object sender, EventArgs e) => Close();
    }
}
