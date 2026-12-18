# Arrow Escape: ghi chú kỹ thuật

Trang này gồm cách mở, build và test dự án, cấu trúc mã, công thức độ khó và những gì đã được kiểm chứng. [README](../README.md) trả lời 4 câu hỏi của bài nộp.

## Game có gì

- 12 màn campaign, từ bàn 5×6 có 7 mũi tên tới bàn 14×20 có 55 mũi tên.
- Mỗi lượt chơi có 3 tim, 2 Hint và 1 Freeze. Hint chỉ ra một mũi tên đang thoáng, hỏi lại đúng gợi ý đó thì không tốn thêm. Freeze dừng đồng hồ 10 giây.
- Mỗi màn có đồng hồ đếm ngược. Hết tim hoặc hết giờ thì thua.
- Ván đang chơi được lưu lại. Nếu app bị tắt, lần mở sau chơi tiếp đúng chỗ đó.
- Chạm để thả mũi tên, kéo để di chuyển bàn, pinch hoặc lăn chuột để phóng to. Nút Back của Android mở và đóng Pause. Rời app thì game tự Pause.
- Âm thanh được tính bằng code từ sóng sin và nhiễu, không có nhạc. Trên Android, chạm vào mũi tên bị chắn thì máy rung nhẹ.
- Chữ trong game là tiếng Anh.

## Mở và chạy

| Việc | Cách làm |
|---|---|
| Mở project Unity | Mở thư mục gốc của repo bằng Unity **6000.3.24f1**. Scene là `Assets/ArrowEscape/Scenes/Main.unity`. |
| Level Lab | Trong Editor: **Tools > Arrow Escape > Level Lab**. |
| Build macOS | **Tools > Arrow Escape > Build macOS**, ra file `Builds/ArrowEscape.app`. |
| Build Android | **Tools > Arrow Escape > Build Android APK**, ra file `Builds/ArrowEscape.apk` (IL2CPP, ARM64). |
| Build Web | Cần module WebGL. **Tools > Arrow Escape > Build Web**, ra thư mục `Builds/Web`. Trang dùng template `Assets/WebGLTemplates/ArrowEscape`. File nén Gzip, có decompression fallback nên chạy được trên host tĩnh không gửi header `Content-Encoding`, ví dụ GitHub Pages. Bản đăng web nằm ở nhánh `gh-pages`. |
| Test .NET và CLI | Cần .NET 9 SDK. Từ thư mục gốc của repo, chạy `dotnet test dotnet/ArrowEscape.sln` và `dotnet run --project dotnet/Cli -- --help`. |
| Smoke test trên macOS | `tools/smoke.sh` build một bản test rồi chơi bằng chạm ảo. |
| Smoke test trên Android | Bật máy ảo hoặc cắm máy thật, rồi chạy `tools/smoke-android.sh`. Script gỡ app đang cài trước khi cài bản test, nên tiến độ chơi trên máy đó sẽ bị xóa. |
| Pinch bằng hai ngón thật | Mở game trên máy ảo, rồi chạy `tools/pinch/run.sh`. |

Build từ dòng lệnh dùng cùng các hàm đó, ví dụ:

```sh
Unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod ArrowEscape.Editor.PlayerBuilds.Android
```

### Level Lab

<img src="media/level-lab.png" width="420" alt="Cửa sổ Level Lab">

1. Chọn seed và độ khó mục tiêu, rồi bấm **Generate**. **Random Seed** tự chọn một seed.
2. Cửa sổ vẽ bàn chơi, điểm cấu trúc, nhãn, áp lực thời gian và mọi số đo dùng để tính chúng.
3. Kéo **Solution Step** để xem lời giải thả từng mũi tên một.
4. **Export JSON** lưu màn ra file. **Open JSON** mở một file màn, kể cả màn tạo từ CLI.
5. **Play This Level** chơi màn đó trong Play Mode. File lưu của campaign không bị đụng tới. Thoát Play Mode thì game quay về campaign.

## Cấu trúc mã

```
Assets/ArrowEscape/
  Core/      C# thuần, không dùng UnityEngine: mô hình màn, luật, JSON, solver, độ khó, bộ sinh màn
  Game/      phần hiển thị trong Unity: mesh và shader, camera, input, HUD, popup, âm thanh, lưu ván
  Editor/    Level Lab và các lệnh build
  Tests/     test EditMode, PlayMode, và smoke test chỉ có trong bản build test
dotnet/
  Core/      biên dịch đúng các file nguồn Core đó cho .NET
  Cli/       lệnh arrow-escape: generate, analyze, solve, campaign, benchmark
  Tests/     test NUnit cho Core và CLI
```

**Core dùng chung.** `Assets/ArrowEscape/Core` không tham chiếu Unity. Unity biên dịch nó thành một assembly, còn `dotnet/Core` biên dịch đúng các file đó cho CLI và test .NET. Mọi thứ quyết định kết quả ván chơi đều nằm ở đây. `GameSession` giữ tim, thời gian, Hint và Freeze. Thời gian chỉ chạy qua `Tick(mili giây)`, nên một ván chơi luôn tất định và test được mà không cần đồng hồ thật. Phần `Game/` hỏi session chuyện gì vừa xảy ra rồi diễn lại trên màn hình.

**Solver.** Thả một mũi tên không bao giờ làm mũi tên khác bị chắn thêm, nên solver tham lam là đủ. Nó thả mọi mũi tên đang thoáng, lặp lại, và ghi mỗi vòng là một đợt. Nếu còn mũi tên sót lại thì chúng chắn lẫn nhau và màn không có lời giải.

**Bộ sinh màn.** Màn được dựng ngược. Bộ sinh màn đặt từng mũi tên một, và đường thoát của mũi tên mới phải tránh mọi mũi tên đã đặt trước nó. Thả các mũi tên theo thứ tự ngược lại thì luôn thoát hết, nên mọi màn sinh ra đều giải được ngay từ cách dựng. Bộ sinh số ngẫu nhiên PCG32 và phép tính chỉ dùng số nguyên giúp cùng một seed cho ra cùng một màn, giống từng byte, trên .NET, Unity Mono và IL2CPP. Test so 15 màn sinh ra với mã SHA-256 đã lưu, trong .NET và trong Unity Editor. Smoke test kiểm một màn trong số đó ngay trong bản build macOS và Android.

**Độ khó.** Bộ đo cho điểm cấu trúc từ 0 tới 100:

| Thành phần | Trọng số | Cách đo |
|---|---|---|
| Độ sâu | 35% | Số đợt, tối đa tính tới 16 |
| Độ chật | 35% | 1 trừ tỷ lệ trung bình mũi tên đang thoáng ở mỗi đợt |
| Số lượng | 20% | Số mũi tên, tối đa tính tới 60 |
| Gấp khúc | 10% | Số chỗ gấp trên số chỗ có thể gấp |

Nhãn: Normal dưới 45, Hard từ 45, Super Hard từ 60. Áp lực thời gian là một số riêng: 0 khi mỗi mũi tên có từ 6 giây trở lên, 100 khi chỉ có 1 giây. Số này hiện cạnh nhãn và không làm nhãn thay đổi. Trọng số và các ngưỡng là giả thuyết, chưa được hiệu chỉnh với người chơi thật.

**Campaign.** 12 màn đến từ các seed cố định trong `dotnet/Cli/Campaign.cs`, được ghi ra bằng `arrow-escape campaign`. Nhãn lần lượt là N N N H N H SH N H H N SH, điểm cấu trúc từ 24 tới 70.

## Điểm độ khó có dự đoán được độ khó không?

[Benchmark](benchmark/README.md) sinh 200 màn và không loại màn nào. Một bot đơn giản chơi mỗi màn 400 lần qua đúng `GameSession` của game. Bot chạm một mũi tên khi đường thoát trông có vẻ trống, và đôi khi nhìn sót vật chắn.

| Tương quan Spearman với tỷ lệ thua | |
|---|---|
| Điểm cấu trúc | +0,95 |
| Chỉ số mũi tên | +0,91 |
| Điểm cấu trúc, khi giữ cố định số mũi tên | +0,83 |

Chỉ riêng số mũi tên đã dự đoán được nhiều. Điểm cấu trúc thêm được một phần, nhưng bot không phải người. Kết quả cho thấy điểm này bám theo số lần người chơi phải nhìn qua các mũi tên bị chắn. Nó không cho thấy người thật thấy những màn đó khó theo cùng thứ tự. Bot chưa thua lần nào vì hết giờ, nên benchmark không nói gì về áp lực thời gian. Bot cũng không bị ảnh hưởng bởi độ gấp khúc.

## Đã kiểm chứng những gì

| Ở đâu | Kết quả |
|---|---|
| .NET | `dotnet test`: đạt 122/122. 11 lần cố ý làm sai luật đều bị test bắt. |
| Unity Editor | EditMode 2/2, PlayMode 12/12. 15 mã hash màn mẫu trùng với .NET. |
| Bản build macOS | Smoke test 34/34: chạm, kéo, pinch, Hint, Freeze, Pause, khôi phục ván bị tắt ngang, thắng, thua cả hai kiểu, chơi đủ 12 màn bằng chạm. |
| Máy ảo Android 15, IL2CPP ARM64 | Cùng smoke test đó, 34/34, gồm cả bước so hash màn mẫu. Input thật của hệ thống qua adb: chạm mũi tên bị chắn và mũi tên thoáng, nút Back, ra Home rồi quay lại, khôi phục sau force stop. Pinch hai ngón thật qua UI Automator. Hệ thống ghi nhận lệnh rung. |
| Pixel 8 thật, chủ dự án tự thử | APK: chạm, kéo, pinch, nút Back, thắng, thua, Retry, âm thanh, rung, lưu ván sau khi tắt app. Bản web trên trình duyệt của điện thoại cũng chạy được. Chưa đo FPS. |
| Clone sạch từ GitHub | `dotnet test` 122/122, campaign sinh lại giống hệt, EditMode 2/2, PlayMode 12/12, build macOS và APK đều thành công. |
| Bản web, Chrome 159 headless có GPU thật (ANGLE Metal) | Thao tác bằng chuột thật giả lập qua Chrome DevTools Protocol. Âm thanh ở trạng thái `suspended` trước cú bấm đầu và `running` sau đó. Bấm mũi tên bị chắn mất tim, bấm mũi tên thoáng thì thả. Cuộn để phóng to, kéo để di chuyển bàn mà không mất tim. Esc và nút Pause mở rồi đóng Pause. Thắng màn 1, thua vì hết tim và vì hết giờ ở màn 2, Retry. Tiến độ còn sau khi tải lại trang. Khung điện thoại 390×844 giả lập vẫn hiển thị đủ. |
| Bản web, trình duyệt xem trước của T3 (Chromium) | Trang dọc 9:16 ở giữa. Hint, Freeze. Ván dở (số tim, mũi tên đã thả, đồng hồ) còn nguyên sau khi tải lại trang. Công cụ này không gửi được sự kiện cuộn và kéo vào canvas nên phần đó thử bằng Chrome ở trên. |

Chưa kiểm:

- Hiệu năng: chưa đo FPS bằng Profiler, mới thử trên một điện thoại thật.
- Safari, Firefox và iPhone.
- Hai hộp thoại Export JSON và Open JSON của Level Lab, vì chúng cần người bấm.

## Thành phần bên thứ ba

| Thành phần | Giấy phép |
|---|---|
| Package Unity: Input System 1.20.2, uGUI 2.0 kèm TextMesh Pro, Test Framework 1.6 | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) |
| Font Poppins, SemiBold và Bold, của Poppins Project Authors (Indian Type Foundry) | SIL Open Font License 1.1, xem `Assets/ArrowEscape/Game/Fonts/OFL.txt` |
| NUnit và .NET test SDK, chỉ dùng cho test .NET | MIT |

Ảnh UI trong `Assets/ArrowEscape/Art/UI/` (icon, hình minh họa trong popup, biểu tượng app) được **tạo bằng AI** qua Yonsepo với model `gpt-image-2.6`. Nút, khung và nền vẽ bằng script trong `tools/art`. Mọi prompt và mọi bước chỉnh sửa có trong [ART_PROMPTS.md](ART_PROMPTS.md). Mũi tên, bàn chơi và hiệu ứng được vẽ bằng code và shader.

## AI được dùng thế nào

Các agent AI viết phần lớn mã, test, công cụ và tài liệu. Chủ dự án soạn brief cùng Gemini 4 Neon, Claude Opus 5.5 rà soát, và duyệt từng mốc. [AI_LOG.md](AI_LOG.md) tóm tắt từng việc theo mẫu của đề: công cụ nào, AI làm gì, chủ dự án sửa hoặc kiểm tra gì. [PROGRESS.md](../PROGRESS.md) theo dõi các mốc và GitHub Issue.
