using QuanLyKyTucXa.BLL.Patterns.State;
using QuanLyKyTucXa.Domain.Entities;
using QuanLyKyTucXa.Domain.Enums;
using QuanLyKyTucXa.Domain.Exceptions;
using Xunit;

namespace QuanLyKyTucXa.UnitTests.TV1;

public class ContractStateTests
{
    private static HopDong CreateContract(TrangThaiHopDong status)
        => new(
            maHopDong: "HD-TEST-01",
            sinhVienId: 1,
            phongId: 10,
            nguoiLapId: 1,
            ngayBatDau: new DateTime(2026, 1, 1),
            ngayKetThuc: new DateTime(2026, 6, 30),
            tienCoc: 500_000m,
            giaThueThang: 800_000m,
            trangThai: status,
            id: 100);

    [Fact]
    public void ActiveState_ExtendAndTerminate_UpdatesDatesAndState()
    {
        // Arrange
        var contract = CreateContract(TrangThaiHopDong.HieuLuc);
        var state = ContractStateResolver.Resolve(contract.TrangThai);
        var newEndDate = new DateTime(2026, 12, 31);

        // Act
        state.GiaHan(contract, newEndDate);
        state.ThanhLy(contract, "Sinh viên tốt nghiệp");

        // Assert
        Assert.Equal(newEndDate, contract.NgayKetThuc);
        Assert.Equal(TrangThaiHopDong.DaThanhLy, contract.TrangThai);
    }

    [Fact]
    public void ExpiredState_Extend_ReactivatesContractToHieuLuc()
    {
        // Arrange
        var contract = CreateContract(TrangThaiHopDong.HetHan);
        var state = ContractStateResolver.Resolve(contract.TrangThai);
        var newEndDate = new DateTime(2026, 12, 31);

        // Act
        state.GiaHan(contract, newEndDate);

        // Assert
        Assert.Equal(TrangThaiHopDong.HieuLuc, contract.TrangThai);
        Assert.Equal(newEndDate, contract.NgayKetThuc);
    }

    [Fact]
    public void ExpiredState_TransferRoom_ThrowsBusinessRuleException()
    {
        // Arrange
        var contract = CreateContract(TrangThaiHopDong.HetHan);
        var state = ContractStateResolver.Resolve(contract.TrangThai);

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() =>
            state.ChuyenPhong(contract, 20, 900_000m, "Muốn đổi phòng", 1));
    }

    [Fact]
    public void TerminatedState_AllTransitions_ThrowBusinessRuleException()
    {
        // Arrange
        var contract = CreateContract(TrangThaiHopDong.DaThanhLy);
        var state = ContractStateResolver.Resolve(contract.TrangThai);

        // Act & Assert
        Assert.Throws<BusinessRuleException>(() => state.GiaHan(contract, new DateTime(2027, 1, 1)));
        Assert.Throws<BusinessRuleException>(() => state.ChuyenPhong(contract, 20, 900_000m, "Lý do", 1));
        Assert.Throws<BusinessRuleException>(() => state.ThanhLy(contract, "Lý do"));
        Assert.Throws<BusinessRuleException>(() => state.DanhDauHetHan(contract));
        Assert.Throws<BusinessRuleException>(() => state.Huy(contract, "Lý do"));
    }
}
