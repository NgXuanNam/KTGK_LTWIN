using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL;

public class BenhNhanBLL
{
    private readonly BenhNhanDAL dal = new();

    public List<BenhNhanItem> LayDanhSach()
    {
        List<BenhNhan> danhSach = dal.LayDanhSach();
        var theoMa = danhSach.ToDictionary(bn => bn.MaBN, StringComparer.OrdinalIgnoreCase);

        return danhSach.Select(bn => new BenhNhanItem
        {
            MaBN = bn.MaBN,
            TenBN = bn.TenBN,
            MaTT = bn.MaTT,
            TenTT = bn.TinhTrang.TenTT,
            GhiChu = bn.GhiChu ?? "",
            BNTXG = bn.BNTXG,
            F = TinhF(bn, theoMa)
        }).ToList();
    }

    private static string TinhF(BenhNhan bn, Dictionary<string, BenhNhan> theoMa)
    {
        int bac = 0;
        var daGap = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        while (bn.BNTXG != null)
        {
            if (!daGap.Add(bn.MaBN) || !theoMa.TryGetValue(bn.BNTXG, out BenhNhan? nguon))
                return "";

            bn = nguon;
            bac++;
        }

        return $"F{bac}";
    }

    public string? Luu(string maBN, string tenBN, int? maTT, string ghiChu, string? bntxg)
    {
        maBN = maBN.Trim();
        tenBN = tenBN.Trim();

        if (maBN.Length == 0 || tenBN.Length == 0)
            return "Vui lòng nhập đầy đủ thông tin bệnh nhân!";
        if (maBN.Length != 6)
            return "Mã bệnh nhân phải có 6 kí tự!";
        if (tenBN.Length > 150)
            return "Tên bệnh nhân tối đa 150 ký tự.";
        if (!maTT.HasValue)
            return "Vui lòng chọn tình trạng.";

        var bn = new BenhNhan
        {
            MaBN = maBN,
            TenBN = tenBN,
            MaTT = maTT.Value,
            GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu,
            BNTXG = string.IsNullOrEmpty(bntxg) ? null : bntxg
        };

        if (dal.TonTai(maBN))
            dal.CapNhat(bn);
        else
            dal.Them(bn);

        return null;
    }

    public List<BenhNhanBaoCao> ThongKe(int maTT)
    {
        return dal.LayTheoTinhTrang(maTT).Select(bn => new BenhNhanBaoCao
        {
            MaBN = bn.MaBN,
            TenBN = bn.TenBN,
            GhiChu = bn.GhiChu ?? ""
        }).ToList();
    }
}

public class BenhNhanBaoCao
{
    public string MaBN { get; set; } = "";
    public string TenBN { get; set; } = "";
    public string GhiChu { get; set; } = "";
}

public class BenhNhanItem : BenhNhanBaoCao
{
    public int MaTT { get; set; }
    public string TenTT { get; set; } = "";
    public string? BNTXG { get; set; }
    public string F { get; set; } = "";
}
