create database QuanLyChungCuMini1
go
use QuanLyChungCuMini1
go

create table Tang
(
	ID_Tang	int primary key identity(1,1),
	TenTang	nvarchar (30) not null,
	KhaDung tinyint not null,
)
go

create table LoaiPhong
(
	ID_LoaiPhong	int primary key identity(1,1),
	TenLoaiPhong	nvarchar(40) not null,
	DienTich		float not null,
	DVT_DT			nvarchar(30) not null,
	SucChuaToiDa	tinyint not null,
	GiaThue			float not null,
	DVT_Tien		nvarchar(30) not null,
	GhiChu			nvarchar(3000),
	KhaDung			tinyint not null,
)
go

create table PhongTro
(
	ID_PhongTro		int primary key identity(1,1),
	SoPhong			varchar(10) not null,
	ID_LoaiPhong	int references LoaiPhong(ID_LoaiPhong) not null,
	ID_Tang			int references Tang(ID_Tang) not null,
	TrangThai		tinyint not null,
	MoTa			nvarchar(3000),
	GhiChu			nvarchar(3000),
	KhaDung			tinyint not null,
)
go

create table KhachThue
(
	ID_KhachThue	int primary key identity(1,1),
	HoTen			nvarchar(40) not null,
	SDT				char(10) not null,
	NgaySinh		smalldatetime,
	SoCCCD			char(10) not null,
	GhiChu			nvarchar(3000),
	KhaDung			tinyint not null
)
go

create table HopDong
(
	ID_HopDong int primary key identity(1,1),
	ID_PhongTro		int references PhongTro(ID_PhongTro) not null,
	ID_KhachThue	int references KhachThue(ID_KhachThue) not null,
	NgayBatDau		smalldatetime not null,
	NgayKetThuc		smalldatetime not null,
	TienDatCoc		float not null,
	DVT				nvarchar(30) not null,
	GhiChu			nvarchar(3000),
	KhaDung			tinyint not null,
)
go

create table LoaiDV
(
	ID_LoaiDV	int primary key identity(1,1),
	TenLoaiDV	nvarchar(30) not null,
	GhiChu		nvarchar(3000),
	KhaDung		tinyint not null,
)
go

create table DichVu
(
	ID_DichVu	int primary key identity(1,1),
	TenDV		nvarchar(40) not null,
	DonGia		float not null,
	DVT			nvarchar(30) not null,
	ID_LoaiDV	int references LoaiDV(ID_LoaiDV) not null,
	Anh			nvarchar(1000),
	GhiChu		nvarchar(3000),
	KhaDung		tinyint not null,
)
go

create table DichVuDK
(
	ID_DK		int primary key identity(1,1),
	ID_HopDong	int references HopDong(ID_HopDong),
	ID_DichVu	int references DichVu(ID_DichVu),
	KhaDung		tinyint not null,
)
go

create table ViTriCongViec
(
	ID_ViTri	int primary key identity(1,1),
	TenViTri	nvarchar(30) not null,
	Luong		float not null,
	GhiChu		nvarchar(3000),
	KhaDung		tinyint not null,
)
go

create table NhanVien
(
	ID_NhanVien	int primary key identity(1,1),
	TenNV		nvarchar(40) not null,
	GioiTinh	bit not null,
	NgaySinh	smalldatetime not null,
	SoCCCD		char(10) not null,
	SDT			char(10) not null,
	Email		varchar(100),
	NgayVaoLam	smalldatetime not null,
	ID_ViTri	int references ViTriCongViec (ID_ViTri) not null,
	GhiChu		nvarchar(100),
	KhaDung		tinyint not null
)
go

create table TaiKhoan
(
	ID_TaiKhoan	int primary key identity (1,1),
	TenDangNhap	nvarchar(40) not null,
	MatKhau		varchar(40) not null,
	ID_NhanVien	int references NhanVien(ID_NhanVien) not null,
	KhaDung		tinyint not null
)
go

create table HoaDon
(
	ID_HoaDon	int primary key identity(1,1),
	ID_HopDong	int references HopDong(ID_HopDong) not null,
	NgayLap		smalldatetime not null,
	NgayThanhToan	smalldatetime not null,
	SoThang		tinyint not null,
	ID_TaiKhoan	int references TaiKhoan(ID_TaiKhoan) not  null,
	HinhThucThanhToan	tinyint not null,
	Thue	float not null,
	TienThuePhong	float not null,
	PhiKhac	float not null,
	GhiChu	nvarchar(3000),
	TongTien	float not null,
	TrangThai	tinyint not null,
	KhaDung		tinyint not null,
)
go


----- Thêm dữ liệu vào các bảng
insert into	Tang(TenTang, KhaDung)
values (N'Tầng 1', 0), (N'Tầng 2', 0), (N'Tầng 3', 0)
go
select*from Tang


insert into LoaiPhong( TenLoaiPhong, DienTich, DVT_DT, SucChuaToiDa, GiaThue,DVT_Tien, GhiChu, KhaDung)
values ( N'Phòng đơn', 25, N'M2',1,4350000,'VND','',0), 
	   ( N'Phòng đôi', 30, N'M2',2,4500000,'VND','',0),	
	   ( N'Phòng gia đình', 35, N'M2',5,5000000,'VND','',0)
go	   
select*from LoaiPhong


set dateformat dmy 
go
insert into KhachThue( HoTen, SDT, NgaySinh, SoCCCD, GhiChu, KhaDung)
values (N'Nguyễn Văn An', '0912345678', '01-01-1990', '123456789', '', 0),
(N'Trần Thị Bích', '0923456789', '02-02-1985', '234567890', '', 0),
(N'Lê Văn Cường', '0934567890', '03-03-1980', '345678901', '', 0), 
(N'Phạm Thị Dung', '0945678901', '04-04-1995', '456789012', '', 0),
(N'Hoàng Văn Em', '0956789012', '05-05-1992', '567890123', '', 0), 
(N'Võ Thị Phương', '0967890123', '06-06-1987', '678901234', '', 0),
(N'Đặng Văn Hà', '0978901234', '07-07-1993', '789012345', '', 0), 
(N'Bùi Thị Hải', '0989012345', '08-08-1991', '890123456', '', 0), 
(N'Đỗ Văn Hùng', '0990123456', '09-09-1988', '901234567', '', 0), 
(N'Nguyễn Thị Hoa', '0901234567', '10-10-1986', '012345678', '', 0),
(N'Trần Văn Kiên', '0913456789', '11-11-1994', '123456780', '', 0), 
(N'Lê Thị Lan', '0924567890', '12-12-1989', '234567891', '', 0),
(N'Phạm Văn Mạnh', '0935678901', '13-01-1991', '345678902', '', 0), 
(N'Hoàng Thị Mai', '0946789012', '14-02-1984', '456789013', '', 0),
(N'Võ Văn Nghĩa', '0957890123', '15-03-1993', '567890124', '', 0), 
(N'Đặng Thị Nga', '0968901234', '16-04-1982', '678901235', '', 0), 
(N'Bùi Văn Quang', '0979012345', '17-05-1986', '789012346', '', 0), 
(N'Đỗ Thị Quyên', '0980123456', '18-06-1990', '890123457', '', 0),
(N'Nguyễn Văn Sang', '0991234567', '19-07-1988', '901234568', '', 0), 
(N'Trần Thị Thanh', '0902345678', '20-08-1987', '012345679', '', 0), 
(N'Lê Văn Thắng', '0913456789', '21-09-1986', '123456780', '', 0)
go
select*from KhachThue

insert into PhongTro(SoPhong, ID_LoaiPhong, ID_Tang, TrangThai,GhiChu,KhaDung)
values (101, 1, 1, 0, '', 1), (102, 2, 1, 1, '', 1), (103, 3, 1, 2, '', 1),
 (201, 2, 2,2, '', 1), (202, 3, 2,1, '', 1), 
(203, 1, 2, 2, '', 1), (204, 2, 2, 0, '', 1), (301, 3, 3, 2, '', 1), 
(302, 1, 3, 1, '', 1), (303, 2, 3, 0, '', 1)
go
select * from PhongTro


create proc LayDS_Tang
AS
BEGIN
	select	ID_Tang, TenTang
	from	Tang
	where	KhaDung = 0
END
GO

create proc ThemXoaSua_Tang		@idtang int output, @ten nvarchar(30), @thaotac tinyint
AS
BEGIN
	if @thaotac = 0		--Thêm tầng
		begin
			insert into Tang (TenTang, KhaDung) values (@ten, 0)
			select	@idtang = SCOPE_IDENTITY()
		end
	else if @thaotac = 1	--Sửa thông tin tầng
		begin
			update	Tang
			set		TenTang = @ten
			where	ID_Tang = @idtang
		end
	else if @thaotac = 2	-- Xoá tầng
		begin
			update	Tang
			set		KhaDung = 1
			where	ID_Tang = @idtang

			update	PhongTro
			set		ID_Tang = 0
			where	ID_Tang = @idtang
		end
END
GO

create proc LayDS_LoaiPhong
AS
BEGIN
	select	ID_LoaiPhong, TenLoaiPhong, DienTich, DVT_DT, SucChuaToiDa, GiaThue, DVT_Tien, GhiChu
	from	LoaiPhong
	where	KhaDung = 0
END
GO

create proc ThemXoaSua_LoaiPhong
	@idlp int output, @ten nvarchar(40), @dientich float, @dvdt nvarchar(30), @succhua tinyint, 
	@giathue float, @dvtien nvarchar(30), @ghichu nvarchar(3000), @thaotac tinyint
AS
BEGIN
	if @thaotac = 0	--Thêm loại phòng
		begin
			insert into LoaiPhong (TenLoaiPhong, DienTich, DVT_DT, SucChuaToiDa, GiaThue, DVT_Tien, GhiChu, KhaDung)
			values (@ten, @dientich, @dvdt, @succhua, @giathue, @dvtien, @ghichu, 0)
			select	@idlp = SCOPE_IDENTITY()
		end
	else if @thaotac = 1	-- Sửa thông tin loại phòng
		begin
			update LoaiPhong
			set
				TenLoaiPhong = @ten,
				DienTich = @dientich,
				DVT_DT = @dvdt,
				SucChuaToiDa = @succhua,
				GiaThue = @giathue,
				DVT_Tien = @dvtien,
				GhiChu = @ghichu
			where	ID_LoaiPhong = @idlp
		end
	else if @thaotac = 2	-- Xoá loại phòng
		begin
			update	LoaiPhong
			set		KhaDung = 1
			where	ID_LoaiPhong = @idlp

			update	PhongTro
			set		ID_LoaiPhong = 0
			where	ID_LoaiPhong = @idlp
		end
END
GO

create proc LayDS_Phong
AS
BEGIN
	select	ID_PhongTro, SoPhong, ID_LoaiPhong, ID_Tang, TrangThai, MoTa, GhiChu
	from	PhongTro
	where	KhaDung = 0
END
GO

create proc ThemXoaSua_Phong
	@idp int output, @sophong varchar(10), @idlp int, @idt int, 
	@trangthai tinyint, @mota nvarchar(3000), @ghichu nvarchar(3000), @thaotac tinyint
AS
BEGIN
	if @thaotac = 0		-- Thêm phòng
		begin
			insert into PhongTro (SoPhong, ID_LoaiPhong, ID_Tang, TrangThai, MoTa, GhiChu, KhaDung)
			values (@sophong, @idlp, @idt, 0, @mota, @ghichu, 0)
			select	@idp = SCOPE_IDENTITY()
		end
	else if @thaotac = 1	--Sửa thông tin của phòng
		begin
			update PhongTro
			set
				SoPhong = @sophong,
				ID_LoaiPhong = @idlp,
				ID_Tang = @idt,
				TrangThai = @trangthai,
				MoTa = @mota,
				GhiChu = @ghichu
			where	ID_PhongTro = @idlp
		end
	else if @thaotac = 2	--Xoá phòng
		begin
			update	PhongTro
			set		KhaDung = 1
			where	ID_PhongTro = @idlp
		end
END
GO

create proc LayDS_KhachThue
AS
BEGIN
	select	ID_KhachThue, HoTen, SDT, NgaySinh, SoCCCD, GhiChu
	from	KhachThue
	where	KhaDung = 0
END
GO

create proc ThemXoaSua_KhachThue
	@idkt int output, @hoten nvarchar(40), @sdt char(10), @ngaysinh smalldatetime, 
	@cccd char(12), @ghichu nvarchar(3000), @thaotac tinyint
AS
BEGIN
	if @thaotac = 0		-- Thêm khách thuê
		begin
			insert into KhachThue (HoTen, SDT, NgaySinh, SoCCCD, GhiChu, KhaDung)
			values (@hoten, @sdt, @ngaysinh, @cccd, @ghichu, 0)
		end
END
GO