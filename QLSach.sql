CREATE DATABASE QLSach
GO
USE QLSach
GO
CREATE TABLE LoaiSach(
    MaLoai INT NOT NULL PRIMARY KEY,
    TenLoai NVARCHAR(50) NOT NULL
)
CREATE TABLE Sach(
    MaSach CHAR(6) NOT NULL PRIMARY KEY,
    TenSach NVARCHAR(150) NOT NULL,
    NamXB INT NOT NULL,
    MaLoai INT NOT NULL REFERENCES LoaiSach(MaLoai)
)
GO
INSERT INTO LoaiSach VALUES (1,N'Khoa Học'),(2,N'Đời sống'),(3,N'Y học')
INSERT INTO Sach VALUES
('KH0001',N'Khám phá sự sống',2018,1),
('KH0002',N'Hải dương học',2018,1),
('YH0001',N'Chuẩn đoán và điều trị',2020,3),
('YH0002',N'Dược Học Cổ Truyền',2019,3)
GO
