using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL;

public class BenhNhanDAL
{
    public List<BenhNhan> LayDanhSach()
    {
        using var db = new Covid19Context();
        return db.BenhNhans.AsNoTracking().Include(bn => bn.TinhTrang)
            .OrderBy(bn => bn.MaBN).ToList();
    }

    public List<BenhNhan> LayTheoTinhTrang(int maTT)
    {
        using var db = new Covid19Context();
        return db.BenhNhans.AsNoTracking().Where(bn => bn.MaTT == maTT)
            .OrderBy(bn => bn.MaBN).ToList();
    }

    public bool TonTai(string maBN)
    {
        using var db = new Covid19Context();
        return db.BenhNhans.Any(bn => bn.MaBN == maBN);
    }

    public void Them(BenhNhan bn)
    {
        using var db = new Covid19Context();
        db.BenhNhans.Add(bn);
        db.SaveChanges();
    }

    public void CapNhat(BenhNhan thongTin)
    {
        using var db = new Covid19Context();
        BenhNhan bn = db.BenhNhans.Find(thongTin.MaBN)
            ?? throw new InvalidOperationException("Không tìm thấy bệnh nhân.");
        bn.TenBN = thongTin.TenBN;
        bn.MaTT = thongTin.MaTT;
        bn.GhiChu = thongTin.GhiChu;
        bn.BNTXG = thongTin.BNTXG;
        db.SaveChanges();
    }
}
