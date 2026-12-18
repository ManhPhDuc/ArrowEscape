# Arrow Escape

Game giải đố màn hình dọc cho điện thoại, làm bằng Unity 6. Mỗi mũi tên rời bàn theo hướng nó chỉ. Chạm một mũi tên để thả nó đi. Nếu có mũi tên khác chắn đường, nó bật lại và người chơi mất một tim. Phải dọn sạch bàn trước khi hết giờ.

- **Chơi trên web:** [manhphduc.github.io/ArrowEscape](https://manhphduc.github.io/ArrowEscape/)
- **Tải APK:** [ArrowEscape.apk](https://github.com/ManhPhDuc/ArrowEscape/releases/latest/download/ArrowEscape.apk) (Android 8.0 trở lên, ARM64), hoặc xem [trang Release](https://github.com/ManhPhDuc/ArrowEscape/releases/latest).
- **Video em tự chơi:** [2 phút 34 giây, màn 1 đến màn 7](https://drive.google.com/file/d/17ED5yvc8raUULAhtVBY3RVLn1ijeL_Zu/view?usp=sharing), trên Google Drive.
- **Video demo:** [33 giây](docs/media/gameplay.mp4) do script điều khiển bằng chạm ảo (màn 1 và màn 7), quay từ bản macOS, không có tiếng.

<p>
  <img src="docs/media/play.png" width="200" alt="Đang chơi">
  <img src="docs/media/hint-and-freeze.png" width="200" alt="Dùng Hint và Freeze">
  <img src="docs/media/win.png" width="200" alt="Qua màn">
</p>

## Nguồn tài nguyên

- **Ảnh UI** (icon, hình minh họa trong popup, biểu tượng app): tạo bằng AI qua Yonsepo, model `gpt-image-2.6`. Prompt và các bước chỉnh sửa ghi trong [docs/ART_PROMPTS.md](docs/ART_PROMPTS.md). Nút, khung và nền vẽ bằng script.
- **Mũi tên, bàn chơi, hiệu ứng:** dựng bằng mesh và shader trong code.
- **Âm thanh:** tổng hợp bằng code từ sóng sin và nhiễu. Không có nhạc.
- **Font:** Poppins SemiBold và Bold, giấy phép SIL Open Font License 1.1.
- **Thư viện:** chỉ dùng package chuẩn của Unity (Input System, uGUI kèm TextMesh Pro, Test Framework). Test .NET dùng NUnit.

Written from scratch. No code or assets from other projects. Dự án không lấy mã hay tài nguyên của dự án nào khác. Các thành phần bên thứ ba ở trên đều được khai báo.

## 1. Bạn chọn game nào, và vì sao?

Em chọn **Maze Out! – Tap Puzzle** của Grand Games. Arrow Escape dựng lại cơ chế chính của game này: chạm một mũi tên để nó trượt ra khỏi bàn, nếu bị mũi tên khác chắn thì mất một tim. Bản của em có 12 màn, 3 tim, 2 Hint, 1 Freeze 10 giây và đồng hồ đếm ngược.

**Vì sao:** Em chơi thử và thấy Maze Out hay nhất trong ba game, lại là kiểu game em thích làm. Luật của nó gọn (chỉ có chạm và bị chắn), nên em tin dựng được bản chơi mượt trong 72 giờ và còn thời gian làm công cụ kiểm tra màn và thang độ khó.

## 2. Bạn làm được gì, chưa làm được gì?

**Đã làm được**

- Game chơi được trọn 12 màn trên Android và macOS. Có chạm, kéo, pinch để phóng to, lưu ván dở khi app bị tắt, nút Back mở và đóng Pause, âm thanh tổng hợp, rung khi chạm vào mũi tên bị chắn.
- Bản web (WebGL) chơi bằng chuột: bấm để thả mũi tên, kéo để di chuyển bàn, cuộn để phóng to. Trang giữ khung dọc ở giữa màn hình laptop và co theo bề ngang điện thoại. Ván dở vẫn còn sau khi tải lại trang.
- Bộ sinh màn theo seed. Màn được dựng ngược từ lời giải nên luôn giải được. Cùng một seed cho ra cùng một màn, giống từng byte trên .NET, Unity Editor, bản macOS và bản Android IL2CPP.
- Solver, bộ đo độ khó, cửa sổ Level Lab trong Unity Editor, công cụ dòng lệnh .NET, và benchmark 200 màn.
- Kiểm chứng: 122 test .NET và 14 test Unity. Một smoke test 34 bước chơi bằng chạm ảo trong bản build macOS và trong APK trên máy ảo Android 15. Ngoài ra đã thử APK bằng chạm thật qua adb và pinch hai ngón qua UI Automator. Em đã tự cài APK và chơi thử trên Pixel 8: chạm, kéo, pinch, nút Back, thắng, thua, Retry, âm thanh, rung và lưu ván sau khi tắt app đều đạt. Chi tiết ở [docs/TECHNICAL.md](docs/TECHNICAL.md).

**Chưa làm được, và chỗ yếu**

- Trọng số của điểm độ khó (35/35/20/10) và ngưỡng nhãn (45 và 60) là giả thuyết, đặt ra trước khi có dữ liệu. Chưa được hiệu chỉnh với người chơi thật.
- Bot trong benchmark chỉ kiểm một con đường dẫn tới thua: vội nên nhìn sót vật chắn. Bot chưa thua lần nào vì hết giờ, nên chưa kiểm được việc thua do thời gian. Bot cũng không bị ảnh hưởng bởi độ gấp khúc của mũi tên, nên phần điểm gấp khúc chưa được kiểm.
- Nhãn Normal, Hard, Super Hard chỉ dựa vào cấu trúc bàn, chưa tính thời gian của từng màn. Áp lực thời gian được đo và báo riêng.
- Chưa có dữ liệu người chơi thật.
- Mới thử trên một điện thoại thật (Pixel 8) và chưa đo FPS bằng Profiler, nên chưa nói được gì về hiệu năng trên máy yếu.
- Bản web đã thử trên Chrome máy tính và trên trình duyệt của Pixel 8. Chưa thử Safari, Firefox và iPhone. Trên web không có rung, và âm thanh chỉ bật sau cú bấm đầu tiên (luật của trình duyệt).

## 3. Màn 5 khó hơn màn 1 ở chỗ nào? Tăng độ khó bằng cách nào?

Em làm 12 màn theo một đường cong độ khó có lên có xuống, không tăng đều. Hai đỉnh khó nhất là màn 7 và màn 12 (Super Hard). Màn 5 là màn nghỉ ngay sau màn Hard đầu tiên (màn 4), nhưng vẫn khó hơn màn 1.

| | Màn 1 | Màn 5 | Màn 7 | Màn 12 |
|---|---|---|---|---|
| Cỡ bàn | 5×6 | 8×11 | 12×17 | 14×20 |
| Số mũi tên | 7 | 19 | 39 | 55 |
| Số đợt | 3 | 5 | 10 | 11 |
| Độ chật | 27% | 41% | 65% | 64% |
| Thời gian cho mỗi mũi tên | 6,0 giây | 4,5 giây | 4,5 giây | 4,0 giây |
| Điểm cấu trúc, nhãn | 24, Normal | 36, Normal | 62, Super Hard | 70, Super Hard |

So với màn 1, hai màn đỉnh khó hơn ở bốn chỗ:

- **Chuỗi chắn dài hơn.** Số đợt là số lượt cần để dọn bàn khi mỗi lượt thả hết các mũi tên đang thoáng, bằng độ dài chuỗi chắn dài nhất. Màn 1 dọn trong 3 đợt, màn 7 cần 10 và màn 12 cần 11. Người chơi phải lần ngược nhiều tầng mới biết mũi tên nào thả được.
- **Bàn chật hơn.** Độ chật là tỷ lệ trung bình các mũi tên đang bị chắn ở mỗi đợt. Lúc mới vào, màn 1 có 3 trên 7 mũi tên thả được, màn 7 chỉ có 8 trên 39 và màn 12 có 15 trên 55. Người chơi phải dò lâu hơn mới tìm ra mũi tên đúng, nên dễ chạm sai và mất tim hơn.
- **Nhiều mũi tên hơn:** 39 và 55 so với 7, trên bàn rộng gấp 7 đến 9 lần, phải kéo và phóng to mới nhìn hết.
- **Ít thời gian hơn:** 4,5 và 4 giây cho mỗi mũi tên so với 6 giây. Áp lực thời gian của màn 1 là 0/100, của màn 12 là 40/100.

Màn 5 khó hơn màn 1 theo đúng các hướng đó nhưng nhẹ hơn: 19 mũi tên, 5 đợt, độ chật 41%, 4,5 giây cho mỗi mũi tên.

Độ khó được tăng bằng các nút chỉnh của bộ sinh màn: bàn lớn hơn, mũi tên dài hơn, đặt mũi tên từ giữa bàn ra để tạo chuỗi chắn dài, và giảm thời gian cho mỗi mũi tên từ 6 xuống 4 giây. Bộ sinh màn thử lại cho tới khi nhãn khớp với mục tiêu của ô đó, và seed của mỗi màn được chọn sao cho bàn kín và có ít mũi tên chỉ dài hai ô.

Cả 12 màn:

| Màn | Cỡ bàn | Mũi tên | Số đợt | Điểm | Nhãn | Giây mỗi mũi tên |
|---|---|---|---|---|---|---|
| 1 | 5×6 | 7 | 3 | 24 | Normal | 6,0 |
| 2 | 6×8 | 10 | 3 | 31 | Normal | 5,5 |
| 3 | 7×10 | 17 | 5 | 37 | Normal | 5,0 |
| 4 | 9×12 | 21 | 7 | 49 | Hard | 5,0 |
| 5 | 8×11 | 19 | 5 | 36 | Normal | 4,5 |
| 6 | 10×14 | 32 | 8 | 51 | Hard | 4,5 |
| 7 | 12×17 | 39 | 10 | 62 | Super Hard | 4,5 |
| 8 | 8×12 | 21 | 5 | 39 | Normal | 4,0 |
| 9 | 11×15 | 33 | 8 | 54 | Hard | 4,0 |
| 10 | 12×16 | 40 | 9 | 58 | Hard | 4,0 |
| 11 | 9×12 | 21 | 6 | 42 | Normal | 4,0 |
| 12 | 14×20 | 55 | 11 | 70 | Super Hard | 4,0 |

Màn 5, 8 và 11 là nhịp nghỉ sau các màn khó. Màn 7 và màn 12 (Super Hard) là hai đỉnh, màn 12 cao nhất. Thời gian cho mỗi mũi tên thì chỉ giảm dần, không lên xuống.

## 4. Nếu có thêm 1 tuần, bạn làm gì trước tiên?

Việc đầu tiên là cho người thật chơi trên điện thoại thật.

1. Gửi APK cho 5 đến 10 người. Ghi lại ở mỗi màn: số lần chạm sai, thời gian, thắng hay thua, và lúc bỏ cuộc. Cùng lúc đo FPS trên vài máy, nhất là máy yếu.
2. So số liệu đó với điểm độ khó để hiệu chỉnh trọng số và ngưỡng nhãn. Kiểm xem thời gian có làm màn khó hơn không, rồi quyết định có đưa thời gian vào nhãn hay không.
3. Sau đó mới thêm màn mới hoặc cơ chế mới.

## Tài liệu khác

- [docs/TECHNICAL.md](docs/TECHNICAL.md): cách mở, build và test, kiến trúc, công thức độ khó, kết quả kiểm chứng.
- [docs/benchmark](docs/benchmark/README.md): benchmark 200 màn và giới hạn của nó.
- [docs/AI_LOG.md](docs/AI_LOG.md): AI đã làm gì và chủ dự án đã quyết định gì.
- [docs/ART_PROMPTS.md](docs/ART_PROMPTS.md): nguồn gốc từng ảnh UI.
- [PROGRESS.md](PROGRESS.md): các mốc và GitHub Issue.
