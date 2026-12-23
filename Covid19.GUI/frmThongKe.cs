using Covid19.BLL;
using Microsoft.Reporting.WinForms;

namespace Covid19.GUI;

public partial class frmThongKe : Form
{
    private readonly TinhTrangBLL tinhTrangBLL = new();
    private readonly BenhNhanBLL benhNhanBLL = new();
    private ReportViewer? reportViewer;

    public frmThongKe()
    {
        InitializeComponent();
    }

    private void frmThongKe_Load(object? sender, EventArgs e)
    {
        try
        {
            cboTinhTrang.DisplayMember = nameof(TinhTrangItem.TenTT);
            cboTinhTrang.ValueMember = nameof(TinhTrangItem.MaTT);
            cboTinhTrang.DataSource = tinhTrangBLL.LayDanhSach();
            reportViewer = new ReportViewer { Dock = DockStyle.Fill, ShowParameterPrompts = false };
            pnlBaoCao.Controls.Add(reportViewer);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi tải tình trạng", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnTimKiem_Click(object? sender, EventArgs e)
    {
        if (cboTinhTrang.SelectedItem is not TinhTrangItem tinhTrang || reportViewer == null)
            return;

        try
        {
            List<BenhNhanBaoCao> danhSach = benhNhanBLL.ThongKe(tinhTrang.MaTT);
            reportViewer.LocalReport.ReportEmbeddedResource = "Covid19.GUI.Reports.BaoCaoBenhNhan.rdlc";
            reportViewer.LocalReport.DataSources.Clear();
            reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DanhSachBenhNhan", danhSach));
            reportViewer.LocalReport.SetParameters(
                new ReportParameter("TenTinhTrang", tinhTrang.TenTT));
            reportViewer.RefreshReport();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
