# Nhật ký AI

Mỗi đầu việc có một mục: thời gian, agent và model, việc được giao, file hoặc commit, cách kiểm chứng, lỗi gặp phải và cách sửa. Mục mới nằm ở cuối. Giờ ghi theo GMT+7, ngày 18/12/2026.

AI viết phần lớn mã nguồn của dự án này. Chủ dự án soạn brief với AI hỗ trợ rà soát, chốt luật chơi, và duyệt kết quả.

## Ai quyết định điều gì

### Chủ dự án quyết định (trong brief)

- Thể loại pure-arrow maze, luật chạm và chắn, 3 tim, 2 Hint, 1 Freeze 10 giây, đồng hồ đếm ngược.
- Core là C# thuần dùng chung cho Unity, Editor, CLI và test.
- Solver tham lam, hai điểm độ khó tách riêng, độ mở tính theo đợt, nhãn chỉ dựa vào Structural Score.
- Generator theo seed với PRNG số nguyên, kiểm bằng SHA-256 trên .NET và Unity.
- 12 màn campaign, benchmark 200 màn không lọc theo điểm, đối chiếu với bot không biết điểm.
- Mũi tên và hiệu ứng trên bàn dựng bằng mesh. Ảnh UI tạo bằng AI qua Yonsepo (đổi lúc khoảng 01:18, trước đó brief cấm ảnh AI).
- Mã tự viết khoảng 3.000 đến 4.000 dòng C#, không tính test.

### Agent tự quyết định

- `LevelDefinition` là dữ liệu chưa kiểm tra, `Level` chỉ tạo được sau khi kiểm tra. Phần còn lại của game không phải kiểm tra lại.
- Đồng hồ là số nguyên mili giây và chỉ chạy qua `Tick`.
- Trọng số và mốc của Structural Score: 35/35/20/10, độ sâu 16, số mũi tên 60, nhãn từ 45 và 60.
- Cách sinh màn: đặt mũi tên theo thứ tự ngược với lời giải.
- Cách bot nhìn bàn và tỷ lệ nhìn sót.
- Ảnh UI: phong cách, prompt, và việc vẽ nút, khung, nền bằng script thay vì dùng ảnh AI.
- Built-in Render Pipeline vì game chỉ vẽ mesh phẳng. Input System vì test có thể bơm thao tác chạm ảo qua đúng đường input của game.

## Nhật ký việc

### 01:10 · Khởi tạo dự án và khung API

- **Agent:** Claude Opus 5.5, luồng chính.
- **Việc:** Unity project, solution .NET dùng chung mã nguồn với Unity, chữ ký API của Core, repo, 10 Issue.
- **Commit:** `1e324ba`.
- **Kiểm chứng:** `dotnet build` không cảnh báo. Unity batchmode import project không lỗi biên dịch.

### 01:14 · Giao phần logic cho GPT-6 Astra, thất bại

- **Agent:** GPT-6 Astra xhigh qua Codex Proxy, hai việc chạy song song: luật Core, và generator cùng analyzer, CLI, benchmark.
- **Lỗi:** Việc generator dừng gần như ngay lập tức vì tài khoản Codex Proxy hết hạn mức tới 04:05, chưa viết dòng nào. Việc luật Core mới sửa được một file sau khoảng 6 phút và chưa commit.
- **Cách xử lý:** Hủy việc thứ hai và bỏ bản nháp của nó. Luồng chính tự viết toàn bộ phần logic để không lỡ mốc M1.

### 01:15 đến 01:22 · Core, solver, analyzer, generator, CLI

- **Agent:** Claude Opus 5.5, luồng chính.
- **File:** `Assets/ArrowEscape/Core`, `dotnet/Cli`. Commit `f12327a`, `04b85e5`, `c11b7aa`.
- **Thử trước khi viết:** một bản nháp Python sinh màn để xem độ kín và độ sâu. Kết quả cho thấy ưu tiên lấp từ trong ra ngoài tạo chuỗi chắn dài hơn. Bản nháp không nằm trong repo.
- **Kiểm chứng:** chạy thật từng lệnh CLI, xem bàn in ra dạng chữ.

### 01:23 đến 01:29 · Test, campaign, golden hash

- **Agent:** Claude Opus 5.5, luồng chính.
- **File:** `dotnet/Tests`, `Assets/ArrowEscape/Tests/EditMode`, `Assets/ArrowEscape/Resources/Campaign`.
- **Kiểm chứng:** `dotnet test` đạt 110/110. Unity EditMode đạt 2/2, trong đó 15 hash sinh trong Unity Editor (Mono) trùng với .NET. Chưa kiểm trên IL2CPP.
- **Thử phá mã:** cố ý làm sai 11 luật, test bắt được cả 11. Một lần phá khác làm vòng lặp khôi phục chạy mãi, test bị treo chứ không báo đỏ.
- **Lỗi đã sửa:** ba test culture hỏng vì project bật `InvariantGlobalization`, tức là culture thật chưa từng được thử. Đã tắt tùy chọn đó, test chạy với culture thật và đạt.

### 01:22 đến 01:29 · Benchmark 200 màn

- **Agent:** Claude Opus 5.5, luồng chính.
- **File:** `dotnet/Cli/Benchmark.cs`, `dotnet/Cli/SimulatedPlayer.cs`, `docs/benchmark`.
- **Lần chạy đầu:** 54/200 màn bot không thua ván nào, trung vị tỷ lệ thua 0,8%. Tương quan Spearman +0,88, riêng số mũi tên đã được +0,87.
- **Chỉnh sửa:** tăng tỷ lệ nhìn sót của bot vì tỷ lệ thua dồn về 0 thì không xếp hạng được màn. Công thức analyzer giữ nguyên từ trước lần chạy đầu.
- **Lần chạy chính thức:** tương quan +0,95, riêng số mũi tên +0,91, giữ cố định số mũi tên thì còn +0,83. Chạy hai lần cho cùng một file CSV.
- **Giới hạn:** bot đơn giản nên tương quan cao là điều dễ đoán. Bot không thua vì hết giờ lần nào, nên benchmark chưa nói được gì về Time Pressure. Kết quả chưa thay được người chơi thật.

### 01:20 đến 01:30 · Bộ ảnh UI

- **Agent:** Claude Opus 5.5 xhigh, nhánh riêng `t3/ui-art-set`. Model ảnh: `gpt-image-2.6` qua Yonsepo.
- **Việc:** nền, nút, khung popup, icon HUD, ảnh thắng/thua, icon ứng dụng.
- **File:** `Assets/ArrowEscape/Art/UI`, `tools/art`, prompt đầy đủ trong `docs/ART_PROMPTS.md`.
- **Kết quả:** 9 ảnh được tạo, 3 ảnh bị loại. Icon ứng dụng đầu tiên giống ký hiệu "mở cửa sổ mới", hai ảnh nền bị cắt mất chi tiết trên máy dài hoặc tablet. Nền, nút và khung cuối cùng vẽ bằng script để cắt 9 mảnh cho sạch.
- **Kiểm chứng:** agent và luồng chính đều mở ảnh xem trên nền sáng, nền xanh đậm và ở cỡ 48 px. Lúc này chưa xem trong Unity.
- **Giới hạn:** script tạo ảnh trong repo là bản viết gọn lại và mới chạy với phản hồi giả. Các ảnh thật do một bản nháp tương tự tạo ra. Ảnh gốc không nằm trong repo.
