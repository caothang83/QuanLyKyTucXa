namespace QuanLyKyTucXa.Domain.Entities;

public abstract class BaseEntity
{
    public int Id { get; protected set; }
    public DateTime NgayTao { get; protected set; } = DateTime.Now;
    public DateTime? NgayCapNhat { get; protected set; }

    public void DanhDauCapNhat()
    {
        NgayCapNhat = DateTime.Now;
    }

    public void GanId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Id phải lớn hơn 0.");
        }

        Id = id;
    }
}
