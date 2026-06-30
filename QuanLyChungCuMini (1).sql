create database QuanLyChungCuMini
go
use QuanLyChungCuMini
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
	NgayLap			smalldatetime not null,
	NgayBatDau		smalldatetime not null,
	NgayKetThuc		smalldatetime not null,
	TienDatCoc		float not null,
	DVT				nvarchar(30) not null,
	SoKhach			tinyint not null,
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
	SoLuong		int not null,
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
(N'Đặng Thị Nga', '0968901234', '16-04-1982', '678901235', '', 0)
go
select*from KhachThue

insert into PhongTro(SoPhong, ID_LoaiPhong, ID_Tang, TrangThai,GhiChu,KhaDung)
values (101, 1, 1, 0, '', 0), 
	   (102, 2, 1, 1, '', 0),
	   (103, 3, 1, 2, '', 0),
	   (201, 2, 2,2, '', 0), 
	   (202, 3, 2,1, '', 0), 
	   (203, 1, 2, 2, '', 0), 
	   (204, 2, 2, 0, '', 0), 
	   (301, 3, 3, 2, '', 0), 
       (302, 1, 3, 1, '', 0), 
	   (303, 2, 3, 0, '', 0)
go
select * from PhongTro

set dateformat dmy
go
insert into HopDong(ID_PhongTro,ID_KhachThue, NgayLap,NgayBatDau,NgayKetThuc,TienDatCoc,DVT, SoKhach,GhiChu,KhaDung)
values 
(1, 1, '01-01-2024', '01-01-2024', '01-01-2025', 1000000, 'VND', 2, '', 0),
(2, 2, '03-01-2024', '03-01-2024', '03-01-2025', 1000000, 'VND', 3, '', 0), 
(3, 3, '05-01-2024', '05-01-2024', '05-01-2025', 200000, 'VND', 2, '', 0), 
(4, 4, '07-01-2024', '07-01-2024', '07-01-2025', 2000000, 'VND', 4, '', 0),
(5, 5, '09-01-2024', '09-01-2024', '09-01-2025', 3000000, 'VND', 1, '', 0),
(6, 6, '11-01-2024', '11-01-2024', '11-01-2025', 2000000, 'VND', 2, '', 0),
(7, 7, '13-01-2024', '13-01-2024', '13-01-2025', 1000000, 'VND', 3, '', 0),
(8, 8, '15-01-2024', '15-01-2024', '15-01-2025', 1000000, 'VND', 4, '', 0), 
(9, 9, '17-01-2024', '17-01-2024', '17-01-2025', 1000000, 'VND', 2, '', 0),
(10, 10, '02-01-2023', '02-01-2023', '02-01-2024', 2000000, 'VND', 3, '', 0),
(1, 11, '04-01-2024', '04-01-2024', '04-01-2025', 1000000, 'VND', 2, '', 0),
(2, 12, '06-01-2024', '06-01-2024', '06-01-2025', 2000000, 'VND', 3, '', 0),
(3, 13, '08-01-2024', '08-01-2024', '08-01-2025', 2000000, 'VND', 2, '', 0), 
(4, 14, '10-01-2024', '10-01-2024', '10-01-2025', 1000000, 'VND', 4, '', 0), 
(5, 15, '12-01-2024', '12-01-2024', '12-01-2025', 1000000, 'VND', 1, '', 0),
(6, 16, '16-01-2024', '16-01-2024', '16-01-2025', 1000000, 'VND', 2, '', 0)
go
select*from HopDong

insert into LoaiDV(TenLoaiDV,GhiChu,KhaDung)
values (N'Dịch vụ cơ bản','',0),(N'Dịch vụ tiện ich','',0),(N'Dịch vụ khác','',0)
go
select*from LoaiDV

insert into DichVu(TenDV,DonGia,DVT,ID_LoaiDV,Anh, GhiChu,KhaDung)
values(N'An Ninh',150000,'VND',2,'','',0),
(N'Bảo trì',200000,'VND',2,'','',0),
(N'Vệ sinh',100000,'VND',2,'','',0),
(N'Giặt ủi',55000,'VND',2,'','',0),
(N'Giao hàng tận nơi',75000,'VND',2,'','',0),
(N'Y tế',100000,'VND',2,'','',0),
(N'Điện',158000,'VND',1,'','',0),
(N'Nước',160000,'VND',1,'','',0),
(N'Internet',130000,'VND',1,'','',0),
(N'Rác',40000,'VND',1,'','',0),
(N'Truyền hình cáp',143000,'VND',1,'','',0),
(N'Thang máy',120000,'VND',1,'','',0),
(N'Gửi xe',80000,'VND',1,'','',0),
(N'Khu vui chơi',75000,'VND',3,'','',0),
(N'Phòng gym',100000,'VND',3,'','',0)
go

insert into DichVuDK(ID_HopDong,ID_DichVu,SoLuong,KhaDung)
values (1,1,12,0),(1,2,2,0),(1,3,11,0),(1,5,12,0),(1,7,120,0),(1,8,50,0),(1,9,12,0),(1,10,12,0),(1,11,12,0),(1,12,11,0),(1,13,12,0),
(2,2,12,0),(2,7,155,0),(2,8,40,0),(2,9,12,0),(2,10,12,0),(2,11,12,0),(2,12,12,0),(2,13,12,0),(2,14,7,0),
(3,4,12,0),(3,3,6,0),(3,7,140,0),(3,8,30,0),(3,9,12,0),(3,10,12,0),(3,11,12,0),(3,12,12,0),(3,13,12,0),(3,15,5,0),
(4,12,12,0),(4,2,2,0),(4,7,145,0),(4,8,40,0),(4,9,12,0),(4,10,12,0),(4,11,12,0),(4,12,12,0),(4,13,12,0),
(5,2,3,0),(5,6,1,0),(5,7,130,0),(5,8,35,0),(5,9,12,0),(5,10,12,0),(5,11,12,0),(5,12,12,0),(5,13,12,0),(5,14,6,0),
(6,7,115,0),(6,8,40,0),(6,9,12,0),(6,10,12,0),(6,11,12,0),(6,12,12,0),(6,13,12,0),(6,14,3,0),
(7,1,12,0),(7,2,3,0),(7,4,5,0),(7,7,155,0),(7,8,40,0),(7,9,12,0),(7,10,12,0),(7,11,12,0),(7,12,12,0),(7,13,12,0),(7,14,2,0),(7,14,3,0),
(8,1,12,0),(8,3,4,0),(8,3,5,12),(8,7,125,0),(8,8,42,0),(8,9,12,0),(8,10,12,0),(8,11,12,0),(8,12,12,0),(8,13,12,0),(8,14,7,0),
(9,1,12,0),(9,7,122,0),(9,8,38,0),(9,9,12,0),(9,10,12,0),(9,11,12,0),(9,12,12,0),(9,13,12,0),
(10,1,12,0),(10,7,125,0),(10,8,33,0),(10,9,12,0),(10,10,12,0),(10,11,12,0),(10,12,12,0),(10,13,12,0),(10,15,6,0),
(11,1,12,0),(11,2,3,0),(11,7,141,0),(11,8,39,0),(11,9,12,0),(11,10,12,0),(11,11,12,0),(11,12,12,0),(11,13,12,0),
(12,1,12,0),(12,4,5,0),(12,7,122,0),(12,8,38,0),(12,9,12,0),(12,10,12,0),(12,11,12,0),(12,12,12,0),(12,13,12,0),(12,15,10,0),
(13,1,12,0),(13,2,5,0),(13,7,147,0),(13,8,25,0),(13,9,12,0),(13,10,12,0),(13,11,12,0),(13,12,12,0),(13,13,12,0),(13,14,8,0),
(14,1,12,0),(14,3,5,0),(14,7,152,0),(14,8,27,0),(14,9,12,0),(14,10,12,0),(14,11,12,0),(14,12,12,0),(14,13,12,0),
(15,1,12,0),(15,5,12,0),(15,7,143,0),(15,8,21,0),(15,9,12,0),(15,10,12,0),(15,11,12,0),(15,12,12,0),(15,13,12,0),(15,14,4,0),(15,15,8,0),
(16,1,12,0),(16,2,4,0),(16,3,4,0),(16,4,11,0),(16,7,119,0),(16,8,34,0),(16,9,12,0),(16,10,12,0),(16,11,12,0),(16,12,12,0),(16,13,12,0)
go

insert into ViTriCongViec(TenViTri,Luong,GhiChu,KhaDung) 
values (N'Quản Lý',10000000,'',0),
(N'Quản trị viên',15000000,'',0),
(N'Lễ tân',6500000,'',0)
go

set dateformat dmy
go
insert into NhanVien(TenNV,GioiTinh, NgaySinh, SoCCCD,SDT,Email,NgayVaoLam,ID_ViTri,GhiChu,KhaDung)
values (N'Võ Thị Thu', 0, '24-12-1999', '456789013', '0946789012', 'thu.vo@example.com', '24-12-2020', 3, '', 0),
(N'Đặng Văn Ánh', 1, '25-01-2001', '567890124', '0957890123', 'anh.dang@example.com', '25-01-2020', 1, '', 0),
(N'Bùi Thị Yến', 0, '26-02-1998', '678901235', '0968901234', 'yen.bui@example.com', '26-02-2020', 2, '', 0), 
(N'Đỗ Văn Bình', 1, '27-03-2000', '789012346', '0979012345', 'binh.do@example.com', '27-03-2020', 3, '', 0)
go

insert into TaiKhoan(TenDangNhap,MatKhau,ID_NhanVien,KhaDung)
values(N'Mlin',123,1,0),
(N'Tluan',123,2,0),
(N'Nkanh',123,3,0),
(N'kkk',123,4,0)
go

set dateformat dmy
go
insert into HoaDon(ID_HopDong,NgayLap,NgayThanhToan,ID_TaiKhoan,HinhThucThanhToan,TienThuePhong,PhiKhac,GhiChu,TongTien,TrangThai,KhaDung)
values
(1, '01-01-2024', '01-01-2024', 1, 0, 5000000, 120000, '', 5120000, 0, 1),
(2, '02-01-2024', '02-01-2024', 2, 1, 6000000, 130000, '', 6130000, 0, 1),
(3, '03-01-2024', '03-01-2024', 3, 1, 5500000, 110000, '', 5610000, 1, 1),
(4, '04-01-2024', '04-01-2024', 4, 2, 7000000, 145000, '', 7145000, 1, 1),
(5, '05-01-2024', '05-01-2024', 1, 0, 5000000, 150000, '', 5150000, 1, 1),
(6, '06-01-2024', '06-01-2024', 1, 2, 6000000, 115000, '', 6115000, 1, 1), 
(7, '07-01-2024', '07-01-2024', 4, 0, 6500000, 155000, '', 6655000, 0, 1), 
(8, '08-01-2024', '08-01-2024', 2, 1, 7000000, 120000, '', 7120000, 0, 1),
(9, '09-01-2024', '09-01-2024', 3, 2, 5500000, 122000, '', 5622000, 0, 1), 
(10, '10-01-2024', '10-01-2024', 2, 2, 6000000, 125000, '', 6125000, 0, 1),
(11, '11-01-2024', '11-01-2024', 4, 0, 5000000, 141000, '', 5141000, 1, 1), 
(12, '12-01-2024', '12-01-2024', 1, 1, 6000000, 122000, '', 6122000, 1, 1),
(13, '13-01-2024', '13-01-2024', 1, 2, 5500000, 147000, '', 5647000, 1, 1), 
(14, '14-01-2024', '14-01-2024', 3, 0, 7000000, 152000, '', 7152000, 1, 1), 
(15, '15-01-2024', '15-01-2024', 4, 1, 5000000, 143000, '', 5143000, 1, 1), 
(16, '16-01-2024', '16-01-2024', 3, 2, 6000000, 119000, '', 6119000, 1, 1)
go




--create proc LayDS_Tang
--AS
--BEGIN
--	select	ID_Tang, TenTang
--	from	Tang
--	where	KhaDung = 0
--END
--GO

--create proc ThemXoaSua_Tang		@idtang int output, @ten nvarchar(30), @thaotac tinyint
--AS
--BEGIN
--	if @thaotac = 0		--Thêm tầng
--		begin
--			insert into Tang (TenTang, KhaDung) values (@ten, 0)
--			select	@idtang = SCOPE_IDENTITY()
--		end
--	else if @thaotac = 1	--Sửa thông tin tầng
--		begin
--			update	Tang
--			set		TenTang = @ten
--			where	ID_Tang = @idtang
--		end
--	else if @thaotac = 2	-- Xoá tầng
--		begin
--			update	Tang
--			set		KhaDung = 1
--			where	ID_Tang = @idtang

--			update	PhongTro
--			set		ID_Tang = 0
--			where	ID_Tang = @idtang
--		end
--END
--GO

--create proc LayDS_LoaiPhong
--AS
--BEGIN
--	select	ID_LoaiPhong, TenLoaiPhong, DienTich, DVT_DT, SucChuaToiDa, GiaThue, DVT_Tien, GhiChu
--	from	LoaiPhong
--	where	KhaDung = 0
--END
--GO

--create proc ThemXoaSua_LoaiPhong
--	@idlp int output, @ten nvarchar(40), @dientich float, @dvdt nvarchar(30), @succhua tinyint, 
--	@giathue float, @dvtien nvarchar(30), @ghichu nvarchar(3000), @thaotac tinyint
--AS
--BEGIN
--	if @thaotac = 0	--Thêm loại phòng
--		begin
--			insert into LoaiPhong (TenLoaiPhong, DienTich, DVT_DT, SucChuaToiDa, GiaThue, DVT_Tien, GhiChu, KhaDung)
--			values (@ten, @dientich, @dvdt, @succhua, @giathue, @dvtien, @ghichu, 0)
--			select	@idlp = SCOPE_IDENTITY()
--		end
--	else if @thaotac = 1	-- Sửa thông tin loại phòng
--		begin
--			update LoaiPhong
--			set
--				TenLoaiPhong = @ten,
--				DienTich = @dientich,
--				DVT_DT = @dvdt,
--				SucChuaToiDa = @succhua,
--				GiaThue = @giathue,
--				DVT_Tien = @dvtien,
--				GhiChu = @ghichu
--			where	ID_LoaiPhong = @idlp
--		end
--	else if @thaotac = 2	-- Xoá loại phòng
--		begin
--			update	LoaiPhong
--			set		KhaDung = 1
--			where	ID_LoaiPhong = @idlp

--			update	PhongTro
--			set		ID_LoaiPhong = 0
--			where	ID_LoaiPhong = @idlp
--		end
--END
--GO

--create proc LayDS_Phong
--AS
--BEGIN
--	select	ID_PhongTro, SoPhong, ID_LoaiPhong, ID_Tang, TrangThai, MoTa, GhiChu
--	from	PhongTro
--	where	KhaDung = 0
--END
--GO

--create proc ThemXoaSua_Phong
--	@idp int output, @sophong varchar(10), @idlp int, @idt int, 
--	@trangthai tinyint, @mota nvarchar(3000), @ghichu nvarchar(3000), @thaotac tinyint
--AS
--BEGIN
--	if @thaotac = 0		-- Thêm phòng
--		begin
--			insert into PhongTro (SoPhong, ID_LoaiPhong, ID_Tang, TrangThai, MoTa, GhiChu, KhaDung)
--			values (@sophong, @idlp, @idt, 0, @mota, @ghichu, 0)
--			select	@idp = SCOPE_IDENTITY()
--		end
--	else if @thaotac = 1	--Sửa thông tin của phòng
--		begin
--			update PhongTro
--			set
--				SoPhong = @sophong,
--				ID_LoaiPhong = @idlp,
--				ID_Tang = @idt,
--				TrangThai = @trangthai,
--				MoTa = @mota,
--				GhiChu = @ghichu
--			where	ID_PhongTro = @idlp
--		end
--	else if @thaotac = 2	--Xoá phòng
--		begin
--			update	PhongTro
--			set		KhaDung = 1
--			where	ID_PhongTro = @idlp
--		end
--END
--GO

--create proc LayDS_KhachThue
--AS
--BEGIN
--	select	ID_KhachThue, HoTen, SDT, NgaySinh, SoCCCD, GhiChu
--	from	KhachThue
--	where	KhaDung = 0
--END
--GO

--create proc ThemXoaSua_KhachThue
--	@idkt int output, @hoten nvarchar(40), @sdt char(10), @ngaysinh smalldatetime, 
--	@cccd char(12), @ghichu nvarchar(3000), @thaotac tinyint
--AS
--BEGIN
--	if @thaotac = 0		-- Thêm khách thuê
--		begin
--			insert into KhachThue (HoTen, SDT, NgaySinh, SoCCCD, GhiChu, KhaDung)
--			values (@hoten, @sdt, @ngaysinh, @cccd, @ghichu, 0)
--		end
--END
--GO