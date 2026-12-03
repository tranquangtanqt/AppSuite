# Tiến trình AppSuite

Danh sách việc cần làm / đã làm của toàn bộ AppSuite. Có vấn đề mới thì thêm 1 dòng `- [ ]` vào đúng
mục; làm xong thì đổi thành `- [x]` và ghi ngày hoàn thành. Chi tiết thiết kế của từng module vẫn nằm
trong `PLAN.md` / `README.md` của module đó — file này chỉ để theo dõi tiến độ.

Cập nhật lần cuối: 2026-10-12

Mục ghi **[Đề xuất · Cao / Nên có / Có thể]** là tính năng còn thiếu tìm ra khi rà toàn bộ module (2026-10-02), chưa
được duyệt làm — người dùng chọn mục nào thì bỏ nhãn đề xuất và làm như việc bình thường.

## Đề xuất ưu tiên — thứ tự làm tiếp (rà 2026-10-02)

Tổng hợp từ các mục `- [ ]` bên dưới, xếp theo lợi ích / công sức. Chi tiết từng việc nằm ở mục của module.

**Bước 0 — người dùng thử tay** (Sandbox không tự kiểm được; nên làm trước khi phát hành bản mới):
- [x] Kéo-thả file từ Explorer vào ScreenCapture / CsvEditor — OK (2026-10-05)
- [x] Mở file `.xlsx` CsvEditor xuất ra bằng Excel thật — OK (2026-10-05)
- [ ] ImageCompare bản Release từ MainLauncher (Tìm chữ, *Lưu PNG*, *Xuất báo cáo HTML*)
- [ ] FileTools đợt 1–5 trên file thật + chạy từ MainLauncher
- [ ] Mcf.CrudDiagram chạy UI thật (xuất lại HTML để có header bảng cố định khi cuộn)
- [ ] ScreenCapture Đợt 1 (chữ & hình vẽ) + Đợt 2 (hiệu ứng ảnh) — danh sách thử tay chi tiết ở mục ScreenCapture >
  "Người dùng thử tay Đợt 1 / Đợt 2"; đã OK: gõ chữ (Unikey / IME), Enter / Esc / nhấp đúp / F2, đổi định dạng khi
  đang gõ, gõ khi zoom, kéo góc chữ (2026-10-06)
- [x] **Commit** toàn bộ thay đổi ScreenCapture ngày 2026-10-06 (Đợt 1, Đợt 2, ô "Ảnh x / n", tab Định dạng tự về
  Trang chủ, nới ô Kiểu nét, kéo khung chữ) — đã commit (2026-10-07, trước Đợt 3a)

**Ưu tiên 1 — nhỏ, lợi ngay:** ✅ xong cả 3 (2026-10-02)
1. ~~Icon riêng (exe + taskbar) cho các module còn lại~~ — 12 project có icon, xem mục Chung
2. ~~Mcf.CrudDiagram: header bảng giữ nguyên khi cuộn~~
3. ~~Chạy 4 project test mới (ImageCompare, Mcf.*) trong Windows Sandbox~~ — 138/138

**Ưu tiên 2 — tính năng nên có, giải quyết vấn đề thật:** ✅ xong cả 3 (test GUI 2026-10-08)
1. ~~ImageCompare: so ảnh lệch bố cục dần~~ — làm phương án B *Soi 1 vùng* 2026-10-05, test GUI Sandbox xong 2026-10-08
2. ~~ScreenCapture: xoay 90° / lật / đổi cỡ ảnh theo % hoặc px~~ — code xong 2026-10-05, test GUI Sandbox xong 2026-10-08
3. ~~Hướng dẫn F1 cho 4 module HtmlGenerator, ModuleB/C~~ — xong 2026-10-05, test GUI Sandbox xong 2026-10-08

**Ưu tiên 3 — có thì tốt, làm khi có nhu cầu:**
- ImageCompare: so sánh hàng loạt 2 thư mục ảnh
- ScreenCapture: còn thiếu so với PicPick, chia 3 đợt (rà 2026-10-05, chi tiết ở mục ScreenCapture): ~~**1. chữ & hình
  vẽ**~~ · ~~**2. hiệu ứng ảnh**~~ — cả 2 xong + test GUI Sandbox 2026-10-06, còn người dùng thử tay ·
  **3. chụp & công cụ** — đề xuất làm 3 lượt (2026-10-06): ~~(a) 1 màn hình, mẫu tên file, kèm con trỏ, việc tự làm sau
  khi chụp~~ (xong 2026-10-07) · (b) hút màu + bảng màu, in, lưu PDF · (c) lasso, cửa sổ con, kính lúp / thước…
- CsvEditor: ~~freeze cột đầu, ẩn / hiện cột~~ (2026-11-03), ~~tự giãn độ rộng cột~~ (2026-11-10)
- Chung: nhớ kích thước / vị trí cửa sổ + file gần đây cho mọi module (helper chung trong `Common`); nhớ thư mục nguồn
  ModuleB / ModuleC / Mcf.DbDef; ~~chuyển Hướng dẫn của ScreenCapture / FileTools sang bản dùng chung~~ (2026-10-08)
- Kỹ thuật: giảm tiếp dung lượng publish (runtime chung), unit test còn thiếu (Rdbms.HtmlGenerator, ModuleB/C, ScreenCapture),
  `codegraph upgrade`

## Chung (repo, build, deploy)

- [x] **Rà mọi hộp thoại bị cắt** (2026-10-22, sau lỗi Cài đặt Rdbms): ContentDialog của WinUI tắt cuộn dọc → nội dung dài hơn
  cửa sổ bị cắt, không có thanh cuộn. Bọc ScrollViewer cho 12 hộp thoại XAML (CsvEditor: Encoding, Lọc, Tìm / thay, Sắp xếp,
  Thống kê; ModuleB: Danh sách file khớp, Cài đặt; ModuleC: Tìm tên bảng; ScreenCapture: Ảnh mới, Đổi cỡ; Rdbms: Thiết lập
  kết nối - bỏ vùng cuộn 360 px trong từng tab để chỉ còn 1 thanh cuộn, So sánh) và hộp thoại tạo trong code có nội dung có
  thể dài (thông báo lỗi `ex.Message`, danh sách file - CsvEditor, FileTools, ModuleB, ScreenCapture, Rdbms, MeRon,
  MainLauncher) qua `SharedUI.Helpers.DialogContent.Scrollable`. Quy ước ghi ở SharedUI\README. Build solution 0 lỗi; unit test
  CsvEditor 120, FileTools 132, MeRon 139, Rdbms 57, ScreenCapture 59 đều đạt; GUI Sandbox (cửa sổ ~600 px): Thiết lập kết nối,
  Cài đặt Rdbms cuộn tới ô cuối, hộp thoại lỗi đọc DB đủ chữ, Ảnh mới vừa khung
- [ ] Thử tay các hộp thoại CsvEditor (Thống kê / Lọc / Sắp xếp với file nhiều cột), ModuleB, ModuleC ở cửa sổ thấp - chưa mở
  được tự động trong Sandbox (cần hộp thoại chọn file / dữ liệu)
- [x] **Vá bảo mật package kéo theo** (2026-10-23): `Directory.Packages.props` bật `CentralPackageTransitivePinningEnabled` +
  ghim SQLitePCLRaw 2.1.6 → 2.1.14 (SQLite bên trong có lỗ hổng High, GHSA-2m69-gcr7-jv3q - MeRon, Rdbms, Mcf.*, ModuleB),
  System.Drawing.Common 4.7.0 → 4.7.3 (Critical), System.Text.RegularExpressions 4.3.0 → 4.3.1, System.Security.Cryptography.Pkcs
  → 8.0.2 (EPPlus / driver database kéo theo). Kéo theo: Microsoft.Extensions.Configuration* của 4 module dùng EPPlus 3.1 → 8.0.
  `dotnet list package --vulnerable --include-transitive` sạch cả 25 project. Build 0 lỗi; unit test MeRon 137, Mcf.DbDef 11,
  Mcf.Screen 29, Mcf.CrudDiagram 21, Rdbms 57, CsvEditor 120, FileTools 131, ImageCompare 106, ScreenCapture 59 đạt; Sandbox
  (Release, framework-dependent): MeRon bản cũ tạo database → MeRon bản mới mở đúng file đó; 6 module dùng SQLite mở cửa sổ,
  không lỗi Event Log. App điện thoại me-ron không ảnh hưởng (Flutter sqflite, định dạng file SQLite không đổi)
- [ ] **Lên .NET 10** trước 2026-11-10 (.NET 8 và .NET 9 cùng hết hỗ trợ ngày này) - cần Visual Studio 2026 (VS 2022 17.14 không
  mở được dự án net10.0); chờ người dùng cài VS 2026 Community
  - Rà tương thích 2026-11-10 (chỉ đọc, chưa build thử: máy chỉ có SDK 9.0.308): không dùng BinaryFormatter / API đã bỏ, không bật TreatWarningsAsErrors. Gói: WinAppSDK 2.2 (net8-windows, chạy trên net10 theo luật tương thích, chưa thấy Microsoft ghi rõ), DataGrid 7.1.2 (net5, ngừng phát triển từ 2021 - rủi ro lớn nhất, phải chạy lại GUI CsvEditor), SkiaSharp 2.88.8 / EPPlus 4.5.3.3 / Tesseract 5.2.0 (netstandard, ổn). SDK 10 sẽ báo NU1510 (chỉ cảnh báo) cho gói đã có sẵn trong .NET: System.Text.Encoding.CodePages, Microsoft.CSharp - bỏ khi nâng cấp. Microsoft.Extensions.* 8.x, Microsoft.Data.Sqlite 8.0.10 chạy được, nên lên 10.x cùng lúc. VS 2022 17.14 + SDK 10 báo NETSDK1233 (không hỗ trợ net10) - build bằng dòng lệnh vẫn được. Máy người dùng / bản release MeRon phải cài .NET 10 Desktop Runtime.

- [x] Mọi module đăng ký đủ ở `AppSuite.sln`, `modules.json`, `Sync-Modules-Dev.ps1`,
  `Publish-AppSuite.ps1`, README gốc; mọi project cùng .NET 8 / WindowsAppSDK 2.2 (rà 2026-09-29; từ 2026-10-01 dùng component WinUI 2.2.1 + Runtime 2.2.0)
- [x] README gốc: sửa số project "9 project (MainLauncher + 8 module)" → 11 project (2026-09-29)
- [x] Có project unit test đầu tiên: `Tests\CsvEditor.Tests` (đã thêm vào `AppSuite.sln`) (2026-09-29)
- [x] Unit test cho engine ImageCompare (40) + parser Excel của Mcf.CrudDiagram (21), Mcf.DbDef (11), Mcf.Screen (29)
  — `Tests\*.Tests`, đã thêm vào `AppSuite.sln`, tất cả đạt trên máy dev; build sln 0 warning (2026-09-30)
- [x] Chạy 4 project test mới trong Windows Sandbox (publish self-contained như CsvEditor.Tests): ImageCompare 77,
  Mcf.CrudDiagram 21, Mcf.DbDef 11, Mcf.Screen 29 — 138/138 đạt, cả trên máy dev (2026-10-02)
- [x] Icon riêng cho 12 project (MainLauncher + 11 module): `Assets\<Tên>.ico` tạo bằng `build\New-AppIcon.ps1` (mỗi module
  1 màu + glyph), `Modules\Directory.Build.props` tự dùng làm icon exe + chép cạnh exe, cửa sổ gọi
  `SharedUI.Helpers.WindowIcon.Apply` (thay `ScreenCapture/Views/AppIcon`). Build sln 0 warning; Sandbox: taskbar + thanh
  tiêu đề của MainLauncher / ModuleA / FileTools / CsvEditor + cửa sổ Hướng dẫn đều có icon (2026-10-02)
- [ ] Unit test còn thiếu: Rdbms.HtmlGenerator (cần PostgreSQL/Oracle thật hoặc tách phần dựng HTML), ModuleB/C
- [x] Unit test ScreenCapture: `Tests\ScreenCapture.Tests` 38 test - tên tab gọn, mẫu tên file, Undo / Redo + cắt ảnh,
  xoay / lật / co giãn + về hướng ban đầu, hiệu ứng, phiên tạm (thư mục tạm riêng, không đụng phiên thật). Thêm vào
  AppSuite.sln (2026-10-16)
- [ ] Cập nhật CodeGraph 1.4.1 → 1.6.0 (`codegraph upgrade`)
- [x] Giảm dung lượng `Application\`: thay metapackage `Microsoft.WindowsAppSDK` bằng component
  `WinUI` + `Runtime` ở 13 project (bỏ onnxruntime/DirectML ~40 MB/exe); ghim metapackage cũ
  `ExcludeAssets="all"` ở ScreenCapture/ImageCompare (Skia) và CsvEditor (DataGrid). Publish Release
  1.298 MB → 735 MB, 12 exe mở được, 6 project test đạt (2026-10-01)
  - Kiểm chứng trên Windows Sandbox như máy người dùng sạch (chỉ cài .NET 8.0.30 + Windows App Runtime 2.2
    từ MSIX trong gói `Microsoft.WindowsAppSDK.Runtime`): 12/12 exe mở cửa sổ, không lỗi Event Log, font
    Việt/Nhật hiển thị đúng; MainLauncher → Module List → Start khởi động đủ 11/11 module (2026-10-01)
- [x] Central Package Management: `Directory.Packages.props` (version mọi package) + `Directory.Build.props`
  (Nullable/ImplicitUsings) + `Modules\Directory.Build.props` (khuôn module WinUI + Windows App SDK component);
  csproj module 68–105 → 14–57 dòng. Publish Release so với trước: 642/642 file trùng hash (chỉ
  `CsvEditor.deps.json` khác số version metapackage bị ExcludeAssets 1.0.0 → 1.1.5); build sln 0 warning
  (hết NETSDK1206), 318 test đạt (2026-10-01)
- [x] `build\Export-Module.ps1`: tách 1 module ra thư mục riêng (module + Common + SharedUI + props, .sln,
  build thử; `-Inline` ghi version vào csproj). Thử ImageCompare (CPM) + CsvEditor (-Inline): build 0 lỗi,
  chạy được. Đích dài > MAX_PATH làm app crash lúc khởi động → script cảnh báo (2026-10-01)
- [x] `build\Clean.ps1`: xoá bin\ obj\ cạnh .csproj (tuỳ chọn `-Application`, `-Targets`, `-WhatIf`), chặn khi có
  exe đang chạy từ thư mục sắp xoá; README thêm mục "Các script trong `build\`" (bảng 4 script + tham số
  Export-Module / Clean) (2026-10-01)
- [ ] Giảm tiếp: publish chung 1 thư mục runtime cho mọi module (dự kiến còn ~250–350 MB) + tuỳ chọn
  `-Standalone` cho bản lẻ 1 module
- [x] `Application\Modules\ModuleB\Data\DataFromExcel.db` (148 MB): không thuộc output publish — ModuleB tạo
  lúc chạy; publish lại sạch thì không còn. Chỉ cần nhớ không zip kèm thư mục đã từng chạy (2026-10-01)
- [x] Repo 9,8 GB do output build: xoá toàn bộ bin/obj; sửa `Sync-Modules-Dev.ps1` — build với RID tường minh
  + lấy `TargetDir` từ MSBuild (hết copy lồng `win-x64\`/`runtimes\`), xoá thư mục đích trước khi copy, dọn
  thư mục module không còn trong danh sách (ModuleD..H), ép module framework-dependent (pubxml template của
  ModuleA/B, ImageCompare đặt `SelfContained=true` cả lúc build). Output launcher Debug 2.882 → 612 MB (2026-10-01)
- [ ] Xoá `Properties\PublishProfiles\win-*.pubxml` (template, `SelfContained=true`) ở MainLauncher/ModuleA/
  ModuleB/ImageCompare? — chúng làm bản build VS F5 kèm .NET runtime; publish thật dùng `Publish-AppSuite.ps1`
- [x] Publish lại `Application\` sạch: 735 MB, không còn onnxruntime/DirectML (2026-10-01)
- [x] Build cả `AppSuite.sln` (x64, `--no-incremental`): 0 warning, 0 error (rà 2026-09-30)
- [ ] File này chưa có mục cho ModuleA/B, Mcf.DbDef, Mcf.Screen, Rdbms.HtmlGenerator — rà PLAN.md của
  chúng (2026-09-30) không thấy việc nào còn dở
- [x] Cửa sổ Hướng dẫn dùng chung `SharedUI.Help.HelpWindow` (dựng bằng code, module chỉ viết nội dung) + Hướng dẫn F1
  cho **CsvEditor** (6 danh mục, nút `?` cuối toolbar) và **ImageCompare** (9 danh mục, nút `?` góc trên-phải, mở đúng
  phần theo chế độ xem đang dùng). GUI Sandbox 14/14: nút + F1, tìm không dấu, đóng app đóng theo (2026-10-02)
- [x] **[Đề xuất · Nên có]** Hướng dẫn F1 cho các module còn lại: 4 module HtmlGenerator, ModuleB/C — dùng
  `SharedUI.Help.HelpWindow`. Mỗi module có `Views\HelpContent.cs` (viết theo code hiện tại, đã đối chiếu tên nút / ô
  tìm trong HTML sinh ra) + nút Hướng dẫn và phím F1; ModuleC gắn vào nút "Huong dan su dung" có sẵn. Build 6 module
  0 warning (2026-10-05). README / PLAN của ModuleB còn tả bản cũ (đọc .docx, không chỉ mục) - Hướng dẫn viết theo
  code thật
- [x] Test GUI Hướng dẫn F1 của 6 module (Sandbox, bản Release): mở bằng nút / F1, bấm lần 2 không mở thêm, tìm không
  dấu ("tim") + từ vô nghĩa → "Không tìm thấy", đóng app → Hướng dẫn đóng theo, process thoát. `help6` 42/42 (2026-10-08)
- [x] **[Đề xuất · Có thể]** Chuyển Hướng dẫn của ScreenCapture / FileTools sang `SharedUI.Help.HelpWindow` (đang là 2
  bản chép riêng cùng bố cục) → bỏ `Views\HelpWindow.xaml(.cs)` của cả 2. Bản chung thêm `UpdateSections` (ScreenCapture:
  đổi phím tắt trong Cài đặt), `ShowSection` cuộn danh mục tới mục đang chọn (FileTools: F1 mở đúng trang), tuỳ chọn
  `searchSummary` (FileTools tìm cả tóm tắt trang: "healthcheck"). ScreenCapture dùng record `HelpSection` / `HelpItem`
  của SharedUI; FileTools giữ `Core\HelpContent` (không phụ thuộc WinUI, có unit test) và đổi sang record SharedUI lúc
  mở cửa sổ. Sửa thêm: đóng FileTools giờ đóng luôn cửa sổ Hướng dẫn (trước đó process còn chạy). Build 0 warning,
  FileTools.Tests 131/131; Sandbox `help_scft` 22/22 (FileTools: ? / chân menu / F1 mở đúng mục + cuộn tới, tìm không
  dấu + tóm tắt, 1 cửa sổ, đóng app đóng theo; ScreenCapture: nút cửa sổ chính / ? Editor / F1, phím tắt theo cài đặt,
  tìm "cat" / "mui ten", 1 cửa sổ). README SharedUI / ScreenCapture / FileTools (2026-10-08)
- [ ] **[Đề xuất · Có thể]** Nhớ kích thước / vị trí cửa sổ và danh sách file / thư mục gần đây cho mọi module —
  đưa 1 helper dùng chung vào `Common` (hiện mỗi module tự lưu hoặc không lưu)

**Lưu ý vận hành**: chạy MainLauncher ở cấu hình nào (Debug/Release) thì phải chạy
`.\build\Sync-Modules-Dev.ps1 -Configuration <cấu hình đó>` để chép module vào cạnh launcher — thiếu
bước này thì Start module nào cũng lỗi "Executable not found" (đã gặp 2026-09-29).

## DbTools (module mới — chạy thư mục script SQL lên PostgreSQL, `Modules/DbTools/PLAN.md`)

- [x] Đợt 1 (2026-11-18): module riêng, 3 trang. **Chạy thư mục SQL**: tách câu (chuỗi, $BODY$, chú thích, `\encoding`), nhận
  loại lệnh, tự sắp thứ tự (phụ thuộc giữa file + DELETE trước INSERT cùng bảng + theo loại; chỉnh tay / Bỏ khỏi danh sách nhớ
  theo thư mục), Kiểm tra (chỉ đọc catalog: CREATE sẽ lỗi vì đã có, lệnh psql / BEGIN / VACUUM không chạy được, xoá / sửa dữ
  liệu), Chạy thử (rollback cuối), Chạy (hỏi lại, 1 transaction, lỗi là rollback hết, báo file + dòng), Xoá đối tượng cũ rồi
  tạo lại + Xem script xoá (DROP IF EXISTS ngược, không CASCADE). **Lịch sử chạy** (bản svn / git, log từng lần). **Kết nối**
  (hồ sơ, mật khẩu DPAPI, Thử kết nối). Unit test 75/75 (gồm 7 test chạy thật trên PostgreSQL 17 tạm); thư mục thật
  `202604_MCF7\...\postgresql_sqlfile` (27 file, đối tượng nền giả lập) chạy thử / chạy / chạy lại xoá-rồi-tạo đều đạt;
  GUI Sandbox (UIA, PostgreSQL 17 trong Sandbox) 26/26
- [x] Chọn schema (2026-11-18): ô Schema cạnh ô database (danh sách schema của DB / gõ tay, nút ✕ = mặc định, nhớ theo hồ sơ):
  để trống = search_path mặc định (thường public); chọn = `SET search_path TO <schema>[, public]` ngay khi mở kết nối, cho cả
  Kiểm tra / Chạy thử / Chạy; ô tích "Tìm cả trong public" (bật sẵn) cho bảng / hàm nền ở public; schema chưa có → báo lỗi,
  không tự tạo. Script xoá ghi rõ schema (không xoá nhầm bảng cùng tên ở public); Kiểm tra "đã có" theo current_schema(),
  trigger / ràng buộc trên bảng thư mục tự tạo không bị báo nhầm vì trigger cùng tên ở public. Hỏi lại / nhật ký / lịch sử ghi
  schema; Thử kết nối báo schema + search_path. Unit test 81/81 (gồm 10 test PostgreSQL 17 thật); GUI Sandbox 36/36
- [x] Người dùng thử tay trên DB dev thật (thư mục `postgresql_sqlfile`): Kiểm tra → Chạy thử → Chạy, chạy vào schema riêng -
  hiện tại ổn, có lỗi sẽ gửi log (2026-11-19)
- [x] Publish DbTools + MainLauncher vào `Application\` (2026-11-18, bản có chọn schema)
- [x] Đợt 2 (2026-11-19): trang **Sao lưu / Khôi phục** gọi pg_dump / pg_restore / psql của máy (tự chọn bản mới nhất trong
  Program Files\PostgreSQL\*\bin / PATH hoặc chọn thư mục bin; mật khẩu qua PGPASSWORD, không trên dòng lệnh / log; thư mục
  lưu dump mặc định D:\DMP, đổi được): **Dump** (custom / SQL, chỉ cấu trúc, 1 schema; file `<db>_yyyyMMdd_HHmm.dump` + .log),
  **Restore** (Xem nội dung = pg_restore -l; tạo DB mới từ template0 / ghi vào DB có sẵn + --clean; bỏ owner / quyền; lỗi là
  huỷ hết; file .sql chạy bằng psql), **Copy DB** (cùng server: TEMPLATE, còn phiên thì hỏi "Ngắt phiên rồi copy"; khác server:
  dump file tạm → restore). Trang **Phiên kết nối** (pg_stat_activity, ngắt đã chọn / ngắt hết). **Sao lưu trước khi chạy**
  (bật sẵn): dump bảng bị đổi dữ liệu (cả dữ liệu), bảng / view bị thay hoặc thêm trigger / index (cấu trúc), định nghĩa hàm /
  trigger cũ ra .sql vào D:\DMP\TruocKhiChay\...; lỗi thì không chạy; Lịch sử có nút Mở bản sao lưu; Dump / Restore / Copy
  cũng ghi lịch sử. Unit test 104/104 (gồm 16 test PostgreSQL 17 thật); GUI Sandbox 37/37 + ảnh ô Database sau sửa
- [x] Nút **Xem lệnh** cạnh Dump / Restore / Copy (2026-11-19): xem / copy trước các bước sẽ chạy dạng script .bat (câu kiểm tra,
  CREATE DATABASE, ngắt phiên, pg_dump / pg_restore / psql đủ tham số; mật khẩu để trống ở dòng set PGPASSWORD), dùng chung
  hàm dựng lệnh với lúc chạy thật. Sửa ô Database tab Restore / Copy trống khi mở tab lần đầu. Unit test 115/115 (gồm 17 test
  PostgreSQL 17 thật, có chạy script dán ra bằng cmd); GUI Sandbox 10/10
- [x] Trang **Thông tin DB** (2026-11-19, tra cứu cấu trúc thay DBeaver, chỉ đọc catalog): Tổng quan (bản server, dung lượng,
  encoding, owner, phiên, số đối tượng theo schema), Bảng (lọc schema / tên, sắp tên / dung lượng / số dòng, số dòng ước lượng +
  Đếm chính xác), Chi tiết bảng (cột + PK / FK, index, ràng buộc, trigger, DDL dựng từ catalog + Copy DDL), Đối tượng khác (view,
  hàm / procedure, trigger, sequence, extension + định nghĩa, Copy). Unit test 125/125 (gồm 19 test PostgreSQL 17 thật, có DDL
  khứ hồi); GUI Sandbox 22/22
- [x] Trang **Sinh dữ liệu mẫu** (2026-11-19): nguồn bảng trong DB (kiểu, khoá, FK, DB tự sinh, N dòng mẫu) hoặc file CSV
  (UTF-8 / Shift-JIS, đoán kiểu); cách sinh từng cột app đề xuất, chỉnh được (Bỏ qua, Tăng dần số / mã, Số / Ngày ngẫu nhiên,
  Chọn trong danh sách, Mẫu chuỗi {n}, Giữ nguyên, NULL, true / false, UUID, Khoá ngoại); kiểm tra NOT NULL / độ dài / numeric /
  không trùng; Xem trước 20 dòng = đầu file; đầu ra CSV và / hoặc INSERT (encoding, tiêu đề, NULL, số dòng tới 1.000.000, thư mục -
  nhớ trong cài đặt); nút Sinh dữ liệu mẫu trong chi tiết bảng (Thông tin DB). Unit test 141/141 (gồm 20 test PostgreSQL 17
  thật, có sinh 2000 dòng rồi INSERT vào DB không lỗi khoá); GUI Sandbox 15/15 (file INSERT chạy bằng psql đủ 1500 dòng)
- [ ] Thông tin DB đợt sau: Xuất CSV danh sách bảng / cột (mở bằng CsvEditor), So sánh 2 DB (bảng / cột / hàm thiếu, khác)
- [x] Publish DbTools (người dùng tự publish 2026-11-19 15:29, có đủ Sao lưu / Thông tin DB / Sinh dữ liệu mẫu)
- [x] Publish MainLauncher (mô tả DbTools mới trong modules.json) - đã publish 2026-11-20
- [ ] Người dùng thử tay trên DB dev: Dump / Restore / Copy (thư mục D:\DMP, client PostgreSQL 12 / 17), Xem lệnh, Thông tin DB
  (chi tiết bảng, DDL), Sinh dữ liệu mẫu
- [x] **Hồ sơ Production** (người dùng 2026-11-20 chọn mục 1): ô tích Quan trọng (Production) ở trang Kết nối; danh sách hồ sơ vạch
  đỏ + nhãn PRODUCTION, ô chọn server ở mọi trang "🔴 PRODUCTION · …"; Chạy (thật), Restore, Copy DB, Ngắt phiên: hộp hỏi lại khung
  đỏ, phải gõ lại đúng tên DB (Copy phải ngắt phiên nguồn → tên DB nguồn; Ngắt phiên nhiều DB → tên hồ sơ) mới bật nút; Chạy thử /
  Dump / Thông tin DB không hỏi thêm; Nhân bản giữ dấu. Trang Chạy dùng chung hộp hỏi lại với Sao lưu / Phiên. Unit test 123/123
  (+ 20 test PostgreSQL thật bỏ qua - chưa có server); GUI Sandbox (UIA, PostgreSQL 17 trong Sandbox) 34/34 (2026-11-20)
- [x] **Thông tin DB - Phụ thuộc + Tìm trong mã nguồn** (người dùng 2026-11-20 chọn 1 phần mục 4): chi tiết bảng có tab Phụ thuộc -
  dòng Ảnh hưởng (DROP bị chặn / CASCADE xoá gì / xoá theo bảng / hàm lỗi lúc chạy / cột view đang dùng) + danh sách view (cả
  gián tiếp, kèm cột), khoá ngoại từ bảng khác, trigger, sequence, hàm SQL chuẩn (catalog) và hàm / procedure nhắc tên bảng trong
  mã nguồn + trigger bảng khác gọi các hàm đó (dò mã nguồn, bỏ chú thích, đọc SQL động); Đối tượng khác có tab Tìm trong mã nguồn
  (mọi view / hàm, Cả từ, Phân biệt hoa thường, bôi đen chỗ khớp). Unit test 149/149 (chạy với PostgreSQL 17 thật trên máy);
  GUI Sandbox (UIA) 18/18 (2026-11-20)
- [x] DbTools: `SqlSplitter` (trang Chạy) cắt nhầm hàm `BEGIN ATOMIC ... END` (PostgreSQL 14+) ở dấu `;` bên trong - phát hiện
  2026-11-20 khi viết test. Sửa như psql: trong câu CREATE [OR REPLACE] FUNCTION / PROCEDURE, BEGIN / CASE ... END chưa đóng thì
  ; không kết thúc câu. Unit test 151/151 (PostgreSQL 17 thật: chạy file có hàm + procedure BEGIN ATOMIC, CALL, chạy lại có
  Xoá đối tượng cũ); 27 file svn postgresql_sqlfile tách y hệt bản cũ (161 câu) (2026-11-20)
- [x] **Cảnh báo phụ thuộc trên trang Chạy** (người dùng 2026-11-20 chọn mục 2 của danh sách cải tiến mới): Kiểm tra / Chạy thử /
  Chạy - script có DROP TABLE, ALTER TABLE ... DROP COLUMN / đổi kiểu / đổi tên cột, đổi tên / chuyển schema bảng (và DROP của
  Xoá đối tượng cũ rồi tạo lại) đụng bảng đang có → tra view / khoá ngoại / hàm đang dùng bảng / cột đó (dùng lại tab Phụ thuộc),
  báo "sẽ LỖI (rollback cả lô)", "CASCADE sẽ xoá kèm" hoặc "hàm sẽ lỗi lúc chạy" trên dòng file, nhật ký và hộp hỏi lại; bỏ đối
  tượng thư mục tự tạo lại. Unit test 154/154 (PostgreSQL 17 thật: câu báo "sẽ LỖI" lỗi thật, câu chỉ cảnh báo hàm chạy được);
  GUI Sandbox (UIA) 7/7 (2026-11-20)
- [ ] **[Đề xuất · chờ chọn]** Cải tiến DbTools mới (gợi ý 2026-11-20, khuyên làm 1 → 3): ~~(1) ô chạy SQL nhanh~~ (xong 2026-11-26, trang Chạy SQL) (READ ONLY mặc
  định, kết quả bảng, CSV / CsvEditor, lịch sử câu); (3) Thông tin DB: tìm 1 cột trong toàn DB, xem 100 dòng đầu, phụ thuộc theo
  cột; (4) so thư mục svn ↔ DB; (5) khôi phục từ "Sao lưu trước khi chạy" + dọn bản cũ; (6) Restore chọn lọc bảng; ~~(7) Phiên: ai
  chặn ai, huỷ câu đang chạy~~ (xong 2026-11-26); (8) so sánh 2 DB, xuất CSV bảng / cột; (9) chạy lên nhiều DB, dòng lệnh; (10) nhập hồ sơ DBeaver /
  pgpass; (11) Sinh dữ liệu mẫu cha - con, ghi thẳng DB; (12) sửa test History_is_newest_first_and_capped chập chờn khi chạy cả bộ
- [ ] **[Đề xuất · chờ chọn]** Cải tiến DbTools còn lại (gợi ý 2026-11-19, khuyên làm 3 → 2):
  1. ~~Hồ sơ "Quan trọng / Production"~~ - xong 2026-11-20 (mục trên)
  2. So thư mục script svn ↔ DB: đối tượng chưa áp, hàm / view định nghĩa khác, bảng thiếu / thừa cột (vừa)
  3. ~~Ô chạy SQL nhanh~~ - xong 2026-11-26 (trang Chạy SQL): mặc định READ ONLY, kết quả dạng bảng, giới hạn dòng, Copy / CSV / mở CsvEditor, lịch sử câu (vừa)
  4. Thông tin DB: tìm cột trong toàn DB; ~~phụ thuộc + tìm chữ trong mã nguồn~~ (xong 2026-11-20, mục trên); xem 100 dòng đầu của bảng
  5. Lịch sử: Khôi phục từ "Sao lưu trước khi chạy" ngay trong app; dọn bản sao lưu cũ (giữ N ngày); bảng "DB nào đã áp bản svn nào"
  6. Restore chọn lọc vài bảng (`pg_restore -t` / `-L`)
  7. Chạy cùng lô lên nhiều DB / schema; chế độ dòng lệnh `DbTools.exe run --folder … --profile … --dry-run`
  8. ~~Phiên kết nối: hiện khoá (ai chặn ai), Huỷ câu đang chạy (`pg_cancel_backend`), tự làm mới~~ - xong 2026-11-26
  9. Sinh dữ liệu mẫu: bảng cha - con cùng lúc; ghi thẳng vào DB + Xoá dữ liệu mẫu vừa sinh
  10. Kết nối: nhập hồ sơ từ DBeaver / pgpass, ~~nhóm hồ sơ theo dự án~~ (xong 2026-11-25, Cây hồ sơ)
- [ ] Đợt 4: Oracle (tạo user / tablespace + quyền, impdp / expdp có REMAP_SCHEMA)
- [x] **Nhật ký server - đợt 1** (người dùng 2026-11-23, đề xuất "PostgreSQL Log Explorer"; kiểm tra server Fujitsu Enterprise
  Postgres 15.5 192.168.145.107:27500: log_statement = all, logfile-%a.log chỉ giữ 7 ngày, thư mục log trên máy server): trang mới
  đọc log qua SQL, chỉ đọc (pg_ls_logdir / pg_read_binary_file, cần superuser hoặc pg_monitor + pg_read_server_files); cấu hình log
  bằng lời (ghi gì, giữ bao lâu, prefix thiếu gì, đủ quyền không); chọn file + đọc 2 / 10 / 50 MB cuối / cả file; tách theo
  log_line_prefix của server thành bảng giờ / loại (SELECT / INSERT / UPDATE / DELETE / DDL / SQL khác / Lỗi / Kết nối / Server) /
  user · DB / máy · ứng dụng / ms / SQL (ghép câu nhiều dòng, duration, DETAIL tham số, STATEMENT của lỗi); lọc chữ / user / DB /
  máy-ứng dụng / loại, ẩn câu của DbTools; chi tiết dòng; xuất CSV (CsvEditor) / TXT; che mật khẩu. Cập nhật F1, README. Unit test
  175/175 (PostgreSQL 17 thật + đọc log server Fujitsu thật); GUI Sandbox 17/17 (2026-11-23)
- [x] Kết nối - **nút Huỷ khi Thử kết nối** (người dùng 2026-11-23: sai port / tường lửa thì "Đang kết nối..." chờ lâu): nút Huỷ
  cạnh vòng xoay (chỉ hiện khi đang thử) thôi chờ ngay; đổi sang hồ sơ khác cũng tự huỷ, không ghi kết quả sang hồ sơ mới; không
  Huỷ thì vẫn báo hết giờ sau 15 giây như cũ. Cập nhật F1, README. Unit test 175/175; GUI Sandbox 7/7 (cổng nhận kết nối không trả
  lời: Huỷ 43 ms) (2026-11-23)
- [x] **Trang Cài đặt** (người dùng 2026-11-23: muốn đổi thời gian chờ kết nối 15 giây): mục cuối menu; thời gian chờ kết nối 5 -
  120 giây (mặc định 15, mọi hồ sơ / mọi trang, đổi là áp ngay; các thao tác đọc nhanh tự chờ ít nhất bằng thời gian này + 10
  giây); thư mục dump + PostgreSQL client (dòng "Dùng: PostgreSQL 17.x"), Sao lưu trước khi chạy - dùng chung với ô ở trang Sao
  lưu / Chạy (sửa ở đâu cũng được); thư mục dữ liệu của app + Mở thư mục. Cập nhật F1, README. Unit test 177/177 (PostgreSQL 17
  thật); GUI Sandbox 15/15 (cổng treo: 5 giây → báo lỗi sau 4,5 s, 20 giây → 20,1 s không cần mở lại app) (2026-11-23)
- [x] **Nhật ký server - đợt 2** (người dùng 2026-11-23): nút **Theo dõi** - đọc file server đang ghi rồi mỗi 2 giây đọc tiếp
  phần mới (giữ 1 kết nối), dòng mới hiện cuối bảng, bộ lọc vẫn áp, câu nhiều dòng / duration / DETAIL tới sau vẫn ghép đúng, tự
  cuộn nếu đang ở cuối, server sang file mới thì tự đọc sang, Dừng / chọn file khác / đổi server / rời trang thì dừng + đóng kết
  nối, mất kết nối tự thử lại; **cảnh báo dung lượng**: dòng Dung lượng thư mục log (tổng, file lớn nhất, tăng ~/ngày) trong Cấu
  hình log, ⚠ khi vượt ngưỡng (Cài đặt, mặc định 1024 MB) hoặc không tự xoá mà dưới 30 ngày nữa sẽ vượt. Sửa kèm: nút Dừng theo dõi
  bị tắt lúc đang theo dõi (lệnh async tự khoá) - phát hiện khi test. Cập nhật F1, README. Unit test 181/181 (cắt log ở mọi vị trí
  ra cùng kết quả; PostgreSQL 17 thật: theo dõi đọc đúng phần mới); GUI Sandbox theo dõi 16/16 + đợt 1 chạy lại 17/17 (2026-11-23)
- [x] Nhật ký server - **đổi thứ tự cột Giờ** (người dùng 2026-11-23): bấm tiêu đề Giờ đổi cũ trước ↑ ↔ mới trước ↓, nhớ cho lần
  sau; lọc giữ thứ tự; Theo dõi khi mới trước thì dòng mới chèn lên đầu, tự giữ ở đầu; Xuất CSV theo thứ tự đang hiện, TXT theo
  thứ tự file. Phân trang: không làm (bảng ListView chỉ dựng dòng đang hiện; chia trang làm dòng mới khi Theo dõi rơi sang trang
  khác) - thử thật thấy chậm thì làm sau. Cập nhật F1, README. Unit test 182/182; GUI Sandbox 11/11 + Theo dõi chạy lại 16/16 (2026-11-23)
- [x] Chạy thư mục SQL - **file Shift-JIS** (người dùng 2026-11-23: svn TABLE 5 file đều "⚠ 1 cảnh báo"): Shift-JIS đọc sạch thì
  không cảnh báo (DbTools vốn tự chuyển sang UTF-8 khi gửi lên server - nay có test chạy thật lên PostgreSQL 17: chữ Nhật vào bảng /
  COMMENT đúng), nhật ký 1 dòng tóm tắt; vẫn cảnh báo khi có byte không hợp lệ theo Shift-JIS, file gần như UTF-8 có byte hỏng thì
  đọc UTF-8 + cảnh báo. Nút **Chuyển UTF-8**: bản UTF-8 không BOM (\encoding SJIS → UTF8) lưu thư mục tạm / <thư mục dump>\UTF8
  (chép đủ bộ, giữ thư mục con) hoặc ghi đè file gốc (chỉ file không phải UTF-8, cảnh báo svn), nhớ lựa chọn, hộp kết quả có Mở thư
  mục. Cập nhật F1, README. Unit test 186/186 (PostgreSQL 17 thật); GUI Sandbox 14/14 (2026-11-23)
- [x] Kết nối - **cây hồ sơ theo thư mục + ô tìm** (người dùng 2026-11-25: nhiều kết nối thì danh sách dài, khó tìm): thư mục lồng
  nhiều cấp (ô Thư mục có gợi ý, kéo-thả hồ sơ / thư mục, chuột phải Thêm vào đây / Đổi tên), tự có / tự mất theo hồ sơ, nhớ mở /
  thu gọn; lọc theo tên / host / database / user / thư mục; cây và ô sửa cuộn riêng. Ô chọn server ở 6 trang xếp theo cây, ghi
  `tên ‹thư mục› (host...)` (tên trước vì ô hẹp cắt đuôi). Hồ sơ lần trước nhớ theo mã (không nhầm 2 hồ sơ cùng tên); file cũ tự
  cấp mã, giữ mật khẩu. Cập nhật F1, README. Unit test 208/208 (PostgreSQL 17 thật); GUI Sandbox 45/45 (có chuột thật kéo-thả,
  44 hồ sơ) (2026-11-25)
- [ ] Người dùng thử tay cây hồ sơ trên hồ sơ thật (kéo-thả, ô Thư mục, tìm, mở lại app vẫn đúng hồ sơ)
- [x] Ô Database hiện trống khi đổi server dù giá trị đúng (lỗi có sẵn, phát hiện 2026-11-25 ở Dump; kiểm ra cả Copy, Thông tin DB,
  Sinh dữ liệu mẫu, Phiên; cùng nguyên nhân: Database đích của Restore, Bảng của Sinh dữ liệu mẫu, Schema của Chạy - 2 hồ sơ cùng
  schema thì hiện "(mặc định: public)" dù chạy vào schema đó): xoá danh sách làm ComboBox gõ được mất chữ → `EditableBox.Reset`.
  Kèm: đổi server rồi mở danh sách, Esc / bấm ra ngoài thì chữ mất hoặc về DB của server cũ → `Ui.KeepTextIfNothingPicked`. Unit
  test 208/208 (PostgreSQL 17 thật); GUI Sandbox 153/153 đo điểm ảnh + chuột, phím thật, PostgreSQL 17; cây hồ sơ chạy lại 45/45 (2026-11-25)
- [x] **Chạy SQL** (trang mới, dưới Thông tin DB - đề xuất (1) ngày 2026-11-20): ô soạn câu, chạy đoạn đang chọn / cả ô (nút Chạy,
  Ctrl+Enter, F5), nhiều câu trong 1 giao dịch; mặc định chỉ đọc (BEGIN READ ONLY ... ROLLBACK, câu ghi bị từ chối 25006), chặn
  BEGIN / COMMIT / ROLLBACK / SET TRANSACTION gõ trong ô; công tắc Cho phép ghi (hỏi lại, Production gõ tên DB, đổi server tự tắt,
  lỗi / Huỷ là rollback hết); bảng kết quả câu trả dòng cuối (tên + kiểu cột, NULL, ô nhiều dòng, cuộn ngang / dọc), SELECT đọc qua
  cursor theo giới hạn 100 / 1.000 / 10.000 / Tất cả; thẻ Thông báo (từng câu, NOTICE); Huỷ + giới hạn 60 giây / câu (Cài đặt);
  Chép dòng đã chọn / cả bảng / 1 ô (TSV dán Excel); Xuất CSV đủ dòng → <thư mục dump>\ChaySql (chạy lại câu trong giao dịch chỉ
  đọc, mở CsvEditor); lịch sử 200 câu (tìm, bấm nạp lại); nhớ ô soạn. Sửa kèm: TextBox WinUI xuống dòng bằng \r làm báo sai dòng
  và chú thích -- nuốt câu sau (đổi về \n trước khi tách). Cập nhật F1, README. Unit test 241/241 (PostgreSQL 17 thật); GUI
  Sandbox 36/36 (PostgreSQL 17, phím Ctrl+Enter thật, Production, Xuất CSV + CsvEditor, Huỷ, đóng / mở lại app) (2026-11-26)
- [ ] Người dùng thử tay trang Chạy SQL trên DB dev / server thật (chỉ đọc trên Production, Xuất CSV bảng lớn, lịch sử)
- [x] Nhật ký server - **Đổi cấu hình log** (người dùng cho phép ghi lên server, 2026-11-26): nút trong flyout Cấu hình log → chọn
  log_statement / log_min_duration_statement / log_connections / log_disconnections → hộp hỏi lại ghi rõ cũ → mới, câu sẽ chạy, lưu ý
  ghi mọi câu / đặt riêng theo database, user (Production gõ tên database) → ALTER SYSTEM SET chỉ thông số đổi + pg_reload_conf, cả
  server, không khởi động lại; đọc lại xác nhận đã áp. Về mặc định = ALTER SYSTEM RESET thông số đặt bằng ALTER SYSTEM. User thường
  → báo cần superuser. Cập nhật F1, README. Unit test 248/248 (PostgreSQL 17 thật: đổi rồi RESET trả về như cũ); GUI Sandbox 20/20
  (PostgreSQL 17 có logging_collector: Huỷ không đổi, đổi thật + postgresql.auto.conf, không đổi gì, Về mặc định, Production, user
  thường) (2026-11-26)
- [x] **Cấu hình server** (trang mới, dưới Nhật ký server - người dùng muốn tách việc đổi cấu hình ra menu riêng, chọn các phương án
  khuyên): mọi thông số của server (pg_settings, ~350) theo nhóm tiếng Việt (Log đầu), tìm, lọc Khác mặc định / ● ALTER SYSTEM /
  ↻ Cần khởi động lại / ⚑ Đặt riêng DB, user; chi tiết (mô tả, mặc định, nguồn file + dòng, áp dụng khi nào, khoảng cho phép, đặt
  riêng); sửa nhiều dòng (kiểm giá trị theo kiểu, đơn vị MB / s...) → chờ áp dụng → Áp dụng: hỏi lại cũ → mới + lưu ý (Production gõ
  tên DB) → ALTER SYSTEM SET / RESET + pg_reload_conf, đọc lại; thông số cần khởi động lại chỉ ghi + báo ◆ (không tự khởi động lại);
  Về mặc định từng dòng / tất cả; user thường xem được, áp bị từ chối. Nút trong Nhật ký server thành lối tắt mở nhóm Log (bỏ hộp 4
  thông số làm sáng nay). Sửa kèm: trên server Windows pending_restart / sourcefile không đúng ở kết nối mới → đọc pg_file_settings.
  Cập nhật F1, README. Unit test 253/253 (PostgreSQL 17 thật); GUI Sandbox 22/22 (2026-11-26)
- [x] **Phiên kết nối - ai chặn ai, huỷ câu đang chạy** (cải tiến (7) danh sách 2026-11-20; người dùng chọn các phương án khuyên): cột
  Chờ / chặn (⛔ bị PID x chặn / 🔒 đang chặn N phiên / loại chờ), Chạy bao lâu (câu + transaction), ô chi tiết (câu đầy đủ, phiên đầu
  chuỗi đang chặn + câu của nó, khoá đang chờ), lọc chỉ phiên đang chạy / chặn / bị chặn, tự làm mới 5 giây (tắt khi rời trang / đổi
  server); Huỷ câu đang chạy (pg_cancel_backend, cảnh báo phiên rảnh), Huỷ câu / Ngắt phiên đang chặn; Production gõ tên DB. Cập nhật
  F1, README. Unit test 265/265 (PostgreSQL 17 thật: chặn khoá dòng, huỷ, ngắt); GUI Sandbox 16/16 (PostgreSQL 17, phiên psql thật chặn khoá: cột, chi tiết, huỷ câu phiên đang chặn, huỷ câu đã chọn, tự làm mới, Production) (2026-11-26)
- [x] **Sửa nút ✕ của ô gõ được vẫn hiện chữ cũ**: Phiên kết nối bấm ✕ Mọi database lúc mới vào trang - giá trị đã rỗng (lọc mọi DB)
  nhưng ô vẫn hiện DB của hồ sơ (TextBlock riêng trong khuôn ComboBox không được xoá) → `Ui.ClearEditable`, dùng cả cho ✕ Bỏ schema
  trang Chạy thư mục SQL (giữ chữ gợi ý "(mặc định: public)"). Sửa kèm: ô Schema trang Chạy lần đầu vào trang hiện trống dù có schema
  của hồ sơ. Cập nhật README. GUI Sandbox 14/14 (đo điểm ảnh, chuột thật) (2026-11-26)
- [x] **Nhật ký server - Chép SQL / Chép SQL đã thay tham số** (người dùng đề xuất): 2 nút cạnh ô chi tiết; bản đã thay: $1, $2... →
  giá trị ở dòng parameters của log (PostgreSQL 16+ "Parameters:"), bỏ qua $n trong chuỗi / chú thích / tên / $$...$$, dòng có thay
  kèm chú thích cuối dòng -- $1 = '...'; nút tắt khi câu không có tham số. Cập nhật F1, README. Unit test 271/271 (PostgreSQL 17 thật:
  câu đã thay cùng kết quả câu có tham số); GUI Sandbox 10/10 (log thật từ psql \bind, dán chạy lại bằng psql) (2026-11-26)
- [x] **Nhật ký server - lọc Từ / Đến giờ + Chép tên bảng** (người dùng đề xuất, chọn các phương án khuyên): 2 ô Từ / Đến (14:02,
  14:02:30, 11-26 14:02, 2026-11-26 14:02, chỉ ngày; Đến gồm cả phút / giây của mốc; gõ sai viền đỏ + gợi ý; nhắc khi mốc Từ trước
  phần đã đọc); nút Chép tên bảng của các câu INSERT / UPDATE / DELETE đang hiện: theo thứ tự (giờ ⇥ lệnh ⇥ bảng) / không trùng
  (bảng ⇥ các lệnh ⇥ số câu), cả MERGE, TRUNCATE nhiều bảng, WITH ... INSERT, tên "..." / schema. Cập nhật F1, README. Unit test
  296/296; GUI Sandbox 9/9 (log thật 2 đợt câu ghi cách nhau, lọc giờ, chép bảng) (2026-11-26)
- [x] **Nhật ký server - cột Loại theo lệnh chính** (người dùng chọn): WITH x AS (DELETE ...) INSERT ... là INSERT (trước: DELETE),
  khớp Chép tên bảng; lệnh chính là SELECT mà CTE xoá / sửa vẫn theo lệnh ghi đó; chữ INSERT trong chuỗi / chú thích không tính.
  Cập nhật F1, README. Unit test 300/300; GUI Sandbox 10/10 (2026-11-26)
- [ ] Cấu hình server đợt sau: sửa đặt riêng theo database / user (ALTER DATABASE / ROLE ... SET); người dùng thử tay trên server thật
- [ ] Nhật ký server: đọc file csvlog / jsonlog (để sau)
- [ ] **[Đề xuất · chờ chọn]** Cải tiến Nhật ký server (gợi ý 2026-11-26, khuyên làm 1 + 2 + 3 thành 1 đợt: cùng nhắm việc "chức
  năng mcframe này chạy câu gì", không cần đổi cấu hình server; hỏi phạm vi trước khi làm):
  1. Loại **Giao dịch**: tách BEGIN / COMMIT / ROLLBACK / SAVEPOINT / RELEASE (JDBC sinh rất nhiều `SAVEPOINT JDBC_SAVEPOINT_n` /
     `RELEASE ...` đẩy câu thật ra xa) thành loại riêng, mặc định ẩn; ROLLBACK vẫn hiện (dấu hiệu lỗi)
  2. **Lọc theo phiên**: chuột phải 1 dòng → Chỉ phiên này (cùng PID) = đúng chuỗi câu của 1 yêu cầu, không lẫn phiên chạy xen kẽ;
     nút ✕ bỏ lọc
  3. **Ghi một thao tác**: nút Bắt đầu ghi → sang mcframe làm 1 chức năng → Dừng: tự đọc phần log mới, đặt sẵn Từ / Đến đúng
     khoảng đó (dùng kèm Chép tên bảng để biết chức năng đụng bảng nào)
  4. **Mở sang trang Chạy SQL**: nút đưa câu (đã thay tham số) sang trang Chạy SQL, mặc định chỉ đọc, tuỳ chọn EXPLAIN để xem câu
     chậm vì đâu (hiện phải tự chép / dán)
  5. **Thống kê gom câu**: gom câu giống nhau (bỏ giá trị / `$n`): số lần chạy, tổng ms, ms lớn nhất, xếp theo chậm nhất / chạy
     nhiều nhất; cần server ghi thời gian (`log_min_duration_statement` / `log_duration`) - FEP hiện cột ms gần như trống
  6. **Đọc theo khoảng giờ trên cả thư mục log**: Từ / Đến hiện chỉ lọc phần đã đọc; bản nâng cấp tự chọn các file phủ khoảng giờ
     đó (FEP: 119 file, 65 MB) và chỉ đọc đoạn cần
  7. csvlog / jsonlog (dòng trên; FEP đang dùng dạng thường nên chưa gấp)
- [ ] Người dùng thử tay Nhật ký server trên server Fujitsu thật (Làm mới → đọc logfile-<thứ>.log, lọc theo user / máy, xuất CSV; Đổi cấu hình log → Về mặc định)
- [ ] Nhật ký server cho Oracle (khi làm Đợt 4): giữ LogEntry / LogFilter / bảng / xuất, viết phần đọc riêng - Unified Audit
  (UNIFIED_AUDIT_TRAIL, cần audit policy + AUDIT_VIEWER), alert log (V$DIAG_ALERT_EXT), V$SQL; không dùng ASH / AWR (Diagnostics Pack)
- [ ] **Tìm hiểu A5M2 (A5:SQL Mk-2 2.20.1, `_Soft\a5m2_2.20.1_x64`) để bổ sung DbTools** (2026-11-27):
  - Không dịch ngược lấy source: exe là mã máy Delphi 12 Win64, chỉ lấy được form / tên class / chuỗi, không ra code Pascal; giấy
    phép cấm sửa exe / phân tích khoá mã hoá, chép code dịch ngược vào AppSuite là vi phạm bản quyền → tìm hiểu bằng cách quan sát
    hành vi + đọc câu SQL A5M2 gửi lên server (log PostgreSQL / trang Nhật ký server của DbTools)
  - [x] Dựng Sandbox (2026-11-27): PostgreSQL 17 `localhost:5432` (trust, `log_statement = all`, `log_line_prefix` có tên ứng dụng
    để tách câu của A5M2), DB mẫu `shop` (schema public + master, 5 bảng có khoá chính / ngoại, chú thích, index, CHECK, view, hàm +
    trigger, 3.000 đơn / 7.500 dòng chi tiết), A5M2 + DbTools bản 9c65a90, lối tắt Desktop
  - Các chức năng cần xem (A5M2 có, DbTools chưa có / mới có 1 phần), mỗi mục ghi: A5M2 làm gì, câu SQL lấy thông tin, đề xuất cho DbTools:
    - [x] 1. Sơ đồ ER (xem 2026-11-27, GUI Sandbox, giao diện A5M2 tiếng Anh: `HKCU\Software\Embarcadero\Locales` =
      `ENU`, tiếng Nhật trong Sandbox hiện ô vuông):
      - A5M2 làm gì: menu Database → ERD → Reverse-Generate ERD: chọn **1 schema**, tick bảng / view, tuỳ chọn tạo quan hệ từ
        khoá ngoại, **đoán quan hệ theo tên cột + kiểu** (cho DB không khai FK), chú thích DB → tên logic (lấy phần trước `:`,
        vd "N: mới, S: đã giao" thành tên logic "N"), khổ giấy, font. Kết quả: trang vẽ các bảng xếp 1 hàng, không tự bố trí
        (đổi mức hiển thị sang "tên logic + vật lý + kiểu" là các hộp đè lên nhau). Menu ERD: mức hiển thị (chỉ tên bảng / khoá /
        cột / + kiểu / + tên logic), nhiều trang, thêm entity / quan hệ / ghi chú / view / subtype, domain, cột dùng chung, sinh
        DDL, đồng bộ lại với DB, xuất bảng định nghĩa entity / CSV. File `.a5er` là text UTF-8 dạng INI ([Entity] PName / LName /
        Field=..., [Relation] Entity1 / Entity2 / Fields1 / Fields2 / RelationType)
      - Câu SQL đọc catalog (log PostgreSQL, ứng dụng `A5:SQL Mk-2 2.20.1`): danh sách bảng pg_class relkind r/v/m/f/p; chú thích
        bảng obj_description, cột col_description; FK 1 câu cho cả DB (pg_constraint contype 'f' + pg_attribute 2 phía,
        array_position ghép cặp cột, confdeltype / confupdtype); mỗi bảng: PK qua information_schema, cột (pg_attribute +
        format_type + information_schema.columns), UNIQUE, index (pg_index + pg_indexes.indexdef), view pg_views.definition;
        bảng con partition. Rất nhiều câu `SELECT pa.attname ... CASE WHEN pc.relname` là của driver (đọc metadata kết quả), bỏ qua
      - Điểm yếu thấy được: chỉ 1 schema mỗi lần → FK `order_item → master.product` (khác schema) không có trên sơ đồ; không tự
        bố trí; sinh DDL mặc định kiểu RDBMS Oracle, không xuất FK (phải tick), mất CHECK, thêm `comment on column x is 'x'` cho
        mọi cột
      - **[Đề xuất · chờ chọn]** cho DbTools (chỉ đọc DB có sẵn, không làm phần thiết kế / sinh DDL vì DbTools đã có DDL kiểu
        pg_dump): (a) trang Sơ đồ ER: chọn nhiều schema (FK khác schema vẫn nối), lọc bảng, **tự bố trí**, mức hiển thị như A5M2,
        tên logic từ chú thích, bấm bảng xem cột; (b) **sơ đồ quanh 1 bảng** (chọn bảng → bảng nối với nó 1-2 bước), hợp DB lớn;
        (c) **đoán quan hệ** khi DB không khai FK (DB mcframe), vẽ nét đứt, người dùng bỏ / giữ; (d) xuất PNG / SVG / Mermaid
        (dán vào Markdown) / `.a5er` (mở bằng A5M2)
      - Người dùng chọn (2026-11-27): làm theo đề xuất (a) + (b) + (c), xuất thêm **HTML** để dễ xem; DB thật có khi ~3000 bảng
        → sơ đồ toàn DB chỉ để nhìn tổng (tên bảng, gom theo schema), cách xem chính là quanh 1 bảng + tìm bảng; HTML 1 file tự
        chứa (SVG, phóng to / kéo, ô tìm bảng, bấm bảng sáng các bảng nối). Làm sau khi xem hết 7 chức năng A5M2.
        **Chốt lại cùng ngày: làm trong Rdbms.HtmlGenerator** (đã có HTML + sơ đồ quanh 1 bảng), mục ở phần Rdbms.HtmlGenerator
    - [x] 2. Bảng định nghĩa bảng (テーブル定義書) (xem 2026-11-27): Database → Generate Table Definition Document: 1 schema,
      tick bảng / view, xuất **Excel / HTML / Markdown**; tên hệ thống / phân hệ / người lập, chú thích DB → tên logic + ghi chú
      (cắt ở `:` như ER), tên sheet = tên logic, tuỳ chọn index / ràng buộc / FK / trigger / thông tin riêng RDBMS (pg_tables),
      vùng in. HTML: index.html (danh sách bên trái) + 1 trang / bảng (thông tin bảng, cột, index, ràng buộc, FK, FK phía PK,
      trigger, pg_tables). Markdown: 1 file .md / bảng. **Excel cần cài Microsoft Excel** (điều khiển COM; Sandbox không có
      → lỗi "Invalid variant operation"). SQL: như ER + `information_schema.TRIGGERS`, `pg_tables`, `pg_views`, CHECK.
      Lỗi thấy được (PG17): mục "FK info" đặt FK vào **bảng được tham chiếu** (customer hiện orders_customer_id_fkey là FK của
      nó, order_item không có FK nào dù có 2), ràng buộc liệt kê cả NOT NULL tự sinh của PG17 (`2200_16423_1_not_null`).
      **AppSuite đã có gần đủ ở Rdbms.HtmlGenerator**: HTML tra cứu (FK 2 chiều, index, ràng buộc), Excel テーブル定義書 bằng
      EPPlus (không cần cài Excel, tiêu đề Nhật / Anh / Việt), kiểm tra thiết kế, so sánh schema, sơ đồ quan hệ quanh 1 bảng
      (SVG, 1 bước). Thiếu so với A5M2: xuất Markdown, trigger, thông tin riêng RDBMS → việc nhỏ, chờ người dùng chọn
    - [x] 3. Trình soạn SQL (xem 2026-11-27): **gợi ý** (Ctrl+Space, tự bật sau `.`) khớp 1 phần, gồm từ khoá + bảng kèm chú
      thích ("order_item <Table> Chi tiết đơn hàng") + **bí danh** (o <Alias> (orders)) + cột của bí danh kèm kiểu, biểu tượng
      PK / Not Null; KHÔNG gợi ý điều kiện JOIN theo FK. Thông tin gợi ý đọc sẵn lúc kết nối (catalog, không hỏi lại DB mỗi lần
      gõ). **Định dạng SQL** Ctrl+Q (mỗi mệnh đề 1 dòng, cột / điều kiện thụt vào, `and` đầu dòng; quy tắc chỉnh ở Tuỳ chọn) +
      gộp 1 dòng Ctrl+Shift+Q. **EXPLAIN** Ctrl+E: cửa sổ riêng, cây nút gập được, Seq Scan tô đỏ, ô Marker, Copy as Text, tab
      SQL; chỉ chạy `explain <câu>` (không ANALYZE / BUFFERS). Chạy câu: `set STATEMENT_TIMEOUT to 30000` rồi câu; lưới kết quả có
      Highlighter, Filter, thêm / xoá / sửa dòng, xuất Excel / CSV, giới hạn 10.000 dòng. Thêm: **Sinh chuỗi mã nguồn** (SQL →
      chuỗi Java / C# StringBuilder / VB / Delphi) và ngược lại **Code stripper** (dán đoạn mã Java / C / VB có SQL trong chuỗi →
      lấy ra SQL), so sánh kết quả 2 lần chạy (Ctrl+F5), tham số SQL, lịch sử, snippet, chạy từ con trỏ / từ con trỏ trở xuống /
      tất cả, tô xám dòng "xoá logic", bảng chéo ra Excel.
      DbTools trang Chạy SQL đang có: READ ONLY mặc định, lưới, giới hạn dòng, Copy / CSV / CsvEditor, lịch sử. **Đề xuất chờ chọn**:
      (a) gợi ý tên bảng / cột / bí danh (kèm chú thích), thêm điều kiện JOIN theo FK (A5M2 không có); (b) định dạng SQL;
      (c) EXPLAIN dạng cây, tô nút tốn (Seq Scan trên bảng lớn), tuỳ chọn ANALYZE (chỉ khi câu chỉ đọc); (d) Code stripper / sinh
      chuỗi mã nguồn (hợp mcframe: SQL trong mã Java); (e) so sánh kết quả 2 lần chạy
    - [x] 4. Sửa dữ liệu bảng trên lưới, nhập / xuất CSV (xem 2026-11-27): bấm đúp bảng ở cây → tab bảng có các trang Data /
      Column / Index / Constraint / FK / FK (PK Side) / Trigger / RDBMS specific info / Source. Data: `SELECT * FROM t ORDER BY
      <PK> limit 10000` (sau `set STATEMENT_TIMEOUT to 30000`), sửa ô (F2) → ✓ Post sinh `UPDATE "public"."customer" SET "phone"
      = $1 WHERE "customer_id" = $2` (chỉ cột đã sửa, WHERE chỉ theo PK, **không kiểm giá trị cũ** - người khác sửa cùng lúc thì
      đè, tự commit ngay, không BEGIN), thêm / xoá dòng, Filter, Highlighter, tô màu dòng, tô xám dòng "xoá logic", hiện tên logic.
      Menu Table: **Import CSV/TSV** (ghép cột bảng ↔ cột CSV kéo lên / xuống, mã hoá, bỏ dòng đầu, gộp nhiều dòng / 1 INSERT
      (1000), giao dịch cả lần nhập, xoá bảng trước khi nhập, ô trống / chữ tuỳ chọn = NULL; không có cập nhật nếu trùng khoá:
      CSV có 1 dòng trùng PK → cả lần nhập ROLLBACK, hộp thoại chỉ báo "duplicate key ... customer_pkey", **không nói khoá / dòng
      nào** dù server có DETAIL "Key (customer_id)=(3)"); **Export** CSV / TSV / XML / JSON / DbUnit / câu INSERT / câu UPDATE,
      Export to Excel; **Create SQL** (mẫu SELECT / INSERT / UPDATE / DELETE của bảng, tham số `:cột`, chú thích cột, cột lọc /
      sắp xếp); Create Dummy Data (mục 6); Modify table design. Cây: TRIGGER (11) đếm cả trigger nội bộ của FK (bảng chỉ có 1).
      DbTools chưa có sửa dữ liệu trên lưới / nhập CSV (Chạy SQL mặc định READ ONLY; Sinh dữ liệu mẫu chỉ ra CSV / INSERT).
      **Đề xuất chờ chọn**: (a) xem + sửa dữ liệu 1 bảng: mở từ Thông tin DB, sửa ô / thêm / xoá dòng, gom thay đổi → xem trước câu
      SQL → Áp dụng trong 1 giao dịch, WHERE theo PK + **kiểm giá trị cũ** (báo nếu dòng đã bị người khác đổi), bảng không có PK
      thì chỉ xem, hồ sơ Production hỏi lại; (b) nhập CSV vào bảng: ghép cột, UTF-8 / Shift-JIS, chế độ Chỉ thêm / **Thêm hoặc cập
      nhật (ON CONFLICT)** / Xoá hết rồi thêm, chạy thử (ROLLBACK) trước, lỗi báo đúng dòng CSV + khoá trùng; (c) xuất bảng / kết
      quả ra câu INSERT / UPDATE (DbTools Sinh dữ liệu mẫu đã có INSERT)
    - [x] 5. Dựng câu truy vấn bằng kéo thả (クエリービルダー) (xem 2026-11-27): SQL → Query Designer (Ctrl+D, chỉ khi đang ở tab
      Query; ở tab bảng Ctrl+D là "điền ngày hôm nay" vào ô). Dùng thư viện Active Query Builder: đọc ngược câu SQL đang có thành
      sơ đồ (cây Main / FIELDS / FROM, hộp bảng có ô tích cột + kiểu, lưới Output / Expression / Alias / Sort / Group By /
      Criteria), cây bảng bên phải (chỉ schema hiện tại), tab SQL (tự định dạng) / Execute / Explain Plan. **Kéo thêm bảng
      `order_item` vào câu `orders JOIN customer` → sinh `, public.order_item` (tích Đề-các, không JOIN)**: A5M2 không gửi câu đọc FK
      nào khi dựng truy vấn (log chỉ có `select * from <bảng> a where 0<>0 limit 1` để lấy cột) → không biết quan hệ, người dùng tự
      kéo nối cột. Hộp bảng mới đè lên hộp cũ, không tự bố trí.
      **Đề xuất chờ chọn**: không làm trình kéo thả đầy đủ (to, ít dùng); thay bằng **"Dựng SELECT từ bảng"** ở Thông tin DB: chọn
      bảng gốc → danh sách bảng nối được theo FK (2 chiều, cả khác schema; DB không khai FK dùng quan hệ đoán ở mục ER) → tick thêm
      → sinh `SELECT ... FROM a JOIN b ON <đủ cặp cột FK>` + bí danh + chú thích cột làm tên cột (`AS "Tên khách"`) → mở sang Chạy
      SQL. Dùng chung phần đọc FK / đoán quan hệ với sơ đồ ER (Rdbms.HtmlGenerator) và gợi ý JOIN (mục 3a)
    - [x] 6. Sinh dữ liệu thử (xem 2026-11-27): Table → Create Dummy Data for Testing: 1 bộ đếm Start / End / Step dùng chung cho
      mọi cột, mỗi cột 1 mẫu định dạng Delphi (`'%d'`, `'%.010d'`, `'TEST%.04d'`) hoặc chữ đặt sẵn NULL / NOW / DATE / TIME /
      TRUE / FALSE / GUID / FIRSTNAME_JP / LASTNAME_JP / FULLNAME_JP / EMAIL / hằng; không ngẫu nhiên theo khoảng, không lấy giá
      trị khoá ngoại có sẵn; tuỳ chọn thứ tự ngẫu nhiên, gộp 1000 dòng / INSERT, **xoá hết bảng trước khi sinh**. SQL: `insert
      into public.customer(...) values ($1..$5),(...)` có tham số, **tự commit**, ghi thẳng giá trị cột serial (sequence không
      tăng → sau này INSERT thường trùng khoá). Thử `order_item` khoảng 90000-90004 + xoá trước: A5M2 chạy `truncate table`, rồi
      `delete from`, `delete from ... where 1=1`, rồi INSERT lỗi FK `order_item_order_id_fkey` → **bảng mất hết 7.500 dòng, không
      sinh được dòng nào** (xoá đã commit trước, không chung giao dịch); hộp lỗi không có DETAIL "Key (order_id)=(90000)".
      **DbTools Sinh dữ liệu mẫu đã hơn hẳn** (theo kiểu cột, ngẫu nhiên min..max, khoá ngoại lấy giá trị có sẵn, tăng dần sau
      max, kiểm NOT NULL / độ dài / trùng khoá trước khi ghi, chỉ ra CSV / INSERT, không đụng DB). Thiếu so với A5M2: ghi thẳng
      vào DB, tên / email giả. **Đề xuất chờ chọn**: (a) nút **Ghi vào DB**: tất cả trong 1 giao dịch (lỗi → ROLLBACK, bảng giữ
      nguyên), lỗi báo dòng + DETAIL của server, tuỳ chọn "xoá dữ liệu cũ" cũng trong giao dịch đó, hồ sơ Production hỏi lại,
      xong thì `setval` sequence / identity theo max; (b) cách sinh Tên người / Email / Số điện thoại giả (Việt / Nhật)
    - [x] 7. So sánh 2 DB / 2 schema (xem 2026-11-27, DB `shop2` = shop + thêm cột `customer.birthday`, `phone` varchar(20) →
      (30), đổi chú thích `email`, bỏ cột `orders.status`, đổi index, thêm bảng `coupon`, bỏ view, đổi thân hàm trigger):
      Database → Schema Comparison: chọn 2 kết nối đã đăng ký + schema mỗi bên (kết nối thứ 2 phải Connect, có tuỳ chọn
      Read-Only Login) → Compare → **chỉ ra chữ** trong ô kết quả: "Schema shop.public does not have table coupon", "different
      numbers of columns" (không nói thiếu cột nào), "different data type on column phone [varchar(20)], [varchar(30)]",
      "different names on column 4. [status], [total]" (**so cột theo vị trí** → bỏ 1 cột là báo sai các cột sau), index thiếu ở
      mỗi bên. **Không thấy**: chú thích đổi, view bị bỏ, hàm đổi thân, trigger, FK, CHECK, sequence; không sinh câu ALTER đồng
      bộ, không xuất file. SQL: danh sách bảng 1 câu, rồi **mỗi bảng ~6 câu** (cột, PK, UNIQUE, index) × 2 phía → DB 3000 bảng
      ~36.000 câu. Thêm ở menu Database: Data Transfer between Schemata, Batch Export / Import, Reverse-Generate Object Source,
      Transaction manager.
      **AppSuite Rdbms.HtmlGenerator "So sánh schema" đã hơn A5M2** (so cột theo tên, kiểu / độ dài / null / mặc định / PK / mô
      tả, FK / index / ràng buộc theo định nghĩa, trang HTML, so với lần đọc trước). **Đề xuất chờ chọn** (Rdbms.HtmlGenerator):
      (a) so thêm view (định nghĩa), hàm / thủ tục (thân), trigger, sequence; (b) sinh script ALTER đồng bộ B → A (chỉ ra file để
      người dùng xem, không tự chạy); (c) so dữ liệu 2 bảng nhỏ (bảng mã / master) theo PK: dòng thêm / bớt / khác ô
  - [x] Tổng hợp đề xuất (2026-11-27, chờ người dùng chọn; thứ tự theo ích lợi / công sức):
    - **Rdbms.HtmlGenerator** (đã chọn ở trên): sơ đồ ER (a)+(b)+(c) + HTML; trigger + thông tin riêng PostgreSQL (làm trước);
      Markdown (sau). Thêm từ mục 7: so view / hàm / trigger / sequence; script ALTER đồng bộ; so dữ liệu bảng nhỏ
    - **DbTools - Chạy SQL** (mục 3): ① gợi ý tên bảng / cột / bí danh + điều kiện JOIN theo FK; ② định dạng SQL; ③ EXPLAIN dạng
      cây (+ ANALYZE cho câu chỉ đọc); ④ Code stripper / sinh chuỗi Java; ⑤ so sánh kết quả 2 lần chạy
    - **DbTools - Dữ liệu bảng** (mục 4): ⑥ xem + sửa 1 bảng có xem trước SQL, 1 giao dịch, kiểm giá trị cũ; ⑦ nhập CSV (Thêm /
      Thêm hoặc cập nhật / Xoá rồi thêm, chạy thử, báo đúng dòng lỗi); ⑧ xuất INSERT / UPDATE
    - **DbTools - Thông tin DB** (mục 5): ⑨ Dựng SELECT từ bảng theo FK → Chạy SQL
    - **DbTools - Sinh dữ liệu mẫu** (mục 6): ⑩ Ghi vào DB trong 1 giao dịch + setval sequence; ⑪ tên / email / điện thoại giả
    - Gợi ý của Claude: ①+⑨ (cùng phần FK, dùng hằng ngày với DB mcframe nhiều bảng), ③, ⑦ trước; ⑥ cẩn thận vì ghi DB thật
    - Người dùng chọn (2026-11-27): làm ①+⑨ trước → đã làm, xem mục dưới. Các đề xuất còn lại vẫn chờ chọn
    - Ghi chú Sandbox: DB mẫu `shop` sau khi thử đã mất dữ liệu `order_item` (do A5M2 mục 6), thêm 10 khách 5000-5009, DB `shop2`
      + kết nối A5M2 `localhost/shop2`; dữ liệu `order_item` đã nạp lại (7.500 dòng) khi thử ①+⑨
- [x] **Chạy SQL: gợi ý tên + JOIN theo khoá ngoại (①); Thông tin DB: Dựng SELECT (⑨)** (2026-11-27, đề xuất từ việc tìm hiểu A5M2):
  - Chốt phạm vi: Ctrl+Space + tự hiện sau dấu chấm, không gợi ý từ khoá SQL; sau JOIN gợi ý bảng nối theo khoá ngoại, chèn cả
    bí danh + ON đủ cặp cột; Dựng SELECT đi nhiều bước (tick bảng → hiện bảng nối với nó), NOT NULL lên bảng cha = JOIN, còn lại
    LEFT JOIN, liệt kê đủ cột (tuỳ chọn AS "chú thích"), thêm xuống cuối ô soạn + bôi đen; chỉ dùng khoá ngoại thật (đoán quan hệ để
    làm chung với sơ đồ ER ở Rdbms.HtmlGenerator)
  - Làm: `Core\SqlCatalog` (bảng / cột / khoá ngoại / search_path, bí danh), `Core\SqlCompletion` (ngữ cảnh tại con trỏ),
    `Core\JoinPlanner` (dựng SELECT), `PgInfo.CatalogAsync` (4 câu cho cả DB), Popup gợi ý ở `QueryPage` + nút ↻ đọc lại, hộp
    thoại `Views\SelectBuilderDialog` (nút Dựng SELECT trong chi tiết bảng) → `QueryViewModel.Pending`. Thứ tự: bảng cha trước,
    bảng con sau, theo tên. Cập nhật F1, README
  - Kết quả: unit test 311/311 (`SqlCompletionTests` 10 + 1 test tích hợp PG17 tạm trên host: danh mục thật, bỏ partition con /
    cột đã xoá, khoá nhiều cột, câu JOIN / SELECT dựng ra chạy được); GUI Sandbox 27/27 (DB `shop`: Ctrl+Space sau JOIN → JOIN
    customer theo khoá, gõ `c.` tự hiện cột, lọc khi gõ, Tab / Enter chèn, Esc đóng, không gợi ý trong chuỗi, vị trí dưới dòng
    đang gõ; Dựng SELECT từ orders: JOIN customer, LEFT JOIN order_item → master.product → hiện master.category, AS chú thích, bỏ
    tick bỏ cả nhánh, Mở ở Chạy SQL thêm cuối ô + F5 chỉ chạy câu mới)

## FileTools (module mới — xử lý file text/CSV/log lớn, `Modules/FileTools/PLAN.md`)

- [x] Đợt 1–2: khung + lõi đọc/ghi stream + **Nối file**, **Tách file** (dung lượng / số dòng / số phần),
  **Trích dòng** (đầu / X–Y / cuối); đăng ký sln / modules.json / build scripts; test 59/59; file 2 GB: trích
  đầu/cuối < 20 ms, tách + nối lại đúng từng byte, RAM 75 MB; GUI qua UI Automation đạt (2026-09-30)
- [ ] Người dùng thử đợt 1–2 trên file thật
- [x] Đợt 3: **Thông tin file**, **Tìm** (không phân biệt dấu), **Đổi encoding** + **Đổi xuống dòng** (hàng loạt,
  ghi đè giữ .bak, báo ký tự mất khi sang Shift-JIS), **Lọc dòng**; test 79/79; file 2 GB: thông tin 12,6 s, tìm 26 s,
  lọc 20 s; GUI qua UI Automation đạt cả 5 trang (2026-09-30)
- [ ] Người dùng thử đợt 3 trên file thật
- [x] Đợt 4 (CSV): **tách theo giá trị cột**, **bỏ dòng trùng** (cả dòng / theo cột), **chọn / sắp cột**, **đổi dấu
  phân cách**; test 97/97; Sandbox: unit test + GUI 4 trang đạt (sửa 1 lỗi bố cục trang Chọn cột). File 2 GB: bỏ trùng
  cả dòng 26 triệu dòng lúc đầu hết RAM (HashSet) → đổi sang `UInt64Set` 8 byte / ô cấp sẵn (2026-09-30)
- [ ] Người dùng thử đợt 4 trên file thật
- [x] Đợt 5: **So sánh 2 file**, **Theo dõi log**, **Thay thế hàng loạt** (xem trước rồi mới ghi), **Tìm file trùng**
  (chuyển bản thừa vào Thùng rác), **Mẫu (preset)**; test 120/120; Sandbox: GUI 5 phần đạt, sửa 1 lỗi (nút Xem trước
  không sáng khi thêm file sau) (2026-09-30)
- [ ] Người dùng thử đợt 5 trên file thật
- [x] Cửa sổ **Hướng dẫn** (F1 / nút ? / mục cuối menu, mở đúng trang đang xem, tìm không dấu); test đảm bảo mọi trang
  đều có hướng dẫn; kiểm tra GUI trong Sandbox đạt (2026-09-30)
- [x] Windows Sandbox (máy không cài .NET): unit test 79/79 + file 300 MB; GUI 8 trang đạt. Ảnh chụp 150% DPI lộ 4 lỗi
  bố cục, đã sửa: danh sách file trang hàng loạt bị ép về 0, trang không cuộn được (cắt nhật ký), tuỳ chọn trang Tìm
  tràn mép, ô từ khoá trang Lọc lệch (2026-09-30)
- [ ] Chạy FileTools từ MainLauncher (sau `Sync-Modules-Dev.ps1`)
- [x] Người dùng: "chuyển trang thì phải chọn lại file, cực quá" → **file đang làm dùng chung**: chọn file ở 1 trang,
  mở trang khác đã điền sẵn (luôn theo file mới nhất; danh sách nhiều file chỉ tự thêm khi trống; trang đang chạy giữ
  file cũ). **Gộp 8 trang thành 4** (16 → 12): Xem file (Thông tin + Trích dòng), Tìm / Lọc dòng, Đổi encoding /
  xuống dòng, CSV: Chọn cột / đổi dấu phân cách; mẫu đã lưu của trang cũ tự chuyển sang trang mới. Unit test 132/132,
  build 0 warning (2026-10-05)
- [x] Test GUI FileTools sau khi gộp trang (Sandbox, bản Release): mẫu cũ của 4 trang bỏ tự chuyển (Query → Terms, trùng
  tên thêm "(Lọc dòng)", Đổi xuống dòng → Xuống dòng LF + Encoding giữ như nguồn, Đổi dấu phân cách → Tab), chuyển trang
  giữ file đang làm (Xem file → Tìm → Đổi encoding → CSV, đổi file ở trang khác thì trang kia đổi theo), Shift+Enter
  thêm dòng / Enter = Tìm (10 dòng khớp), Lọc ra file giữ tiêu đề, CSV ghi ra .tsv. `ft_merge` 19/19 (2026-10-08)
- [x] Xem file → Trích dòng: ô tick "Mở file sau khi trích" mặc định tắt (trích xong không tự mở, đã có nút Mở kết quả;
  tick thì mở luôn); tên file thêm
  ngày: `CM_dong10-20_20261028_110604.sql` (cùng đổi cho file tạm của Tìm, So sánh, Theo dõi log). F1, README. Unit test
  131/131 (2026-10-28)
- [ ] Thử tay: Trích dòng không tự mở, tên file có ngày
- [x] Nối file (theo nhận xét UI): nút ⇅ đảo chiều sắp xếp (A → Z / Z → A, Cũ → mới / Mới → cũ, Nhỏ → lớn / Lớn → nhỏ,
  lưu vào Mẫu); đổi Thứ tự nối / chiều là tự sắp lại (bỏ nút Sắp xếp lại); danh sách trống hiện hướng dẫn kéo-thả; kéo dòng
  để đổi thứ tự; Alt+↑ / Alt+↓ trong danh sách = Lên / Xuống. Không làm: mục "Tuỳ chọn nâng cao" (chỉ 3 ô tick), tổng
  số file · dung lượng (đã có). F1, README. Unit test 132/132; GUI Sandbox 9/9 (2026-10-28)
- [x] Menu: Bỏ dòng trùng chuyển từ nhóm CSV sang nhóm Biến đổi (dùng cho cả file text / log, không chỉ CSV); F1 bỏ
  tiền tố "CSV:", README (2026-10-28)
- [x] Bố cục Tách file + Xem file → Trích dòng: mỗi lựa chọn cùng hàng với ô số + đơn vị (trước: ô số lệch hàng, cả 3
  ô đều sửa được), ô của lựa chọn không chọn bị mờ (`Views/ModeChoice.cs`); nút Tách file lên hàng Thư mục chứa các
  phần; ô tick Trích dòng xuống dưới. F1, README. Unit test 132/132; GUI Sandbox 6/6 (2026-10-28)
- [ ] Thử tay: kéo dòng đổi thứ tự trong Nối file + kéo-thả file từ Explorer thả lên danh sách vẫn thêm được
- [x] Tìm / Lọc dòng: bấm đúp (hoặc Enter) 1 dòng kết quả → trích ±N dòng quanh nó (ô "Bấm đúp 1 dòng → trích ± N dòng"
  ở góc phải tiêu đề danh sách, mặc định 20, lưu vào Mẫu) ra file tạm `{tên}_quanh{số dòng}_{ngày giờ}` rồi mở; nhật ký
  ghi dòng khớp là dòng thứ mấy trong file trích; CSV kèm dòng tiêu đề; dùng file của lần Tìm (dù ô File nguồn đã đổi).
  F1, README. Unit test 133/133; GUI Sandbox 7/7 (2026-11-02)
- [ ] Thử tay: bấm đúp dòng kết quả Tìm trên file log thật (file mở bằng app mặc định có đúng đoạn không)

## MeRon (module mới — bản máy tính của app điện thoại me-ron, `Modules/MeRon/PLAN.md`)

- [x] Bấm "Hướng dẫn (F1)" ở menu thì cửa sổ Hướng dẫn nằm sau cửa sổ chính (người dùng báo 2026-11-09; phím F1 thì đúng):
  mở trong ItemInvoked lúc cú bấm chưa xong, thả chuột thì cửa sổ chính lên lại → mở ở lượt sau của DispatcherQueue (Low).
  GUI Sandbox chuột thật: trước 0/3, sau 3/3 + F1. Unit test 217/217 (2026-11-09)
- [x] FileTools, MainLauncher cùng lỗi Hướng dẫn nằm sau cửa sổ chính khi bấm menu - sửa giống MeRon. GUI Sandbox chuột thật:
  trước 0/3 mỗi app, sau 3/3 + F1 (2026-11-09)
- [x] Cài đặt → Giao diện: Theo Windows / Sáng / Tối, lưu `settings.json`, áp dụng lúc khởi động (`Application.RequestedTheme`) + nút Mở lại ngay; cả hộp thoại, cửa sổ Hướng dẫn, thanh tiêu đề. Cập nhật F1, README. Unit test 187/187; GUI Sandbox 17/17 (2026-11-04)

Đánh giá giao diện theo ui-ux-pro-max (ảnh Sandbox nền xám, 1422×808 và 1000×700, sáng / tối, 2026-11-04):
- [x] Số tiền trong thẻ tự thu nhỏ khi thiếu chỗ (Viewbox), thẻ trạng thái chia đều + tự xuống hàng, form đơn thấy đủ cột Thành tiền (2026-11-04)
- [x] Công nợ, Khách lâu không đặt: ô tìm không giãn cao, hàng tiêu đề chia lại, trước đây cửa sổ hẹp làm mất cả danh sách (2026-11-04)
- [x] Cửa sổ hẹp: menu trái tự thu về icon dưới 900 logical (`PaneDisplayMode="Auto"`), đủ tab và ô ngày (2026-11-04)
- [x] Công nợ: tên khách, khoảng ngày rút gọn "..." kèm tooltip; dưới 760 logical nút Chi tiết, Thanh toán hết chỉ còn icon (2026-11-04)
- [x] Công nợ: nút cam Thanh toán hết lặp ở mọi thẻ → nút viền, giữ chữ; Chi tiết chỉ icon ở cửa sổ nhỏ (2026-11-04)
- [ ] Tương phản: chữ trắng trên cam ~3,6:1, xanh lá ~3,4:1, xanh dương ~4,2:1, cam chế độ tối ~2,6:1 (chữ nhỏ cần 4,5:1); nhãn Đã lên đơn cam trên nền cam nhạt
- [x] Menu trái 17 mục → Thống kê, Danh mục, Dữ liệu thành nhóm mở / đóng; nhóm ẩn khi ẩn hết mục con (2026-11-04)
- [x] Đặt hàng: thẻ đơn gọn, đơn 1 món không giảm giá bỏ dòng Tổng (Chi tiết + ảnh Zalo giữ nguyên); giữ nền xanh đậm theo ý người dùng, đổi màu nhãn và số tổng cho dễ đọc (2026-11-04)
- [x] Biểu đồ: 4 thẻ số chia đều 1 hàng, biểu đồ lên trong màn hình; Đặt hàng không có đơn chỉ báo 1 lần (2026-11-04)
- [x] Bảng trống ở Tổng hợp có lời nhắc (dùng chung ReportTable nên cả Theo đơn hàng, Theo món ăn) (2026-11-04)
- [x] Nhãn: Tổng sau giảm giá (Theo đơn hàng) / Tổng trước giảm giá (Theo món ăn), đã đối chiếu dữ liệu tháng 10: chênh đúng bằng tổng giảm giá (2026-11-04)
- [x] Thanh tiêu đề tối theo app (2026-11-04)
- [x] Gom 69 chỗ mã màu trong XAML về `App.xaml` (giữ nguyên màu), màu trong `Views/Ui.cs` vẫn riêng; AccessKey ở Đặt hàng, form đơn. Đợt 2: unit test 192/192, GUI Sandbox 19/19 (2026-11-04)
- [x] Gom cỡ chữ: từ 13 cỡ còn 5 cỡ theo vai trò (12 chú thích, 14 nội dung, 16 tên khách / tổng tiền trên thẻ / tiêu đề nhóm, 20 số trong thẻ nhỏ, 28 số lớn báo cáo), đặt tên `FontSize...` + `GroupTitleTextBlockStyle` ở `App.xaml`; bỏ Bold, dùng SemiBold; tiêu đề Chi tiết giữ 20 cho đủ chỗ dòng tóm tắt; người dùng duyệt ảnh trước / sau. Làm trước .NET 10 vì máy chưa có .NET 10. Unit test 192/192; GUI Sandbox 22/22 (2026-11-05)
- [ ] Tạm giữ cam #E8590C theo ý người dùng (2026-11-04). Nếu sau cần đổi sang #C2410C cho chữ trắng dễ đọc hơn: đổi toàn bộ gồm `App.xaml` (SystemAccentColor, nhóm Dark, `OrangeBrush`), màu cam trong `Views/Ui.cs`, chữ trên nền accent theo TextOnAccent; thẻ Chênh lệch ở Tổng hợp giữ chữ trắng ở chế độ tối

Quyết định 2026-10-12: module AppSuite (không build Flutter cho Windows), import TSV = thay toàn bộ, làm 4 đợt.

- [x] Đợt 1: khung module (sln / modules.json / build scripts / icon), SQLite cùng schema điện thoại, **Nhập dữ liệu**
  (thư mục backup hoặc thư mục cha → bản mới nhất, kiểm tra cả 8 file trước, thay toàn bộ trong 1 transaction, bản sao
  an toàn `Backups\`), **Khách hàng / Món ăn / Danh mục món ăn / Địa chỉ**, Hướng dẫn F1; unit test 19/19, backup thật
  nạp không lỗi; GUI Sandbox 36/36 (sửa: số hiện `2,617` theo ngôn ngữ Windows → luôn `vi-VN`; ô tìm che số mục khi
  cửa sổ hẹp; nhãn Địa chỉ lệch cỡ chữ; thư mục không được nhớ khi bấm Kiểm tra lại) (2026-10-12)
- [ ] Người dùng thử tay Đợt 1
- [x] Đợt 2: **Đặt hàng** (lọc trạng thái / khách / khoảng ngày + chọn nhanh, sắp xếp, thẻ đơn), **Thêm / sửa đơn** (món
  thường + tự do, khoá dòng đổi giá, giảm giá, đã thanh toán trước, cảnh báo trùng đơn, huỷ / xoá), **Chi tiết** (gộp theo
  khách, Thanh toán toàn bộ, Chụp ảnh → clipboard + PNG); sửa có chủ đích 4 lỗi của điện thoại (lọc ngày bỏ sót, xoá đơn
  để lại dòng món, thanh toán cả đơn huỷ, lưu lại đơn huỷ bị bỏ huỷ); unit test 32/32; GUI Sandbox 36/36 + Đợt 1 37/37
  (2026-10-12)
- [ ] Người dùng thử tay Đợt 2
- [x] Đợt 3: **Mua hàng** (phiếu nhập: lọc ngày, thêm / sửa / xoá, kiểm tra từng ô) + 4 **báo cáo** (Theo đơn hàng, Theo
  món ăn, Tổng hợp + chênh lệch bán − mua, Khách hàng tiềm năng) bằng truy vấn SQL tổng hợp (36 ms trên dữ liệu thật),
  bấm khách → Chi tiết đơn; khoảng ngày dùng chung + chọn nhanh; không tính đơn Huỷ ở mọi báo cáo (điện thoại lệch 2 chỗ);
  sửa lỗi tab trạng thái không reset khi vào lại trang (SelectorBar trong trang cache) cho cả Đặt hàng; lỗi form tự tắt
  khi sửa; unit test 38/38; GUI Sandbox 32/32 + Đợt 1 37/37 + Đợt 2 36/36 (2026-10-12)
- [ ] Người dùng thử tay Đợt 3
- [x] Đợt 4: **Xuất TSV** đúng định dạng điện thoại (xuất lại bộ backup thật giống từng byte file điện thoại; bảng trống =
  dòng tiêu đề, `\r` → dấu cách để điện thoại nhập được; ghi `.partial` rồi đổi tên), **Xoá toàn bộ dữ liệu** (xác nhận 2
  lần, bản sao `truoc-xoa` trước); rà soát tài liệu (README viết lại theo menu + quy trình dùng, PLAN, F1 16 mục, README
  gốc, modules.json); unit test 43/43; GUI Sandbox 15/15 + Đợt 1–3 chạy lại đạt (2026-10-12)
- [ ] Người dùng thử tay Đợt 4 + nhập thử bộ xuất từ máy tính trên điện thoại thật
- [x] Lấy backup thẳng từ link folder Google Drive công khai, không cần đăng nhập (`GoogleDriveBackupSource`: dán link
  vào ô thư mục → folder con mới nhất → tải 8 file về `%TEMP%\AppSuite\MeRon\GoogleDrive` → kiểm tra / nhập như cũ; nút
  Huỷ, nhớ link, báo lỗi rõ khi link sai / chưa chia sẻ / mất mạng); unit test 57/57 + tải thật từ folder Drive của
  điện thoại đạt; GUI Sandbox 17/17 (Drive giả `MERON_DRIVE_BASE_URL` vì Sandbox không ra Internet) (2026-10-13)
- [ ] Người dùng thử tay: dán link folder Drive → Kiểm tra lại → Nhập
- [x] Đăng nhập Google (OAuth + Drive API, Client ID loại Desktop trong project `me-ron`) để chuyển folder sang "Hạn chế":
  trang Nhập có khung "Hoặc lấy từ Google Drive (đăng nhập)" - liệt kê các bản backup app điện thoại / MeRon đã tải lên (mới
  nhất trước, nơi lưu, đủ bảng chưa), bấm 1 bản → tải về + kiểm tra như thư mục; folder không cần công khai
  (`Core\Cloud\DriveBackupBrowser.cs`, `Core\Import\DriveApiBackupSource.cs`). Unit test 110/110 (2026-10-15)
- [x] Thử với Drive thật (người dùng, 2026-10-15): đăng nhập chỉ thấy 1 bản (20261014_164527) - folder chung có bản của nhiều
  tài khoản (phanphuong…, Saku Ra…), quyền drive.file chỉ thấy file app tạo bằng chính tài khoản đang đăng nhập
- [x] Thư mục cha / link folder Drive: liệt kê HẾT các bản (mới nhất trước, mọi tài khoản) dưới ô thư mục, bấm để chọn bản
  khác bản mới nhất; nhãn "Đang xem". Unit test 111/111; GUI Sandbox trang Nhập 13/13 (2026-10-15)
- [x] Dán link folder Google Drive vào ô thư mục là tự đọc (không cần Enter; chỉ khi ô có con trỏ - mở trang không tự tải lại).
  Người dùng dán link mà không thấy danh sách vì app chưa đọc (chưa Enter). Folder điện thoại công khai đọc được đủ 39 bản.
  GUI Sandbox: dán link 4/4, phím Enter 3/3, nhập qua link 17/17 (2026-10-15)
- [ ] Đăng nhập thấy được bản của các tài khoản khác: cần quyền đọc cả Drive (drive.readonly, loại "restricted") - chờ người
  dùng quyết; chưa có thì giữ folder điện thoại công khai và dùng link
- [x] Rê chuột vào vùng trống hay hiện tooltip "F1": phím F1 gắn ở NavigationView → `KeyboardAcceleratorPlacementMode="Hidden"`;
  GUI Sandbox 4/4 (bản cũ tái hiện lỗi ở 2/3 điểm rê chuột, F1 vẫn mở Hướng dẫn) (2026-10-13)
- [x] Form đơn: ô chọn món đổi ComboBox → ô gõ lọc kiểu autocomplete (không dấu, các từ không cần liền nhau "bao xiu",
  tên bắt đầu bằng chữ gõ lên trước, Enter chọn món đầu), bắt buộc chọn 1 món trong danh sách (gõ món không có → lỗi đỏ
  dưới dòng, Lưu báo + đưa con trỏ về ô); Thêm món = dòng trống + con trỏ vào ô món (trước: mặc định món đầu); món tự
  do giữ nguyên gõ tay; unit test 58/58; GUI Sandbox 22/22 (chạy 4 lần) + Đợt 2 36/36 (2026-10-13)
- [ ] Người dùng thử tay ô chọn món mới
- [x] Giữ điều kiện tìm kiếm khi chuyển trang bằng menu (vd Đặt hàng → Mua hàng → Đặt hàng): trước đây vào lại từ menu
  là về mặc định; nay mặc định chỉ ở lần đầu mở trong phiên, tắt app mở lại mới về mặc định. Áp dụng: Đặt hàng, Mua
  hàng, 4 báo cáo, ô tìm ở Khách hàng / Món ăn / Danh mục / Địa chỉ (cache trang); Theo món ăn giữ món đang lọc khi nạp
  lại danh sách món (2026-10-13)
- [x] Sửa lỗi "Không đọc được đơn hàng: Unspecified error" sau khi vào Chi tiết rồi quay lại và đổi tab / lưu đơn (lúc
  có lúc không): ViewModel dùng chung cả phiên nhưng trang Đặt hàng / Theo đơn hàng không cache → trang cũ đã gỡ vẫn
  nghe danh sách đơn, ném COMException khi danh sách đổi → cache 2 trang này (1 trang duy nhất), Frame CacheSize 20
  (2026-10-13)
- [x] Sửa lỗi do cách sửa trên: cache trang Đặt hàng / Theo đơn hàng làm SelectorBar tự áp lại tab cũ (lúc có lúc không) →
  quay lại từ Chi tiết / form thì bộ lọc trạng thái tự về "Tất cả". Bỏ cache 2 trang này; chống COMException tận gốc: rời
  trang thì gỡ x:Bind (Bindings.StopTracking) + ItemsSource danh sách. Bộ lọc vẫn giữ (ViewModel cả phiên). Unit test 58/58;
  GUI Sandbox Đặt hàng 36/36 (chạy 3 lần), giữ bộ lọc 16/16, báo cáo 32/32 (2026-10-13)
- [x] Sao chép đơn (khách quen đặt lặp lại): chuột phải thẻ đơn (Đặt hàng / Chi tiết / Theo món ăn, cả Shift+F10) hoặc
  nút "Sao chép đơn" trong form sửa → form Thêm đặt hàng điền sẵn khách, món + số lượng, món tự do, giảm giá, ghi chú;
  giao hôm nay (giữ giờ giao gốc), Đã lên đơn, chưa thanh toán, giá hiện tại (báo ở đầu form khi giá đổi; món không còn →
  món tự do); chưa lưu đến khi bấm Lưu, Lưu về thẳng danh sách. Unit test 61/61; GUI Sandbox `meron_copy.ps1` 21/21 +
  Đặt hàng 36/36 (2026-10-13)
- [x] Sao chép đơn: giữ nguyên ngày giờ giao của đơn gốc (trước: giao hôm nay); đơn gốc không có ngày giao → hôm nay
  (2026-10-14)
- [x] Sửa lỗi ô chọn khách (lọc khách ở Đặt hàng / Theo đơn hàng, form đơn): gõ tên rồi bấm chuột vào gợi ý thì tên lên ô
  nhưng danh sách không đóng, phải bấm lần 2 → đóng danh sách + bỏ gợi ý cũ sau khi chọn. GUI Sandbox `meron_suggest.ps1`
  (gõ phím thật + bấm chuột) 11/11; Đặt hàng 36/36, Sao chép 19/19, giữ bộ lọc 16/16, báo cáo 32/32 (2026-10-14)
- [x] Sửa lỗi rê chuột vào dòng món trong form đơn hiện 1 tooltip trống (tooltip giải thích dòng bị khoá trả chuỗi rỗng
  với dòng thường → nay không có tooltip; dòng khoá vẫn giải thích). GUI Sandbox `meron_tooltip.ps1` 3/3 (2026-10-14)
- [x] Form đơn + form phiếu nhập: Tổng (và Thành tiền, Tổng số lượng) đổi ngay lúc đang gõ Số lượng / Giảm giá / Đơn giá món
  tự do / Giá tiền (trước: chỉ đổi khi rời ô); số tiền canh phải, số lượng canh giữa; ô món tự do thẳng hàng với ô món, ô
  tên món tự do / tên hàng / Ghi chú cùng cỡ chữ với các ô khác. GUI Sandbox `meron_live.ps1` 7/7 (chạy 3 lần); Đặt hàng
  36/36, Sao chép 19/19, ô chọn khách 11/11, tooltip 4/4, giữ bộ lọc 16/16, báo cáo 32/32 (2026-10-14)
- [x] Phím tắt (mục "Phím tắt" mới trong F1 + README): Ctrl+F ô tìm / lọc khách; Ctrl+N thêm ở mọi trang danh sách (thêm
  Khách hàng, Món ăn, Danh mục, Địa chỉ); Ctrl+1…4 tab trạng thái (Đặt hàng, Theo đơn hàng); Ctrl+D khoảng ngày nhanh (Đặt
  hàng, Mua hàng, 4 trang Thống kê); form: Ctrl+Shift+N lưu + mở đơn mới cùng ngày giao, Ctrl+M thêm món / thêm hàng, ↑ / ↓
  trong ô Số lượng, Ctrl+Shift+C sao chép đơn, Esc quay lại (đang mở gợi ý / lịch / menu thì Esc đóng cái đó trước). Không
  hiện tooltip phím tắt, bỏ qua khi đang mở hộp thoại. GUI Sandbox `meron_keys.ps1` (phím thật) 35/35; live 7/7, Đặt
  hàng 36/36, Sao chép 19/19, ô chọn khách 11/11, tooltip 4/4, giữ bộ lọc 16/16, báo cáo 32/32 (2026-10-14)
- [x] Ô ngày mới `DateBox` thay CalendarDatePicker (Từ / Đến ngày mọi trang, Ngày giao, Ngày thanh toán, Ngày nhập): gõ thẳng
  dd/MM/yyyy + gõ tắt (14/10, 14, 141026), gõ sai trả lại ngày cũ, ↑ / ↓ ±1 ngày, Alt+↓ / F4 mở lịch; lịch tiếng Việt (Tháng
  Mười 2026, T2…CN, tuần từ thứ Hai) + nút Hôm nay + Xoá ngày (ô không bắt buộc). Unit test 86/86 (thêm 25 DateInput); GUI
  Sandbox `meron_date.ps1` 18/18; phím tắt 35/35, live 7/7, Đặt hàng 36/36, Sao chép 19/19, ô chọn khách 11/11, tooltip
  4/4, giữ bộ lọc 16/16, báo cáo 32/32 (2026-10-14)
- [x] Trang mới "Khách lâu không đặt" (Thống kê): khách đã đặt ≥ 2 đơn mà đơn gần nhất (ngày giao, bỏ đơn Huỷ) cách hôm nay
  ≥ 30 ngày (chọn nhanh 14 / 30 / 60 / 90, gõ số); lần cuối, thói quen (TB ngày giữa các lần đặt, cần ≥ 3 ngày đặt; nhãn cam
  khi nghỉ ≥ 2 lần thói quen), số đơn + tiền, 3 món hay đặt; sắp xếp, tìm (Ctrl+F); nút Xem đơn, Đặt lại (chép đơn gần nhất,
  giao hôm nay), Tin nhắn (chép câu hỏi thăm cho Zalo), chép SĐT. Unit test 92/92; GUI Sandbox `meron_lapsed.ps1` 12/12 (dữ
  liệu thật: 46 khách); các bộ khác đạt hết (2026-10-14)
- [ ] Để sau: Khách lâu không đặt - ghi "đã liên hệ" (lưu riêng, không mất khi nhập backup); Chụp ảnh danh sách
- [x] Đăng nhập Google + Xuất lên Google Drive (trang Xuất / Xoá dữ liệu): OAuth Desktop app + PKCE, loopback 127.0.0.1,
  quyền drive.file, refresh token trong Windows Credential Manager; xuất TSV rồi tải lên thư mục yyyyMMdd_HHmmss trong folder
  đã chọn hoặc folder riêng "MeRon backup". File client_secret_….json không commit (.gitignore). Unit test 106/106 (14 mới,
  có đăng nhập giả lập qua cổng loopback); GUI Sandbox `meron_google.ps1` 9/9 (không mạng: tới bước chờ trình duyệt + huỷ),
  export 15/15, các bộ khác đạt (2026-10-14)
- [x] Sửa lỗi "Google Drive báo lỗi (HTTP 403): Request had insufficient authentication scopes": trang đồng ý của Google cho
  bỏ tick ô quyền Drive → đăng nhập kiểm tra quyền được cấp, thiếu thì thu hồi + báo cách tick; phiên cũ thiếu quyền khi upload
  thì tự đăng xuất + báo đăng nhập lại. Trang trình duyệt chỉ báo sau khi đã đổi mã + kiểm tra quyền (trước: báo "Đã đăng
  nhập" dù app từ chối); log ghi các quyền Google cấp. Unit test 107/107; GUI Sandbox Google 9/9 (2026-10-14)
- [ ] Người dùng thử tay: Đăng nhập Google thật, Xuất lên Google Drive (để trống ô Folder, rồi thử dán link folder điện
  thoại), Đăng xuất / mở lại app vẫn nhớ đăng nhập
- [ ] Người dùng thử tay Sao chép đơn
- [x] Giao diện mới (mẫu thử trong Sandbox, người dùng chọn): màu chủ đạo cam `#E8590C` thay màu nhấn Windows; thẻ đơn bo
  góc + vạch màu trạng thái bên trái + nhãn tròn, Đã thanh toán nền xanh nhạt (mức "xanh đậm vừa"), Đã lên đơn nền trắng, Huỷ
  xám mờ; Đặt hàng: tiêu đề to + nhãn "N đơn · Tổng X"; Theo đơn hàng: 4 ô số liệu có icon (thêm TB mỗi đơn), ô trạng thái
  có thanh % số đơn, bảng món có thanh so với món bán nhiều nhất. Cập nhật F1, README. Unit test 107/107 (2026-10-15)
- [x] Giao diện mới đợt 2 (mẫu thử trong Sandbox, người dùng duyệt): Mua hàng (thẻ phiếu vạch xanh dương = chi, nhãn "N phiếu ·
  Tổng X" xanh dương, trống thì chữ xám); Theo món ăn (3 ô: Tổng số món / Tổng thành tiền / Số món khác nhau, bảng có thanh);
  Tổng hợp (3 ô Bán cam / Mua xanh dương / Chênh lệch xanh lá khi lãi - đỏ khi lỗ, 2 bảng có thanh); Khách hàng (ô tròn chữ
  cái đầu bỏ qua số phòng, địa chỉ thành nhãn), Món ăn (giá cam, danh mục nhãn xanh dương), Danh mục món ăn, Địa chỉ (mã nhãn
  cam) - bảng trong khung bo góc, số mục nhãn tròn. Cửa sổ F1 giữ nguyên (người dùng chọn). Cập nhật F1, README. Ảnh trước /
  sau ở `Pictures\MeRon giao dien mau 2026-10-15\5_dot2_cac_trang_con_lai` (2026-10-15)
- [x] Giao diện mới đợt 3 (mẫu thử trong Sandbox, người dùng duyệt): Khách hàng tiềm năng (hạng 1–3 vàng / bạc / đồng, ô tròn
  chữ cái đầu, thanh tỷ lệ tiền); Khách lâu không đặt (ô số ngày to - cam khi nghỉ quá thói quen); Nhập / Xuất (khung có
  icon, Xoá toàn bộ khung đỏ, bảng xem trước bo góc); form đơn 2 khung + nhãn trạng thái tròn; form phiếu nhập 1 khung, Tổng
  xanh dương. Ảnh trước / sau ở `Pictures\MeRon giao dien mau 2026-10-15\6_dot3_khach_nhap_xuat_form`. Unit test 112/112; GUI Sandbox 18 bộ
  đạt hết (Đặt hàng 36/36, báo cáo 33/33, Khách lâu không đặt 12/12, Sao chép 19/19, cảnh báo chưa xuất 12/12, tổng quát 37/37...) (2026-10-15)
- [x] Cảnh báo trước khi nhập đè mất phần sửa trên máy tính: trigger SQLite trên 8 bảng đếm dòng thêm / sửa / xoá (tắt trong
  lúc nhập); trang Nhập hiện khung vàng "Có thay đổi trên máy tính chưa xuất" (số dòng, từ lúc nào) + nút Mở trang Xuất; hộp
  xác nhận đổi tiêu đề + nút "Vẫn nhập, bỏ thay đổi" (chọn sẵn Huỷ); xuất TSV / Drive, nhập, xoá toàn bộ → về 0. Database
  cũ bắt đầu đếm từ lần mở app đầu tiên sau khi cập nhật. Unit test 112/112; GUI Sandbox cảnh báo 12/12, xuất 15/15, báo
  cáo 33/33, Đặt hàng 36/36, tổng quát 37/37, trang Nhập 13/13 (2026-10-15)
- [ ] Thêm đơn (nút Thêm, Ctrl+N, Ctrl+Shift+N, Sao chép đơn): mở form là con trỏ ở sẵn ô Khách hàng, ô trống thì hiện luôn
  danh sách khách để chọn; sửa đơn thì không. Cập nhật F1, README (2026-10-16)
- [ ] Form đơn: chọn món (bấm gợi ý / Enter) → con trỏ sang ô Số lượng cùng dòng; Thêm món tự do → con trỏ ở ô Tên, Enter
  → ô Đơn giá; vào ô số thì số cũ bôi đen sẵn để gõ đè. Cập nhật F1, README (2026-10-16)
- [ ] Trang Cài đặt (cuối menu): ẩn / hiện từng mục menu trái bằng ô tích theo nhóm, nhóm ẩn hết thì ẩn tiêu đề, Hiện tất
  cả; Đặt hàng luôn hiện; lưu settings.json cạnh database (nhập backup không mất). Cập nhật F1, README (2026-10-16)
- [x] Thẻ đơn: số Tổng nhỏ lại (17 → 14, bằng dòng món), giữ màu cam + đậm (2026-10-16)
- [ ] Trang **Thông tin dữ liệu** (nhóm Dữ liệu): tổng quan (file, số dòng 8 bảng, khoảng ngày, dữ liệu thừa), theo năm →
  bấm xem 12 tháng, **Dọn dữ liệu cũ** (mốc trước năm nay / 1 năm / 2 năm / ngày tự chọn, xem trước, tuỳ chọn xoá khách /
  món không còn dùng; tự xuất TSV "Truoc khi don" + bản sao .db trước khi xoá; nhắc xuất sang điện thoại). Unit test
  6 mới (122/122); GUI Sandbox với backup thật 27/27 (dọn trước 01/08/2026: 924 đơn + 30 khách), tổng quát 37/37, Cài
  đặt 21/21. Cập nhật F1, README (2026-10-16) - chờ thử tay
- [ ] Thông tin dữ liệu, đợt 2: **đơn chưa thanh toán luôn giữ** khi dọn (dòng "Giữ lại N đơn" + mở Chi tiết lọc sẵn; khách
  / món của chúng cũng giữ); **Khôi phục phần đã dọn** (don-dep.json trong bộ "Truoc khi don", chỉ thêm dòng còn thiếu,
  id bị chiếm → id mới, trùng tên → nối); "Truoc khi don" giữ hết, không tự xoá; khung **Đường dẫn liên quan** (file,
  Backups, Xuất, Truoc khi don, nhập gần nhất / link Drive, tài khoản + folder Drive, nút Mở). Unit test 125/125 (khôi
  phục: đủ, 2 lần không trùng, trùng tên → nối, id bị chiếm → id mới); GUI Sandbox backup thật: đợt 2 24/24 (trước
  01/08/2026: giữ 3 đơn chưa TT 65.000 đ, xoá 921 → khôi phục đủ 2.617 đơn / 268 khách), đợt 1 27/27. Cập nhật F1,
  README (2026-10-16) - chờ thử tay
- [x] Chi tiết: tên khách chỉ hiện 1 lần ở đầu khung, các thẻ đơn trong khung bỏ tên (ngày giao lên đầu thẻ) (2026-10-16)
- [ ] Trang **Biểu đồ** (Thống kê), chỉ dữ liệu đơn hàng: 4 ô số chính so với kỳ trước, doanh thu theo ngày / tuần / tháng
  (tự chọn), số đơn theo thứ, khách mới / quay lại (cột chồng + chú thích), 10 món bán chạy; rê chuột xem chi tiết, công
  tắc Bảng số liệu; mặc định 30 ngày qua. Màu đã chạy validate_palette (sáng + tối). Unit test 135/135 (10 mới); GUI
  Sandbox backup thật 11/11 (tổng đơn các tuần = 2.616), tổng quát 37/37, Cài đặt 21/21. Cập nhật F1, README
  (2026-10-16) - chờ thử tay, xem nền tối
- [x] Ô chọn khách (form đơn, lọc Đặt hàng / Theo đơn hàng) và ô chọn món: **Tab** = chọn gợi ý đầu như Enter (trước: Tab
  chỉ nhận khi gõ đủ tên, còn lại khách trả về cũ / món báo lỗi); **↑ / ↓** tô gợi ý rồi **Enter / Tab** chọn đúng gợi ý
  đang tô (khách trùng tên cũng đúng người). Ô món: Tab chọn xong con trỏ sang Số lượng, Shift+Tab chọn rồi lùi; gõ sai +
  Tab vẫn báo lỗi. GUI Sandbox gõ phím thật 24/25 (1 ca do test đọc thứ tự UIA khi danh sách mở lên trên - app chọn
  đúng). Cập nhật F1, README (2026-10-19)
- [x] Danh sách gợi ý (ô khách / ô món) mở **lên trên** (dòng món ở thấp, cửa sổ nhỏ): WinUI đảo thứ tự và có lúc cuộn
  khuất gợi ý đầu → nay luôn cuộn tới gợi ý đầu (nằm sát ô) - đúng cái Enter / Tab sẽ chọn (`SuggestionList.cs`) (2026-10-19)
- [x] Nhập đơn liên tục bằng bàn phím: chọn khách (Enter / Tab / bấm gợi ý) → con trỏ sang nút **Thêm món**; Enter / Space
  thêm dòng → gõ món, Tab / Enter → Số lượng → gõ số, **Enter / Tab → nút Thêm món** để thêm món tiếp (Shift+Tab lùi như
  thường). GUI Sandbox gõ phím thật 25/25 (4 dòng 3,2,4,5 + lưu được), bộ Tab / ↑↓ 24/25 (ca còn lại do test đọc thứ tự
  UIA khi danh sách mở lên trên). Cảnh báo trùng đơn bằng phím: Enter / Esc = Huỷ, Tab / ← → Vẫn lưu + Enter = lưu (GUI
  7/7). F1 thêm mục "Nhập đơn chỉ bằng bàn phím" + "Chọn trong danh sách gợi ý" (Phím tắt). Cập nhật F1, README (2026-10-19)
- [x] Form thêm đơn: 2 nút mới ở cuối trang + phím tắt - **Lưu và thêm mới** (Ctrl+Shift+N, có từ trước: đơn mới trống,
  cùng ngày giao) và **Lưu và chép cho khách khác** (Ctrl+Shift+K: đơn mới giống đơn vừa lưu - món, số lượng, giảm giá,
  ngày giao, ghi chú, đã thanh toán trước - bỏ trống khách, con trỏ ở ô Khách hàng). Form sửa không hiện 2 nút (phím vẫn
  dùng được). GUI Sandbox 18/19 (1 ca do dữ liệu test: gõ "thuy" ra lại đúng khách cũ). Cập nhật F1, README (2026-10-19)
- [x] Form thêm đơn: dòng **Lần trước** dưới ô Khách hàng - chọn khách xong hiện đơn gần nhất (theo ngày giao, không tính
  Huỷ): "Lần trước (12/10): 2 Bánh bao, 1 Chè · 34.000 đ" (tối đa 4 món, +N món); **Chép vào đơn / Ctrl+L**: chép món như
  Sao chép đơn (giá hiện tại, món không còn → món tự do, báo ở đầu form), giảm giá / ghi chú chỉ khi ô trống, đã có món thì
  hỏi Thay; xong con trỏ ở nút Thêm món. Form sửa không hiện. Unit test 137/137 (2 mới); GUI Sandbox 11/12 (1 ca do test
  không đọc ô món tự do - ảnh chụp xác nhận đủ 2 dòng, lưu xong Lần trước hiện đúng). Cập nhật F1, README (2026-10-19)
- [x] Form đơn - ô chọn món: bấm 1 lần vào gợi ý (vd "Cháo dưỡng nhan") mà danh sách không đóng, phải bấm lần 2 (người dùng
  báo 2026-10-23, có ảnh). Sửa như ô khách hôm 2026-10-14: `ProductSuggest.CloseList` - đóng thêm 1 lần sau 1 nhịp và bỏ
  gợi ý cũ (gõ tiếp thì nạp lại) cho cả bấm chuột, Enter và Tab. Sandbox CHƯA tái hiện được lỗi trên bản cũ (gõ phím ảo, gõ
  Unicode kiểu Unikey "Cháo", bấm gợi ý thứ 2, dòng 2 trùng món đều đóng ngay); bản mới đạt 13/13 + 11/11 (bấm chuột, Tab,
  gõ lại → gợi ý hiện lại). Unit test 137/137
- [ ] Thử tay: thêm đơn, gõ món như thường ngày rồi bấm 1 lần vào gợi ý → danh sách phải đóng ngay (nếu còn lỗi: ghi lại
  gõ chữ gì, có dùng Unikey / EVKey không, chuột hay touchpad)
- [x] **Công nợ** ⭐ (menu Bán hàng, 2026-10-23): đơn Đã lên đơn đã tới ngày giao gom theo khách - tổng nợ, số đơn, đơn cũ
  nhất bao nhiêu ngày (cam khi ≥ 30), dòng tổng số khách · đơn · tổng nợ; sắp xếp nợ nhiều / nợ lâu, tìm, tuỳ chọn tính cả đơn
  giao sau hôm nay. Mỗi khách: **Ảnh hoá đơn** (1 bấm → Chi tiết các đơn đang nợ, có tiêu đề, tự chụp ảnh vào clipboard +
  PNG), **Thanh toán hết** (hỏi lại, 1 lần ghi), tin nhắn nhắc thanh toán, chép SĐT. Cập nhật F1, README, MOBILE_TODO 33. Unit
  test 141/141 (4 mới); GUI Sandbox 18/18 trên bản sao database thật (113 khách / 330 đơn / 12.996.000 đ; ảnh hoá đơn 9 đơn đúng)
- [x] Thanh toán toàn bộ (Chi tiết) và Thanh toán hết (Công nợ) ghi thêm **ngày thanh toán = lúc bấm** (trước chỉ đổi trạng
  thái, ngày để trống - như điện thoại); đơn đã thanh toán từ trước giữ ngày cũ (người dùng chọn 2026-10-23). Unit test 141/141
- [x] Người dùng xem trang Công nợ (ảnh 2026-10-23): giao diện ổn; góp ý → nút **"Ảnh hoá đơn" đổi thành "Chi tiết"** (chỉ mở
  màn Chi tiết các đơn đang nợ, vẫn có dòng tiêu đề trong ảnh, không tự chụp - Chụp ảnh ở đó) vì tự chụp mỗi lần bấm sinh nhiều
  ảnh; **tự dọn ảnh chụp cũ**: Cài đặt → khung Ảnh chụp "Tự xoá ảnh cũ hơn N ngày" (mặc định 30, 0 = giữ hết, lưu
  settings.json), mỗi lần mở app đưa ảnh MeRon (chi_tiet_don_hang_… / hoa_don_cong_no_… trong Pictures\MeRon) cũ hơn N ngày vào
  Thùng rác, ảnh khác giữ nguyên; nút Dọn ngay, Mở thư mục ảnh, đếm số ảnh (`Core\CaptureFiles.cs`). Cập nhật F1, README,
  MOBILE_TODO. Unit test 145/145 (4 mới); GUI Sandbox 16/16
- [ ] Thử tay: gửi thử 1 ảnh (Công nợ → Chi tiết → Chụp ảnh) qua Zalo
- [x] Khoảng ngày Từ – Đến: đổi Từ ngày mà Từ > Đến → **Đến ngày = Từ ngày**; đổi Đến ngày mà Đến < Từ → **Từ ngày lùi
  theo = Đến ngày** (người dùng chọn) (Đặt hàng, Mua hàng, 4 báo cáo, Biểu đồ; ô trống thì không ép; chỉ tải lại 1 lần).
  Cập nhật F1, README. Unit test 146/146 (1 mới); GUI Sandbox 16/16 (gõ ngày + phím ↑ / ↓ thật, trang Đặt hàng + Mua hàng)
  (2026-10-27)
- [x] Ô **Giá bán** (Thêm / sửa món ăn) bỏ khung nút ▲▼ bật ra cạnh ô khi bấm vào (NumberBox Compact → Hidden, như mọi ô số
  khác - rà cả module chỉ còn chỗ này); ↑ / ↓ vẫn ±1.000. GUI Sandbox 5/5 (2026-10-27)
- [x] Thao tác nhanh (người dùng chọn 1 + 3 trong danh sách đề xuất 2026-10-27):
  **Chuột phải thẻ đơn** (Đặt hàng / Chi tiết / Theo món ăn): Đã thanh toán, Giao hôm nay / ngày mai (giữ giờ giao), Huỷ đơn
  (hỏi lại) - không mở form, danh sách tự tải lại; **Thêm khách mới ngay trong form đơn** ("＋ Thêm khách mới" cuối gợi ý /
  Enter khi không khớp → hộp thoại điền sẵn tên, lưu xong chọn luôn, đơn đang nhập giữ nguyên). Cập nhật F1, README. Unit
  test 147/147 (1 mới); GUI Sandbox 23/23 (bản sao database thật; chuột phải thật)
- [ ] Đề xuất còn lại (2026-10-27): ô món ưu tiên món khách hay đặt; dán tin Zalo → đơn nháp;
  danh sách giao hàng theo khu + phiếu chuẩn bị; so cùng kỳ năm trước (Biểu đồ); ~~món tăng / giảm; món theo thứ~~ (xong
  2026-11-13, xem dưới); doanh thu theo khu; ~~công nợ theo tuổi nợ~~ (xong 2026-11-13, xem dưới)
- [x] Công nợ theo tuổi nợ (người dùng chốt 4 đề xuất 2026-11-13): hàng ô đầu trang Công nợ, mỗi đơn chưa thanh toán vào 1
  nhóm theo số ngày từ ngày giao (tiền, số đơn, số khách; nhóm lâu nhất tô cam); bấm ô = lọc khách có nợ trong nhóm; ô **Mốc
  ngày** người dùng gõ (mặc định 7, 30; tối đa 5 mốc; sai thì báo đỏ, giữ mốc cũ; nhớ trong settings.json; nút Mặc định);
  ô Chưa tới ngày giao khi tích đơn đặt trước; ô ngày trên thẻ khách cam khi quá mốc lớn nhất (thay số 30 cố định).
  Cập nhật F1, README. Unit test 268/268; GUI Sandbox (UIA) 23/23 (2026-11-13)
- [ ] Người dùng thử tay Công nợ theo tuổi nợ trên dữ liệu thật (đổi mốc, bấm lọc từng ô)
- [x] **Lịch sử chỉnh sửa** (người dùng hỏi 2026-11-16, mục đích chính: khôi phục đơn xoá / sửa nhầm): trang mới nhóm Dữ liệu;
  mọi thao tác ghi đơn qua `OrderRepository` (thêm, sửa, huỷ, xoá, thanh toán / Thanh toán toàn bộ / hết, đổi ngày giao, sửa
  hàng loạt + Hoàn tác, Nhập đơn hàng loạt + Hoàn tác lô) lưu đơn trước / sau vào file riêng `me_ron_history.db` (nhập backup /
  Xoá toàn bộ không mất); mỗi dòng: nhãn Xoá / Sửa / Thêm, thao tác, khách, đơn, từng thay đổi (2 → 5, + món, Tổng…); lọc
  ngày sửa / loại / khách, mã đơn; **Khôi phục** 1 đơn hoặc **cả lô** (cảnh báo đơn đã sửa tiếp, mã đơn là đơn khác → thêm
  thành đơn mới, khách không còn; lần khôi phục cũng ghi lịch sử); Mở đơn; nút Nhật ký ứng dụng (mở thư mục Logs). Cài đặt:
  giữ lịch sử N ngày (mặc định 90, 0 = giữ hết, Dọn ngay). Câu hỏi xoá đơn bỏ "Không hoàn tác được". Chỉ đơn hàng (khách / món
  / phiếu nhập chưa ghi). Cập nhật F1, README. Unit test 276/276; GUI Sandbox (UIA) 25/25 (2026-11-16)
- [ ] Người dùng thử tay Lịch sử chỉnh sửa trên dữ liệu thật (xoá / sửa nhầm 1 đơn rồi Khôi phục; Thanh toán toàn bộ rồi Khôi phục cả lô)
- [x] Lịch sử chỉnh sửa - **phân trang** (người dùng 2026-11-23: danh sách dài cuộn lag, không có phân trang): 100 dòng / trang,
  nút Trang trước / Trang sau + "Trang 2/50 · dòng 101–200" cố định dưới danh sách (ẩn khi ≤ 100 dòng); đọc file lịch sử 1 lần,
  lọc loại / ô tìm / chuyển trang dùng lại dữ liệu đã đọc (gõ tìm 177–447 ms → 24–34 ms với 5.000 dòng); đổi lọc về trang 1, vào
  lại trang giữ trang; "các thay đổi" tính 1 lần mỗi dòng. Cập nhật F1, README. Unit test 317/317; GUI Sandbox 10/10 (2026-11-23)
- [ ] Lịch sử chỉnh sửa - **app tự đóng đột ngột** (người dùng báo 2026-11-23): chưa tái hiện được trong Sandbox với 5.000 dòng
  giả (cuộn 3.000 nấc, gõ tìm, vào lại trang - app vẫn sống, ~300 MB). Cần log máy bị lỗi: `Logs\meron-<ngày>.log` cạnh
  MeRon.exe + Event Viewer → Windows Logs → Application (Error, nguồn .NET Runtime / Application Error, MeRon.exe)
- [x] Thông báo gọn (người dùng 2026-11-16, chọn cách b): khung vàng "Chưa xuất sang điện thoại" ở trang Đặt hàng (~200 px,
  4 dòng) thu thành **1 dòng** dưới bộ lọc (~37 px): "N dòng thay đổi chưa xuất (từ dd/MM HH:mm) · nhập backup sẽ đè mất"
  (`UnsyncedEdits.ShortText`), câu đầy đủ ở tooltip; nút Xuất lên Google Drive + Xuất… (mở trang Xuất) + ✕; xuất xong dòng
  xanh "Đã xuất" / lỗi đỏ "Chưa xuất được". Ảnh trước / sau đã duyệt. Unit test 277/277; GUI Sandbox (UIA) 7/7 (2026-11-16)
- [x] Nhập đơn hàng loạt (người dùng 2026-11-16): thông báo xanh ("Đã lưu 1 đơn…") **tự đóng sau 8 giây** (rê chuột vào thì
  giữ); mỗi thẻ có **nút xoá** dạng icon (thùng rác đỏ, góc dưới phải) bỏ dòng khỏi ô chữ, thông báo có Hoàn tác (trả chữ + ghim).
  Unit test 277/277; GUI Sandbox (UIA) 17/17 (2026-11-16)
- [x] Nhập đơn hàng loạt - **Giảm giá** (người dùng 2026-11-19: popup Sửa đơn chưa có Giảm giá): dòng chữ có cột `giảm 10k`
  (cũng hiểu `giảm giá 10.000`, `gg 10k`, `-10k`, ghi lẫn trong phần món từ 1.000đ); popup Sửa đơn có ô Giảm giá + Tạm tính / Tổng,
  Áp dụng ghi cột `giảm …`; thẻ hiện tổng đã trừ "(giảm …)"; Lưu tạo đơn kèm Giảm giá; giảm ≥ tiền hàng thì cảnh báo; chọn khách /
  món trên thẻ giữ cột giảm; câu lệnh Chép cho Claude có thêm cột giảm. Unit test 300/300; GUI Sandbox (UIA) 10/12 - 2 lượt script
  tìm chữ thiếu " đ", ảnh + DB đã lưu đúng (giảm 10.000 / 2.000, tổng 35.000 / 28.000) (2026-11-19)
- [ ] Cập nhật hướng dẫn của Project "MeRon – đọc sổ đơn" trên claude.ai thêm cột `giảm …` (app chỉ đổi câu lệnh Chép ở nút ▾)
- [x] **Gõ giá theo nghìn** (người dùng 2026-11-20: nhập giá < 1000, trừ 0 và 1, thì tự nhân 1000; không áp số lẻ): ô Đơn giá món
  tự do + Giảm giá (form đơn, popup Sửa đơn ở Nhập đơn hàng loạt), Giá bán (Món ăn): gõ 2–999 rời ô / Enter → × 1000, Tổng tạm
  tính lúc gõ cũng vậy; đơn cũ giá 500đ mở ra rời ô vẫn 500; ô Giá tiền Mua hàng không đổi. Nhập đơn hàng loạt: cột `| 45` = 45.000,
  `| giảm 10` = 10.000 (giá cuối tên món vẫn cần `k`). Unit test 316/316; GUI Sandbox (UIA) 16/18 - 2 bước gõ phím thật
  không vào được do cửa sổ Sandbox không ở trên cùng; lượt đầu các bước đó đạt (gõ 30 + Tab → 30.000, Tổng tạm tính 30.000) (2026-11-20)
- [x] **Cuộn tới cuối danh sách bị giật** (người dùng 2026-11-20: danh sách đơn nhảy lên vài đơn rồi nhảy xuống): ItemsRepeater chỉ
  dựng thẻ quanh chỗ đang xem, thẻ cao thấp khác nhau → chiều cao ước lượng đổi mỗi nấc chuột. Đặt `VerticalCacheLength="40"` cho
  8 danh sách thẻ (Đặt hàng, Mua hàng, Công nợ, Lịch sử, Nhập đơn hàng loạt, Khách lâu không đặt, Khách hàng tiềm năng, Theo món
  ăn). Sandbox với bản sao dữ liệu thật (27 đơn 13–16/11): trước 8 lần nhảy ~20 px ở cuối, sau 0 (2026-11-20)
- [x] Công nợ (người dùng 2026-11-16): (1) Chi tiết của khách → sửa đơn → quay lại thì tiêu đề "khách · Tổng" tính lại (trước
  giữ tổng cũ); (2) **Hoàn tác** thanh toán trên thông báo xanh sau Thanh toán hết (Công nợ) / Thanh toán toàn bộ (Chi tiết) -
  lỡ thanh toán nhầm khách: đơn trả về Đã lên đơn + ngày thanh toán cũ, đơn đã sửa sau đó giữ nguyên.
  Unit test 278/278; GUI Sandbox (UIA) 14/15 - 1 lượt sai kỳ vọng của script (hết đơn thì màn Chi tiết ẩn dòng tiêu đề), app đúng (2026-11-16)
- [x] Ô ngày (DateBox, mọi trang MeRon) khi có focus bị che chữ ("/11/2026"): nút ✕ xoá chữ của TextBox hiện ra nằm dưới nút
  lịch, chiếm ~30 px → bỏ nút ✕ (Xoá ngày đã có trong lịch). Ảnh trước / sau Sandbox 2/2 (2026-11-16)
- [x] Công nợ: ô tuổi nợ đang lọc - bấm xong (chuột còn trên ô) không thấy viền cam vì trạng thái rê chuột của Button thay
  viền bằng màu xám → viền cam vẽ bằng Border đè lên nút (không bắt chuột). Ảnh trước / sau Sandbox 4/4 (2026-11-16)
- [x] Tự sao lưu database (người dùng 2026-11-16; bản hằng ngày + trước Nhập đã có từ 11-10): Cài đặt → khung **Sao lưu tự
  động**: số bản hằng ngày giữ lại đổi được (mặc định 14, 1 – 365, giảm thì xoá ngay bản thừa); danh sách mọi bản trong Backups
  (thời gian, loại, số đơn / khách, dung lượng) + nút **Khôi phục** (hỏi lại, chép dữ liệu hiện tại ra bản "Trước khi lấy lại
  bản sao" rồi thay, MeRon tự mở lại). Unit test 280/280; GUI Sandbox (UIA) 13/13 (2026-11-16)
  + 2 ô tích (mặc định bật): **Tự sao lưu mỗi ngày** và **Tự sao lưu khi thao tác** (trước Nhập / Xoá toàn bộ / Dọn); tắt thì
  không chép bản mới, bản cũ giữ; Khôi phục bản sao vẫn luôn chép bản "trước khi lấy lại". Câu "luôn có bản sao" ở trang Nhập /
  Xuất / Thông tin dữ liệu + F1 sửa thành "nếu bật". Unit test 280/280; GUI Sandbox (UIA) 7/7 (2026-11-16)
- [x] **Đơn cần xác nhận** (người dùng 2026-11-16: món tự do chưa rõ giá nhập tạm 1đ; vợ ghi "Nhung" chưa rõ Nhung nào; không
  muốn thêm khách tạm mỗi lần): dấu `[Cần xác nhận: lý do]` đầu ô Ghi chú (không thêm cột, tương thích điện thoại) + tự tính khi
  món ≤ 1đ / khách chung "Chưa rõ khách" (app tự tạo 1 lần). Form đơn: nút Chưa rõ khách, ô tích Cần xác nhận + lý do, dòng cam
  món chưa có giá. Nhập đơn hàng loạt: nút Chưa rõ khách trên thẻ. Thẻ đơn: nhãn cam; chuột phải Chọn khách đúng… (gợi ý theo
  chữ đã ghi, ＋ Thêm khách mới) / Đã xác nhận. Đặt hàng: nút lọc Cần xác nhận (n) mọi ngày. Công nợ: ⚠ n đơn cần xác nhận,
  hỏi lại khi chép tin nhắn; khách chung nằm cuối, không nhắc nợ. Chi tiết: hỏi lại khi Chụp ảnh, nhãn không vào ảnh. F1 mục
  riêng "Đơn cần xác nhận". Unit test 284/284; GUI Sandbox (UIA) 17/17 (2026-11-16)
- [ ] Người dùng thử tay Đơn cần xác nhận trên dữ liệu thật (chưa rõ khách ở form + Nhập hàng loạt, món 1đ, Chọn khách đúng)
- [ ] Ô lọc khách ở Đặt hàng tìm cả trong ghi chú (đã gợi ý, chưa làm - ô hiện chọn 1 khách, cần đổi cách lọc)
- [ ] Đề xuất cải tiến MeRon (2026-11-16, chờ người dùng chọn; khuyên làm theo thứ tự): Phiếu chuẩn bị theo ngày giao (tổng số
  lượng từng món + danh sách giao theo toà / khu, chụp ảnh gửi Zalo); Nhập đơn hàng loạt nhiều ngày 1 lần dán; sao chép nhiều
  đơn sang ngày khác. Nhỏ: Hoàn tác "Đã thanh toán" 1 đơn; tự sao lưu khi qua ngày mới lúc app vẫn mở; Khách lâu không đặt
  "đã liên hệ"; áp giá mới cho đơn chưa thanh toán; doanh thu theo khu; so cùng kỳ năm trước
- [x] (đã publish 2026-11-23) Publish MeRon vào `Application\` (bản đang dùng 2026-11-18, chưa có Giảm giá ở Nhập đơn hàng loạt) - các việc 11-16 → 11-19 đã commit
- [x] **Chuông Thông báo** ở chân menu trái (người dùng 2026-11-16 chọn cách B; bỏ khung nhắc xuất ở Đặt hàng; có dòng sao lưu):
  số cam = việc đang chờ; khung liệt kê n đơn cần xác nhận (chưa rõ khách / chưa có giá / tự đánh dấu) → Xem các đơn (mở Đặt
  hàng, lọc Cần xác nhận bật sẵn); Chưa xuất sang điện thoại → Xuất lên Google Drive ngay trong khung; Sao lưu gần nhất (thành
  việc chờ khi chưa có / quá 3 ngày) → Mở Cài đặt sao lưu. `Core\Notices.cs`. Sửa kèm: `SelectMenu` tìm cả mục ở chân menu
  (Cài đặt). F1 mục Thông báo. Unit test 286/286; GUI Sandbox (UIA) 11/11 (2026-11-16) - để sau, khi có thêm loại nhắc khác (vd tự sao lưu lên Google)
- [x] Thống kê theo món ăn (người dùng chốt 4 đề xuất 2026-11-13): cột **So với kỳ trước** ▲▼ % theo số lượng (kỳ trước =
  cùng số ngày liền trước, như Biểu đồ; "mới" = kỳ trước chưa bán; món kỳ trước có mà kỳ này không bán nữa nối cuối bảng, mờ,
  ▼ 100%; Mọi ngày thì không có cột; các trang khác dùng chung bảng không đổi) + bảng **Theo thứ trong tuần** món × T2…CN
  (trung bình mỗi ngày = tổng ÷ số lần thứ đó có trong khoảng, nền cam đậm theo thứ bán nhiều nhất của món, in đậm thứ đó;
  khoảng dưới 1 tuần thì nhắc chọn 4–8 tuần). Cập nhật F1, README. Unit test 263/263; GUI Sandbox (UIA) 13/13 (2026-11-13)
- [ ] Người dùng thử tay Thống kê theo món ăn (▲▼, Theo thứ trong tuần) trên dữ liệu thật, chọn 4–8 tuần
- [ ] Thử tay: chuột phải thẻ đơn ở trang Chi tiết (Sandbox chỉ chạy trang Đặt hàng)
- [x] **Nhập đơn hàng loạt - dán chữ → bảng nháp → lưu** (người dùng hỏi 2026-11-02, mẫu thật = ảnh 1 trang sổ ghi tay;
  làm 2026-11-03). Sổ viết tay: Common.Ocr không đọc được chữ viết tay, OCR offline khác không chắc → người dùng nhờ Claude
  (claude.ai / app điện thoại, gói đang có - không cần API key) chép ảnh thành chữ theo mẫu, nút **Câu lệnh cho Claude** chép
  sẵn câu lệnh. Trang mới **Nhập đơn hàng loạt** (menu Bán hàng): ô chữ tự lưu, mỗi dòng `khách | món; món | giá | CK`
  (hoặc `khách: món + món`, `3sc`, `45k`, `?` = đọc không chắc, dòng `Ngày | 29/10`); **Làm mới** (F5) ghép khách theo Tên +
  Địa chỉ (từ có số trùng nguyên từ), món theo bảng **chữ viết tắt** sửa được (mặc định sc = sữa chua, pm = phô mai, bb = bánh
  bao, pana = panacota); món lạ có giá → món tự do (45k = đơn giá); CK = Đã thanh toán (người dùng chốt). Bảng nháp: viền đỏ
  chưa lưu được / cam nên xem lại (đọc không chắc, khách đã có đơn ngày đó), ＋ Thêm khách (popup, điền sẵn tên + số căn hộ),
  ô Chọn khách / Chọn món (viết lại dòng trong ô chữ), Sửa dòng, Chỉ hiện dòng cần xem; **Lưu N đơn** (Ctrl+S) bỏ dòng đã lưu
  khỏi ô chữ; **Hoàn tác lô vừa lưu**. Code: `Core/Orders/BatchOrders.cs` (+ `CustomerForm` nhận địa chỉ điền sẵn). Cập nhật F1,
  README. Unit test 180/180 (+18 BatchOrderTests; 2 bỏ qua là test cần backup thật); GUI Sandbox 26/27 trên database thử 6 khách
  / 12 món (dòng còn lại là kiểm tra của script không thấy thẻ cuối chưa cuộn tới - ảnh cho thấy thẻ đúng): đọc 7 dòng sổ, thêm
  khách 1201, chọn món "bún", chọn khách "Hà", lọc, lưu 6 đơn (1 đã thanh toán), dán lại → báo trùng, hoàn tác, mở lại app
  vẫn còn ô chữ + chữ viết tắt
- [x] **Nhập đơn hàng loạt - So khớp với MeRon** (người dùng yêu cầu 2026-11-03): mỗi lần Làm mới, từng dòng so với đơn
  (không Huỷ) cùng ngày giao: ✓ Đã có trong MeRon (cùng khách + món + số lượng + thanh toán) / ≠ Khác đơn trong MeRon (ghi
  rõ MeRon thiếu / thừa món, số lượng sổ / MeRon, CK) - 2 loại này không tự tick (thay cảnh báo "khách đã có đơn ngày đó") /
  Chưa có trong MeRon (tick sẵn); khách 2 đơn / ngày: cặp giống hệt ghép trước. Nút **So khớp ngày dd/MM**: bảng Khác / Chỉ
  có trong sổ / Chỉ có trong MeRon (sổ không ghi) / Chưa so được / Khớp + Chép kết quả. Tóm tắt lên hàng riêng (cửa sổ hẹp
  không dồn chữ). Code `Core/Orders/BatchReconcile.cs`. Cập nhật F1, README. Unit test 183/183 (+3 so khớp); GUI Sandbox
  32/33 (dòng còn lại: script không thấy thẻ cuối chưa cuộn tới - đơn đó có trong bảng so khớp): dòng khác đơn → "MeRon
  thiếu 1 Giò; MeRon thừa 3 Sữa chua uống", dòng trùng → ✓ khớp, bảng tổng hợp Chỉ có trong MeRon (5) / Khớp (1) / Chưa so
  được (1), hoàn tác → hết "đã có trong MeRon"
- [x] **Món tự do có giá ghi kèm** (người dùng chốt 2026-11-03): "5 lạng tôm 100k" = món tự do tên "5 lạng tôm", số lượng 1,
  đơn giá 100.000 (trước tính 5 × 100.000 = 500.000); "2 phần cá | 45k" = "2 phần cá" 1 × 45.000. So khớp món tự do theo tên
  này. Unit test cập nhật; GUI Sandbox: thẻ Thảo "5 lạng tôm (món tự do 100.000 đ)", tổng 100.000
- [x] **Nhớ chữ viết tắt trên bảng nháp** (2026-11-03): chữ lạ không khớp món nào → ô chọn món có cả danh sách (trước chỉ có
  Sửa dòng); chọn món cho chữ 1 từ → hỏi "Nhớ chữ viết tắt?" → Nhớ thêm "pn = Panacota" vào bảng (chữ khớp nhiều món như
  "bún" thì không hỏi - sẽ làm sai "bún chả"). GUI Sandbox: "2 pn" → chọn Panacota → Nhớ → bảng có "pn = Panacota", dòng mới
  "1 pn" tự hiểu
- [x] **Nhắc xuất trên trang Đặt hàng** (người dùng yêu cầu 2026-11-03; ý "Nhắc sao lưu" trong `_note.txt`): còn thay đổi
  chưa xuất → khung vàng "Chưa xuất sang điện thoại" (số dòng, từ lúc nào, lần nhập backup sau sẽ đè mất) + nút Xuất lên
  Google Drive (đã đăng nhập Google: xuất + tải lên ngay tại trang, bộ đếm về 0; chưa: mở trang Xuất) + Mở trang Xuất; ✕ ẩn đến
  khi có thay đổi mới. Câu cảnh báo dùng chung với trang Nhập (`UnsyncedEdits.Describe`). Cập nhật F1, README. Unit test
  183/183; GUI Sandbox 44/44 cả lô Nhập đơn hàng loạt (nhắc hiện, nút khi chưa đăng nhập → trang Xuất, ✕ → ẩn kể cả vào lại,
  thay đổi mới → hiện lại). Chưa thử tải lên Drive thật trong Sandbox (không có mạng / tài khoản Google)
- [x] **Nhập đơn hàng loạt - nút Mở Claude ▾** (người dùng yêu cầu 2026-11-03): mở Project claude.ai "MeRon – đọc sổ đơn"
  (đã có hướng dẫn chép sổ) trên trình duyệt - gửi ảnh trang sổ, dán kết quả vào ô chữ; gộp với Câu lệnh cho Claude thành 1 nút
  tách (▾ → Chép câu lệnh mẫu) để ô Ngày giao không bị ép ở cửa sổ hẹp. Cập nhật F1, README (2026-11-03)
- [x] **Nút Mở Claude → Chép link Claude ▾** (người dùng yêu cầu 2026-11-04): không tự mở trình duyệt nữa, thân nút (và mục
  trong ▾) chỉ chép link Project vào clipboard, người dùng tự mở trình duyệt và dán link. Cập nhật F1, README. GUI Sandbox
  14/14 (không mở trình duyệt, clipboard đúng link, Chép câu lệnh mẫu vẫn chạy, ô Ngày giao đủ rộng) (2026-11-04)
- [x] Sửa lỗi Nhập đơn hàng loạt: ô Chọn khách xổ ra, chọn "w3 Ngọc" nhưng dòng vẫn báo nhiều khách khớp, ô chọn trở về trống. Nguyên nhân: so khớp bỏ từ có số rồi mới so tên, mà 228/285 khách có tên kèm số phòng / toà. Nay trùng nguyên tên được nhận trước, chọn khách ghi đúng tên khách (tên là duy nhất). Gõ đúng nguyên tên thì khỏi phải chọn. Unit test 193/193; GUI Sandbox 4/4 (bản chưa sửa rớt 2/4) (2026-11-05)
- [x] Nhập đơn hàng loạt: nút **Chọn khách** cạnh ＋ Thêm khách trên dòng không khớp khách nào (đọc sai, viết tắt): khung tìm trong toàn bộ khách, gõ tên / số điện thoại rồi chọn (Enter, Tab, bấm chuột), dòng được thay bằng khách đó, giữ món, giá, CK; Esc thì không đổi gì. Cập nhật F1, README. Unit test 194/194; GUI Sandbox 9/9 (2026-11-05)
- [x] Nhập đơn hàng loạt: nút Sửa dòng trên dòng đã sẵn sàng, hiện khi rê chuột hoặc Tab tới, thẻ không đổi cao (trước đây chỉ dòng cần xem mới có). Cập nhật F1, README. Unit test 194/194; GUI Sandbox 8/8 (2026-11-05)
- [x] Nhập đơn hàng loạt: bảng nháp tự cập nhật, hết phải bấm F5 sau khi sửa ô chữ / chữ viết tắt: dán (Ctrl+V) thì đọc ngay, gõ thì đọc sau khi ngừng gõ 0,6 giây, gõ rồi xoá về như cũ thì không đọc lại; nút Làm mới (F5) giữ nguyên. 100 dòng đọc + vẽ khoảng 25-75 ms, giữ vị trí cuộn. Ctrl+S ngay sau khi gõ thì đọc chữ mới nhất trước khi hỏi. Sửa kèm: dòng đã tự bỏ tick sửa chữ không tự tick lại; ô chữ vừa đổi mà chọn khách / món trên dòng cũ thì không ghi nhầm dòng, báo chọn lại. Cập nhật F1, README. Unit test 200/200; GUI Sandbox 15/15 (2026-11-05)
- [x] Nhập đơn hàng loạt: nút **Chọn khách** trên dòng đã khớp 1 khách, để đổi khách khi app ghép nhầm: dòng ổn hiện cùng Sửa dòng khi rê chuột hoặc Tab tới (nền đặc, ở cửa sổ hẹp nút đè lên chữ không bị lộ chữ), dòng viền cam nằm sẵn trên thẻ; giữ món, giá, CK và dòng đã bỏ tick vẫn bỏ tick. Sửa kèm: Esc đóng được khung tìm khách (trước đây khung không đóng vì ô tìm tự mở lại danh sách gợi ý). Cập nhật F1, README. Unit test 201/201; GUI Sandbox 18/18 (2026-11-05)
- [x] Nhập đơn hàng loạt: nút **Sửa đơn** trên mỗi dòng (dòng ổn hiện khi rê chuột, dòng cần sửa nằm sẵn trên thẻ): popup giống form đơn (khách, món, món tự do, số lượng, đã thanh toán, tổng tiền), Áp dụng chỉ viết lại dòng chữ, không ghi database. Sửa kèm khi đọc dòng: tên món bắt đầu bằng x (xôi, xoài) không còn bị mất chữ x, tên món có giá ở cuối ("Yến chưng 40k") không bị hiểu nhầm là giá, số lượng 4 chữ số. Cập nhật F1, README. Unit test 217/217; GUI Sandbox 48/48 (2026-11-06)
- [ ] Người dùng thử tay popup Sửa đơn với dữ liệu thật
- [ ] Người dùng xác nhận: "lá" là món gì (chữ viết tắt)
- [ ] Nhập đơn hàng loạt từ Excel / CSV (đề xuất cũ 2026-11-02) - làm khi có file mẫu
- [x] Công nợ → Chi tiết: dòng tiêu đề trong ảnh chụp bỏ chữ "Đơn chưa thanh toán" và "tính đến ngày", chỉ còn "tên khách ·
  Tổng ..." (người dùng: ảnh trông hơi kỳ, công nợ thì chắc chắn là chưa thanh toán). Cập nhật F1, README. Unit test 217/217 (2026-11-09)
- [x] Lỗi người dùng báo 2026-11-09 + 2026-11-11: Nhập đơn hàng loạt, chọn khách / món ở ô Chọn khách / Chọn món trên thẻ
  (vd "Nhung Lê | 1 xôi gạo lứt; 1 bún? chay": chọn Nhung Lê W3 → xôi/khoai luộc → bún; "1505 Tâm Bầu? | 5 nếp cẩm; 9 flan"
  → Sữa chua hũ) thì app tắt: COMException 0x80070490 "Element not found" / 0x80004005 "Unspecified error". Nguyên nhân: viết
  lại dòng ngay trong SelectionChanged → `Refresh` → `Rows.Clear()` xoá chính ô đang đóng danh sách / trả tiêu điểm. Sửa:
  `AfterComboClosed` đợi DropDownClosed rồi viết lại ở lượt sau (DispatcherQueue Low); nút Chọn khách (khung tìm) cũng vậy.
  Unit test 237/237; GUI Sandbox (UIA) 4 lần chọn liên tiếp viết lại đúng, app không tắt. Chưa tái hiện được cú sập bằng chuột
  trong Sandbox (chuột giả lập không tới app khi cửa sổ Sandbox không ở trước) (2026-11-12)
- [ ] Thử tay trên máy thật bản mới: chọn liên tiếp khách + nhiều món trên cùng 1 thẻ bằng chuột (đúng các bước lỗi ở trên)
- [x] Ô Chọn khách: chọn "Nhung Lê (W3)" nhưng dòng chữ chỉ ghi "Nhung Lê" → vẫn khớp 2 khách trùng tên, chọn không có tác dụng
  (thấy khi thử 2026-11-12). Sửa cùng mục Ghim bên dưới: khách trùng tên thì dòng ghi kèm địa chỉ ("Nhung Lê W3") + ghim theo id (2026-11-13)
- [x] **Nhập đơn hàng loạt - Ghim lựa chọn** (người dùng chốt 2026-11-13): khách / món chọn trong popup Sửa đơn, ô Chọn khách /
  Chọn món, nút Chọn khách được ghim vào dòng (khách theo id, món theo id hoặc món tự do) - đọc lại / áp dụng dòng khác / tắt mở
  app không bị đè (lưu `nhap-don-hang-loat.ghim.json` cạnh ô chữ); đúng cả 2 khách trùng hẳn tên, món tự do trùng tên món có sẵn.
  Thẻ có nhãn Đã ghim + nút Bỏ ghim. Sửa tay chữ dòng đã ghim: mặc định tự bỏ ghim; Cài đặt → Nhập đơn hàng loạt → Hỏi trước
  khi bỏ ghim thì hỏi Bỏ ghim / Giữ ghim (giữ = chữ dòng trả về như cũ). Kèm: Sửa đơn giữ giá ở cột riêng chưa món nào dùng;
  Hoàn tác lô trả dòng về kèm ghim. Cập nhật F1, README. Unit test 245/245; GUI Sandbox (UIA) 19/19 (2026-11-13)
- [x] Nhập đơn hàng loạt: ô **Tick hết đơn sẵn sàng** (người dùng yêu cầu 2026-11-13) cạnh Chỉ hiện dòng cần xem: bấm tick mọi đơn
  sẵn sàng (lưu được, không cảnh báo, chưa có trong MeRon - kể cả dòng đang lọc ẩn), dòng cần xem giữ nguyên; đã tick hết thì bấm
  lại bỏ tick toàn bộ; tick 1 phần thì ô lửng (–); không có gì để tick thì ô khoá. Cập nhật F1, README. Unit test 247/247; GUI
  Sandbox (UIA) 10/10 (2026-11-13)
- [x] Lỗi người dùng báo 2026-11-13: "Ngọc Nam w1 | 1 Cháo dưỡng nhan; 1 Sữa đậu; ..." báo "Sữa sữa đậu": 2 món khớp, chọn món
  trong ô Chọn món không đổi được. Nguyên nhân: chữ viết tắt "đậu = sữa đậu" đổi từng từ nên "Sữa đậu" thành "Sữa sữa đậu";
  chọn món ghi lại "1 Sữa đậu" rồi đọc lại vẫn bị đổi. Sửa: chữ đã trùng nguyên tên 1 món thì không đổi chữ viết tắt; đổi xong
  không ra món thì thử chữ như ghi. Cập nhật F1, README. Unit test 248/248 (2026-11-13)
- [x] **Đặt hàng - Chọn nhiều, sửa hàng loạt đơn đã lưu** (người dùng chốt 2026-11-13: hay cần đổi ngày giao, ngày thanh toán,
  đổi tên món; có Xoá): nút Chọn nhiều (Ctrl+M), thẻ có ô tick, bấm thẻ = tick, Shift + bấm = cả dải, Chọn hết theo bộ lọc. Thanh
  thao tác: Ngày giao; Ngày thanh toán (đã thanh toán → đổi ngày, chưa → Đã thanh toán ngày đó); Tên món (đổi tên giữ giá / thay
  bằng món khác - đơn đã thanh toán giữ giá / cập nhật tên theo Danh mục); Trạng thái (Trả về Đã lên đơn, Huỷ, Khôi phục); Xoá.
  Hộp xem trước trước mỗi thao tác (đơn đã thanh toán tô cam, đơn bỏ qua kèm lý do); Hoàn tác lô gần nhất (đơn đã xoá chèn lại
  đúng mã; đơn bị sửa thêm sau đó giữ nguyên). Cập nhật F1, README. Unit test 256/256; GUI Sandbox (UIA) 20/20 (tạo 4 đơn, chọn, ngày thanh toán + hoàn tác, đổi tên món, thay món, huỷ / khôi phục, đổi ngày giao + hoàn tác, xoá + hoàn tác) (2026-11-13)
- [x] Đổi tên món thuộc Danh mục bằng sửa hàng loạt: mở đơn đó trong form rồi Lưu thì tên quay về tên trong Danh mục (form lấy tên món theo Danh mục) - người dùng chốt làm như phần mềm bán hàng thường làm: món trong Danh mục thì Đổi tên món = đổi luôn tên trong Danh mục + các đơn đã chọn (giữ giá, cùng 1 transaction, Hoàn tác trả cả tên Danh mục; trùng tên món khác thì không cho), món tự do vẫn chỉ đổi chữ trên đơn; form đơn giữ cách lấy tên theo Danh mục. Unit test 257/257; GUI Sandbox (UIA) 13/13 (2026-11-13)
- [ ] Tách món gộp ("Bánh bao xá xíu/trứng sữa", "Xôi/khoai luộc") thành 2 món (2026-11-13, tạm dừng - chờ người dùng): đã gợi ý tạo 2 món mới + chữ viết tắt; món gộp không xoá được → đổi tên "(cũ) ..." hoặc đánh dấu Ngừng bán (lưu riêng trên máy tính, điện thoại không biết); đơn cũ giữ nguyên hoặc gán lại bằng Thay bằng món khác; có thể làm nút "Tách món". Chờ trả lời: tên + giá món mới, đơn cũ giữ / gán lại, còn nhập đơn trên điện thoại không, có cần nút Tách món. Lưu ý: tách xong xuất sang điện thoại ngay (nhập backup là thay toàn bộ)
- [ ] Để sau (sửa hàng loạt): sao chép nhiều đơn sang ngày khác (khách đặt cố định); áp giá mới của món cho đơn chưa thanh toán
- [ ] Người dùng thử tay Ghim trên dữ liệu thật (chọn khách trùng tên, Sửa đơn rồi sửa dòng khác / tắt mở app, bật Hỏi trước khi bỏ ghim)
- [x] Cửa sổ hẹp (~1000 px): ô Chọn món trên thẻ bị cắt mất nửa phải (hàng nút Sửa đơn / Chọn khách / Chọn món / Sửa dòng không
  xuống dòng) → hàng nút / ô chọn dùng `WrapPanel` (chuyển từ CsvEditor sang `SharedUI.Controls`, CsvEditor dùng lại bản chung):
  thiếu chỗ thì xuống hàng 2, hiện đủ cả Sửa dòng. Unit test MeRon 257/257, CsvEditor 213/213; GUI Sandbox (UIA, cửa sổ 1024 px
  logical, ảnh trước / sau) 3/3 (2026-11-13)
- [x] Lỗi dữ liệu (đọc từ code, tái hiện trong GUI Sandbox 3/3 trên bản cũ, đã sửa 2026-11-10):
  - Ngày không ghi năm luôn lấy năm hiện tại: ngày 02/01/2027 dán "Ngày | 30/12" → app hỏi "Tạo 1 đơn giao ngày 30/12/2027".
    Sửa: `DateInput.Parse(..., nearToday)` - ngày + tháng của năm trước / sau cách hôm nay ≤ 60 ngày thì lấy năm đó; dùng cho
    dòng "Ngày |" và ô ngày giao / thanh toán / nhập hàng (`DateBox.NearToday`); ô lọc Từ / Đến ngày giữ năm nay như cũ
  - Hoàn tác lô xoá theo mã đơn đã nhớ, không kiểm tra (sửa đơn sau khi lưu vẫn bị xoá; sau Nhập dữ liệu có thể xoá nhầm đơn
    khác). Sửa: `Core/Orders/BatchUndo.cs` nhớ đơn như lúc lưu, chỉ xoá đơn còn y nguyên; đơn đã sửa / thanh toán / huỷ / không
    còn thì giữ, hộp thoại liệt kê, dòng không trả về ô chữ
  - Dán 2 dòng giống hệt → cả 2 tự tick, Lưu tạo 2 đơn trùng. Sửa: `BatchReconciler.DuplicateLines` - dòng trùng hệt 1 dòng
    phía trên viền cam "Trùng dòng N (dán 2 lần?)", không tự tick (khách đặt 2 đơn thật thì tick tay)
  Cập nhật F1, README. Unit test 235/235; GUI Sandbox 17/17 (2026-11-10)
- [x] **Sao lưu hằng ngày**: mở app lần đầu trong ngày tự chép database ra `Backups\me_ron_hang-ngay_<thời gian>.db` (luồng
  nền sau khi hiện cửa sổ, lỗi chỉ ghi log, database trống bỏ qua), giữ 14 bản gần nhất, không đụng các bản trước Nhập / Xoá
  / Dọn / Khôi phục (`MeRonDatabase.MakeDailyCopy`). App mở liền nhiều ngày không tắt thì chỉ có bản của ngày mở.
  Cập nhật F1, README. Unit test 237/237; GUI Sandbox 7/7 (2026-11-10)
- [x] Ghi lỗi crash vào log (giống các module khác): exception chưa xử lý (luồng giao diện + luồng nền) ghi mức Critical kèm
  stack vào Logs\meron-<ngày>.log cạnh MeRon.exe trước khi app tắt. Cập nhật F1 (Cài đặt → App tự tắt), README. Unit test 217/217 (2026-11-09)
- [x] Chi tiết: nút **Thư mục ảnh** cạnh Chụp ảnh - mở Pictures\MeRon, vừa chụp thì chọn sẵn ảnh đó (người dùng đề nghị
  2026-10-27). Cập nhật F1, README
- [x] Form đơn: **gõ số lượng cùng tên món** - "2 chao" / "chao 2" (cả "2x chao", "chao x2") rồi Enter / Tab → món + số
  lượng, con trỏ sang nút Thêm món (không tự thêm dòng - người dùng đổi 2026-10-27); ↑ / ↓ tô món khác vẫn giữ số; tên món có đúng số đó ("Combo 2") vẫn là
  tên, số trong "40k" không tính (2026-10-27). Cập nhật F1, README. Unit test 162/162; GUI Sandbox 26/26
- [x] Form đơn: **báo trùng đơn ngay khi chọn khách** / đổi ngày giao (khung vàng dưới ô Khách hàng, tự tắt khi hết trùng);
  Lưu vẫn hỏi Cảnh báo trùng đơn như cũ - kiểm tra 2 lần (người dùng đề nghị 2026-10-27). Cập nhật F1, README
- [ ] Biểu đồ đợt sau (khi dùng Mua hàng): bán − mua theo tháng, lãi theo món (cần giá vốn)
- [ ] Để sau: Nhập dữ liệu khi thư mục chỉ có 1 vài file .tsv (hiện báo lỗi thiếu file, không nhập; thư mục cha chọn bản
  mới nhất dù thiếu file) → cân nhắc chế độ "chỉ thay các bảng có file" hoặc chỉ chọn bản đủ 8 file (2026-10-13)
- [ ] App điện thoại me-ron: 25 điểm (lỗi sai số liệu, toàn vẹn dữ liệu, nhập/xuất TSV, tìm kiếm, bảo mật Drive + chức năng
  bản máy tính đã có: Sao chép đơn / Đặt lại, ô chọn món gõ để lọc, Khách lâu không đặt, giữ bộ lọc, nhập cả bộ backup
  từ Google Drive một lần, cảnh báo thay đổi chưa xuất trước khi nhập, chọn bản backup bất kỳ, số liệu thêm ở Thống kê) ghi
  ở `Modules/MeRon/MOBILE_TODO.md` (2026-10-13, thêm mục F 2026-10-14, mục G + điểm 23–25 2026-10-15, điểm 26–32 2026-10-19: Lần trước + Chép vào đơn, Lưu và thêm mới / Lưu và chép cho khách khác, con trỏ đúng chỗ trong form đơn, tên khách 1 lần ở Chi tiết, ẩn / hiện menu, Thông tin dữ liệu + Dọn / Khôi phục, Biểu đồ)

## MainLauncher

- [x] Card module bị cắt mất hàng nút Start/Stop/Restart khi mô tả dài → card cao cố định, tên 1 dòng,
  mô tả tối đa 2 dòng + tooltip (2026-09-29)
- [x] Thu gọn khoảng trống thừa trong card (Height 228 → 186) (2026-09-29)
- [x] Bỏ hàng tile liên kết tài liệu (WinUI / Windows App SDK / Gallery / Toolkit) ở header Dashboard (2026-09-29)
- [x] Mở cửa sổ ở trạng thái maximize (2026-09-29)
- [x] README MainLauncher cập nhật theo các thay đổi trên (2026-09-29)
- [x] Bấm **Logs** ở menu trái → app đơ rồi tắt (người dùng báo 2026-10-22; Event Log: 0xc000027b trong Microsoft.UI.Xaml.dll).
  Nguyên nhân: `LogsViewModel` cần `InMemoryLoggerProvider` qua DI nhưng provider chỉ được `AddProvider` cho logging, chưa
  đăng ký → `InvalidOperationException: Unable to resolve service...` lúc dựng LogsPage. Sửa: `services.AddSingleton(InMemoryLog)`;
  tạo `LogsViewModel` ngay lúc khởi động (trang Logs có cả dòng từ lúc mở app, trước đây chỉ từ lần đầu mở trang). Thêm:
  lỗi khi chuyển trang / lỗi chưa bắt ghi vào `Logs\launcher-*.log` (trước đây chỉ thấy app tắt). GUI Sandbox 6/6 (bản cũ
  tái hiện: trang không mở được, log có đúng lỗi trên) (2026-10-22)
- [x] **Ẩn / hiện module ở Dashboard và Module List** (người dùng hỏi 2026-10-22): nút "Ẩn / hiện" cạnh tiêu đề Modules
  (Dashboard) và cạnh Reload (Module List) - ô tích từng module + Hiện tất cả, dòng "Đang hiện 10 / 12" - cùng 1 lựa chọn,
  Settings có danh sách đủ để bật lại; lưu `Config\launcher-settings.json` (không sửa modules.json); module ẩn mà đang chạy
  vẫn hiện tạm để bấm Stop; thẻ thống kê vẫn đủ. README cập nhật. GUI Sandbox 20/20 (ẩn 2 ở cả 2 trang, mở lại app vẫn ẩn,
  ẩn lúc đang chạy → hiện tạm ở cả 2 trang rồi ẩn khi Stop, Settings, Hiện tất cả, ẩn hết → dòng nhắc) (2026-10-22)
- [x] **Hướng dẫn (F1)**: mục "Hướng dẫn (F1)" ở menu trái + phím F1 mở cửa sổ Hướng dẫn dùng chung (7 mục: Bắt đầu nhanh,
  Dashboard, Module List, Start / Stop / Restart, Ẩn / hiện module, Logs, Settings và cấu hình - gồm các trường của
  modules.json). README cập nhật. GUI Sandbox 8/8 (mở từ menu không đổi trang, 1 cửa sổ, tìm không dấu, F1) (2026-10-22)
- [x] 3 lỗi trong `_note.txt` (2026-10-22):
  - Mở MainLauncher khi đang chạy → không mở bản thứ 2, cửa sổ đang có hiện lên trước (kể cả đang thu nhỏ) + thông báo
    "AppSuite đang chạy" (named mutex + event).
  - Đóng MainLauncher mà còn module chạy → hỏi "Đóng hết / Để chạy tiếp / Huỷ" + "Nhớ lựa chọn"; Settings: Hỏi / Luôn đóng
    hết / Luôn để chạy tiếp (`launcher-settings.json`).
  - Mở lại MainLauncher → nhận module đang chạy (đúng đường dẫn .exe): thẻ Running, Stop được, Start mờ.
  Cập nhật F1, README. GUI Sandbox 24/24 (2026-10-22)
- [x] Giao diện tiếng Việt có dấu: menu (Tổng quan / Danh sách module / Nhật ký / Cài đặt), thẻ thống kê, nút Chạy / Dừng /
  Chạy lại, trạng thái (Đang chạy / Đã dừng / Lỗi...), "x/y module đang chạy", trang Cài đặt, mô tả 12 module trong
  modules.json; nội dung dòng nhật ký giữ tiếng Anh. Sửa kèm: nút Làm mới bị cắt khi cửa sổ hẹp (thẻ thống kê rộng cố định).
  Cập nhật F1, README. GUI Sandbox 28/28 (đi qua mọi trang, không còn chữ tiếng Anh / không dấu) (2026-10-22)
- [x] Giao diện gọn hơn (duyệt bằng mockup + ảnh trước / sau, Pictures\AppSuite_UI\MainLauncher_2026-10-22): header 170 → 100,
  thẻ thống kê thấp ~ một nửa + viền, menu trái 320 → 240, thẻ module 186 → 168, các trang cùng lề / cỡ tiêu đề. Sửa kèm:
  gợi ý phím "F1" nổi ở mép trên cửa sổ (`KeyboardAcceleratorPlacementMode="Hidden"`); màu biểu tượng module đổi mỗi lần mở
  app (`string.GetHashCode()` ngẫu nhiên theo tiến trình → băm FNV-1a cố định). GUI Sandbox 28/28 (2026-10-22)
- [x] **Kéo thả đổi thứ tự module** ở Tổng quan và Danh sách module (chung 1 thứ tự), lưu `launcher-settings.json`
  (`ModuleOrder`, không sửa modules.json); module ẩn giữ chỗ; module mới đứng cuối; Cài đặt → "Sắp xếp lại theo
  modules.json". Cập nhật F1, README. GUI Sandbox 11/11 (kéo chuột thật) + giao diện 28/28 (2026-10-22)
- [x] **Khởi động cùng Windows** (Cài đặt, 2026-10-23): công tắc ghi `HKCU\...\CurrentVersion\Run` ("AppSuite MainLauncher" =
  exe + `--startup`, chỉ tài khoản hiện tại, không cần admin); trạng thái đọc từ registry mỗi lần mở trang - báo khi bị tắt
  ở Task Manager hoặc đang trỏ MainLauncher ở thư mục khác, bật lại là sửa. Ô "thu nhỏ xuống thanh tác vụ" (mặc định bật,
  launcher-settings.json). Module không tự chạy theo (dùng AutoStart). Cập nhật F1, README. GUI Sandbox 21/21 (bật / tắt →
  registry, giả lập Task Manager tắt + đường dẫn cũ, chạy `--startup` thu nhỏ / bỏ tích thì mở to)
- [ ] Thử tay: bật công tắc ở bản `Application\` thật, đăng xuất / đăng nhập lại Windows → MainLauncher tự mở, nằm ở khay
- [x] **Bấm X thu xuống khay hệ thống** (Cài đặt, mặc định bật, 2026-10-23): bấm X ẩn cửa sổ, module chạy tiếp, icon AppSuite ở
  khay (bong bóng "AppSuite vẫn đang chạy" lần đầu); bấm icon mở lại; chuột phải: Mở AppSuite / "N module đang chạy" /
  Thoát AppSuite (thoát hẳn, còn module thì hỏi như cũ). Tắt công tắc → icon mất, X là thoát. Khởi động cùng Windows + bật
  khay → nằm sẵn ở khay. `Services\TrayIcon` (Win32, như ScreenCapture). Cập nhật F1, README. GUI Sandbox 22/22
- [ ] Windows 11 mặc định để icon mới trong nút ^ - xem có cần nhắc người dùng kéo icon ra thanh tác vụ không (thử tay)
- [ ] ModuleA / ModuleB (module mẫu) vẫn hiện chữ không dấu ("Ung dung quan ly A - chay doc lap voi MainLauncher")
- [ ] **[Đề xuất · Nên làm]** Stop chờ module tự đóng 5 giây rồi buộc tắt (`ProcessManager.StopProcess`: `CloseMainWindow` +
  `WaitForExit(5000)` + `Kill`) - module đang hỏi "Lưu không?" bị tắt mất phần chưa lưu; chờ 5 giây trên luồng UI nên launcher
  đứng hình lúc đó. Restart còn buộc tắt ngay (`StopProcess(force: true)`), không chờ. Hướng sửa: chờ không chặn UI, quá giờ
  thì hỏi "Module chưa đóng - Buộc tắt / Chờ tiếp" thay vì tự Kill; Restart đóng nhẹ như Stop trước. (F1 đã ghi rõ cách chạy
  hiện tại để người dùng lưu trước)
- [ ] Bản đang dùng ở `Application\` là bản cũ - publish lại MainLauncher (`build\Publish-AppSuite.ps1 -Targets MainLauncher`)

## ScreenCapture
- [x] Editor: ribbon cửa sổ hẹp có nút Thêm, góc phải hàng tab luôn có Lưu, Copy, Hoàn tác, Làm lại, Hướng dẫn; ribbon cao cố định nên đổi tab không làm ảnh nhảy; nhóm Màu & Cỡ nét lên sau Vẽ hình; chữ giao diện sang tiếng Việt (Mosaic, Copy giữ nguyên); màu chủ đạo cam thay màu nhấn Windows. Cập nhật F1, README. Unit test 64/64; GUI Sandbox 24/24 (2026-11-06)
- [x] Giao diện đợt 2 (review 2026-11-06): Tìm chữ ở cửa sổ thấp còn chỗ cho danh sách (trạng thái tối đa 2 dòng, 4 nút 1 hàng,
  Phân biệt dấu / hoa thường thành nút Ấ / Aa cạnh ô tìm: 0 → 3 dòng ở cửa sổ ~600 px); cửa sổ chính lưới thẻ cuộn được + cỡ
  tối thiểu; Cài đặt / Editor có cỡ tối thiểu, mở không cao quá màn hình; thanh tiêu đề tối theo Windows; chữ nhỏ nhất cỡ 12
  (nút ribbon bớt lề để nhóm Màu & Cỡ nét vẫn trên ribbon ở 1010 px); `Huỷ`; tên ảnh `09:15:22` ở thanh tiêu đề / Danh sách ảnh /
  hộp thoại; icon Con dấu (số 1), Lên trên / Xuống dưới (2 ô chồng), Elip rỗng; tooltip mọi công cụ; nền quanh ảnh xám trung
  tính; ghi chú Cài đặt 1 dòng (chi tiết sang F1); tab Định dạng ẩn Màu nền với đường / mũi tên / bút, Cỡ nét với chữ. Unit test
  68/68; GUI Sandbox 18/18 × sáng / tối (2026-11-09)
- [ ] Người dùng thử tay ribbon mới trên màn hình thật
- [ ] Đợt 3b / 3c (gợi ý 2026-11-09, so với PicPick): ~~hút màu + bảng màu~~ (xong 2026-11-09, xem Lượt 3b); in, lưu PDF; chọn vùng tự do (lasso);
  chụp cửa sổ con (nút, khung nội dung); kính lúp + toạ độ / kích thước px khi kéo chọn vùng
- [ ] Ý mới (gợi ý 2026-11-09): ~~ghim ảnh nổi trên màn hình~~ (xong 2026-11-10, xem dưới); tự che thông tin nhạy cảm
  (OCR tìm email / số điện thoại / số tài khoản → đề xuất Mosaic, tick chọn); Copy ảnh dạng file (dán vào Explorer / Teams /
  Outlook); thêm unit test (ghép ảnh cuộn, mẫu tên file, đọc / ghi phiên)
- [x] **Ghim ảnh lên màn hình** (người dùng chọn 2026-11-10): ảnh nổi luôn ở trên, viền cam, không ở taskbar; kéo chuột trái =
  di chuyển, lăn chuột = phóng to / thu nhỏ quanh con trỏ, Ctrl + lăn = độ mờ 20–100%, chuột phải = menu (Độ mờ 100 / 80 / 60 /
  40, Kích thước gốc, Copy, Mở trong Editor, Đóng, Đóng tất cả), bấm đúp / Esc = đóng; ghim nhiều ảnh. Ghim từ: Cài đặt >
  Chung > Sau khi chụp > Ghim ảnh lên màn hình (mặc định tắt; đè đúng chỗ vừa chụp, ảnh lớn thì giữa màn hình nửa cỡ), nút
  Ghim ở thanh nhanh Editor, nút Ghim trên thông báo nhỏ (3 nút thì thông báo rộng hơn); menu khay Đóng tất cả ảnh ghim. Ảnh
  ghim tự ẩn lúc chụp. Cửa sổ Win32 layered (`Views/PinnedImageWindow.cs`, `Models/PinGeometry.cs`). Cập nhật F1, README.
  Unit test 99/99; GUI Sandbox 27/27 (2026-11-10)
- [ ] Thử tay ảnh ghim trên máy thật: kéo bằng chuột thật, lăn chuột thật (Sandbox gửi message thẳng vào cửa sổ), Ctrl+C sau
  khi bấm vào ảnh, kéo sang màn hình thứ 2 khác DPI
- [ ] Để sau (ảnh ghim): chế độ bấm xuyên qua ảnh ghim; nhớ các ảnh đang ghim khi tắt mở lại app
- [x] **Thước đo trên màn hình** (người dùng hỏi + chọn mặc định 2026-11-17, hướng A): phím tắt `Ctrl+Shift+M` / nút Thước đo ở
  cửa sổ chính / menu khay → màn hình đứng yên, đo bằng pixel thật (màn hình ≠ 100% ghi thêm pixel logic, vd "logic 160 ×
  146,7 (150%)"). 3 chế độ: **Dò cạnh** (rê chuột → vạch ngang / dọc dừng ở chỗ màu đổi = khoảng trống giữa các thành phần,
  Độ nhạy 0–100), **Chữ nhật** (kéo, có đường gióng), **Đường thẳng** (Δx, Δy, độ dài; Shift = ngang / dọc). Ghim nhiều số đo,
  kính lúp + toạ độ (L), mũi tên dời 1 px (Shift 10), Ctrl+C copy chữ số đo, Ctrl+Z / Backspace / chuột phải bỏ số cuối,
  Delete xoá hết, Enter mở ảnh kèm vạch đo trong Editor (tab "Thước đo"), Esc thoát. Thanh công cụ giữa màn hình có con trỏ,
  dời sang cạnh dưới khi con trỏ đứng yên sát thanh. `Models/Ruler.cs`, `Views/RulerOverlayWindow.cs`. Cập nhật F1, README. Unit test
  113/113 (+14); GUI Sandbox (UIA) 25/25 (2026-11-17)
- [x] **Bug cũ phát hiện khi làm Thước đo** (người dùng đồng ý sửa 2026-11-17): lớp phủ Vùng chọn (dùng cho Vùng chọn / Vùng
  cố định / Chụp cuộn / Chụp lấy chữ) và Hút màu lệch xuống-phải 3 px so với màn hình thật (Sandbox 150%: ảnh nền bắt đầu ở
  43 / 523 thay vì 40 / 520) → ảnh chụp ra lệch 3 px so với vùng nhìn thấy, hút màu cạnh viền lấy nhầm pixel. Nguyên nhân:
  cửa sổ WinUI không viền vẫn chừa khung 3 px. Sửa: `WindowChrome.AlignClientTo` (nới cửa sổ cho vùng client trùng màn hình
  ảo) cho cả 3 lớp phủ. GUI Sandbox: Hút màu / Vùng chọn khớp màn hình, chọn đúng khoảng trắng → ảnh chụp viền 0 pixel tối
  (2026-11-17)
- [x] Bug Thước đo (người dùng báo 2026-11-17, ảnh máy thật): rê chuột tới thanh công cụ thì thanh nhảy lên / xuống, không
  bấm được nút. Sửa: không né ngay khi tới gần - chỉ dời sang cạnh kia khi con trỏ đứng yên 0,8 giây sát thanh mà không vào
  thanh, hoặc đang kéo đo tới gần. GUI Sandbox: đi chuột từ từ tới nút Chữ nhật rồi bấm chuột thật → thanh đứng yên, đổi chế
  độ được (tổng 33/33, 2026-11-17)
- [ ] Thử tay Thước đo trên máy thật: nhiều màn hình khác DPI, dò cạnh trên trang web / Excel (nền có bóng mờ → chỉnh Độ nhạy)
- [x] **Thước đo trong Editor** (hướng B, người dùng yêu cầu 2026-11-17): nút Thước đo (nhóm Đo, tab Trang chủ; cửa sổ hẹp
  nằm trong nút Thêm) - rê chuột dò khoảng trống, bấm = ghim, kéo = chữ nhật, Ctrl + kéo = đường thẳng (Shift ngang / dọc),
  theo pixel ảnh ở mọi mức zoom; thước kẻ mép trên / trái khung ảnh (số theo zoom, vạch hồng con trỏ, dải hồng khoảng đo);
  Copy số đo / Chèn vào ảnh (thành hình vẽ thường: mũi tên 2 đầu / chữ nhật + ô chữ, 1 bước Hoàn tác) / Xoá số đo. Unit test
  124/124; GUI Sandbox (UIA) 27/27 (2026-11-17)
- [x] **Thước đo: Dò cạnh chỉ ngang / chỉ dọc** (người dùng hỏi + chọn mặc định 2026-11-17): nút "Ngang + dọc" (đổi vòng
  Chỉ ngang → Chỉ dọc → Ngang + dọc) + phím H ở cả Thước đo trên màn hình và trong Editor; nhãn / Copy / Mở trong Editor /
  Chèn vào ảnh chỉ có chiều đang đo; nhớ trong cài đặt, dùng chung 2 nơi. Unit test 129/129; GUI Sandbox (UIA) 16/16 + chạy
  lại Thước đo Editor 27/27, Thước đo màn hình 33/33 (2026-11-17)
- [x] Bug cũ phát hiện khi làm Thước đo trong Editor (người dùng đồng ý sửa 2026-11-17): ở màn hình phóng to ảnh trong Editor
  nhoè 1 hàng pixel ở mép (150%: chiều dọc khi chiều cao khung × 1,5 không tròn; 125%: cả chiều ngang) - SKXamlCanvas tạo bitmap
  (int)(DIP × tỉ lệ) = 331 px rồi kéo giãn ra 332 px. Sửa: khung ảnh Editor + lớp vẽ Thước đo dùng số DIP nguyên
  (CanvasSize.ExactDip). GUI Sandbox: bản cũ 3 / 3 trường hợp có pixel màu pha, bản mới 0 (100% Di chuyển, 100% Thước đo, 125%);
  chạy lại Thước đo Editor 27/27, chiều đo 16/16, Thước đo màn hình 33/33; unit test 136/136 (2026-11-17)
- [x] Thước kẻ Editor nhoè ở màn hình phóng to (người dùng yêu cầu sửa 2026-11-17, cùng nguyên nhân SKXamlCanvas): thước
  không co giãn theo lưới nữa, dài theo số DIP nguyên của khung ảnh. GUI Sandbox: bản trước ~140 pixel pha ở vạch thước (100%
  và 125%), bản mới 0; chạy lại Thước đo Editor 27/27, chiều đo 16/16 (2026-11-17)

- [x] Popup **Danh sách ảnh** khi nhiều ảnh bị đẩy lên trên (che nút / tab) hoặc bị cắt mất nút "Mở lại tab vừa đóng"; ít ảnh
  (lọc) thì đúng chỗ (người dùng báo 2026-10-22). Nguyên nhân: danh sách `MaxHeight="520"` cố định + ô lọc + nút ≈ 640 px,
  cửa sổ thấp không đủ chỗ dưới nút → WinUI dời popup. Sửa: `FitTabListToWindow` (lúc Opening) đặt chiều cao tối đa theo chỗ
  trống thật dưới nút (160-520). GUI Sandbox 40 ảnh: bản cũ 3/6 (tái hiện: mất nút Mở lại tab), bản sửa 6/6 (phóng to, có lọc,
  cửa sổ thấp); unit test 59/59 (2026-10-22)
- [x] **[Đề xuất · Nên làm]** Kéo tab đổi chỗ (người dùng hỏi 2026-10-16) - **xong 2026-10-19**, xem dòng tổng kết dưới. Hiện tắt hẳn: `DocumentTabs` đặt
  `CanReorderTabs="False" CanDragTabs="False"` (PLAN.md: "chưa có kéo đổi thứ tự tab"). Giải pháp: bật 2 cờ (TabView tự
  làm phần kéo vì TabItems là TabViewItem trực tiếp) + `TabItemsChanged` / `TabDragCompleted` → `UpdateTabPosition()`
  ("Ảnh x / n", chữ đậm) + `TrySaveSession()` (phiên tạm ghi theo thứ tự tab → mở lại giữ thứ tự mới). Cần kiểm: kéo-thả
  file ảnh vào Editor (`AllowDrop` cả cửa sổ) chỉ nhận khi gói kéo có file (StorageItems), không nuốt thao tác kéo tab;
  không cho kéo tab ra ngoài thành cửa sổ riêng (`TabDroppedOutside` bỏ qua); Danh sách ảnh / Ctrl+1…9 theo thứ tự mới.
  Công sức: nhỏ.
- [x] **[Đề xuất · Nên làm]** (xong 2026-10-19) Đóng ảnh đã **tự lưu** thì hỏi xoá luôn file đã lưu (ảnh chỉ dùng 1 lần) - người dùng hỏi
  2026-10-16. Hiện: tự lưu xong tab coi là đã lưu → đóng không hỏi gì, file nằm lại trong thư mục tự lưu. Giải pháp:
  - Cờ mới `AutoSavedPath` trên tab (ghi vào phiên tạm): chỉ file do **tự lưu sau khi chụp** tạo ra mới được đề nghị xoá
    - ảnh mở từ file có sẵn (Mở ảnh / kéo-thả) và file người dùng tự Lưu thành **không bao giờ** bị xoá. Lưu đè (Ctrl+S)
    vào chính file tự lưu vẫn giữ cờ; file đã bị đổi tên / xoá bên ngoài thì bỏ qua.
  - Cài đặt > Lưu ảnh, ô mới "Khi đóng ảnh đã tự lưu": **Giữ file** (mặc định, như bây giờ) / **Hỏi có xoá file không**
    / **Luôn xoá file**. Xoá = chuyển vào **Thùng rác** (lấy lại được), không xoá hẳn.
  - Hỏi: hộp thoại "Đóng và xoá file / Đóng, giữ file / Huỷ" + ô "Không hỏi lại" (đổi cài đặt). Ảnh còn sửa chưa lưu thì
    gộp vào hộp hỏi Lưu hiện có. Đóng tất cả: 1 hộp hỏi cho cả loạt ("Xoá N file đã tự lưu?"). Tắt Editor bằng nút X
    (nhớ tab cho lần sau) thì **không** xoá gì. Thêm lệnh "Đóng và xoá file" ở menu chuột phải của tab (mục dưới).
  - Công sức: vừa (cờ + phiên tạm + cài đặt + 2 hộp thoại + F1 / README + unit test phần chọn file được xoá).
- [x] **[Đề xuất · Nên làm]** (xong 2026-10-19, chưa làm đường dẫn ở thanh trạng thái) Mở thư mục chứa ảnh của tab - người dùng hỏi 2026-10-16. Tab có `FilePath` (tự lưu / Lưu /
  mở từ file) nên biết thư mục. Giải pháp làm cả 2:
  - **Menu chuột phải trên tab** (ContextFlyout của TabViewItem; Shift+F10 / phím menu cũng mở): Mở thư mục chứa ảnh
    (Explorer chọn sẵn file - `explorer /select,`), Copy đường dẫn file, Lưu thành…, Đóng, Đóng các tab khác, Đóng các
    tab bên phải, Đóng và xoá file (chỉ ảnh đã tự lưu, xem mục trên). Ảnh chưa lưu → "Mở thư mục" mờ, gợi ý mở thư mục
    tự lưu; file đã bị xoá / đổi tên → mở thư mục cha nếu còn.
  - **Nút "Mở thư mục" ở tab Tệp** của ribbon (cạnh Lưu / Lưu thành) cho ảnh đang mở; tooltip ghi đường dẫn. Có thể thêm
    đường dẫn bấm được ở thanh trạng thái.
  - Công sức: nhỏ - vừa.
- [x] **Mở lại tab vừa đóng** (2026-10-19, `Models\ClosedTabStack.cs`): Ctrl+Shift+T / menu chuột phải của tab / nút cuối
  Danh sách ảnh / menu khay "Mở lại ảnh vừa đóng (N)" - tab đóng gần nhất về đúng vị trí cũ, còn nguyên ảnh, hình vẽ,
  Undo, zoom (giữ chính EditorViewModel); bấm tiếp lùi dần; tối đa 10 tab / ~300 MB; danh sách thuộc launcher nên Editor
  đóng rồi mở lại vẫn dùng được; tắt app là mất. Unit test 45/45 (4 mới); GUI Sandbox 18/18 (kể cả mở lại vào cửa sổ Editor
  mới, đóng / mở lại lần 2). Menu khay chưa test GUI (menu Win32). Cập nhật F1, README
  - Giới hạn đưa vào **Cài đặt > Phiên làm việc** (người dùng yêu cầu): "Mở lại tab vừa đóng: giữ tối đa N tab (0–50, mặc định
    10, 0 = tắt), M MB (50–4000, mặc định 300)"; đổi là cắt ngay. Unit test 46/46; GUI 7/8 (1 ca do test không đọc câu
    "đang tắt" - app đúng). Cập nhật F1, README (2026-10-19)- [x] **Tab: kéo đổi chỗ + menu chuột phải + Mở thư mục + đóng ảnh đã tự lưu** (2026-10-19, `Views\EditorWindow.Tabs.cs`):
  kéo tab đổi thứ tự (ghi phiên tạm theo thứ tự mới); menu chuột phải tab (Mở thư mục chứa ảnh, Copy đường dẫn, Lưu
  thành…, Đóng / các tab khác / bên phải, Đóng và xoá file); nút Mở thư mục ở tab Tệp; Cài đặt > Lưu ảnh > Khi đóng ảnh
  đã tự lưu: Giữ (mặc định) / Hỏi (+ Không hỏi lại) / Luôn xoá - vào Thùng rác, chỉ file do tự lưu tạo ra (cờ
  `AutoSavedPath` trong phiên tạm), đóng nhiều tab hỏi 1 lần. Unit test 41/41 (3 mới); GUI Sandbox 25/27 + chạy lại kéo
  tab / Explorer: kéo tab qua (lần 1 chuột giả lập kéo nhanh quá không bắt đầu kéo), Explorer mở đúng thư mục nhưng test
  chưa đọc được file đang chọn sẵn. Thêm GUI 14/14: Luôn xoá (không hỏi, vào Thùng rác), tắt Editor bằng X không xoá gì
  (phiên tạm nhớ cờ tự lưu), Đóng tất cả (hỏi lưu → 1 hộp "Xoá 2 file đã tự lưu?" → xoá, ảnh mở từ file còn nguyên).
  Cập nhật F1, README. Người dùng thử tay 2026-10-19: kéo tab OK, Mở thư mục chọn sẵn file OK - còn chờ thử Shift+F10
- [ ] Thanh tab nhiều ảnh: tab đang mở nền màu chủ đạo + chữ trắng đậm; tên tab gọn (hôm nay chỉ giờ, ngày khác
  "15/10 16:22", đầy đủ ở tooltip); lăn chuột trên thanh tab = cuộn; Danh sách ảnh (nút cuối thanh tab / bấm "Ảnh x / n" /
  Ctrl+Shift+A: ảnh thu nhỏ, lọc theo tên / giờ); Ctrl+Tab / Ctrl+Shift+Tab, Ctrl+PgDn / PgUp, Ctrl+1…8, Ctrl+9. Cập
  nhật F1, README (2026-10-16)
- [x] Ảnh mới (giống New của PicPick): `Ctrl+N` / tab Tệp / nút ở cửa sổ chính → hộp thoại mẫu kích thước (clipboard,
  ảnh đang mở, màn hình, cỡ phổ biến), rộng / cao + đổi chiều, màu nền (mặc định Đen, nhớ lần trước) → tab mới trong
  Editor. GUI Sandbox 17/17 (2026-10-02)
- [x] Zoom ảnh trong Editor: cụm nút góc phải thanh trạng thái, Ctrl + lăn chuột, Ctrl + `+`/`-`/`0`,
  mỗi tab nhớ mức zoom riêng — kiểm tra GUI trong Windows Sandbox đạt (2026-09-29)
- [x] Cửa sổ Hướng dẫn liệt kê mọi tính năng (16 danh mục, tìm kiếm không dấu, phím tắt theo cài đặt);
  mở bằng nút ở cửa sổ chính, nút `?` / tab Tệp của Editor, menu khay, F1 — kiểm tra GUI đạt (2026-09-29)
- [x] Esc không huỷ được màn chọn vùng (Vùng chọn / trỏ-chọn cửa sổ / Chụp cuộn) — chỉ Vùng cố định có
  bắt phím; sửa cho mọi chế độ + dự phòng khi overlay không nhận được bàn phím — kiểm tra trong Sandbox đạt (2026-09-29)
- [x] Phím tắt đóng tab đang mở trong Editor: `Ctrl+W` / `Ctrl+F4` (ảnh chưa lưu thì hỏi như nút ×,
  giữ phím lặp không mở 2 hộp thoại) — kiểm tra GUI trong Sandbox 11/11 (2026-09-29)
- [ ] Zoom sâu trên ảnh lớn: hiện kẹp theo bộ nhớ (ảnh 1920×1080 tối đa ≈ 400%); muốn hơn thì phải đổi
  canvas sang chỉ vẽ phần đang hiển thị
- [x] Cắt khôi phục được **qua phiên làm việc**: tắt mở lại app vẫn kéo khung ra lấy lại phần đã cắt
  (lưu ảnh gốc vào phiên) — kiểm tra GUI trong Sandbox đạt (2026-09-29)
- [ ] Trỏ-chọn cửa sổ con (nút, vùng nội dung) như PicPick — hiện mới chọn cửa sổ cấp cao nhất
- [x] Mở ảnh có sẵn vào Editor: nút *Mở* ở tab Tệp, `Ctrl+O`, nút *Mở ảnh* ở cửa sổ chính, kéo-thả file; PNG / JPG / BMP /
  GIF / WEBP, nhiều file → nhiều tab, xoay theo EXIF, tab coi như đã lưu. Kèm sửa: tiêu đề cửa sổ chính mất khi hẹp (hàng
  nút giờ xuống dòng). GUI Sandbox 15/15 (2026-10-02)
- [x] Người dùng thử **kéo-thả** file ảnh vào Editor / cửa sổ chính trên máy thật (Sandbox không kiểm tự động được: agent
  chạy quyền admin nên Windows chặn thả từ Explorer) — OK (2026-10-05)
- [x] Lưu / Lưu thành: *Lưu* (`Ctrl+S`) ghi đè file đang gắn với tab (đã lưu / mở từ file / tự lưu, nhớ qua phiên), chưa
  có thì hỏi; *Lưu thành…* (`Ctrl+Shift+S`) PNG / JPG / BMP, chất lượng JPG trong Cài đặt > Lưu ảnh; ghi an toàn qua file
  tạm, lỗi IO báo không văng. Kèm sửa: gõ `x.jpg` ra `x.jpg.png`; lưu Cài đặt làm mất màu nền Ảnh mới. GUI Sandbox 14/14
  (2026-10-02)
- [x] Bug: dán ảnh to (Ctrl+V) rồi không vẽ thêm được — bấm đâu cũng chọn ảnh dán. Ảnh dán / Highlight / Mosaic-Blur giờ
  chỉ chọn bằng *Move* (handle góc của shape đang chọn vẫn kéo được); công cụ vẽ bấm bên trong là vẽ chồng lên. GUI
  Sandbox: 2 chữ nhật vẽ trên ảnh dán, Move + Delete xoá ảnh dán (2026-10-02)
- [x] Bug: taskbar / Alt+Tab không có icon (chỉ khay có). Thêm `Assets\ScreenCapture.ico` (vẽ như icon khay) làm
  `ApplicationIcon` của exe + `AppWindow.SetIcon` cho cửa sổ chính / Editor / Cài đặt / Hướng dẫn. Sandbox: taskbar,
  thanh tiêu đề, icon exe đều hiện (2026-10-02)
- [x] Các module khác cũng chưa có icon riêng (exe + taskbar) — đã làm cho mọi project, xem mục Chung (2026-10-02)
- [x] **[Đề xuất · Nên có]** Xoay 90° / lật ngang - dọc; đổi kích thước ảnh theo % hoặc px (co giãn nội dung — khác
  kéo khung ảnh hiện có). Nút *Xoay* (nhóm Cắt & Sửa): xoay phải / trái 90° (`Ctrl+R` / `Ctrl+Shift+R`), 180°, lật
  ngang / dọc, *Đổi cỡ ảnh…* (`Ctrl+E`, ô % và px đồng bộ, giữ tỉ lệ). Shape được thay bằng bản sao đã biến đổi (vẫn
  sửa được, 1 bước Undo); chữ / stamp giữ chiều đứng, stamp mũi tên đổi hướng, ảnh dán xoay theo; co giãn → nét, cỡ
  chữ, stamp co theo. Phần đã Cắt không khôi phục được sau khi xoay / đổi cỡ. Kiểm tra logic 24/24, build 0 warning
  (2026-10-05)
- [x] Test GUI trong Sandbox: menu Xoay, Ctrl+R / Ctrl+E, hộp thoại Đổi cỡ ảnh, Undo / Redo, lưu phiên rồi mở lại
  (`sct_orient`: Xoay phải / trái, Lật ngang, Undo, mở lại; `sct_resize` 13/13: menu + Ctrl+E mở hộp thoại, 50% giữ tỉ
  lệ → 500 × 260 + hình co theo, bỏ giữ tỉ lệ → 800 × 520, Ctrl+E lần 2 khi đang mở không lỗi, Undo / Redo, mở lại app
  giữ cỡ, Hủy không đổi gì) (2026-10-08)
- [x] Thanh trạng thái không cập nhật sau Undo / Redo (Đổi cỡ ảnh → Undo: ảnh về 1000 × 520 nhưng vẫn ghi "ảnh giờ là
  500 × 260 px") → giờ ghi bước vừa làm: "Undo: Đổi cỡ ảnh - ảnh giờ là 1000 × 520 px." / "Redo: Thêm Mũi tên." (cỡ ảnh
  chỉ ghi khi ảnh đổi cỡ). Sandbox `sct_resize` (2026-10-08)
- [x] Hộp thoại Đổi cỡ ảnh: gõ rộng 99999 → px kẹp 16384 × 8520 nhưng ô % dừng ở 1000 (thật ~1638%) và nút Đổi cỡ vẫn
  bật → ô % tối đa theo đúng cạnh 16384 px của từng chiều (khớp px); thêm giới hạn **64 triệu pixel** (~256 MB / ảnh,
  vd 8000 × 8000) cho cả Đổi cỡ ảnh lẫn Ảnh mới: quá thì nút mờ + ghi "… triệu pixel - quá lớn". Sandbox `sct_resize`
  18/18 (2026-10-08)
- [x] Menu Xoay > **Về hướng ban đầu**: xoay / lật ngược mọi lần Xoay / Lật trước đó trong 1 bước Undo (tối đa 2 phép),
  hình vẽ đi theo ảnh, mờ khi ảnh chưa xoay; hướng ảnh (`ImageOrientation`) lưu qua phiên → mở lại app vẫn về được.
  Kiểm tra logic: mọi chuỗi ≤ 5 phép xoay / lật (3906) về đúng từng pixel; GUI Sandbox `sct_orient` 6/6 (người dùng đề
  xuất, 2026-10-07); GUI `sct_extra`: Ctrl+R → Lật dọc → Xoay 180° → về ban đầu → Undo → Redo đúng, lưu phiên OK

### Còn thiếu so với PicPick (rà 2026-10-05) — làm theo 3 đợt: Đợt 1, 2 xong (2026-10-06, chờ thử tay), Đợt 3 chưa làm

Đã tương đương: chụp toàn màn hình / cửa sổ / vùng / vùng cố định / cuộn dọc-ngang / lặp lần trước / hẹn giờ, phím tắt,
khay; Editor tab, hình vẽ, tô màu, stamps, Mosaic / làm mờ, cắt, khung ảnh, dán, vùng chọn, zoom, Undo, xoay / lật /
đổi cỡ, lưu / tự lưu / copy. (★ = mức nên làm)

**Đợt 1 — Chữ & hình vẽ** (dùng hằng ngày khi viết tài liệu / báo lỗi):
- [x] ★★★ Chữ: chọn font, đậm / nghiêng, nền ô chữ, viền chữ; gõ / sửa chữ ngay trên ảnh (hiện nhập qua hộp thoại).
  Ô gõ đặt đè đúng chỗ chữ (Enter xuống dòng, Esc / Ctrl+Enter / bấm ra ngoài = xong, nhấp đúp hoặc F2 / Enter để
  sửa), chữ nhiều dòng; kéo handle góc = đổi khung chữ (Ctrl + kéo = đổi cỡ chữ, xem mục thử tay bên dưới); chữ Nhật /
  Trung / Hàn tự lấy phông Windows có ký tự đó (trước ra ô vuông) (2026-10-06)
- [x] ★★ Hình: tô nền cho chữ nhật / elip, nét đứt, bo góc, độ trong suốt, nhiều kiểu đầu mũi tên — tab contextual
  *Định dạng* (chỉ hiện nhóm hợp với loại hình; áp cho hình đang chọn + nhớ riêng cho từng công cụ); nhóm Màu & Cỡ nét
  chuyển theo sang tab này; đầu mũi tên: không / tam giác / chữ V / chấm tròn ở cả 2 đầu, to theo Size (2026-10-06)
- [x] ★★ Khung chú thích (callout / bong bóng lời nói) — công cụ *Chú thích*: kéo khung hoặc bấm 1 cái, gõ chữ luôn
  (tự xuống dòng, khung tự cao thêm), kéo chấm ở đầu đuôi để chỉ chỗ khác; viền + chữ Color1, nền Color2, bo góc /
  nét đứt / độ đục; xoay / lật ảnh, Cắt, lưu phiên đều giữ (2026-10-06)
- [x] Test GUI Đợt 1 trong Sandbox (bản Release): bấm Text lên ảnh → gõ (Enter xuống dòng, dán chữ Nhật) → Esc; đậm +
  cỡ 40 ở tab Định dạng; nhấp đúp sửa chữ nhiều dòng và chữ của phiên cũ; khung chú thích (kéo khung, gõ chữ, kéo đuôi);
  chữ nhật tô nền / nét đứt / độ đục 50% / bo góc 12; mũi tên 2 đầu; Undo / Redo; đóng → session.json → mở lại: 12/12.
  Test bắt được và đã sửa 2 lỗi: chữ nhiều dòng mất dòng 2 khi sửa lại; ô gõ chữ tự đóng do vùng ảnh giành focus
  (2026-10-06)
- Người dùng thử tay Đợt 1 (máy thật, chạy từ MainLauncher):
  - [x] Gõ tiếng Việt (Unikey / EVKey Telex) và tiếng Nhật (IME, chọn chữ Hán) trong ô gõ chữ trên ảnh — OK (2026-10-06)
  - [x] Enter xuống dòng; Esc / Ctrl+Enter / bấm ra ngoài = xong; nhấp đúp / F2 sửa chữ (cả nhiều dòng); đang gõ bấm
    sang ô Phông / màu → chữ được ghi và định dạng áp lên chữ đó — OK (2026-10-06)
  - [x] Gõ chữ khi zoom 50% / 200% (ô gõ đúng chỗ, đúng cỡ); kéo handle góc đổi cỡ chữ — OK (2026-10-06)
  - [x] Người dùng muốn kéo góc chữ = đổi KHUNG chữ như PicPick → kéo góc: khung cố định bề rộng, chữ tự xuống dòng,
    cỡ chữ giữ nguyên, khung không thấp hơn chữ (nền ô chữ phủ cả khung); giữ Ctrl khi kéo = đổi cỡ chữ (cách cũ).
    Lưu phiên / xoay ảnh / ô gõ chữ (tự xuống dòng) theo khung. GUI Sandbox: thu khung "old text" còn 50 px → 2 dòng cỡ
    20; Ctrl + kéo → cỡ 40.8; bộ Đợt 1 vẫn 12/12 (2026-10-06)
  - [ ] **[Đề xuất · Có thể]** Định dạng riêng từng phần chữ trong 1 khung (đậm / màu 1 từ) - hiện phông, cỡ, màu áp cho
    cả khung (người dùng ghi nhận khi thử, 2026-10-06)
  - [ ] Tab Định dạng: vài phông (Meiryo, Yu Gothic, Times), đậm / nghiêng, nền ô chữ, viền chữ + màu viền; chữ nhật /
    elip tô nền, bo góc, nét đứt / chấm, độ đục; các kiểu đầu mũi tên, mũi tên 2 đầu, Size lớn; chữ trên tab không bị
    cắt; vẽ xong → Định dạng, bấm chỗ trống → Trang chủ
  - [ ] Khung chú thích: bấm 1 cái / kéo khung, chữ dài tự cao khung, kéo đuôi, co giãn khung, xoay / lật ảnh có khung
  - [ ] Ô "Ảnh x / n" khi chuyển / đóng tab; tắt mở lại app → hình (phông, khung chú thích, mũi tên 2 đầu) còn nguyên
- [x] Tab Định dạng: ô Kiểu nét bị cắt chữ ("Nét lì") ở DPI 150% → nới ô Kiểu nét / Đầu mũi tên, kiểm tra ảnh chụp Sandbox
  150% hiện đủ chữ (người dùng báo, 2026-10-06)
- [x] Đang gõ / sửa chữ trên ảnh (Text, Khung chú thích) → tự mở tab Định dạng với phông / cỡ / màu của chữ đó; gõ xong
  bấm chỗ trống → về Trang chủ, Esc → giữ chọn chữ ở tab Định dạng (người dùng báo, 2026-10-07) — người dùng thử tay Sandbox OK (2026-10-07)
- [x] Tab Định dạng: ô Cỡ chữ (NumberBox Compact) bật khung ▲▼ nổi đè lên ô phông / nút B I → đổi thành ô xổ xuống gõ được
  như Word (8…128, gõ số khác 6–400 rồi Enter) (người dùng báo, 2026-10-07); GUI `sct_extra` 13/13: đổi cỡ khi đang gõ chữ, bấm chuột chọn 36 trong danh sách, chọn lại chữ hiện đúng cỡ
- [x] Ô Cỡ chữ: gõ 50 + Enter thì ô trắng (ComboBox gõ được hiện lại chữ của SelectedItem, 50 không có trong danh sách)
  → cỡ lẻ được chèn tạm vào danh sách, áp cỡ sau khi ComboBox xong lượt gõ. GUI Sandbox `sct_fontsize` 7/7: gõ 50 / abc /
  33.5, chọn 8, cỡ tạm bỏ khỏi danh sách, lưu phiên FontSize 72 (người dùng báo, 2026-10-07)
- [x] README ScreenCapture cập nhật theo Đợt 1 + 2 + các sửa 2026-10-07 (trước đó còn ghi Text "nhập qua dialog"): gõ chữ
  trên ảnh, Chú thích, tab Định dạng, menu Xoay (cả Về hướng ban đầu), Hiệu ứng, nền trong suốt, "Ảnh x / n", phím tắt
  Ctrl+R / Ctrl+E / F2 (2026-10-07)
- [x] Vẽ xong hình → tab Định dạng; bấm chỗ trống / Esc để bỏ chọn → tự về Trang chủ để chọn công cụ khác (người dùng
  góp ý). Tự mở Định dạng khi chưa chọn hình (đặt định dạng trước khi vẽ) thì giữ nguyên. Test GUI Sandbox 10/10, bộ
  test Đợt 1 vẫn 12/12 (2026-10-06)
- [x] Thanh trạng thái Editor (góc phải, cạnh zoom): "Ảnh x / n" = tab ảnh đang mở là thứ mấy trên tổng số tab, đổi
  theo khi chuyển / đóng / thêm tab. Test GUI Sandbox 5/5 (mở phiên 3 tab, chọn tab, đóng tab khác / tab đang mở)
  (2026-10-06)

**Đợt 2 — Hiệu ứng ảnh:**
Nút *Hiệu ứng* (nhóm Cắt & Sửa) - chỉ áp lên ảnh nền, hình đã vẽ giữ nguyên (dời theo khi ảnh nới ra), mỗi lần 1 bước
Undo; mục có "…" mở hộp thoại tuỳ chọn + xem trước (kể cả hình đã vẽ), tuỳ chọn nhớ trong lúc app chạy.
- [x] ★★★ Viền ảnh (border), đổ bóng, mép rách (torn edge) — viền màu / độ dày; bóng mờ dưới-phải theo đúng hình ảnh
  (mép rách trước rồi đổ bóng thì bóng theo răng cưa), nền quanh bóng trong suốt; xé cạnh chọn, độ sâu (2026-10-06)
- [x] ★★ Độ sáng / tương phản, làm xám, đảo màu, sepia, làm nét (2026-10-06)
- [x] ★★ Nền trong suốt cho Ảnh mới (cần sửa Cắt / đổi khung đang tô nền trắng) — Ảnh mới có nền "Trong suốt"; ảnh có
  phần trong suốt thì nới khung / xoá vùng / Cut / dán nới ảnh tô trong suốt; Editor hiện ô caro (2026-10-06)
- [x] ★ Watermark chữ / ảnh — chữ (phông, cỡ, đậm, màu) hoặc ảnh (cỡ %), độ đục, giữa / 4 góc / lặp chéo kín ảnh;
  chỉ in lên phần ảnh, không ra nền trong suốt (2026-10-06)
- [x] Kiểm tra: console 18/18 (số liệu từng hiệu ứng, ma trận màu Skia dịch theo thang 0-1); GUI Sandbox 15/15 (viền →
  mép rách → đổ bóng → làm xám → watermark → Undo / Redo → session: cỡ 1063 × 583, góc bóng trong suốt, chữ dời đúng
  27 px). Test bắt được: SKXamlCanvas trong ContentDialog không vẽ → xem trước dùng Image + WriteableBitmap (2026-10-06)
- Người dùng thử tay Đợt 2:
  - [ ] Từng hiệu ứng trên ảnh chụp thật (ảnh lớn / 4K): xem trước hiện, kéo thanh trượt mượt; Undo / Redo
  - [ ] Mép rách + đổ bóng → lưu PNG (mở bằng Photos: nền trong suốt) và JPG (nền trắng)
  - [ ] Copy ảnh có bóng rồi dán vào Word / Excel / Teams / Outlook — nền trong suốt có ra đen / caro không
  - [ ] Watermark chữ (4 góc, lặp chéo) và ảnh logo PNG thật
  - [ ] Ảnh mới nền Trong suốt → vẽ, nới khung, Select → Cut: phần mới trong suốt chứ không trắng
  - [ ] F1: các mục mới (Text, Khung chú thích, Tab Định dạng, Hiệu ứng ảnh, Nền trong suốt)

**Đợt 3 — Chụp, công cụ phụ, lưu & chia sẻ** (chưa làm; đề xuất chia 3 lượt theo công sức, 2026-10-06 — chờ người
dùng chọn lượt / mục; nên commit Đợt 1 + 2 trước):

*Lượt 3a — việc nhỏ, dùng ngay:*
- [x] ★★ Chụp 1 màn hình (màn đang có chuột) khi dùng nhiều màn hình — kiểu chụp **Màn hình hiện tại**: thẻ ở cửa sổ
  chính (lưới thành 2 × 4, thêm thẻ *Chụp lại lần trước*), menu khay, phím tắt (mặc định chưa gán), Chụp lại lần gần
  nhất (2026-10-07)
- [x] ★★ Mẫu tên file khi tự lưu — Cài đặt > Lưu ảnh > *Mẫu tên file* (chọn mẫu / gõ tuỳ ý + xem trước), mặc định
  `{date}_{time}_{app}` → `2026-10-07_10-31-10_EXCEL.png` (theo người dùng); thẻ {date} {time} {app} {window} {mode} {size}
  {n}, `\` = thư mục con. Cửa sổ bị chụp: vùng = cửa sổ trên cùng chứa tâm vùng (liệt kê cùng lúc ảnh nền đứng yên).
  Console 16/16 (`FileNameTemplate`); GUI Sandbox `sct_3a` 10/10: ảnh = đúng 1 màn hình 1514×900, tên
  `…_powershell.png`, `{window}_{n}` 001 → 002 (cả Chụp lại lần trước), `{date}\{mode}_{n}` thư mục con, gõ mẫu tuỳ ý
  trong Cài đặt không trắng ô + lưu settings.json. F1 + README cập nhật (2026-10-07) — cần thử tay trên máy 2 màn hình
- [x] Mẫu `{date}\{date}_{time}_{app}.png` (người dùng đề xuất, 2026-10-07): thêm vào danh sách mẫu; đuôi ảnh gõ kèm ở
  cuối mẫu tự bỏ (trước đó ra `….png.png`). Console 18/18. Người dùng thử tay Vùng chọn trên Teams →
  `2026-10-07_14-51-14_ms-teams.png` OK
- [x] Bug (người dùng báo): xoá ảnh tự lưu ngoài app rồi Ctrl+W → không hỏi lưu (tab bị coi là đã lưu) →
  `NeedsSave` tính cả file đã lưu không còn trên ổ; hộp thoại ghi rõ "File đã lưu không còn trên ổ…", Lưu ghi lại đúng
  chỗ cũ (tạo lại thư mục ngày). Đóng tất cả cũng tính tab này là chưa lưu. GUI Sandbox `sct_missing` 5/5 (2026-10-07)
- [x] Người dùng thử tay máy 2 màn hình khác DPI (chính 1920×1200 @150%, phụ 1920×1080 @100% bên phải): Màn hình hiện
  tại ra đúng kích thước từng màn; `{app}` EXCEL / CalculatorApp / Code đúng. Bug: chụp màn có chuột (VS Code) mà cửa
  sổ active (Explorer) ở màn kia → tên `…_explorer.png` → Màn hình hiện tại chỉ lấy cửa sổ active nếu tâm nó nằm trên màn
  được chụp, không thì cửa sổ dưới con trỏ. Hồi quy Sandbox `sct_3a` 10/10 + `sct_missing` 5/5 (2026-10-07) — cần thử
  lại tay trường hợp Explorer ở màn kia
- [x] Thử tay lại (bản sau 15:48): Màn hình hiện tại khi cửa sổ active ở màn kia → `{app}` = app dưới con trỏ — người
  dùng xác nhận OK (2026-10-07)
- [x] ★ Tuỳ chọn chụp kèm con trỏ chuột — Cài đặt > Chung > *Chụp kèm con trỏ chuột* (mặc định tắt): vẽ con trỏ đúng
  hình + vị trí (trừ hotspot) bằng DrawIconEx sau BitBlt, ép alpha 255; áp cho Toàn màn hình / Màn hình hiện tại / Cửa
  sổ hiện tại / Chụp lại lần trước, không áp cho vùng chọn / chụp cuộn. GUI Sandbox `sct_cursor` 5/5: tắt → không có
  con trỏ; bật → mũi tên đúng chỗ, chỗ khác sạch, không lỗ trong suốt; cả Toàn màn hình. F1 + README (2026-10-07)
- [x] ★ Chọn việc tự làm sau khi chụp — Cài đặt > Chung > nhóm **Sau khi chụp**: Mở trong Editor (tắt được), Copy, Tự
  lưu (đồng bộ với ô ở trang Lưu ảnh), Hiện thông báo nhỏ (`CaptureToastWindow`: góc dưới-phải màn có con trỏ, ảnh thu
  nhỏ, Mở trong Editor / Mở thư mục, không giành focus, tự ẩn 6 giây, tắt hiệu ứng mờ dần, đóng trước lần chụp sau);
  bỏ hết 4 việc → không cho OK; lỗi lưu / copy khi không mở Editor → luôn hiện thông báo. Tắt Editor: tự lưu ảnh gốc
  thẳng ra file (`SavePngToFolder` tự tạo thư mục con). GUI Sandbox `sct_after` 18/18. F1 + README (2026-10-07) — cần
  thử tay
- [ ] Sau khi chụp: *Mở bằng app khác* / *In* (In đi cùng ★★ In ảnh)

*Lượt 3b — trung bình:*
- [x] ★★ Hút màu trên màn hình + **Bảng màu** kiểu PicPick (2026-11-09): phím tắt mặc định `Ctrl+Alt+C` / menu khay / nút Hút màu
  - kính lúp 11 × 11 pixel + mã màu, bấm = lấy, Esc / chuột phải = huỷ; tự copy mã (HTML `#757369` hoặc RGB
  `rgb(117, 115, 105)`, nhớ lựa chọn), thêm vào Màu tự chọn, thông báo nhỏ có nút Mở Bảng màu. Bảng màu (nút ở cửa sổ
  chính, menu khay, trong bảng Màu nét / Màu nền của Editor): Màu chủ đề 10 × 5 sắc độ, Màu chuẩn, Màu tự chọn 20 ô (đầy
  thì bỏ màu cũ nhất, nhớ qua lần mở), vùng màu + thanh sắc màu, H / S / L 0–255 như PicPick, R / G / B, #; mở từ Editor có
  Dùng làm Màu nét / Màu nền. Unit test 91/91 (thêm 23 `ColorToolsTests`); GUI Sandbox 25/25 × sáng / tối
- [ ] ★★ In ảnh
- [ ] ★ Lưu PDF (GIF tuỳ nhu cầu); gửi email / Office / mở bằng chương trình khác

*Lượt 3c — khó hơn:*
- [ ] ★★ Chụp tự do (lasso - vẽ đường viền bất kỳ, phần ngoài thành trong suốt)
- [ ] ★★ Trỏ-chọn cửa sổ con (nút, ô, khung nội dung) — đã có mục riêng ở trên
- [ ] ★ Kính lúp, thước đo pixel, đường chữ thập, thước đo góc, bảng trắng vẽ lên màn hình

*Ngoài lộ trình (người dùng đề xuất, 2026-10-08):*
- [x] **Tìm chữ** giống ImageCompare — nút *Tìm chữ* (nhóm Chữ, tab Trang chủ) / `Ctrl+F` mở khung bên phải ảnh: ô ngôn
  ngữ (Tiếng Nhật = Windows OCR, dự phòng Tesseract; Tiếng Việt / English = Tesseract cả trang; nhớ trong settings.json
  `OcrLanguage`), đọc ảnh nền 1 lần / tab (đọc lại khi ảnh đổi), tìm không dấu / hoa thường + gần đúng ≈, chỗ khớp tô vàng
  đè lên ảnh, danh sách bấm để cuộn tới, `Enter` / `Shift+Enter` / `Esc`; **Copy chữ** cả ảnh; **Tô Highlight (N)** →
  hình Highlight thật (1 bước Undo); tab Vùng chọn có **Copy chữ** (đã đọc ảnh thì lấy chữ trong vùng, chưa thì đọc riêng
  vùng). OCR tách khỏi ImageCompare thành thư viện chung **`Common.Ocr`** (+ `Common.Ocr.targets` chép native Tesseract đúng
  kiến trúc + tessdata + VC++ runtime — để trong thư viện thì bản publish thiếu VC++ runtime và thừa native x86). Kèm sửa:
  dòng OCR tiếng Nhật không chen dấu cách (`OcrText.JoinLine`; Copy chữ của ImageCompare trước ra "受 注 番 号").
  Build solution 0 warning; ImageCompare.Tests 104/104; Sandbox `sct_ocr` 17/17 (Tesseract vie: đọc đúng 6/6 dòng, tìm
  'giao' 2, 'khach hang' 1, 'Delivred' ≈, Enter, Copy chữ, Highlight 3 → phiên lưu 3 hình, Copy chữ vùng 2 cách, nhớ /
  lưu ngôn ngữ); máy thật Windows OCR tiếng Nhật: 140 dòng 0,45 s, 受注番号 / 受注数量 khớp, 用途区分 ≈ (OCR đọc 厓途区分).
  Bản publish ScreenCapture 62 → 72 MB. F1 + README (2026-10-08) — cần thử tay trên ảnh thật
- [x] Bug (người dùng báo): Tìm chữ tiếng Nhật gõ "日" không ra kết quả - "Không đọc được chữ: Operation aborted. Another
  RecognizeAsync operation is already running!". Gõ qua IME làm ô tìm đổi nhiều lần → mỗi lần huỷ + đọc lại ảnh, mà huỷ
  chỉ thôi chờ, lệnh đọc của Windows OCR vẫn chạy → lần đọc mới gọi cùng OcrEngine bị từ chối. Sửa ở `Common.Ocr`
  (`WindowsFormReader.Recognize`: mọi lần đọc trên 1 engine xếp hàng qua khoá, luôn chờ lệnh đọc xong rồi mới xét huỷ -
  ImageCompare dùng chung cũng được sửa) + ScreenCapture: đang đọc đúng ảnh + ngôn ngữ thì gõ tiếp chờ lần đang chạy,
  không đọc lại từ đầu. Unit test mới `WindowsOcrConcurrencyTests` (cần OCR tiếng Nhật của Windows): code cũ tái hiện
  đúng lỗi, code mới đạt; ImageCompare.Tests 106/106, ScreenCapture.Tests 46/46 (2026-10-21)
- [ ] Thử tay: Tìm chữ tiếng Nhật trên ảnh thật, gõ qua IME (日, 予定...) - ra kết quả, không còn lỗi Operation aborted
- [x] **Lấy chữ từ ảnh nhanh hơn** (người dùng hỏi 2026-10-21): (1) **Chụp lấy chữ** - phím tắt mới `Ctrl+Alt+T` (đổi
  được ở Cài đặt > Phím tắt; settings.json cũ tự bổ sung) + menu khay "Chụp lấy chữ": chọn vùng trên màn hình như Vùng chọn
  → OCR (ngôn ngữ theo khung Tìm chữ) → copy chữ vào clipboard, không mở Editor / không tự lưu; luôn hiện thông báo nhỏ
  ("Đã copy chữ: N dòng" + 2 dòng đầu / không đọc được + ngôn ngữ đang chọn / lỗi) với nút Mở trong Editor. (2) Editor:
  **chuột phải vào trong vùng chọn** → menu Copy chữ / Copy ảnh vùng / Cut / Cắt ảnh / Xoá nội dung vùng / Bỏ chọn (kèm phím
  tắt); **`Ctrl+Shift+C`** = Copy chữ trong vùng chọn, không có vùng = chữ cả ảnh (trước đây Ctrl+Shift+C = copy ảnh như
  Ctrl+C). Không thêm thẻ ở cửa sổ chính (lưới 8 thẻ). Cập nhật F1, README. Unit test 50/50 (4 mới: phím mặc định đủ /
  không trùng / Ctrl+Alt+T / settings cũ được bổ sung); GUI Sandbox (Tesseract vie) 12/13 - mục còn lại: clipboard bị ghi
  đè bởi máy thật đúng lúc test (Sandbox dùng chung clipboard), thông báo vẫn đúng 2 dòng đã copy (2026-10-21)
- [ ] Thử tay: Ctrl+Alt+T chọn vùng chữ Nhật trên màn hình thật → dán; chuột phải vùng chọn → Copy chữ; Ctrl+Shift+C
- [x] **Che các chỗ tìm thấy** (người dùng chọn 2026-10-21): khung Tìm chữ thêm **Che Mosaic (N)** / **Làm mờ (N)** (4 nút
  chỗ khớp xếp 2 × 2) - tìm tên khách / số điện thoại / mã đơn rồi che hết trước khi gửi ảnh; mỗi chỗ thành 1 hình Mosaic /
  Làm mờ thật (sửa / xoá từng cái được), cả nhóm 1 bước Undo, vùng nới 4 px. Mức che tự tăng theo chiều cao chữ
  (`RedactAnnotation.StrengthToHide`) - ảnh Sandbox lần đầu cho thấy chữ 40 px làm mờ ở Size 3 vẫn đọc được số. Cập nhật
  F1, README. Unit test 59/59 (9 mới); GUI Sandbox 9/9 (tìm "090" → 2 chỗ, Che Mosaic (2), Undo 1 lần gỡ cả 2, Làm mờ (2),
  phiên tạm còn đúng 2 hình Làm mờ) (2026-10-21)
- [ ] Thử tay: Che Mosaic / Làm mờ trên ảnh chụp thật có chữ Nhật (tên khách, 電話番号) - xem đã kín chưa trước khi gửi
- [ ] **[Đề xuất · Nên có]** Tìm theo mẫu cho Che: "mọi số điện thoại" / "mọi email" / "mọi dãy số ≥ N chữ số" - che hết
  các giá trị khác nhau trong 1 lần thay vì tìm từng cái
- [x] **Chữ nhật tô** (người dùng xin 2026-10-28, như "Highlight Rectangle" của PicPick): nút riêng cạnh Chữ nhật - viền
  Color1, nền Color2 trong mờ ~37% (chữ bên dưới vẫn đọc được); Color2 đang trắng → tự đổi vàng; hình vẽ ra là chữ nhật có
  tô nền (tab Định dạng sửa như thường); đổi Color2 giữ độ trong mờ. F1 + README. GUI Sandbox 7/7 (2026-10-28)
- [ ] Thử tay: Chữ nhật tô trên ảnh chụp thật (màu, độ mờ có vừa mắt không)
- [x] Bug (người dùng báo 2026-10-29): Tìm chữ (Tiếng Việt / English) đọc sai chữ Anh trên hộp thoại VS -
  `C:\Users\tantq\vAppData\…`, `resolve this ¡ssue.` → `Common.Ocr` thêm dữ liệu `eng` (4,1 MB): dòng không có chữ
  tiếng Việt có dấu được đọc lại bằng "eng", giữ bản tin cậy hơn; dòng có dấu giữ nguyên "vie" (đo: 24 dòng tiếng Việt
  không đổi, "vie+eng" cả trang thì mất dấu). 14 ảnh chụp thật: thêm `localhost:8020`, `Ver2.0` đọc đúng; chậm thêm
  ~10–20%. Dùng chung cho Tìm chữ / Copy chữ của ScreenCapture và Tìm chữ của ImageCompare. Unit test mới (ảnh thật)
  - ImageCompare 107/107, ScreenCapture 59/59 (2026-10-29)
- [ ] Thử tay: Tìm chữ trên ảnh có chữ Anh / đường dẫn / URL (và ảnh tiếng Việt - dấu vẫn đúng như trước)
- [x] Bug (người dùng báo 2026-10-29): Tìm chữ không ra dòng lỗi đang chọn trong Error List của VS ("Resource file "My
  Project\Resources.resx" cannot be found.") - Copy chữ trong vùng cũng không ra (chỉ lọc từ lần đọc cả ảnh). Sửa:
  `TextRecognizer.RecognizeCarefully` (tách dải dòng chữ, đọc lại từng dải, giữ bản tin cậy hơn hẳn); nút **Đọc kỹ** cạnh ô
  ngôn ngữ của khung Tìm chữ (đọc lại cả ảnh, chậm hơn 1,5–3 lần); Copy chữ trong vùng chọn và Chụp lấy chữ luôn đọc kỹ
  (Tiếng Việt / English). F1, README, PLAN. Unit test ImageCompare 109/109, ScreenCapture 59/59; GUI Sandbox 14/14 (2026-10-29)
- [ ] Thử tay: Đọc kỹ / Copy chữ trong vùng trên ảnh VS thật (Error List) và ảnh tiếng Việt
- [ ] Ý tưởng: nút Đọc kỹ cho Tìm chữ của ImageCompare (dùng chung `RecognizeCarefully`)

## ImageCompare

- [x] Tooltip phím tắt ("Ctrl+V"...) có thể hiện khi rê chuột vùng trống: phím tắt gắn ở Grid gốc →
  `KeyboardAcceleratorPlacementMode="Hidden"`; GUI Sandbox 3/3 không còn tooltip (2026-10-13)
- [x] Module So sánh ảnh + Tìm chữ (OCR Tesseract, tiếng Việt) — kiểm tra engine 30/30 + GUI trong Sandbox (2026-09-25)
- [x] Commit toàn bộ module + đăng ký vào sln / modules.json / build scripts
- [ ] Chạy thử GUI hộp thoại *Lưu PNG* và *Xuất báo cáo HTML*
- [ ] Chạy bản Release trên máy thật từ MainLauncher (kể cả Tìm chữ):
  `.\build\Publish-AppSuite.ps1 -Targets ImageCompare,MainLauncher`
- [x] Chế độ **So chữ** (A ↔ B qua OCR: đổi chữ / chỉ A / chỉ B / khác màu chữ / gần giống; tiếng Nhật = Windows OCR,
  dự phòng Tesseract jpn; Việt / Anh = Tesseract vie) + cảnh báo ở Khác biệt khi 1 vùng phủ ≥ 60% ảnh. Unit test 61/61
  và GUI trong Sandbox (số Khác biệt không đổi so với bản cũ); nhánh Windows OCR chạy app trên máy dev: 130 đoạn giống,
  54 chỗ khác, 6 khác màu chữ thật — xem PLAN.md (2026-10-01)
- [x] So chữ hiện chữ sai (người dùng báo: "230川7" → "230107"…): thêm bước đọc lại riêng từng chỗ nghi khác
  (TextDiffVerifier) + kẹp ngưỡng đen trắng giữ chữ xám. Ảnh thật (Windows OCR): 54 → 26 chỗ khác, 130 → 158 giống,
  khác màu chữ 6 → 9; unit test 68/68 trong Sandbox, Khác biệt vẫn cùng số (2026-10-01)
- [x] So chữ ghép nhầm nhãn + giá trị combobox (`受注区分受注`, `使用インキ耐光24H`) và cắt `ページ数` thành 2 mục: tách
  đoạn tại viền ô + nhập mảnh lẻ vào cặp. Ảnh thật: 184 đoạn giống (158 trước), unit test 70/70 (2026-10-02)
- [x] So chữ: chữ xám của ô bị khoá báo "đổi chữ" (`三 → 受注`, `商印そ → 商印その他`, `耐 → 耐光2`…) → đọc lại vùng nới
  bằng khung phía kia + so màu khi đọc lại giống. Ảnh thật: khác màu 9 → 15, đổi chữ 8 → 1; Sandbox (Tesseract) 71 → 56
  chỗ khác; unit test 72/72 cả 2 nơi (2026-10-02)
- [x] So chữ: mục chỉ-1-phía mà OCR bỏ sót phía kia (`枚` xám đọc thành `物`, `胴ｻｲｽﾞ`) → đọc lại vùng dự đoán cắt sát
  + so hình nét chữ (không OCR). Ảnh thật: khác màu 15 → 19, chỉ còn khung trình duyệt; Sandbox (Tesseract) 56 → 45;
  unit test 74/74 cả 2 nơi (2026-10-02)
- [ ] So chữ: còn vài chỗ font bitmap của ảnh cũ đọc sai (`角途区分`, `使用インキ耐、`) và thanh tiêu đề / URL — cân nhắc
  tự đề xuất vùng bỏ qua cho khung trình duyệt; thử thêm trên vài cặp màn hình khác (Việt / Anh chưa có ảnh thật)
- [x] So chữ: xuất kết quả - nút Copy (tách Tab, dán Excel) / Lưu CSV (BOM) / Xuất báo cáo HTML (ảnh cắt A | B); chuột
  phải 1 mục trong danh sách (mọi chế độ): Copy mục này / Copy cả danh sách. Unit test 77/77; GUI trong Sandbox: menu,
  clipboard, hộp thoại lưu CSV + HTML đều chạy (2026-10-02)
- [ ] Chạy bản Release So chữ trên máy chưa có gói OCR tiếng Nhật của Windows nhưng có mạng: thử hướng dẫn cài trong README
- [x] **[Đề xuất · Nên có]** Khác biệt cho 2 ảnh lệch bố cục dần (đã phân tích 2026-10-02: B giãn 7 → 46 px từ trên
  xuống, dịch tay cả ảnh không giúp): người dùng chọn *Soi 1 vùng* — mục căn mới "Soi 1 vùng (khoanh trên ảnh)": kéo
  chuột khoanh vùng → vùng tự tìm chỗ khớp ở B, từng ô (nhãn / ô nhập) căn riêng, chỉ so vùng đó (`RegionAligner`).
  Unit test 85/85, build 0 warning. Ảnh thật IE ↔ Edge: khối 受注数量 74,6% → 89% giống; phần đỏ còn lại là khác cách
  vẽ chữ / viền ô (so pixel không bỏ được — dùng So chữ) (2026-10-05)
- [x] Test GUI *Soi 1 vùng* trong Sandbox (bản Release): chọn mục căn → nhắc kéo chuột, kéo khoanh → "Soi vùng 530 × 170
  tại (10, 161)" đúng chỗ kéo, bấm không kéo giữ vùng cũ, khoanh lại thay vùng, Lưu PNG + Xuất báo cáo HTML (có dòng
  "Soi vùng …"). `ic_focus` 9/9 (2026-10-08)
- [x] Soi 1 vùng / Tự căn khớp nhầm dòng ở **bảng nhiều dòng giống nhau** (ảnh thử: 10 dòng "Item i / value i", B mỗi
  dòng cao hơn 4px): Tự căn ra (0, 138); khoanh dòng 3–6 ra lệch y 30…42 thay vì −12…−24 (lệch đúng 1 dòng = 54px) →
  báo đỏ cả các chữ số. Nguyên nhân: ở bảng như vậy mọi cách ghép dòng đều sai lệch gần ngang nhau (~7 mức sáng), và
  chính dòng khác thật ("value 5 CHANGED") làm cách ghép đúng bị điểm xấu hơn. Sửa: Tự căn - nhiều đỉnh tương quan gần
  bằng nhau thì lấy độ dịch nhỏ nhất, giữ (0, 0) khi chỉ kém ≤ 3% (trước: +0.05 tuyệt đối); Soi 1 vùng - chấm điểm cả
  vùng theo 8 dải ngang, bỏ ¼ dải khớp tệ nhất. Unit test 100/100 (+8 `RepeatedRowsTests`: ảnh Skia + ảnh System.Drawing
  y như Sandbox trong `TestData\`), ảnh thật IE ↔ Edge trước / sau giống hệt (Tự căn (2, 2), 3 vùng soi không đổi);
  Sandbox `ic_focus` 12/12: Tự căn (0, 0), dòng 3–6 lệch y −24…−12, chỉ còn chữ CHANGED bị tô. README + F1 (2026-10-08)
- [x] Soi 1 vùng: sau mỗi lần khoanh, khung xem tự co giãn lại (78,5% → 81,6%) vì khung nội dung = A ∪ B đặt theo độ
  lệch ở tâm vùng soi (đổi theo vùng) → ảnh nhảy nhẹ dưới con trỏ ngay sau khi thả chuột. Sửa: kết quả mới cùng 2 ảnh và
  vẫn Soi 1 vùng thì giữ zoom / vị trí (đổi ảnh / cách căn vẫn vừa cửa sổ lại như cũ). Sandbox `ic_focus` 13/13: 2 lần
  khoanh, zoom 83,1% + gốc ảnh (217, 214) không đổi. README + F1 (2026-10-08)
- [x] Ảnh IE mode ↔ Edge chồng mờ trông lệch 2px dù DOM trùng (người dùng hỏi, 2026-10-07): đo trên 2 ảnh → thanh tiêu đề
  trùng (0, 0), nội dung trang lệch đều (2, 2) = viền 2px quanh trang của IE mode; riêng cột phải (受注金額, 厚物,
  リサイクル) còn lệch thật thêm ~4–5px ngang. Thêm ghi chú ℹ trong khung tóm tắt khi Tự căn ra lệch ≤ 4px + dòng F1.
  GUI Sandbox `ic_shift` 3/3: 2 ảnh mẫu → Tự căn (2, 2) + có ℹ; ảnh giống hệt → không có ℹ; Chồng mờ: khối trái khít
  (ảnh mẫu trong Sandbox `C:\sbx\files\A_IE-mode.png`, `B_Edge.png`)
- [x] So chữ báo nhầm chữ xám ô bị khoá (IE mode ↔ Edge: 用途区分 "他", FSC認証製品, 検査Ｓ１ - chữ y hệt, chỉ khác viền ô;
  OCR đọc mỗi phía 1 kiểu kể cả khi đọc lại) (người dùng hỏi, 2026-10-07) → tuỳ chọn **So nét chữ** (bật sẵn): mục 2 phía
  mà nét chữ trùng khít từng chữ (`TextDiffVerifier.SameShapeStrict`: tổng lệch ≤ 20%, mỗi khung ~1 chữ ≤ 35%) được đánh
  dấu `SameGlyphs` và ẩn; bỏ tick = như trước, hiện với dấu ≡; bật / tắt không đọc lại. Ảnh thật (Windows OCR, 2 lần):
  ẩn FSC認証製品 / 検査Ｓ１ / ページ数, giữ 7 chỗ khác thật (icon tiêu đề: khung lệch 200%). Unit test 92/92 (thêm "１→２"
  không ẩn, 1 chữ số đổi trong dòng dài vẫn báo); GUI Sandbox `ic_glyphs` 4/4 (Tesseract: 17 ↔ 29 chỗ);
  GUI máy thật (Windows OCR) 4/4: bật 6 chỗ (đều khác thật) ↔ tắt 8 (≡ FSC認証製品, 検査Ｓ１). README + F1 cập nhật
- [x] So nét chữ chưa áp cho mục chỉ 1 phía (vd "chỉ B: 他" khi OCR bỏ sót 1 phía - đã có `SameShape` thường, ngưỡng lỏng)
  → dò lại cặp IE ↔ Edge: Windows OCR không còn mục 1 phía nào là chữ (4 mục đều thanh địa chỉ - khác thật); Tesseract
  còn `厚物・薄物共通` (chỉ B, chữ y hệt): `SameShape` nới vùng dự đoán 3 px dính **vạch viền ô** sát trái ở A → khung nét
  lệch cỡ. Sửa: mục 1 phía mà OCR + `SameShape` không chốt được thì `SameShapeNear` dò khung cùng cỡ ±4 px quanh chỗ dự
  đoán (chỉ nới 1 px): trùng theo ngưỡng chặt + cùng màu → `SameGlyphs` (ẩn khi bật So nét chữ, tắt hiện ≡); trùng hình
  mà khác màu → khác màu chữ. Unit test 103/103 (+3: cùng chữ / khác chữ / khác màu cạnh vạch viền); cặp thật Windows OCR
  không đổi, Tesseract thêm 3 mục ≡ (`厚物・薄物共通`, `6` = chữ "C" xám ô combo, mũi tên combo #6D6D6D ↔ #949799 -
  dưới ngưỡng khác màu, như các mũi tên 2 phía vốn đã ≡). Sandbox `ic_glyphs` 4/4: 17 → 14 chỗ (tắt vẫn 29). README +
  F1 (2026-10-08)
- [x] Thanh tuỳ chọn So chữ ở cửa sổ hẹp (Sandbox 150%) bị tràn: nhãn "So nét chữ" bị cắt, phải cuộn ngang → tuỳ chọn
  của chế độ không đủ chỗ cạnh các tab thì tự xuống 1 dòng riêng dưới tab (`UpdateOptionsPlacement`, so bề rộng nội dung
  với chỗ cạnh tab - không bập bênh), đủ chỗ thì về lại; hẹp nữa vẫn cuộn ngang như cũ. Áp cho mọi chế độ. Sandbox
  `ic_legend` 6/6 (150% phóng to: So chữ + Khác biệt xuống dòng, hiện đủ, không cuộn; Thanh trượt về cạnh tab; cửa sổ
  800 px vẫn cuộn ngang; phóng to lại hiện đủ). README (2026-10-08)
- [x] Bug (người dùng báo): **Tìm chữ không thấy chữ Nhật** (tìm 確定状況 → "Không thấy", danh sách dòng toàn ký tự rác) -
  Tìm chữ luôn đọc OCR tiếng Việt / Anh. Thêm ô ngôn ngữ ở Tìm chữ (dùng chung với So chữ, cùng bộ đọc + cache: Tiếng
  Nhật = Windows OCR `ja`, dự phòng Tesseract `jpn`), bảng kết quả ghi "Đọc bằng …". Kèm **tìm gần đúng (≈)**: không khớp
  chính xác thì cho sai / thiếu / thừa 1 ký tự (OCR đọc 受注数量 → 受淺数量, 受注金額合計 → 受注金合計). Ảnh của người
  dùng: 9 / 9 nhãn thử đều tìm thấy (5 chính xác, 4 gần đúng; trước: 0). Unit test 90/90, build 0 warning (2026-10-05)
- [ ] Người dùng thử lại Tìm chữ trên máy thật với ảnh tiếng Nhật (Sandbox không có gói OCR tiếng Nhật của Windows)
- [x] Bug (người dùng báo, ảnh chụp): hàng tuỳ chọn tràn → thanh cuộn ngang **nổi đè lên** các ô (che mép dưới ô tìm / ô
  chọn) - lộ ra khi Tìm chữ thêm ô ngôn ngữ. Khi tràn tự chừa lề dưới 14 px cho thanh cuộn (`Options_SizeChanged`, không
  tràn thì giữ chiều cao cũ); thu gọn hàng Tìm chữ (ô tìm 220 → 190, ô ngôn ngữ, nút "Copy chữ"). Build 0 warning; chưa
  xem lại trên GUI (2026-10-05)
- [ ] **[Đề xuất · Có thể]** Phương án A *Căn từng vùng* cả trang (tự chia ô như Soi 1 vùng nhưng không cần khoanh)
- [ ] **[Đề xuất · Nên có]** So sánh hàng loạt 2 thư mục ảnh (ghép theo tên file) → bảng tổng hợp giống / khác + báo
  cáo HTML — cho kiểm thử hồi quy nhiều màn hình 1 lần
- Giới hạn đã biết: OCR không chạy trên ARM64 (không có bản Tesseract native)

## Mcf.CrudDiagram.HtmlGenerator (ModuleH — `Note/ModuleH.txt`)

- [x] Dòng không có dữ liệu thì không vẽ
- [ ] Chạy UI thật (chọn thư mục → Đọc Excel → Xuất HTML → Mở HTML): index đủ 71 logic, tìm `MAM_BP`
  ra đúng các logic dùng bảng đó — PLAN.md ghi "chưa tự kiểm chứng bằng UI thật, cần user xác nhận"
- [x] Header bảng giữ nguyên khi scroll: `.table-scroll` cuộn cả 2 chiều, cao tối đa `100vh - 32px` (sticky chỉ dính theo
  khung cuộn gần nhất); `th` sticky + viền dưới bằng `box-shadow` (border-collapse làm mất viền khi dính); nhảy tới khối ID
  chừa 44px cho header. Kiểm bằng Edge: cuộn tới dòng 33 header vẫn ở trên, `#blk-...` không bị che. Cần xuất lại HTML
  để trang cũ có CSS mới (2026-10-02)

## Rdbms.HtmlGenerator (ModuleE)

- [x] Nhiều hồ sơ kết nối (dev / test / prod): combobox Hồ sơ + nút ⋯ (Thêm = sao chép hồ sơ đang chọn, Đổi tên, Xoá);
  mỗi hồ sơ có nguồn + 4 tab kết nối + file `{database} ({hồ sơ})`.db/.html riêng; config.xml cũ tự thành hồ sơ "Mặc
  định" (giữ tên file cũ). Unit test mới `Tests\Rdbms.HtmlGenerator.Tests` 12/12; GUI Sandbox: hồ sơ 26/26, bộ cũ
  29/29. Cập nhật F1, README (2026-10-16); thử tay với DB thật (dev / prod) theo dõi ở mục "Thử tay: So sánh schema" bên dưới
- [x] Đổi tiêu đề cửa sổ "Module E" → "Rdbms.HtmlGenerator - Từ điển dữ liệu (PostgreSQL / Oracle)", tiêu đề trong
  trang bỏ "Module E", dòng mô tả sửa đúng tên file `{tên database}.db/.html` (2026-10-09)
- [x] Không kết nối được thì báo hộp thoại thay vì trông như treo: timeout 10 giây (Postgres + Oracle), lỗi ghi vào
  log + ContentDialog kèm gợi ý (không tới được host / sai user-password / sai database, Service Name, SID).
  Build 0 warning (2026-10-09)
- [ ] Thử tay: bấm "1. Doc Database" với host không tới được (vd 192.168.145.107:1400) → hộp thoại sau ~10 giây
- [x] Thêm nguồn **MySQL / MariaDB** (`MySqlConnector`) và **SQL Server** (`Microsoft.Data.SqlClient` 7, không kéo
  Azure.Identity; Windows Authentication, `Host\Instance`). Nguồn đổi từ radio → **combobox** (nhớ lựa chọn); hộp thoại
  kết nối 4 tab, mở sẵn tab đang chọn. Tiêu đề đổi thành "Từ điển dữ liệu database". Thử bằng console: cả 4 nguồn ngắt
  đúng timeout khi host không tới được / cổng đóng; SQL Server đọc đúng trên LocalDB (khóa chính ghép, khóa ngoại 2 cột,
  view, MS_Description tiếng Việt, lọc schema, sai database → 4060). Build 0 warning (2026-10-09)
- [x] Nút **Cài đặt**: giới hạn thời gian kết nối (mặc định 10 giây), giới hạn thời gian truy vấn (mặc định 120 giây),
  tự mở HTML sau khi xuất; nút "Mặc định". Hộp thoại lỗi phân biệt không kết nối được / truy vấn quá giờ (2026-10-09)
- [x] Nút màu xanh chạy theo bước: đọc xong → "2. Xuat HTML" xanh, xuất xong → "Mo file HTML" xanh (trước đây luôn
  là nút 1); mở lại module tự tính bước từ file .db / .html có sẵn. Cài đặt thêm "Tự mở thư mục chứa file HTML sau khi
  xuất" (Explorer chọn sẵn file). Build 0 warning, app khởi động OK (2026-10-09)
- [x] Thử GUI trong Windows Sandbox (bản Release framework-dependent, không mạng, `.db` mẫu): combobox nhớ nguồn,
  hộp thoại mở sẵn tab đang chọn, Thử kết nối (thiếu Host / host không tới được → đỏ sau 10 giây / đổi tab xoá kết quả),
  Windows Authentication khoá ô Username, Lưu, Cài đặt (Mặc định / Lưu timeout 3 giây + mở thư mục), nút xanh bước
  2 → 3, Xuất HTML mở Explorer, đọc DB lỗi → hộp thoại "tối đa 3 giây" + nút 1 xanh lại: 20/20 (2026-10-09)
- [x] Cỡ chữ hàng nút không đồng nhất: 3 nút bước (gán Style Accent/Default của WinUI) bỏ qua style gọn chung nên chữ
  14 / padding to. SharedUI `CompactStyles.xaml` thêm `CompactButtonStyle` / `CompactAccentButtonStyle` (style ngầm định
  của Button dựa trên `CompactButtonStyle`); nút bước dùng 2 style này. Build solution 0 warning, Sandbox 20/20 (2026-10-09)
- [x] 27 nút `AccentButtonStyle` ở FileTools (12 trang), ImageCompare, Mcf.CrudDiagram / DbDef / Screen, ModuleB/C,
  ScreenCapture (Cài đặt) đổi sang `CompactAccentButtonStyle` — cùng cỡ với nút bên cạnh. Build solution 0 warning;
  Sandbox: mở từng module + mọi trang FileTools + cửa sổ Cài đặt ScreenCapture, không app nào văng, ảnh chụp đồng nhất
  (2026-10-09)
- [x] Cửa sổ hẹp: hàng nút bị cắt → tách 2 hàng (trên: Nguồn + Thiết lập, Cài đặt / Hướng dẫn dồn phải; dưới: 3 bước
  nối bằng mũi tên). Sandbox: cửa sổ ~650 px logic vẫn thấy đủ 7 nút, 21/21 (2026-10-09)
- [x] Bảng trùng tên ở 2 schema làm **cả lần đọc lỗi** (`UNIQUE constraint failed: Tables.TableName`) → chỉ tên trùng
  đổi thành `schema.bảng` (`TableNameQualifier`). Sửa kèm: khoá ngoại nhiều cột của PostgreSQL bị nhân chéo (đọc từ
  `pg_constraint` thay vì information_schema); gom khoá ngoại theo cả schema. Thử console: PostgreSQL 17 tạm (cổng riêng,
  đã xoá) + SQL Server LocalDB, đọc → SQLite → HTML OK (2026-10-09)
- [x] Đọc DB lỗi thì nút "2. Xuất HTML" tắt dù file .db cũ vẫn còn → giữ bật cho bản cũ (2026-10-09)
- [x] Nút **Huỷ** khi đang đọc DB (chỉ hiện lúc đọc, dừng ngay kể cả đang chờ kết nối, .db cũ giữ nguyên) (2026-10-09)
- [x] Giao diện có dấu: cửa sổ, hộp thoại, dòng trạng thái, log, trang HTML xuất ra ("Thiết lập kết nối", "1. Đọc
  database → SQLite", "Tên bảng...", "Khoá chính"...); F1 + README theo tên nút mới. Sandbox 29/29 (thêm: đọc lỗi vẫn
  xuất được .db cũ; Huỷ khi SQL Server chờ ở cổng không trả lời → dừng < 1 giây, không hộp thoại lỗi, .db cũ còn)
  (2026-10-09)
- [x] Nút **Thử kết nối** trong hộp thoại thiết lập (thanh nút Luu | Thử kết nối | Huy): thử bằng thông tin đang nhập
  ở tab hiện tại, chưa cần Lưu; báo phiên bản máy chủ + số bảng / view sẽ đọc (0 bảng = cảnh báo vàng), lỗi đỏ kèm gợi ý.
  Sửa kèm: Oracle sai Service Name trước đây bị báo nhầm "không tới được máy chủ" (ORA-12514 nằm trong ORA-50201);
  `BindByName = true` cho mọi lệnh Oracle (câu đọc bảng dùng `:owner` 2 lần - có thể lỗi ORA-01008 từ trước).
  Thử GUI bằng UI Automation trên LocalDB: thiếu Host / OK 2 bảng / OK 0 bảng / sai database; console: PostgreSQL sai
  mật khẩu (28P01), Oracle sai mật khẩu (1017) / sai Service Name (12514). Build 0 warning (2026-10-09)
- [ ] Thử Oracle với tài khoản thật sau khi thêm `BindByName` (máy dev không có mật khẩu Oracle / PostgreSQL để thử
  đường thành công)
- [x] Thông báo lỗi PostgreSQL lúc đăng nhập bị lỗi font khi máy chủ dùng locale tiếng Nhật (máy chủ gửi Shift-JIS
  trước khi thống nhất UTF-8, chữ vỡ thành "�p�X���[�h...") - phần "Chi tiết" thay bằng dòng "thông báo gốc bị sai bảng mã"
  + mã lỗi + nghĩa tiếng Nhật chuẩn (vd 28P01 パスワード認証に失敗しました); thông báo đọc được giữ nguyên (2026-10-23).
  Unit test 77/77 (thêm `ServerMessageTextTests`: tạo chữ vỡ thật bằng Shift-JIS → UTF-8)
- [ ] Thử tay với máy chủ PostgreSQL tiếng Nhật thật: sai mật khẩu → hộp thoại lỗi không còn chữ vỡ
- [x] Trang HTML thêm **số dòng ước tính** (menu trái + đầu bảng, từ thống kê của DB), bảng **Index** (cột, DESC,
  biểu thức, loại, INCLUDE / WHERE) và **Ràng buộc UNIQUE / CHECK** cho cả 4 nguồn; `.db` cũ vẫn xuất được, trang nhắc
  đọc lại. Thử console PostgreSQL 17 tạm + SQL Server LocalDB, ảnh HTML bằng Edge headless trong Sandbox, GUI Sandbox
  29/29 (2026-10-09)
- [x] Thử với **Oracle 19c thật** (ABLIC_ITA: 6.472 bảng / view, 245.309 cột, đọc 18 giây): số dòng 2.494 / 3.405 bảng có
  thống kê, 5.846 index, 142 UNIQUE + 2.445 CHECK (19.111 NOT NULL tự sinh bỏ đúng). Sửa thêm: index theo hàm hiện biểu
  thức thật thay cho SYS_NC...$ (ALL_IND_EXPRESSIONS, LONG); HTML bỏ trường rỗng → 52 MB còn 24 MB. Ảnh HTML trong
  Sandbox OK (2026-10-09)
- [ ] Thử index / ràng buộc / số dòng với MySQL thật
- [ ] **[Đề xuất · Có thể]** Schema rất lớn (24 MB HTML với 245k cột): cân nhắc nén dữ liệu trong trang hoặc tách file
  theo nhóm bảng nếu trình duyệt mở chậm
- [x] Đổi nguồn (vd Oracle → MySQL) vẫn trỏ file .db / .html của nguồn cũ: MySQL chưa đọc mà "2. Xuất HTML" vẫn bật
  và xuất ra bản Oracle; đọc MySQL thành công thì ghi đè `.db` của Oracle. Nguyên nhân: tên file tính theo nguồn của
  hồ sơ, nhưng nguồn chỉ ghi vào hồ sơ sau khi đã tính lại file đích. Unit test 12/12; GUI Sandbox 16/16 (đổi nguồn tắt /
  bật đúng nút, xuất đúng `mydb.html` / `ORCL.html`, file Oracle không bị ghi, đọc lỗi báo đúng cổng 3306, mở lại nhớ
  nguồn) (2026-10-21)
- [x] Giao diện mới: tiêu đề gọn, Cài đặt / Hướng dẫn cùng hàng tiêu đề; thẻ **Kết nối** (nhãn Hồ sơ / Nguồn thẳng cột,
  2 combobox cùng rộng, dòng tóm tắt Host:Port/Database + "đã đọc lúc …" / "chưa đọc lần nào" / nhắc Thiết lập kết
  nối); thẻ **Các bước** (3 nút có biểu tượng chia đều - cửa sổ hẹp không bị cắt, tiến trình chỉ hiện khi bận, trạng
  thái trong thẻ; đổi nguồn thì trạng thái nói nguồn mới đã đọc chưa thay vì giữ "Đã xuất ...ORCL.html"); **Nhật ký** có
  tiêu đề + nút **Copy** (chép mọi dòng log). Duyệt bằng ảnh trước / sau (Pictures\AppSuite_UI\Rdbms_2026-10-21).
  Cập nhật F1, README. Unit test 12/12; GUI Sandbox 29/29 + 26/26 + 21/21 (2026-10-21)
- [x] **So sánh schema** giữa 2 lần đọc (vd dev ↔ prod, bản cũ ↔ bản mới): nút "So sánh schema" trên cùng → chọn A / B
  từ các file .db (A chọn sẵn file của hồ sơ / nguồn đang chọn, Đổi chỗ, chọn trùng báo lỗi, chưa đủ 2 file báo cách
  tạo) → trang `So sánh {A} - {B}.html`: tóm tắt số bảng, bảng chỉ có ở A / B, bảng có thay đổi (cột thêm / bớt / kiểu /
  độ dài / Null / mặc định / khoá chính / mô tả; khoá ngoại, index, ràng buộc so theo nội dung, không theo tên hệ thống
  sinh), ô tích ẩn thay đổi chỉ khác mô tả; .db bản cũ thì bỏ qua index và ghi rõ. Cập nhật F1, README. Unit test 23/23
  (11 mới); GUI Sandbox 16/16 + ảnh trang kết quả (2026-10-21)
- [ ] Thử tay: So sánh schema với 2 DB thật (dev / prod) - kiểm tra trang kết quả có báo thừa / thiếu gì không
- [ ] Thử tay: đổi nguồn Oracle ↔ MySQL trên máy thật với DB thật, xuất HTML đúng database; Copy nhật ký rồi dán
- [ ] Thử MySQL với máy chủ thật (máy dev không có MySQL — mới thử được trường hợp không kết nối được)
- [ ] Thử tay GUI: combobox đổi nguồn, hộp thoại kết nối 4 tab (tích Windows Authentication khoá ô user/pass),
  hộp thoại Cài đặt (Lưu / Mặc định / Huỷ), tự mở HTML; regression PostgreSQL + Oracle với DB thật
- [x] **Lịch sử các lần đọc + "So với bản trước"**: trước khi "1. Đọc database" ghi đè, `.db` cũ chép vào
  `Data\Database\Lịch sử\{tên}\yyyy-MM-dd HHmmss.db`; đọc xong nhật ký ghi tóm tắt so với lần trước ("1 bảng mới, 2 bảng có
  thay đổi" / "Không có thay đổi" - khi đó không giữ bản trùng); nút "So với bản trước (đọc lúc …)" dưới trạng thái mở trang
  So sánh bản cũ ↔ bản đang dùng; hộp thoại So sánh schema liệt kê cả bản cũ; Cài đặt "Giữ lại số bản đọc cũ" (mặc định 10,
  0 = không giữ). Unit test 29/29 (6 mới `SchemaHistoryTests`); GUI Sandbox 30/30 với PostgreSQL 17 tạm trong Sandbox
  (2026-10-22)
- [x] Trang HTML: lọc **Tất cả / Bảng / View** (kèm số lượng, nhãn VIEW / MATERIALIZED VIEW, áp dụng cả cho tìm cột, nhớ lựa
  chọn) + ô **Tìm cả trong mô tả** (bảng / cột khớp comment, menu trái hiện mô tả khớp, tô chỗ khớp). Edge headless trong
  Sandbox 20/20 (2026-10-22)
- [x] **Excel định nghĩa bảng (テーブル定義書)**: nút "Excel định nghĩa bảng" (dòng "Xuất thêm") → `{tên} テーブル定義書.xlsx`:
  sheet テーブル一覧 (link sang từng sheet) + mỗi bảng / view 1 sheet (thông tin bảng, カラム定義 với データ型 / 桁数 tách riêng,
  インデックス, 外部キー link, 制約), in A4 ngang. **Kiểm tra chất lượng schema**: nút "Kiểm tra chất lượng" → trang HTML 8 quy
  tắc (Nên sửa: không khoá chính, khoá ngoại khác kiểu; Cân nhắc: khoá ngoại không index + CREATE INDEX, index trùng / bị
  bao trùm + DROP INDEX, chưa thống kê; Thông tin: thiếu mô tả bảng / cột, tên khác quy ước), link sang trang từ điển. Cập
  nhật F1, README. Unit test 50/50 (21 mới); GUI Sandbox 23/24 - mục còn lại do kịch bản tìm sai chuỗi (XML ghi `&apos;`),
  link đã kiểm tay trong file (2026-10-22)
- [x] **Bỏ qua bảng / view khi đọc** theo mẫu tên (Cài đặt, trống = đọc hết): vd `tmp_%, %_bk` - `%` / `*` nhiều ký tự, `?`
  1 ký tự, `_` là chữ thật; có dấu chấm thì so với `schema.bảng`; bỏ cả cột / khoá ngoại / index / ràng buộc của bảng đó;
  nhật ký ghi bảng nào bị bỏ. Cập nhật F1, README. Unit test 57/57 (7 mới `TableNameFilterTests`); GUI Sandbox 14/14 với
  PostgreSQL tạm (không mẫu đọc hết, có mẫu bỏ đúng 2 bảng, `tmpl_settings` giữ, xoá mẫu đọc lại đủ) (2026-10-22)
- [x] Hộp thoại **Cài đặt không cuộn được** (người dùng báo 2026-10-22: không thấy ô Bỏ qua bảng): ContentDialog tắt cuộn dọc
  của chính nó → ô "Giữ lại số bản đọc cũ" (từ sáng 2026-10-22) và "Bỏ qua bảng / view" bị cắt mất ở mọi cửa sổ thấp; kiểm thử
  UIA vẫn đặt được giá trị cho ô khuất nên không phát hiện. Sửa: ScrollViewer riêng, MaxHeight theo cửa sổ lúc mở; mô tả dưới
  các ô số thành TextBlock xuống dòng (Description của NumberBox bị cắt). GUI Sandbox: cuộn được, 2 ô cuối thấy trọn
  (2026-10-22)
- [ ] Thử tay: mở `{tên} テーブル定義書.xlsx` bằng Excel thật (Sandbox không có Excel) - xem bố cục, bấm link, xem trước khi in;
  Kiểm tra chất lượng với DB thật (Oracle lớn: số mục, tốc độ). Người dùng đã xuất thử Z_ADDON_IGUACU_BK (SQL Server) 2026-10-23
  → báo 既定値 dạng ((0)) (đã sửa, mục dưới); còn xem bố cục / in bản tiếng Anh / tiếng Việt
- [x] **Excel định nghĩa bảng: chọn ngôn ngữ + sửa từ lần xuất thử thật** (2026-10-23): Cài đặt → "Ngôn ngữ Excel định nghĩa
  bảng" Tiếng Nhật (mặc định, テーブル定義書) / Tiếng Anh (Table Definition, sheet Table List) / Tiếng Việt (Định nghĩa bảng,
  sheet Danh sách bảng) - tiêu đề, nhãn, ○ / ✓, định dạng ngày, tên file (mỗi ngôn ngữ 1 file); config.xml cũ → tiếng Nhật.
  Sửa: 既定値 của SQL Server hiện ((0)) / (getdate()) → bỏ ngoặc bao ngoài (0, getdate()) ở Excel, HTML và trang so sánh; phần
  đầu sheet bảng ghi giá trị vào cả 6 ô C..H của vùng gộp → chỉ ô đầu; 件数（概算） là chữ "1,997" → số định dạng #,##0. Cập nhật
  F1, README. Unit test 71/71; GUI Sandbox 31/31 (config cũ → Nhật, chọn Anh / Việt → Lưu → config.xml, xuất 3 file riêng
  đúng tên sheet / nhãn, mở lại app giữ lựa chọn, Mặc định / Huỷ)
- [x] Người dùng xuất thử bản tiếng Anh / tiếng Việt với DB thật (Z_ADDON_IGUACU_BK, 2026-10-23): đúng tên sheet, nhãn, ✓,
  ngày, mặc định 0 (không còn ((0))). Thêm: nút **Mở thư mục** cuối dòng "Xuất thêm" (luôn bấm được) - Explorer tại
  Data\Database chọn sẵn file vừa xuất (chưa xuất gì → file .db); định nghĩa CHECK của SQL Server bỏ ngoặc bao ngoài
  (([A]=(1) OR [A]=(0)) → [A]=(1) OR [A]=(0)) ở Excel + HTML. Cập nhật F1, README. Unit test 77/77; GUI Sandbox 6/6
- [x] **Sơ đồ quan hệ trong trang HTML** (2026-10-23): mỗi bảng có khung SVG tự vẽ (không thư viện) - bảng đang xem ở giữa,
  bảng con (có FK trỏ tới) bên trái, bảng cha bên phải; hộp chỉ ghi cột PK / FK liên quan, đường nối từ cột FK tới cột được
  tham chiếu (mũi tên, rê chuột xem cột); bấm hộp mở bảng đó (Back quay lại); tự tham chiếu = vòng cung; bảng ngoài file = viền
  đứt; tối đa 8 bảng mỗi bên + "+N bảng khác"; thu gọn được; sáng / tối. Cập nhật F1, README. Thử bằng template + dữ liệu mẫu,
  ảnh Edge headless (orders 6 bảng, categories tự tham chiếu, tenants 15 bảng con, giao diện tối, bấm hộp → customers)
- [ ] Thử tay: xuất lại HTML của DB thật (Z_ADDON_IGUACU_BK / Oracle) → xem sơ đồ với bảng nhiều khoá ngoại, tên dài
- [ ] Thử tay: đọc lại DB thật 2 lần (có / không đổi schema) → xem dòng nhật ký + nút "So với bản trước"; trang HTML thử lọc
  View và tìm theo mô tả tiếng Việt / tiếng Nhật
- [x] ~~Bảng cùng tên ở 2 schema khác nhau (vd dbo.X và sales.X)~~ — thực tế không phải bị gộp mà làm cả lần đọc lỗi;
  đã sửa 2026-10-09 (xem mục bên trên)
- [x] Trang HTML: **Tra cột hàng loạt** - dán danh sách (mỗi dòng 1 tên): tên tiếng Nhật (dòng đầu mô tả / comment, hoặc tên
  Nhật từ Excel) → tên cột, tên cột → tên tiếng Nhật, dán lẫn được; khớp nguyên tên, toàn khổ / nửa khổ, hoa / thường, khoảng
  trắng không tính. Kết quả giữ thứ tự dòng: 1 tên ra nhiều kết quả ghi hết "data_no (3 bảng) / dt_no (1 bảng)" tô vàng,
  không thấy để trống tô đỏ; cột Có ở bảng link sang bảng (Back quay lại khung tra). Tuỳ chọn chỉ tra trong bảng đang chọn,
  theo lọc Tất cả / Bảng / View; Copy cột Kết quả để dán Excel. Cập nhật F1, README. Unit test 77/77; thử trang bằng Edge
  headless 31/31, 200k cột tra 500 dòng ~60 ms, ảnh sáng / tối (2026-11-11)
- [x] Tra cột hàng loạt - ô **Cách khớp**: Khớp nguyên tên / Bắt đầu bằng / Kết thúc bằng / Chứa (comment mỗi DB 1 kiểu, vd
  "データＮＯ // #MA.IF_DATA_NO // Data No." - không cắt cứng theo dấu, người dùng chọn); khớp 1 phần so với cả mô tả, dòng
  khớp tên cột thì chỉ ra tên Nhật (không trộn 2 chiều), tối đa 20 kết quả mỗi dòng (Copy lấy đủ), trình duyệt nhớ lựa chọn.
  Schema lớn: dò bằng 1 chuỗi nối mọi khoá + indexOf, tra từng đợt có báo "Đang tra x / n". Cập nhật F1, README. Unit test
  77/77; Edge headless 46/46; 200k cột 500 dòng: DB thường ~0,1 s, xấu nhất ~2 s không đứng trang (2026-11-11)
- [x] Tra cột hàng loạt - cột **Mô tả khớp**: tra từ tiếng Nhật ra tên cột thì hiện đúng mô tả đã khớp (vd 貸借区分 → dc_type,
  "貸借区分 // #MA.DC_TYP // Dr/Cr type"; khớp 1 phần hiện cả mô tả nhiều dòng; nhiều kết quả ghi theo từng tên cột); chiều tên
  cột → tiếng Nhật để trống; Copy vẫn chỉ cột Kết quả. Cập nhật F1, README. Unit test 77/77; Edge headless 56/56 (2026-11-11)
- [x] Tra cột hàng loạt - ô **Phạm vi** thay ô tick "Chỉ tra trong bảng đang chọn": Tất cả bảng (theo lọc) / Bảng đang chọn /
  Danh sách bảng nhập vào (tên bảng hoặc tên tiếng Nhật của bảng, cách nhau xuống dòng / dấu phẩy / khoảng trắng, không
  theo lọc Bảng / View, báo "Tra trong n bảng" + tên không có bảng). Cập nhật F1, README. Unit test 77/77; Edge headless
  68/68 (2026-11-11)
- [x] Tra cột hàng loạt - ô tick **Hiện nhiều dòng** (góc phải trên bảng kết quả): cột Mô tả khớp và Có ở bảng mỗi mô tả /
  mỗi bảng 1 dòng (nhiều kết quả thì thụt dưới tên cột), bỏ tick về nối " / " trên 1 dòng; trình duyệt nhớ lựa chọn; Copy
  không đổi. Cập nhật F1, README. Unit test 77/77; Edge headless 76/76 (2026-11-11)
- [x] Trang HTML - tìm nâng cao (đợt 1): **nhiều từ** ở ô Tên bảng / Tên cột (phải chứa đủ mọi từ, ô Tách từ: Khoảng trắng /
  , / ; / | / Không tách / Khác + ký tự tự nhập); **Bộ lọc nâng cao**: Kiểu dữ liệu (từ DB, bỏ độ dài, kèm số cột), Mô tả cột
  có / chưa có (lọc bật là tìm cả khi ô Tên cột trống); kết quả tìm cột **phân trang 200 dòng**, nút **Nhóm theo bảng /
  Danh sách phẳng** (phẳng: cột Bảng, bấm tiêu đề sắp xếp tăng / giảm / gốc), tiêu đề nhóm link sang bảng, Back về đúng
  trang kết quả; bấm **tên cột → hộp thoại chi tiết** (đủ thuộc tính, khoá ngoại 2 chiều, index, cột cùng tên ở bảng khác -
  khác kiểu tô đỏ). Cập nhật F1, README. Unit test 77/77; Edge headless 47/47 (mới) + 76/76 (cũ); 300k cột mọi thao tác
  < 150 ms (2026-11-11)
- [x] Trang HTML - đợt 2: **từ khoá vào địa chỉ trang** `#search?t=..&c=..` (Tên bảng / Tên cột, lọc Bảng / View, Tìm cả
  mô tả, Tách từ, Kiểu, Mô tả, bảng chọn, trang, kiểu xem, sắp xếp): Back / Forward đi qua từng lần tìm (chốt khi ngừng gõ
  1,5 giây / Enter / bấm kết quả; đổi trang / kiểu xem không thêm bước), bookmark / gửi link mở đúng kết quả, nút **Copy
  link**; **lịch sử tìm**: bấm vào ô Tên bảng / Tên cột trống hiện 20 lần gần nhất (↑ ↓ Enter, × xoá, Xoá hết); trang
  **Thống kê cột** 3 tab: Cùng tên khác kiểu (ô Bỏ qua độ dài), Cùng tên khác mô tả, Cột dùng chung nhiều nhất - bấm dòng
  xem bảng theo từng kiểu / mô tả, ô Lọc, Copy bảng, theo lọc Bảng / View. Cập nhật F1, README. Unit test 77/77; Edge
  headless 79/79; 300k cột: thống kê mở lần đầu ~0,5 s, mọi thao tác khác < 100 ms (2026-11-12)
- [ ] Thử tay: xuất lại HTML của DB thật → thử Back / Copy link / lịch sử, Thống kê cột với schema thật (xem tên cột khác
  kiểu / khác mô tả có hợp lý không)
- [ ] Thử tay: xuất lại HTML của DB thật → Tra cột hàng loạt với danh sách tên tiếng Nhật thật, thử 4 cách khớp
- [x] Tra cột hàng loạt - ô Danh sách bảng nhập vào có **ký tự đại diện** (người dùng chốt 2026-11-13: làm theo đề xuất, cần
  `*` ở giữa tên, ô danh sách cột chưa cần): `*` = bao nhiêu ký tự cũng được (t_ma*, *_sub, t_*_sub, *ma*), `?` = đúng 1 ký tự,
  `-mẫu` = loại trừ (-*_bk; chỉ có loại trừ thì bỏ khỏi mọi bảng); khớp cả tên tiếng Nhật, không phân biệt hoa / thường,
  ＊ ？ full-width cũng được; dòng báo "t_ma* → 52 bảng · -*_bk → bỏ 3 bảng", mẫu 0 bảng chữ đỏ. Cập nhật F1, README. Edge
  headless (qua DevTools) 17/17 + bộ cũ 79/79; 300k cột: đọc mẫu ~30 ms như dán tên đủ (lần đầu với bộ bảng mới vẫn
  phải dựng chỉ mục cột như trước: 7.500 bảng ~1,5 s) (2026-11-13)
- [ ] Thử tay: xuất lại HTML của DB thật → Tra cột hàng loạt, ô Danh sách bảng thử t_ma* / t_*_sub / -*_bk
- [ ] **Sơ đồ ER (từ việc tìm hiểu A5M2, người dùng chốt 2026-11-27: làm ở đây thay vì trang mới trong DbTools)** - mở rộng
  sơ đồ quan hệ quanh 1 bảng đang có trong HTML: (a) sơ đồ tổng theo schema (DB thật ~3000 bảng: chỉ tên bảng, tìm bảng,
  phóng to / kéo, bấm bảng sáng các bảng nối; FK khác schema vẫn nối), (b) quanh 1 bảng 2 bước (hiện 1 bước, tối đa 8 hộp /
  bên), (c) đoán quan hệ khi DB không khai FK (DB mcframe) theo tên cột + kiểu, nét đứt, giữ / bỏ; mức hiển thị như A5M2, tên
  logic từ chú thích. Chi tiết A5M2 ở mục DbTools "Tìm hiểu A5M2". Chưa làm - xem hết A5M2 trước
- [ ] **Trigger + thông tin riêng PostgreSQL** trong HTML / Excel định nghĩa bảng (người dùng chốt 2026-11-27, làm trước Markdown):
  trigger của bảng (tên, sự kiện, thời điểm, điều kiện, hàm), thông tin riêng PG (owner, tablespace, có index / rule / trigger,
  RLS như `pg_tables` A5M2 hiện; cân nhắc thêm partition, số dòng ước tính). Chưa làm
- [ ] Xuất Markdown định nghĩa bảng (1 file / bảng như A5M2) - để khi nâng cấp sau

## ModuleC

- [x] Nút "Huong dan su dung" đã gắn cửa sổ Hướng dẫn chung (SharedUI.Help.HelpWindow, F1) - không còn placeholder (kiểm lại 2026-10-22)
- [ ] **[Đề xuất · Có thể]** Nhớ thư mục nguồn lần trước như Mcf.Screen / Mcf.CrudDiagram (ModuleB, ModuleC,
  Mcf.DbDef.HtmlGenerator chưa lưu)

## CsvEditor (ModuleF — `Note/ModuleF.txt`)

- [x] Chọn vùng ô (kéo chuột, Shift+bấm, Shift+mũi tên, Ctrl+Shift+mũi tên), Ctrl+C / Ctrl+V theo vùng dạng Tab (dán qua lại Excel, bỏ cột ẩn và dòng bị lọc, 1 bước Hoàn tác, chép 1 ô dán lên vùng thì điền cả vùng), Đếm / Tổng / TB ở thanh trạng thái, chuột phải thêm Sao chép cả dòng. Cập nhật F1, README. Unit test 180/180; GUI Sandbox 22/22, lặp Shift+mũi tên 20/20, toàn bộ 46/47 (bấm đúp giả lập) (2026-11-04)
- [x] Thử tay: dán qua lại với Excel thật - người dùng báo OK (2026-11-06)
- [ ] Thử tay: kéo chọn vùng bằng chuột thật, bấm đúp sửa ô sau khi có chọn vùng
- [x] Sửa lỗi: kéo chọn vùng khi đang sửa ô làm con trỏ nhảy lên ô Lọc đầu tiên (`Grid.Focus` chạy cả sau cú bấm thường, lúc đang sửa DataGrid chuyển tiêu điểm cho ô con). Nay chỉ gọi sau khi thật sự kéo, ghi ô đang sửa trước. Unit test 180/180; GUI Sandbox chọn vùng 22/22, kịch bản sửa + kéo 4/4 (2026-11-05)
- [ ] Người dùng báo (bản Release 2026-11-05, file 123 cột, sau khi dán): dòng tô xanh đứng yên, bấm dòng khác không đổi. Chưa tái hiện: thử ngẫu nhiên 110 thao tác (bấm, bấm đúp, kéo chọn, kéo điền, chép, dán, hoàn tác, F2, Tab, Esc) trên đúng bản đó không kẹt lần nào. Chưa biết có liên quan tới lỗi con trỏ nhảy ở trên không. Gặp lại thì ghi: thao tác ngay trước đó, Esc có hết không, phím mũi tên có đổi dòng không
- [x] Kéo chọn vùng / kéo điền ra ngoài mép bảng thì tự cuộn (trên, dưới, trái, phải; càng xa mép càng nhanh, cột chậm hơn dòng; kéo vào lại hoặc thả chuột thì dừng; vùng bắt đầu ở cột cố định không cuộn ngang). Kéo quá 4 px là giữ con trỏ để kéo vọt thẳng ra ngoài cửa sổ vẫn nhận. Sửa kèm lỗi có từ trước: núm kéo điền nằm ngay sau chữ thay vì góc ô, khung xem trước kéo điền rộng 0 ở ô trống. Unit test 197/197; GUI Sandbox 20/20 (2026-11-10)
- [x] Giãn cột vừa nội dung như Excel: bấm đúp vạch ngăn bên phải tên cột, chuột phải tiêu đề → Giãn vừa nội dung / Giãn vừa tất cả cột, Cột ▾, Ctrl+Shift+W. Đo cả cột (dòng đang hiện), 100–800 px; sửa ô không tự giãn (người dùng chọn). Cập nhật F1, README. Unit test 197/197; GUI Sandbox (chung đợt trên) (2026-11-10)
- [ ] Thử tay: kéo ra mép bằng chuột thật (tốc độ cuộn có vừa không), bấm đúp mép cột bằng chuột thật
- [x] Ghi log + bản khôi phục khi app gặp lỗi: `Logs\csveditor-<ngày>.log` (giữ 14 ngày; mở / lưu / xuất file, mọi lỗi kèm stack; không ghi nội dung ô); bắt lỗi không xử lý được (giao diện, luồng nền); mọi lỗi khi mở file báo hộp thoại thay vì tắt app. App tắt vì lỗi mà còn thay đổi chưa lưu → chép bảng ra `Data\Recovery` (file gốc không đụng tới); lần mở sau hỏi Mở bản khôi phục (gắn lại file gốc, ● chưa lưu, Ctrl+S ghi vào file gốc, không vào File gần đây) / Xoá / Để sau. Cập nhật F1, README. Unit test 205/205; GUI Sandbox gây lỗi thật 24/24 (2026-11-10)

Đánh giá giao diện theo ui-ux-pro-max (quy tắc WinUI / UX + ảnh Sandbox ~1010×600 logical, 2026-11-04):
- [x] Thẻ lọc tràn: 5 thẻ cùng lúc thì thẻ cuối bị cắt → `Views/WrapPanel` tự xuống hàng (vị trí tính ở `Services/WrapLayout`, có unit test) (2026-11-04)
- [x] Tìm / Thay thế: hộp thoại che bảng → thanh tìm `Views/FindBar` (Ctrl+F / Ctrl+H, Enter / Shift+Enter, Esc), kết quả tự tính lại khi sửa / lọc / sắp xếp để Thay thế tất cả không ghi nhầm ô; ô trống không báo gì; tìm chỉ ở cột đang hiện. Sửa 2 lỗi sập app có từ trước: gõ regex dở ("("), nhảy tới ô ở cột đang ẩn. Cập nhật F1, README. Unit test 146/146; GUI Sandbox 31/31 (2026-11-04)
- [x] Thay thế tất cả chỉ thay phần chữ khớp như Excel (`SearchService.CreateReplacer`; Khớp toàn bộ ô thì thay cả ô, Regex dùng được $1) - người dùng chọn. Unit test 155/155 (2026-11-04)
- [x] Thanh trạng thái: tên file và thông báo tự rút gọn "..." kèm tooltip, không tràn khi tên file dài; thông báo đậm hơn (Opacity 0.6 → 0.8, đã đo 8.6:1 trên nhãn cùng độ đậm); chiều cao cố định, nút Huỷ hiện ra không làm bảng nhảy (2026-11-04)
- [x] Nhãn bảng mã / dấu phân cách → gộp thành 1 nút thật có ▾, Tab + Enter được, khoá khi chưa có file (2026-11-04)
- [x] Bảng gọn: dòng thấp nhất ~27 logical (12 dòng thay vì 10 ở cửa sổ 600 logical, ẩn ô lọc thì 13); Cột ▾ → Hiện ô lọc dưới tên cột. Duyệt ảnh trước / sau: chọn phương án B, gọn luôn luôn (2026-11-04)
- [x] Bảng dễ đọc: kẻ ô, vạch ngăn cột cố định (`FrozenDivider`); số giữ canh trái theo lựa chọn của người dùng. Cập nhật F1, README. GUI Sandbox 46/47 + sửa ô bằng F2 3/3 (mục không đạt: bấm đúp giả lập không vào chế độ sửa) (2026-11-04)
- [x] Ô có xuống dòng (2026-11-04): dòng gọn cố định làm cắt mất dòng đầu / cuối → chiều cao tối thiểu 26, ô nhiều dòng tự cao lên. Sửa lỗi mất dữ liệu có từ trước: F2 + Enter trên ô nhiều dòng làm mất các dòng sau (ô nhập 1 dòng) → ô nhập nhiều dòng, Enter = ghi, Shift+Enter = xuống dòng. Sửa lỗi hỏng xuống dòng: DataGrid ghi chữ thô (\r) đè giá trị, lưu ra CR thay vì CRLF, Hoàn tác không về đúng → `Services/CellText`, bộ gán `CsvRow[]`. Unit test 169/169; GUI Sandbox ô nhiều dòng 17/17
- [x] Shift+Enter xuống dòng ở mọi ô khi sửa (trước đây chỉ ô đã có xuống dòng), F2 chọn cả ô thì xuống dòng ở cuối chữ, không xoá; tắt gạch đỏ chính tả ở ô sửa. Cập nhật F1, README. Unit test 169/169; GUI Sandbox 10/10 (2026-11-04)
- [x] Người dùng thử tay: bấm đúp sửa ô bằng chuột thật ở dòng gọn - OK (2026-11-04)
- [x] Thanh công cụ ở cửa sổ hẹp (người dùng báo 2026-11-04, cửa sổ ~948 logical): dưới 1040 logical chỉ còn icon + tooltip, bỏ khoảng trống thanh cuộn, thêm tên trợ năng cho 6 nút. Thẻ nền đặc cho bảng: đã thử, người dùng chọn giữ nền hiện tại (2026-11-04)
- [x] Lọc ra 0 dòng: giữa bảng hiện lời nhắc + nút Bỏ lọc. Chưa có cột: khoá Xuất, Dòng, Cột, Tìm, Đi tới dòng, Lọc, Sắp xếp, Thống kê, Xem dọc; Bảng trống rồi huỷ thì về màn hình bắt đầu (2026-11-04)
- [x] Trợ năng: mọi nút có tên (19/19 trên màn hình đã kiểm tra), ô lọc tên theo cột ("Lọc cột Mã đơn"), nút trong hộp thoại Lọc / Sắp xếp; Alt hiện chữ tắt 15 nút (`AccessKey`). Cập nhật F1, README. Unit test 169/169; GUI Sandbox 7/7, toàn bộ 46/47 (2026-11-04)
- [x] Việt hoá: hộp thoại Lọc (Thoả mãn tất cả / 1 trong các điều kiện, Phủ định), Tìm, Thống kê (Nhỏ nhất / Lớn nhất), Chọn bảng mã / dấu phân cách; thống nhất "Huỷ"; "Dòng: 60"; Trước / Sau dùng icon. Cập nhật F1, README. Unit test 137/137; GUI Sandbox 44/46 (2 lỗi do cách kiểm tra, ảnh cho thấy đúng) (2026-11-04)
- [x] Icon Mở đổi sang thư mục nét mảnh, cùng kiểu các icon khác (2026-11-04)
- [x] File gần đây: tên file và thư mục tự rút gọn "..." (Grid thay StackPanel ngang), rê chuột xem đủ đường dẫn (2026-11-04)
- [x] Chế độ tối: thanh tiêu đề tối theo app (`AppWindow.TitleBar.PreferredTheme`), Sandbox đạt, chưa xem trên máy thật (2026-11-04)
- [ ] Thanh tiêu đề chế độ tối ở các module khác: mới sửa CsvEditor, có thể đưa vào `SharedUI`
- [x] Chọn giao diện ngay trong app (Theo Windows / Sáng / Tối) như MeRon: nút bảng màu cạnh `?`, lưu `Data\Config\settings.json` (hỏng → Theo Windows), áp dụng lúc mở app cho cả hộp thoại, thanh tiêu đề, cửa sổ Hướng dẫn; đổi xong hỏi Mở lại ngay (còn thay đổi thì hỏi Lưu / Không lưu / Huỷ trước, mở lại đúng file đang mở) / Để lần sau. Cập nhật F1, README. Unit test 213/213; GUI Sandbox 33/33 (2026-11-11)
- [ ] Thử tay trên máy thật: đổi giao diện CsvEditor, Mở lại ngay khi đang mở file

- [x] Các tính năng theo spec: mở/lưu CSV/TSV (tự nhận delimiter/encoding), sửa ô, thêm/xoá dòng/cột,
  đổi tên cột, Find/Replace, Filter, Sort nhiều cột, Statistics, Undo/Redo, context menu, validation
- [x] Unit test theo spec: Open, Save, Search, Sort, Filter, Statistics, Undo, Redo — `Tests\CsvEditor.Tests`
  (xUnit v3), 70/70 đạt trên máy dev và trong Windows Sandbox không cài .NET (2026-09-29)
- [x] Bug tìm ra nhờ test: tooltip Undo sau Xóa cột hiện sai tên cột, xoá cột cuối thì văng
  `ArgumentOutOfRangeException` — đã sửa `RemoveColumnCommand` (2026-09-29)
- [x] Sort/Filter/Statistics đọc số theo culture máy — máy vi-VN/de-DE hiểu "2.5" thành 25 (sắp xếp,
  lọc, tổng sai). Sửa: `Services/CsvNumber` đọc dấu chấm thập phân trước, rồi dấu thập phân của máy,
  không đoán dấu phân nhóm; +15 test culture, 85/85 đạt trên máy dev và Sandbox (2026-09-29)
- [x] Dọn 5 warning `WMC1506`: bind thẳng vào thuộc tính có thông báo của ViewModel (`IsBusy`,
  `IsDirty`, `Issues.Count`), bỏ `Bindings.Update()` chạy lại mọi binding sau mỗi thay đổi (2026-09-29)
- [x] 2 thiếu sót lộ ra khi bỏ `Bindings.Update()` (đã sửa, có test): nút Undo/Redo không bật lại
  (thiếu `NotifyCanExecuteChanged`); mở file mới không tắt nút Clear Filter/Clear Sort (2026-09-29)
  — build 0 warning; GUI Sandbox 11/11, unit test 89/89
- [x] Mở file không có dòng tiêu đề: checkbox "Dòng đầu là tiêu đề" cạnh Open (người dùng chọn, không đoán); bỏ tick →
  cột `Cột 1`…, số cột theo dòng dài nhất, Save không ghi dòng tên cột; đổi khi đang mở → mở lại (hỏi nếu chưa lưu).
  Kèm sửa: mở lại sau Save As đọc nhầm file cũ. Unit test 93/93, GUI Sandbox 16/16 (2026-10-02)
- [x] `PLAN.md` lỗi thời ("Bỏ unit test", mục "Rủi ro chưa kiểm chứng", Sort đọc số theo culture) —
  cập nhật theo test 89/89 + GUI Sandbox 11/11 + `CsvNumber` (2026-09-30)
- [x] Hỏi *Lưu / Không lưu / Hủy* khi còn thay đổi chưa lưu lúc đóng cửa sổ, Open file khác, mở lại (đổi encoding /
  delimiter, đổi "Dòng đầu là tiêu đề"); Lưu khi chưa có file → Save As; huỷ Save As / lưu lỗi → dừng, không mất thay
  đổi. Lưu lỗi (file bị khoá…) báo hộp thoại thay vì văng app. GUI Sandbox (21 bước, cả 2 việc) đạt (2026-10-02)
- [x] Chế độ có tiêu đề, dòng dài hơn header: tự thêm cột `Cột N` cho phần dư (+ 1 cảnh báo; tên cột ghi vào dòng tiêu
  đề khi lưu) — trước đây field thừa bị cắt khi Save. Cảnh báo lệch cột tính lại sau sửa so với số field phổ biến nhất
  (không báo cả bảng khi chỉ 1 dòng dài). Unit test 96/96 (2026-10-02)
- [x] Kéo-thả file `.csv/.tsv/.txt` vào cửa sổ để mở; nút 🕘 *File gần đây* (10 file, `Data\Config\recent-files.json`,
  file đã xoá → báo + bỏ khỏi danh sách, *Xoá danh sách*); `Ctrl+O` = Open; mở lỗi (file khoá…) báo hộp thoại thay vì văng
  (2026-10-02)
- [x] *Export .xlsx* (Open XML SDK, ghi streaming + file tạm): xuất các dòng đang hiện theo lọc / sắp xếp; số thật ghi
  thành số, mã `00123` / 16 chữ số / `=…` giữ dạng chữ; tiêu đề đậm + cố định + nút lọc; báo khi vượt giới hạn Excel.
  *Go To* `Ctrl+G` (theo số dòng đang hiện). Copy / Paste dạng Tab bọc `"…"` như Excel (ô nhiều dòng dán sang Excel đúng
  1 ô). Unit test 120/120 (2026-10-02)
- [x] Thử tay trên máy thật: kéo-thả file từ Explorer vào CsvEditor (Sandbox không tự động hoá được: UIPI chặn thả từ
  Explorer vào app chạy quyền cao); mở file .xlsx vừa xuất bằng Excel thật (Sandbox không có Excel) — OK (2026-10-05)
- [x] **[Đề xuất · Có thể]** ~~Cố định (freeze) cột đầu khi cuộn ngang; ẩn / hiện cột~~ (xong 2026-11-03, xem dưới); ~~tự giãn độ rộng cột~~ (xong 2026-11-10)
- [x] **Thiết kế lại giao diện - đợt 1 (mục 1–4 của đề xuất 2026-11-02)** (2026-11-03, duyệt qua bản nháp + ảnh trước /
  sau trong Sandbox, ảnh ở `Pictures\AppSuite_CsvEditor_giao_dien_moi_2026-11-03`): (1) thanh công cụ tiếng Việt
  `Mở 🕘 Lưu Xuất▾ | ↶ ↷ | Dòng▾ Cột▾ | Tìm → Lọc Sắp xếp 📊 … ?` vừa 1 hàng ở ~1000 px (trước ~20 nút, tràn), giữ mọi phím
  tắt; tiêu đề cửa sổ = tên file (● khi chưa lưu) thay "Module F - CSV/TSV Editor"; ô "Dòng đầu là tiêu đề" xuống thanh
  trạng thái cạnh encoding / delimiter; (2) màn hình bắt đầu: vùng kéo-thả, Mở file..., Bảng trống, file gần đây bấm để mở;
  (3) thẻ `Hiện x / y dòng` · `Lọc: … ✕` · `Ô lọc: … ✕` · `Sắp xếp: … ↓ ✕` (bấm chữ = sửa) thay nút Clear Filter / Clear Sort
  và nút ✕ góc bảng; (4) menu chuột phải tiếng Việt - trên ô: Sao chép, Dán, Lọc / Lọc bỏ theo giá trị ô, Chèn / Nhân bản
  / Xoá dòng; trên tiêu đề cột (mới): Sắp xếp tăng / giảm, Bỏ ô lọc cột, Đổi tên, Chèn cột bên phải, Xoá cột. Kèm: Cột ▾ khi
  chưa chọn ô thì thanh trạng thái nhắc (trước im lặng). Cập nhật F1,
  README. Build 0 warning, unit test 120/120; GUI Sandbox: mở file qua 🕘, Dòng ▾, chuột phải ô → lọc theo giá trị (12 / 60
  dòng), chuột phải tiêu đề → sắp xếp giảm, thẻ + tiêu đề cửa sổ đúng
- [x] **Ô lọc ở tiêu đề cột hụt so với cột 1 đoạn** (người dùng báo, file 123 cột, 2026-11-03; lỗi có từ trước đợt giao diện
  mới): template tiêu đề của Toolkit DataGrid chừa cột `Auto` MinWidth 32 cho mũi tên sắp xếp (app không sắp xếp bằng bấm
  tiêu đề) và căn trái ContentPresenter, nên ô lọc chỉ rộng bằng MinWidth 64 của TextBox, tên cột bị cắt sớm, nút ✕ xoá ô
  lọc nằm trong phần bị cắt (không bao giờ thấy). Đặt Width cũ theo tiêu đề không có tác dụng. Sửa: `FilterTextBox_Loaded`
  bỏ cột mũi tên + giãn ContentPresenter, ô lọc `Stretch`; bỏ luôn phần nới cột +16 px vừa thêm (nguyên nhân "Thành tiề" là
  32 px này). Unit test 120/120; GUI Sandbox: khoảng hở ô lọc → cột kế 74 → 26 px (= Padding + vạch), tên cột đủ chữ, gõ
  "5003" → Hiện 1 / 5 dòng + thẻ Ô lọc + nút ✕ trong ô hiện
- [x] **Tự nhận Shift-JIS** (người dùng yêu cầu 2026-11-03 - trước phải bấm đổi bảng mã mỗi lần): file không BOM, không
  phải UTF-8 hợp lệ mà đọc trọn vẹn theo Shift-JIS (CP932, có ký tự mở rộng ①, ㈱) → mở bằng Shift-JIS, nhãn "Shift-JIS",
  lưu lại đúng từng byte. Có kana (cả kana nửa cỡ ｶﾅ) hoặc 2 kanji liền nhau → không cảnh báo; không thì vẫn dùng kèm cảnh
  báo "đoán là Shift-JIS" (file Latin-1 có é… đôi khi cũng ghép thành cặp Shift-JIS hợp lệ). Kèm sửa: mẫu 8 KB đầu cắt giữa
  1 chữ nhiều byte không còn bị coi là "không phải UTF-8" (file UTF-8 tiếng Nhật / Việt > 8 KB có thể bị báo nhầm, và với
  bước Shift-JIS mới thì có thể bị đọc nhầm). Màn hình bắt đầu: trước đó ghi nhầm "tự nhận Shift-JIS" khi chưa làm - giờ đúng.
  Cập nhật F1, README, PLAN. Unit test 125/125 (+5: Shift-JIS có / không kana, lưu giữ byte, mẫu cắt giữa chữ, Latin-1);
  GUI Sandbox 8/8 (nhãn Shift-JIS, tiêu đề / ô tiếng Nhật, ㈱, kana nửa cỡ, không cảnh báo)
- [x] **Xem dọc 1 dòng** (người dùng yêu cầu 2026-11-03 - file IF 123 cột phải cuộn ngang để đọc 1 bản ghi): nút ▤ cuối
  thanh công cụ / `Ctrl+R` / chuột phải ô → *Xem dọc dòng này* mở khung 400 px bên phải: "Dòng x / y", ˄ ˅ sang dòng trên /
  dưới, ✕ đóng, ô *Tìm cột hoặc giá trị*, danh sách `số. tên cột | ô giá trị`. Sửa trong khung: rời ô / Enter ghi vào bảng
  (1 bước Hoàn tác), Shift+Enter xuống dòng trong ô, Esc trả lại; Hoàn tác / Làm lại cập nhật khung; khung theo dòng đang
  chọn trên bảng. Cập nhật F1, README. Unit test 125/125; GUI Sandbox 17/17 (file 123 cột: chưa chọn dòng → nhắc, chọn dòng 3
  → 123 ô đúng giá trị, tìm "ext" → 3 cột, tìm theo giá trị, sửa CO_CD → bảng + tiêu đề ●, Hoàn tác → khung về cũ,
  dòng dưới / trên, đóng → nút tắt)
- [x] **Đi tới cột theo tên** (người dùng yêu cầu 2026-11-03): Cột ▾ → *Đi tới cột...* / `Ctrl+Shift+G` mở hộp thoại gõ 1
  phần tên cột - gợi ý `số. tên` (trùng tên → vị trí cột nếu gõ toàn số → bắt đầu bằng → chứa, `Services/ColumnFinder`),
  chọn gợi ý hoặc Enter = cột khớp nhất, không khớp → báo trong hộp thoại; cuộn ngang tới cột, giữ dòng đang chọn, thanh
  trạng thái `Cột x/y: tên`. Lỗi phát hiện khi test: phím tắt gắn ở cả khung cửa sổ làm rê chuột đâu cũng nổi tooltip
  "Ctrl+Shift+G" → tắt (`KeyboardAcceleratorPlacementMode="Hidden"`); gõ "2" ban đầu nhảy tới ITEM_012 (luật "số chỉ là vị trí
  khi không tên nào chứa số đó") → đổi: vị trí cột ưu tiên, chỉ sau tên trùng hẳn. Cập nhật F1, README. Unit test 131/131
  (+6 ColumnFinder); GUI Sandbox 14/14 (file 123 cột: ext_data → EXT_DATA_NO, item_120 / số 2, không khớp, Ctrl+Shift+G + gõ
  thật → 10 gợi ý ITEM_090..099, ↓↓ Enter → ITEM_091, không còn tooltip khi rê chuột)
- [x] **Ẩn / hiện cột, cố định cột** (người dùng yêu cầu 2026-11-03; mục cũ "[Đề xuất · Có thể] Cố định cột đầu; ẩn / hiện
  cột" - còn lại tự giãn độ rộng cột): chuột phải tiêu đề → *Ẩn cột này* / *Cố định cột 1 – N (đến cột này)* / *Bỏ cố định
  cột*; Cột ▾ → *Ẩn / hiện cột...* (tick từng cột, ô tìm, Hiện tất cả / Bỏ tick tất cả, phải còn ≥ 1 cột), *Cố định đến cột
  đang chọn*, *Bỏ cố định cột*. Chỉ là cách xem - lưu / xuất Excel / Xem dọc vẫn đủ cột. Thẻ `Đang ẩn N cột: 5 tên đầu, … ✕`
  và `Cố định N cột đầu (đến …) ✕`. Giữ khi thêm / xoá / đổi tên cột, bỏ khi mở file khác; Đi tới cột đang ẩn → tự hiện.
  Cập nhật F1, README. Unit test 131/131; GUI Sandbox 20/20 (file 123 cột: ẩn CO_CD bằng chuột phải, ẩn 113 cột ITEM bằng
  hộp thoại, đi tới ITEM_050 → hiện lại, ✕ hiện tất cả, cố định 3 cột → cuộn tới ITEM_120 vẫn thấy DATA_LNO..DATA_NO, bỏ cố
  định, mở file khác → bỏ hết)
- [ ] Người dùng thử tay giao diện mới CsvEditor trên máy thật (kéo-thả vào màn hình bắt đầu, Bảng trống, Shift+F10)
- [ ] **[Đề xuất · Có thể]** Thiết kế lại giao diện - đợt 2 (mục 5–7 còn lại): (5) sọc dòng, số canh phải, cố định cột đầu,
  ẩn / hiện hàng lọc; (6) thanh trạng thái: encoding / dấu phân cách là nút, Đếm / Tổng / TB vùng chọn; (7) lỗi dữ liệu
  thành InfoBar bấm nhảy tới dòng
- [x] **So sánh 2 file CSV** (người dùng duyệt thiết kế + bản thử 2026-11-17; ảnh bản thử `Pictures\AppSuite_UI\CsvEditor_SoSanh_2026-11-17`):
  nút `⇄` / `Ctrl+Shift+D` so bảng đang mở (A) với file B theo bản ghi và từng ô. Hộp thoại: file B (Chọn / kéo-thả / file gần
  đây), ghép **theo cột khoá** (tích 1 hoặc nhiều cột, tự gợi ý cột / tổ hợp ≤ 3 cột không trùng, dòng kiểm tra ✓ / ⚠ trùng kèm
  ví dụ) hoặc **không có cột khoá** - tự căn theo thứ tự dòng (Myers như FileTools, dòng giống ≥ 1 nửa số cột = Sửa), cách so
  (bỏ khoảng trắng, hoa thường, số theo giá trị), bỏ qua cột. Cửa sổ kết quả: mỗi ô khác 1 dòng (Khoá | Cột | A | B | Trạng thái),
  4 ô số Giống / Sửa / Chỉ có ở B / Chỉ có ở A là bộ lọc (ẩn Giống sẵn), tìm, đổi chỗ A ⇄ B, Tuỳ chọn..., bấm đúp / Enter tới ô
  trong A, F8 chỗ khác kế tiếp, Xuất Excel (sheet Kết quả tô màu + Tóm tắt). Cập nhật F1 (mục So sánh 2 file), README. Unit test
  241/241 (+28 `CompareTests`); GUI Sandbox (UIA) 32/32 (51/6/5/3 với file đổi thứ tự cột + thêm cột, khoá trùng ⚠, thiếu B /
  thiếu khoá báo lỗi, F8 + Enter phím thật, xuất Excel, theo thứ tự dòng, đổi chỗ, không có khoá → chọn sẵn căn dòng 5/1/1/0,
  khoá ghép Mã KH + Tháng, Tối) (2026-11-17)
- [ ] Người dùng thử tay So sánh 2 file với file thật (file IF nhiều cột, file lớn, Shift-JIS) và mở file Excel xuất ra
