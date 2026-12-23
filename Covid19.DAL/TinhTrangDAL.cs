using Covid19.DAL.Models;

namespace Covid19.DAL;

public class TinhTrangDAL
{
    public List<TinhTrang> LayDanhSach()
    {
        using var db = new Covid19Context();
        return db.TinhTrangs.OrderBy(tt => tt.MaTT).ToList();
    }
}
