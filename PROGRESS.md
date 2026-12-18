# Tiến độ

Trạng thái gồm `Todo`, `In progress`, `In review` và `Done`. `In review` nghĩa là đã làm xong và đã kiểm chứng theo cột bằng chứng. `Done` chỉ được đặt sau khi chủ dự án duyệt.

| Mốc | Việc | Issue | Trạng thái | Bằng chứng |
|---|---|---|---|---|
| M1 | Core: mô hình, luật, JSON, GameSession | #1 | Done | dotnet test 122/122, 11/11 lỗi cố ý bị bắt, Astra đã review chéo |
| M1 | Solver, replay, Difficulty Analyzer | #2 | Done | dotnet test 122/122, điểm kiểm tay trên bàn nhỏ, Astra đã review chéo |
| M1 | Seeded Generator và 12 màn campaign | #3 | Done | 15 hash trùng giữa .NET và Unity Editor, 12 màn giải được, Astra đã review chéo |
| M1 | CLI .NET và benchmark 200 màn | #4 | Done | [docs/benchmark](docs/benchmark/README.md), Astra đã review chéo |
| M2 | Bàn chơi: mesh, animation, camera, chạm | #5 | Done | PlayMode 11/11, smoke macOS 34/34 |
| M2 | HUD, popup, hỗ trợ, âm thanh, lưu ván | #6 | Done | Smoke macOS 34/34, ván dở còn nguyên sau khi kill process |
| M2 | Level Lab trong Editor | #7 | Done | [Ảnh cửa sổ](docs/media/level-lab.png), Play This Level trùng hash với CLI |
| M2 | Build macOS, smoke test, video, ảnh | #8 | Done | [Video](docs/media/gameplay.mp4), [ảnh](docs/media), `tools/smoke.sh` 34/34 |
| M3 | APK ARM64 và QA trên máy ảo Android | #9 | In review | Smoke Android IL2CPP 34/34, QA bằng adb, [pinch thật](docs/media/android-pinch.png) |
| M4 | README, AI log, thử clone sạch | #10 | In review | [README](README.md), [docs/TECHNICAL.md](docs/TECHNICAL.md), [Release v1.0.0](https://github.com/ManhPhDuc/ArrowEscape/releases/tag/v1.0.0), clone sạch đạt |
| Web | Bản WebGL trên GitHub Pages | #11 | In review | Chrome 159: chuột, Pause, Hint, Freeze, thắng, thua 2 kiểu, Retry, reload; nhánh gh-pages; Pages bị từ chối (private) |

## CP1

08:40: chủ dự án duyệt M1 (#1 đến #4 chuyển `Done`) và cho bắt đầu M3. M2 vẫn `In review` vì chủ dự án đang chơi thử. Hai quyết định của chủ dự án: nút Back trên Android mở Pause và bấm lần nữa thì chơi tiếp; xóa 55 file tạm của Unity khỏi lịch sử git bằng force push.

Sau đó chủ dự án duyệt M2 (#5 đến #8 chuyển `Done`) và quyết định đổi âm Release cho cao và sạch hơn, gộp vào M3.

## CP2

M3 và M4 đã xong phần việc của agent và đang chờ chủ dự án duyệt. Link nộp APK: [Release v1.0.0](https://github.com/ManhPhDuc/ArrowEscape/releases/tag/v1.0.0). Còn chờ chủ dự án: viết phần "vì sao" ở câu 1 của README, điền các ô "(chủ dự án điền)" trong bảng tóm tắt của AI_LOG, và chuyển repo sang public hoặc mời người chấm.

## Bản web

10:47: chủ dự án quyết định làm thêm bản chơi trên web (Unity WebGL, GitHub Pages), làm song song trong lúc CP2 chờ duyệt. Hạn 13:30, nếu 13:00 chưa chạy được trên trình duyệt thì dừng và báo. APK vẫn là bản nộp chính.

Kết quả: bản web chạy được trên Chrome máy tính. Nhánh `gh-pages` đã có bản build. GitHub từ chối bật Pages vì repo đang private ở gói miễn phí (lỗi 422). Khi chủ dự án chuyển repo sang public thì cần bật Pages từ nhánh `gh-pages`, thư mục gốc. Chưa thử Safari, Firefox, điện thoại thật, và chưa nghe âm thanh bằng tai. Chi tiết ở AI_LOG.
