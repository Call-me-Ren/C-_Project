# Nộp sản phẩm đồ án C# (sau khi sửa theo góp ý của cô)

File zip: `nhomX-QLThuVien-Teo-Ti-Buoi-Xoai.zip` chứa gói sản phẩm đồ án gồm các mục A, B,C:

- A. Thư mục source code đồ án + file DB
- B. File docx/PDF: nội dung đồ án (như đã hướng dẫn mục 14)
- C  Thư mục source code phần WEB (cá nhân), có thể gom chung trong mục A

lưu ý:
- Các màn hình có cách trình bày giống nhau thì chụp 1 lần, chọn cái nào đẹp nhất.
- Trong báo cáo có ghi rõ phần Hướng dẫn cài đặt : các thư viện bổ sung như xls, pdf, …, link download tools
- up file zip lên google drive rồi share cho lớp trưởng

Hạn chót: 10/12/2026, nộp cho lớp trưởng, nhóm nào không nộp sẽ xem như không chấm đồ án.

---

Mọi nhóm theo cấu trúc này nha

Cấu trúc bên trong:
```text
   nhomX-TenDeTai-....zip
   ├── A_SourceCode/      source đồ án (đủ các project GUI, BUS, DAL/DAO, DTO + file .sln/.slnx)
   │   └── Database/      file DB: script .sql tạo bảng + dữ liệu, hoặc file backup .bak
   ├── B_BaoCao.pdf nội dung đồ án theo mục 14
   └── C_Web/             phần web cá nhân, mỗi bạn 1 file zip
       ├── TenThanhVien1.zip
       ├── TenThanhVien2.zip
       └── ...
```

Bỏ file nặng trước khi nén (bắt buộc):
Không đưa vào zip các thư mục: `bin/`, `obj/`, `.vs/`, `.git/`, `node_modules/`
- Bạn nào dùng Git: mở terminal tại thư mục project, chạy
  ```bash
  git archive --format=zip -o ..\TenBan.zip HEAD
  ```
  (tự động bỏ các thư mục trên)
- Không dùng Git: xoá tay các thư mục trên rồi mới nén.
→ Source đúng chuẩn thường chỉ vài MB.

Mọi nhóm tự gom chung hết vào một zip folder rồi 1 bạn đẩy lên, mọi người nhớ check nha tổng một zip folder của nhóm khoảng 55–80 MB thôi á, với bỏ hẳn folder `docs/` nếu có, do AI viết code hay sinh file md khá nặng ấy, nộp source thôi nhen
