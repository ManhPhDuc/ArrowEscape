# Nhật ký AI

Ghi lại quyết định, phần việc AI làm, kết quả kiểm chứng và giới hạn đã biết. Mục mới nằm ở cuối.

## Cách làm việc

- AI viết phần lớn mã nguồn của dự án này. Chủ dự án soạn brief, chốt luật chơi và duyệt kết quả. Brief được soạn với AI hỗ trợ rà soát.
- Claude Opus 5.5 (trong Claude Code) điều phối, chốt kiểu dữ liệu và API của Core, rà soát và ghép mã. GPT-6 Astra viết phần logic. Claude Opus 5.5 viết phần hình ảnh và UI.

## 18/12/2026 · Khởi tạo

- **Một bộ mã Core cho mọi nơi.** Mã nằm trong `Assets/ArrowEscape/Core`, assembly đặt `noEngineReferences`. `dotnet/Core` biên dịch lại đúng các file đó với `netstandard2.1` và C# 9, nên mã không hợp với Unity sẽ hỏng ngay khi `dotnet build`.
- **Dữ liệu màn có hai kiểu.** `LevelDefinition` là dữ liệu chưa kiểm tra. `Level` chỉ tạo được qua `Level.Create`, nên phần còn lại của game không phải kiểm tra lại.
- **Thời gian là số nguyên mili giây.** `GameSession` chỉ chạy đồng hồ qua `Tick`, nhờ vậy test không cần đồng hồ thật và bản lưu không lệch do số thực.
- **Built-in Render Pipeline và Input System.** Game chỉ vẽ mesh phẳng không ánh sáng, nên URP không đem lại gì ngoài dung lượng. Input System cho phép smoke test bơm sự kiện chạm ảo qua đúng đường input của game.
