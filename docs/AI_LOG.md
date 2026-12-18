# Nhật ký AI

AI viết phần lớn mã nguồn của dự án. Chủ dự án soạn brief cùng Gemini 4 Neon, Claude Opus 5.5 rà soát; chủ dự án chốt luật chơi, kiểm tra và duyệt từng mốc.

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
| Android: APK, nút Back, QA trên máy ảo | Claude Opus 5.5, adb, UI Automator | Build IL2CPP, chạy smoke test trên Android, tìm và sửa lỗi Back | Quyết định nút Back mở và đóng Pause. Tự cài APK và chơi thử trên Pixel 8: đạt |
| Dọn lịch sử git | Claude Opus 5.5 | Xóa 55 file tạm của Unity khỏi lịch sử | Duyệt việc xóa và force push |
| README và tài liệu nộp bài | Claude Opus 5.5 | Viết README, `docs/TECHNICAL.md`, dịch tài liệu sang tiếng Việt | Đổi README thành 4 câu hỏi của đề, viết bằng tiếng Việt. Câu 1: AI soạn nháp, chủ dự án chọn lý do và chỉnh câu chữ |
| Bản web trên GitHub Pages | Claude Opus 5.5, Chrome 159 headless | Cài module WebGL, thêm lệnh build và template trang dọc, thử trên trình duyệt, chuẩn bị nhánh `gh-pages` | Quyết định làm thêm bản web, đăng qua nhánh `gh-pages` và không tạo Release mới. Tự chuyển repo sang public. Tự chơi thử bản web: đạt |
