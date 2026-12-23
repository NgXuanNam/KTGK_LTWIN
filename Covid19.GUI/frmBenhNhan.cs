using Covid19.BLL;

namespace Covid19.GUI;

public partial class frmBenhNhan : Form
{
    private readonly BenhNhanBLL benhNhanBLL = new();
    private readonly TinhTrangBLL tinhTrangBLL = new();

    public frmBenhNhan()
    {
        InitializeComponent();
        dgvBenhNhan.AutoGenerateColumns = false;
    }

    private void frmBenhNhan_Load(object? sender, EventArgs e)
    {
        try
        {
            cboTinhTrang.DisplayMember = nameof(TinhTrangItem.TenTT);
            cboTinhTrang.ValueMember = nameof(TinhTrangItem.MaTT);
            cboTinhTrang.DataSource = tinhTrangBLL.LayDanhSach();
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không tải được dữ liệu. Kiểm tra SQL Server và lệnh Update-Database.\n" + ex.Message,
                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TaiDanhSach()
    {
        List<BenhNhanItem> danhSach = benhNhanBLL.LayDanhSach();
        cboLayNhiemTu.Items.Clear();
        cboLayNhiemTu.Items.Add("");
        foreach (BenhNhanItem bn in danhSach)
            cboLayNhiemTu.Items.Add(bn.MaBN);

        dgvBenhNhan.DataSource = danhSach;
        dgvBenhNhan.ClearSelection();
        txtMaBN.Clear();
        txtTenBN.Clear();
        txtGhiChu.Clear();
        if (cboTinhTrang.Items.Count > 0)
            cboTinhTrang.SelectedIndex = 0;
        cboLayNhiemTu.SelectedIndex = 0;
        txtMaBN.Focus();
    }

    private void dgvBenhNhan_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvBenhNhan.SelectedRows.Count == 0 ||
            dgvBenhNhan.SelectedRows[0].DataBoundItem is not BenhNhanItem bn)
            return;

        txtMaBN.Text = bn.MaBN;
        txtTenBN.Text = bn.TenBN;
        cboTinhTrang.SelectedValue = bn.MaTT;
        txtGhiChu.Text = bn.GhiChu;
        int viTri = cboLayNhiemTu.FindStringExact(bn.BNTXG ?? "");
        if (cboLayNhiemTu.Items.Count > 0)
            cboLayNhiemTu.SelectedIndex = viTri < 0 ? 0 : viTri;
    }

    private void btnCapNhat_Click(object? sender, EventArgs e)
    {
        try
        {
            string? loi = benhNhanBLL.Luu(txtMaBN.Text, txtTenBN.Text,
                cboTinhTrang.SelectedValue as int?, txtGhiChu.Text, cboLayNhiemTu.SelectedItem as string);

            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiDanhSach();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi cập nhật", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void mnuThongKe_Click(object? sender, EventArgs e)
    {
        using var form = new frmThongKe();
        form.ShowDialog(this);
    }

    private void Thoat_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
