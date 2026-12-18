# Nhật ký AI

Mỗi đầu việc có một mục: thời gian, agent và model, việc được giao, file hoặc commit, cách kiểm chứng, lỗi gặp phải và cách sửa. Mục mới nằm ở cuối. Giờ ghi theo GMT+7, ngày 18/12/2026.

AI viết phần lớn mã nguồn của dự án này. Chủ dự án soạn brief với AI hỗ trợ rà soát, chốt luật chơi, và duyệt kết quả.

## Tóm tắt

| Việc | Công cụ | AI làm gì | Bạn phải sửa gì |
|---|---|---|---|
| Brief và luật chơi | Gemini 4 Neon, Claude Opus 5.5 | Gemini 4 Neon soạn khung brief, mốc thời gian và ràng buộc từ yêu cầu của chủ dự án; Claude Opus 5.5 phản biện các điểm mâu thuẫn (solver, benchmark, công thức điểm) và đề xuất thông số mặc định | Đồng ý các chỉnh sửa kỹ thuật và thông số mặc định Claude đề xuất. Giữ repo private khi làm, tự chuyển public trước khi nộp. Đổi ý cho phép ảnh UI tạo bằng Yonsepo, trước đó brief cấm ảnh AI. Giới hạn code chỉ gồm cơ chế chính, mốc ban đầu khoảng 3.000–4.000 dòng. Thực tế khoảng 4.700 dòng không tính test, vì thêm Level Lab, CLI benchmark, bản Android và web |
| Core: luật chơi, JSON, lưu ván | Claude Opus 5.5 | Viết mã và test .NET. GPT-6 Astra được giao trước nhưng hết hạn mức nên không làm được | Chốt luật trong brief: 3 tim, 2 Hint, 1 Freeze 10 giây, đồng hồ đếm ngược. Kiểm tra và duyệt M1 ở CP1 |
| Solver, độ khó, bộ sinh màn, 12 màn | Claude Opus 5.5 | Viết solver tham lam, điểm độ khó, bộ sinh màn dựng ngược, chọn seed cho campaign | Chốt trong brief: solver tham lam, hai điểm độ khó tách riêng, nhãn chỉ dựa vào cấu trúc, bộ sinh màn theo seed. Tìm hiểu công thức điểm rồi duyệt M1 ở CP1 |
| CLI và benchmark 200 màn | Claude Opus 5.5 | Viết CLI, bot chơi thử, benchmark | Chốt trong brief: benchmark 200 màn không lọc theo điểm, bot không biết điểm. Xem kết quả và cách bot nhìn sót, đạt nên không sửa |
| Ảnh UI | Claude Opus 5.5 xhigh, `gpt-image-2.6` qua Yonsepo | Viết prompt, tạo và chỉnh ảnh, vẽ nút, khung, nền bằng script | Đổi brief để cho phép ảnh UI tạo bằng AI qua Yonsepo. Xem ảnh trong game, đạt nên không sửa |
| Bàn chơi, HUD, popup, âm thanh | Claude Opus 5.5 xhigh | Mesh, shader, camera, chạm, HUD, popup, âm thanh tổng hợp | Nghe thử và thấy âm Release hơi đặc, chọn bản "cao và sạch" trong 5 bản nghe thử. Phần còn lại đạt, duyệt M2 |
| Level Lab | Claude Opus 5.5 | Viết cửa sổ Level Lab trong Editor | Mở thử trong Editor, tìm hiểu từng nút. Đạt nên không sửa, duyệt M2 |
| Smoke test, bản macOS, video | Claude Opus 5.5 | Viết smoke test 34 bước bằng chạm ảo, quay video và chụp ảnh | Xem báo cáo 34/34 bước và video. Đạt nên không sửa, duyệt M2 |
| Review chéo Core và CLI | GPT-6 Astra xhigh, Claude Opus 5.5 | Astra tìm 4 điểm, Claude kiểm lại và sửa 3 | Yêu cầu dùng Astra để review chéo |
| Android: APK, nút Back, QA trên máy ảo | Claude Opus 5.5, adb, UI Automator | Build IL2CPP, chạy smoke test trên Android, tìm và sửa lỗi Back | Quyết định nút Back mở và đóng Pause |
| Dọn lịch sử git | Claude Opus 5.5 | Xóa 55 file tạm của Unity khỏi lịch sử | Duyệt việc xóa và force push |
| README và tài liệu nộp bài | Claude Opus 5.5 | Viết README, `docs/TECHNICAL.md`, dịch tài liệu sang tiếng Việt | Đổi README thành 4 câu hỏi của đề, viết bằng tiếng Việt. Câu 1: AI soạn nháp, chủ dự án chọn lý do và chỉnh câu chữ |
| Bản web trên GitHub Pages | Claude Opus 5.5, Chrome 159 headless | Cài module WebGL, thêm lệnh build và template trang dọc, thử trên trình duyệt, chuẩn bị nhánh `gh-pages` | Quyết định làm thêm bản web, đăng qua nhánh `gh-pages` và không tạo Release mới. Tự chuyển repo sang public |

Nhật ký chi tiết của từng việc nằm ở bên dưới.

## Ai quyết định điều gì

### Chủ dự án quyết định (trong brief)

- Thể loại pure-arrow maze, luật chạm và chắn, 3 tim, 2 Hint, 1 Freeze 10 giây, đồng hồ đếm ngược.
- Core là C# thuần dùng chung cho Unity, Editor, CLI và test.
- Solver tham lam, hai điểm độ khó tách riêng, độ mở tính theo đợt, nhãn chỉ dựa vào Structural Score.
- Generator theo seed với PRNG số nguyên, kiểm bằng SHA-256 trên .NET và Unity.
- 12 màn campaign, benchmark 200 màn không lọc theo điểm, đối chiếu với bot không biết điểm.
- Mũi tên và hiệu ứng trên bàn dựng bằng mesh. Ảnh UI tạo bằng AI qua Yonsepo (đổi lúc khoảng 01:18, trước đó brief cấm ảnh AI).
- Mã tự viết khoảng 3.000 đến 4.000 dòng C#, không tính test. Thực tế khoảng 4.700 dòng: Core 1.826, Game 1.869, Editor 435, CLI 593.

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

### 01:14 đến 02:05 · Bàn chơi, HUD, popup, âm thanh, lưu ván

- **Agent:** Claude Opus 5.5 xhigh, nhánh riêng `t3/arrow-escape-unity-game`.
- **File:** `Assets/ArrowEscape/Game`, `Assets/ArrowEscape/Scenes/Main.unity`, `Assets/ArrowEscape/Tests/PlayMode`.
- **Agent tự quyết:** màu mũi tên theo hướng thoát, hình mũi tên cắt nét bằng shader, nhận chạm qua EventSystem nên lượt chạm bắt đầu trên UI không lọt xuống bàn, tự mở Pause khi app bị đưa xuống nền.
- **Kiểm chứng:** 11/11 test PlayMode trong Editor. Agent xem ảnh thật ở 720×1560, 1080×1920, 1290×2796 và 1536×2048. Luồng chính đọc lại toàn bộ mã của phần này.
- **Lỗi gặp phải:** luồng chính build thử một commit giữa chừng thì scene cũ hơn script, camera và HUD báo lỗi null mỗi khung hình. Agent đã lưu lại scene khớp với mã. Một số commit trung gian có thể vẫn lệch, commit cuối thì không.
- **Lỗi gặp phải:** góc khung popup bị bóp méo vì sai biên cắt 9 mảnh. Đã sửa. Luồng chính dời nhãn đếm ngược Freeze vì nó chạm vào chữ số đồng hồ.

### 01:30 đến 02:26 · Level Lab

- **Agent:** Claude Opus 5.5, luồng chính.
- **File:** `Assets/ArrowEscape/Editor`.
- **Kiểm chứng:** mở cửa sổ thật trong Editor, sinh màn Normal và Super Hard, kéo Solution Step, chụp lại nội dung cửa sổ. Bấm Play This Level thì màn trong Play Mode có hash trùng với CLI. Thoát Play Mode thì dữ liệu tạm được xóa, nút Play bình thường lại chạy campaign.
- **Chưa kiểm tra:** hộp thoại Export JSON và Open JSON, vì chúng cần người bấm.

### 01:31 đến 02:26 · Smoke test và bản macOS

- **Agent:** Claude Opus 5.5, luồng chính.
- **File:** `Assets/ArrowEscape/Tests/Smoke`, `tools/smoke.sh`.
- **Cách chạy:** bản build riêng có một màn hình cảm ứng ảo. Lần mở thứ nhất chơi dở rồi tự kill process. Lần mở thứ hai kiểm ván dở, rồi thắng, thua, chơi lại và qua đủ 12 màn bằng thao tác chạm.
- **Kết quả:** 34/34 bước đạt, log không có exception. Để thử hết giờ, test cho thời gian chạy nhanh 20 lần.
- **Lỗi của chính bài test:** lần đầu test chờ vô hạn khi game báo lỗi, nên đã thêm giới hạn 300 giây và dừng ngay khi có exception. Lần sau test chạm đúng vào mép nút Restart khi định chạm bàn chơi sau popup, nên đã đổi điểm chạm.
- **Giới hạn:** video quay từng khung hình nên không có tiếng. Chưa ai nghe thử âm thanh, mới chỉ tính mức âm lượng.

### 02:25 · Dọn mã

- **Agent:** Claude Opus 5.5, luồng chính.
- **Việc:** bỏ trường `HighestUnlocked` trong file lưu vì game không có màn chọn level. Test .NET giảm từ 110 xuống 109 vì một ca chỉ thử trường này.
- **Số dòng C# không tính test:** 4.652 dòng trong file. Bỏ dòng trống, chú thích và dòng chỉ có ngoặc thì còn 2.660.

### 02:27 · Thử pipeline Android

- **Agent:** Claude Opus 5.5, luồng chính.
- **Kết quả:** `PlayerBuilds.Android` tạo được APK IL2CPP ARM64, 23 MB, mất khoảng 2 phút. Chưa cài và chưa chạy APK này ở đâu cả. Phần đó thuộc M3.

### 04:08 đến 04:40 · Review chéo Core và CLI

- **Agent:** GPT-6 Astra xhigh review, chỉ đọc và chạy thử. Claude Opus 5.5 ở luồng chính kiểm lại và sửa. Chủ dự án yêu cầu lượt review này trong brief.
- **Astra báo đã chạy:** 109/109 test, 54.850 màn sinh ra đều giải được, 5.000 thứ tự thả ngẫu nhiên không có ngõ cụt, 200.000 chuỗi JSON hỏng không gây lỗi lạ, benchmark chạy lại trùng file trong repo. Luồng chính không chạy lại các số fuzz này.
- **Đã sửa, có test đỏ trước khi sửa:**
  - File lưu bị sửa tay có thể vừa đang Freeze hoặc có Hint, vừa còn nguyên lượt. Nay bị từ chối.
  - File JSON dài bất thường được đọc hết rồi mới báo lỗi. Nay file quá 1 triệu ký tự bị từ chối trước khi phân tích.
  - CLI im lặng bỏ qua tùy chọn gõ sai. Nay báo lỗi với tùy chọn lạ, tùy chọn lặp và file thừa. Phần file thừa do luồng chính tìm thêm.
- **Không sửa theo Astra:** file lưu không giữ thời gian nảy 0,45 giây của mũi tên bị chặn. Agent quyết định giữ nguyên, vì bàn khôi phục được vẽ ở trạng thái đứng yên. Nếu giữ thời gian nảy, game sẽ lờ một lượt chạm mà người chơi không hiểu lý do. Đã ghi rõ trong chú thích và thêm test.
- **Kiểm chứng sau khi sửa:** `dotnet test` 122/122, EditMode 2/2, PlayMode 11/11, smoke macOS 34/34. File campaign và CSV benchmark sinh lại không đổi. Đã build lại bản macOS.

### 08:40 · Duyệt CP1

- **Chủ dự án quyết định:** duyệt M1, cho làm M3 song song trong lúc tự chơi thử M2. Nút Back trên Android mở Pause, bấm lần nữa thì chơi tiếp. Xóa file tạm của Unity khỏi lịch sử git.
- **Agent:** Claude Opus 5.5, luồng chính. Viết lại ba commit cuối bằng `git filter-branch` để bỏ thư mục `.utmp/`, rồi force push. Nội dung code sau khi viết lại giống hệt trước, và không commit nào trên `main` còn chứa `.utmp/`. GitHub có thể vẫn giữ commit cũ nếu ai biết mã hash, cho tới khi GitHub tự dọn.

### 09:00 đến 09:10 · Chủ dự án duyệt M2 và đổi âm Release

- **Chủ dự án quyết định:** duyệt M2, chuyển #5 đến #8 sang `Done`.
- **Chủ dự án quyết định:** âm Release nghe hơi đặc, đổi sang bản "cao và sạch": 0,18 giây, trượt 700 lên 1800 Hz, bỏ họa âm, hệ số 0,40, tiếng xì 0,04. Hàm `Tone` nhận mức họa âm làm tham số, mặc định 0,25, để 6 âm còn lại giữ nguyên.

### 08:45 đến 09:10 · M3: nút Back, âm Release, smoke test trên Android

- **Agent:** Claude Opus 5.5, luồng chính. Làm tại chỗ vì việc này cần điều khiển máy ảo và Unity liên tục.
- **File:** `GameFlow.cs`, `Sfx.cs`, `PlayerBuilds.cs`, `Tests/Smoke`, `Tests/PlayMode/PlayTests.cs`, `tools/smoke-android.sh`.
- **Nút Back:** Input System báo nút Back của Android dưới dạng phím Escape. Bấm lần đầu mở Pause, bấm lần nữa thì chơi tiếp. Khi đang hiện popup thắng hoặc thua thì nút không làm gì. Test PlayMode mới đỏ trước khi sửa, xanh sau khi sửa, cả bộ đạt 12/12.
- **Âm Release:** sửa đúng các thông số chủ dự án đưa. Đã đọc diff để chắc 6 âm còn lại gọi `Tone` như cũ. Chưa ai nghe thử trên máy.
- **Smoke test trên Android:** cùng bài smoke của macOS, chạy trong APK IL2CPP ARM64 trên máy ảo Android 15. Kết quả 34/34, gồm bước so hash: màn sinh ra trong IL2CPP trùng hash với .NET.
- **Lỗi của chính bài test:**
  - Thư mục do adb tạo thì app không ghi được, nên app tự tạo thư mục kết quả.
  - Trên Android, `CaptureScreenshot` tự ghép đường dẫn, nên đổi sang chụp vào texture rồi tự ghi file.
  - `Process.Kill` không chạy trên Android, nên dùng `android.os.Process.killProcess`.
  - Khi build Unity, adb server bị khởi động lại, nên script chờ máy ảo kết nối lại.
  - Android hiện hộp thoại xác nhận chế độ toàn màn hình, nên script tắt hộp thoại này trước khi chạy.
- **Smoke macOS bị hỏng hai lần** trong lúc chủ dự án đang dùng máy: chạm vào bàn chơi không được tính, còn nút HUD và thao tác kéo vẫn chạy. Giả thuyết: bài test cho game nhận input khi không có focus, nên chuột thật bị tính là ngón tay thứ nhất bị kẹt. Đã sửa bằng cách tắt mọi thiết bị thật trong bản smoke, sau đó chạy lại đạt 34/34. Chưa tái hiện được lỗi một cách chủ động, nên đây mới là giả thuyết khớp với triệu chứng. Bản phát hành không bật chế độ nhận input khi không có focus.

### 09:12 đến 09:28 · M3: QA bản phát hành trên máy ảo Android

- **Agent:** Claude Opus 5.5, luồng chính.
- **Cách thử:** cài APK phát hành, rồi điều khiển bằng sự kiện thật của Android qua `adb shell input` và chụp màn hình. Không dùng chạm ảo của smoke test.
- **Đạt:**
  - Chạm mũi tên bị chặn thì mất một tim, chạm mũi tên thoát được thì nó rời bàn.
  - Haptic được hệ thống ghi nhận: `dumpsys vibrator_manager` có dòng `performHapticFeedback` từ app.
  - Force stop rồi mở lại thì ván dở trở về đúng tim, mũi tên và thời gian.
  - Bấm Home rồi quay lại thì game tự Pause.
  - Icon và tên app hiện đúng trong launcher.
- **Lỗi tìm được:** sau khi mở app, lần bấm Back đầu tiên bị bỏ qua. Log tạm cho thấy máy ảo khai báo 15 bàn phím. `Keyboard.current` là bàn phím được thêm sau cùng, còn Back lại đến từ bàn phím đầu tiên. Đã đổi sang một `InputAction` nghe phím Escape của mọi bàn phím. Test PlayMode với hai bàn phím đỏ trước khi sửa, xanh sau khi sửa. Trên máy ảo, sau hai lần mở app, lần bấm Back đầu tiên đều mở Pause.
- **Kiểm chứng sau khi sửa:** `dotnet test` 122/122, EditMode 2/2, PlayMode 12/12, smoke macOS 34/34, smoke Android 34/34.
- **Chưa kiểm tra:** chưa nghe âm thanh vì máy ảo chạy không có audio. Chưa thử điện thoại thật. Số đo hiệu năng trên máy ảo dùng đồ họa phần mềm nên không đại diện.

### 09:28 đến 09:31 · M3: pinch bằng UI Automator

- **Agent:** Claude Opus 5.5, luồng chính.
- **File:** `tools/pinch`.
- **Cách làm:** `adb input` không gửi được hai ngón tay, nên luồng chính viết một lớp Java nhỏ chạy bằng `uiautomator runtest` có sẵn trên máy ảo. Lớp này biên dịch bằng `javac` và `d8` có trong SDK của Unity, dựa trên các lớp stub chỉ dùng lúc biên dịch.
- **Lỗi gặp phải:** UI Automator v1 trên Android 15 thiếu annotation `android.test.RepetitiveTest`, nên đã đóng gói kèm một bản thay thế. Lần đầu lại gọi sai tên hàm, phải đọc danh sách hàm thật trong `uiautomator.jar` của máy ảo bằng `dexdump` rồi sửa thành `performTwoPointerGesture`.
- **Kết quả:** trong APK phát hành, pinch ra thì bàn phóng to, pinch vào thì thu nhỏ lại. Số tim và số mũi tên không đổi. Ảnh ở `docs/media/android-pinch.png`.


### 09:31 đến 09:45 · M4: README, tài liệu, clone sạch

- **Chủ dự án quyết định:** README chỉ một trang, trả lời 4 câu hỏi của đề. Phần kỹ thuật chuyển sang `docs/`. Đầu README có link tải APK, ảnh, video và mục nguồn tài nguyên. Phần "vì sao" ở câu 1 do chủ dự án tự viết. Câu 3 dùng số đo thật của màn 1 và màn 5. Màn 5 nhẹ hơn màn 4 là chủ ý tạo nhịp nghỉ, và không sắp lại campaign. Câu 2 phải nói thẳng các chỗ yếu. Thêm bảng tóm tắt vào đầu AI_LOG. Tạo GitHub Release có APK.
- **Chủ dự án quyết định:** README viết bằng tiếng Việt vì đề bài và người chấm dùng tiếng Việt. Giao diện game giữ tiếng Anh.
- **Agent:** Claude Opus 5.5, luồng chính. Viết README tiếng Việt và `docs/TECHNICAL.md` tiếng Việt, dịch trang benchmark, thêm tóm tắt tiếng Việt cho `docs/ART_PROMPTS.md` (các prompt giữ tiếng Anh vì chúng được viết bằng tiếng Anh). Mọi con số trong README lấy từ lệnh `analyze` và file campaign. Luồng chính đã đối chiếu từng câu với mã và sửa 4 chỗ viết sai ở bản nháp tiếng Anh (rung, ô chỉnh cỡ bàn, Solution Step, số hash được kiểm trong bản build).
- **Clone sạch:** clone repo từ GitHub vào một thư mục mới. Kết quả: `dotnet test` 122/122, campaign sinh lại giống hệt, không file nào chứa đường dẫn riêng của máy này. Unity mở project từ đầu, EditMode 2/2, PlayMode 12/12, không có cảnh báo biên dịch. Build macOS và APK đều thành công.

### 10:47 đến 11:04 · Bản web

- **Chủ dự án quyết định:** làm thêm bản WebGL để chơi trên trình duyệt. Trang dọc, ở giữa màn hình, vừa laptop và điện thoại. Không đổi gameplay. Đăng bằng nhánh `gh-pages`, không đăng lên `main`. Không tạo Release mới. Chủ dự án tự chuyển repo sang public, agent không được làm việc này. APK vẫn là bản nộp chính.
- **Chủ dự án quyết định:** câu 1 của README chọn Maze Out! – Tap Puzzle của Grand Games và nêu lý do. AI soạn nháp, chủ dự án chọn lý do và chỉnh câu chữ.
- **Agent:** Claude Opus 5.5, luồng chính. Cài module WebGL từ gói chính thức của Unity vào thư mục Unity hiện có, không dùng Unity Hub. Thêm `PlayerBuilds.Web` và template `Assets/WebGLTemplates/ArrowEscape`. File nén Gzip và bật decompression fallback, vì GitHub Pages không gửi header `Content-Encoding`. Build mất khoảng 2 phút rưỡi, ra khoảng 11 MB.
- **Thử trên trình duyệt:** công cụ xem trước của T3 (Chromium) bấm được vào canvas nhưng không gửi được sự kiện cuộn và kéo. Vì vậy phần chính được thử trên Google Chrome 159 chạy headless, có GPU thật (ANGLE Metal, Apple M2), điều khiển bằng một script qua Chrome DevTools Protocol. Kết quả: âm thanh chuyển từ `suspended` sang `running` sau cú bấm đầu, bấm, cuộn để phóng to, kéo để di chuyển bàn, Esc và nút Pause, Hint, Freeze, thắng màn 1, thua vì hết tim, thua vì hết giờ, Retry, giữ ván dở và tiến độ sau khi tải lại trang, khung điện thoại 390×844 giả lập.
- **Chưa kiểm được:** âm thanh bằng tai, Safari, Firefox, trình duyệt trên điện thoại thật.
- **GitHub Pages:** nhánh `gh-pages` đã được đẩy lên. GitHub từ chối bật Pages với lỗi 422 "Your current plan does not support GitHub Pages for this repository", vì repo đang private ở gói miễn phí. Agent không đổi chế độ của repo.
