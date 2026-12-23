using Covid19.DAL;

namespace Covid19.BLL;

public class TinhTrangBLL
{
    private readonly TinhTrangDAL dal = new();

    public List<TinhTrangItem> LayDanhSach()
    {
        return dal.LayDanhSach().Select(tt => new TinhTrangItem
        {
            MaTT = tt.MaTT,
            TenTT = tt.TenTT
        }).ToList();
    }
}

public class TinhTrangItem
{
    public int MaTT { get; set; }
    public string TenTT { get; set; } = "";
}
