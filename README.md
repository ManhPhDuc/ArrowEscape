# Arrow Escape

Game giải đố màn hình dọc cho điện thoại, làm bằng Unity 6. Mỗi mũi tên rời bàn theo hướng nó chỉ. Chạm một mũi tên để thả nó đi. Nếu có mũi tên khác chắn đường, nó bật lại và người chơi mất một tim. Phải dọn sạch bàn trước khi hết giờ.

- **Chơi trên web:** [manhphduc.github.io/ArrowEscape](https://manhphduc.github.io/ArrowEscape/)
- **Tải APK:** [ArrowEscape.apk](https://github.com/ManhPhDuc/ArrowEscape/releases/latest/download/ArrowEscape.apk) (Android 8.0 trở lên, ARM64), hoặc xem [trang Release](https://github.com/ManhPhDuc/ArrowEscape/releases/latest).
- **Video:** [33 giây chơi thử](docs/media/gameplay.mp4), quay từ bản macOS, không có tiếng.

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
- Kiểm chứng: 122 test .NET và 14 test Unity. Một smoke test 34 bước chơi bằng chạm ảo trong bản build macOS và trong APK trên máy ảo Android 15. Ngoài ra đã thử APK bằng chạm thật qua adb và pinch hai ngón qua UI Automator. Chi tiết ở [docs/TECHNICAL.md](docs/TECHNICAL.md).

**Chưa làm được, và chỗ yếu**

- Trọng số của điểm độ khó (35/35/20/10) và ngưỡng nhãn (45 và 60) là giả thuyết, đặt ra trước khi có dữ liệu. Chưa được hiệu chỉnh với người chơi thật.
- Bot trong benchmark chỉ kiểm một con đường dẫn tới thua: vội nên nhìn sót vật chắn. Bot chưa thua lần nào vì hết giờ, nên chưa kiểm được việc thua do thời gian. Bot cũng không bị ảnh hưởng bởi độ gấp khúc của mũi tên, nên phần điểm gấp khúc chưa được kiểm.
- Nhãn Normal, Hard, Super Hard chỉ dựa vào cấu trúc bàn, chưa tính thời gian của từng màn. Áp lực thời gian được đo và báo riêng.
- Chưa có dữ liệu người chơi thật.
- Chưa thử trên điện thoại thật. Máy ảo dùng đồ họa phần mềm nên không nói được gì về hiệu năng. Âm thanh chưa được nghe trên Android vì máy ảo chạy không có audio.
- Bản web mới được thử trên Chrome máy tính (Chrome 159 chạy headless, có GPU thật). Chưa thử Safari, Firefox hay trình duyệt trên điện thoại thật; khung điện thoại chỉ được giả lập trong Chrome. Trên web không có rung, và âm thanh chỉ bật sau cú bấm đầu tiên (luật của trình duyệt). Âm thanh trên web cũng chưa được nghe bằng tai. Link web chỉ mở được khi repo chuyển sang public và GitHub Pages được bật.

## 3. Màn 5 khó hơn màn 1 ở chỗ nào? Tăng độ khó bằng cách nào?

| | Màn 1 | Màn 5 |
|---|---|---|
| Cỡ bàn | 5×6 | 8×11 |
| Số mũi tên | 7 | 19 |
| Số đợt | 3 | 5 |
| Độ chật | 27% | 41% |
| Thời gian cho mỗi mũi tên | 6,0 giây | 4,5 giây |
| Điểm cấu trúc, nhãn | 24, Normal | 36, Normal |

- **Số đợt** là số lượt cần để dọn bàn khi mỗi lượt thả hết các mũi tên đang thoáng. Nó bằng độ dài chuỗi chắn dài nhất. Màn 5 cần 5 đợt, màn 1 chỉ cần 3.
- **Độ chật** là tỷ lệ trung bình các mũi tên đang bị chắn ở mỗi đợt. Ở màn 5, trung bình khoảng 4 trên 10 mũi tên đang bị chắn, so với gần 3 trên 10 ở màn 1. Người chơi có nhiều cơ hội chạm sai hơn.
- Màn 5 có số mũi tên gần gấp ba, nhưng mỗi mũi tên lại có ít thời gian hơn.
- Ngược lại, mũi tên ở màn 5 ít gấp khúc hơn màn 1 (48% so với 63% số chỗ có thể gấp).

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

Màn 5 nhẹ hơn màn 4 là chủ ý: nó tạo nhịp nghỉ sau màn Hard đầu tiên. Màn 8 và màn 11 cũng là nhịp nghỉ. Màn 12 Super Hard là đỉnh cao nhất. Thời gian cho mỗi mũi tên thì chỉ giảm dần, không lên xuống.

## 4. Nếu có thêm 1 tuần, bạn làm gì trước tiên?

Việc đầu tiên là cho người thật chơi trên điện thoại thật.

1. Gửi APK cho 5 đến 10 người. Ghi lại ở mỗi màn: số lần chạm sai, thời gian, thắng hay thua, và lúc bỏ cuộc. Cùng lúc đo FPS, nghe âm thanh và thử rung trên máy thật.
2. So số liệu đó với điểm độ khó để hiệu chỉnh trọng số và ngưỡng nhãn. Kiểm xem thời gian có làm màn khó hơn không, rồi quyết định có đưa thời gian vào nhãn hay không.
3. Sau đó mới thêm màn mới hoặc cơ chế mới.

## Tài liệu khác

- [docs/TECHNICAL.md](docs/TECHNICAL.md): cách mở, build và test, kiến trúc, công thức độ khó, kết quả kiểm chứng.
- [docs/benchmark](docs/benchmark/README.md): benchmark 200 màn và giới hạn của nó.
- [docs/AI_LOG.md](docs/AI_LOG.md): AI đã làm gì và chủ dự án đã quyết định gì.
- [docs/ART_PROMPTS.md](docs/ART_PROMPTS.md): nguồn gốc từng ảnh UI.
- [PROGRESS.md](PROGRESS.md): các mốc và GitHub Issue.
