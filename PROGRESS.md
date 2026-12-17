# Tiến độ

Trạng thái gồm `Todo`, `In progress`, `In review` và `Done`. `In review` nghĩa là đã làm xong và đã kiểm chứng theo cột bằng chứng. `Done` chỉ được đặt sau khi chủ dự án duyệt.

| Mốc | Việc | Issue | Trạng thái | Bằng chứng |
|---|---|---|---|---|
| M1 | Core: mô hình, luật, JSON, GameSession | #1 | In review | dotnet test 122/122, 11/11 lỗi cố ý bị bắt, Astra đã review chéo |
| M1 | Solver, replay, Difficulty Analyzer | #2 | In review | dotnet test 122/122, điểm kiểm tay trên bàn nhỏ, Astra đã review chéo |
| M1 | Seeded Generator và 12 màn campaign | #3 | In review | 15 hash trùng giữa .NET và Unity Editor, 12 màn giải được, Astra đã review chéo |
| M1 | CLI .NET và benchmark 200 màn | #4 | In review | [docs/benchmark](docs/benchmark/README.md), Astra đã review chéo |
| M2 | Bàn chơi: mesh, animation, camera, chạm | #5 | In review | PlayMode 11/11, smoke macOS 34/34 |
| M2 | HUD, popup, hỗ trợ, âm thanh, lưu ván | #6 | In review | Smoke macOS 34/34, ván dở còn nguyên sau khi kill process |
| M2 | Level Lab trong Editor | #7 | In review | [Ảnh cửa sổ](docs/media/level-lab.png), Play This Level trùng hash với CLI |
| M2 | Build macOS, smoke test, video, ảnh | #8 | In review | [Video](docs/media/gameplay.mp4), [ảnh](docs/media), `tools/smoke.sh` 34/34 |
| M3 | APK ARM64 và QA trên máy ảo Android | #9 | Todo | |
| M4 | README, AI log, thử clone sạch | #10 | Todo | |

## CP1

M1 và M2 đã xong phần việc của agent và đang chờ chủ dự án duyệt. Chưa kiểm tra: chạy trên Android, điện thoại thật, nghe âm thanh, haptic, hash trên IL2CPP, hai hộp thoại file của Level Lab.
