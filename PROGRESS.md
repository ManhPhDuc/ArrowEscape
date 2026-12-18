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
| M3 | APK ARM64 và QA trên máy ảo Android | #9 | Done | Smoke Android IL2CPP 34/34, QA bằng adb, [pinch thật](docs/media/android-pinch.png), chủ dự án thử trên Pixel 8 |
| M4 | README, AI log, thử clone sạch | #10 | Done | [README](README.md), [docs/TECHNICAL.md](docs/TECHNICAL.md), [Release v1.0.0](https://github.com/ManhPhDuc/ArrowEscape/releases/tag/v1.0.0), clone sạch đạt |
| Web | Bản WebGL trên GitHub Pages | #11 | Done | Chrome 159: chuột, Pause, Hint, Freeze, thắng, thua 2 kiểu, Retry, reload; [GitHub Pages](https://manhphduc.github.io/ArrowEscape/), chủ dự án thử |

## CP1

08:40: chủ dự án duyệt M1 (#1 đến #4 chuyển `Done`) và cho bắt đầu M3. M2 vẫn `In review` vì chủ dự án đang chơi thử. Hai quyết định của chủ dự án: nút Back trên Android mở Pause và bấm lần nữa thì chơi tiếp; xóa 55 file tạm của Unity khỏi lịch sử git bằng force push.

Sau đó chủ dự án duyệt M2 (#5 đến #8 chuyển `Done`) và quyết định đổi âm Release cho cao và sạch hơn, gộp vào M3.

## CP2

Chủ dự án tự cài APK và chơi thử trên Pixel 8, thử bản web, rồi duyệt M3 (#9) và bản web (#11), chuyển `Done`. Link nộp APK: [Release v1.0.0](https://github.com/ManhPhDuc/ArrowEscape/releases/tag/v1.0.0).

Với M4 (#10), chủ dự án yêu cầu: AI_LOG chỉ giữ bảng tóm tắt theo mẫu của đề, bỏ nhật ký chi tiết; câu 3 của README nói rõ đường cong 12 màn và so hai màn khó nhất (7 và 12) với màn 1; cập nhật README theo kết quả thử APK và bản web trên Pixel 8. Sau khi sửa, chủ dự án duyệt M4, chuyển `Done`. CP2 hoàn tất.

## Bản web

10:47: chủ dự án quyết định làm thêm bản chơi trên web (Unity WebGL, GitHub Pages), làm song song trong lúc CP2 chờ duyệt. Hạn 13:30, nếu 13:00 chưa chạy được trên trình duyệt thì dừng và báo. APK vẫn là bản nộp chính.

Kết quả: bản web chạy được trên Chrome máy tính. Lúc đầu GitHub từ chối bật Pages vì repo private (lỗi 422). Sau khi chủ dự án chuyển repo sang public, Pages được bật từ nhánh `gh-pages` và chạy ở [manhphduc.github.io/ArrowEscape](https://manhphduc.github.io/ArrowEscape/). Chưa thử Safari và Firefox.
