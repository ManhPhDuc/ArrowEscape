# Benchmark: điểm cấu trúc có dự đoán được tỷ lệ thua không?

Trang này mô tả cách chạy benchmark 200 màn và những gì nó đo được. Sinh lại cả hai file bằng lệnh:

	dotnet run -c Release --project dotnet/Cli -- benchmark --out docs/benchmark

- `benchmark.csv` có một dòng cho mỗi màn.
- `results.txt` là bản tóm tắt đầy đủ do chương trình in ra, bằng tiếng Anh.

## Cách làm

1. Bộ sinh màn tạo 200 màn từ seed 1000 tới 1199, gồm 8 cỡ bàn và 5 kiểu lấp bàn. Không loại màn nào vì điểm của nó.
2. Mỗi màn có 4 giây cho mỗi mũi tên, để đồng hồ không mang thông tin ẩn về độ khó.
3. Một bot chơi mỗi màn 400 lần qua đúng `GameSession` của game. Bot nhìn một mũi tên, dò theo đường thoát của nó, và chạm nếu đường trông có vẻ trống. Bot nhìn sót vật chắn với xác suất 3%, cộng thêm 1,5% cho mỗi ô trống đứng trước vật chắn. Khi đã thấy vật chắn, 60% số lần bot sẽ xét mũi tên chắn đó tiếp theo.
4. Bot không bao giờ đọc điểm cấu trúc, nhãn, các đợt hay lời giải. Bot không dùng Hint hay Freeze.

## Kết quả

| Tương quan Spearman với tỷ lệ thua | |
|---|---|
| Điểm cấu trúc | +0,95 |
| Chỉ số mũi tên | +0,91 |
| Chỉ độ sâu | +0,88 |
| Điểm cấu trúc, khi giữ cố định số mũi tên (tương quan riêng phần) | +0,83 |

Chia 200 màn thành bốn nhóm 50 màn có số mũi tên gần nhau, tương quan trong từng nhóm từ +0,80 tới +0,91.

Tỷ lệ thua: thấp nhất 0%, trung vị 9,6%, cao nhất 76,5%. Có 8 màn bot chưa thua lần nào. Tỷ lệ thua trung bình theo nhãn: Normal 4,1% (98 màn), Hard 23,1% (72 màn), Super Hard 56,2% (30 màn). Tất cả các ván thua đều do hết tim, không ván nào thua vì hết giờ.

## Benchmark cho thấy gì và không cho thấy gì

- Chỉ riêng số mũi tên đã dự đoán tốt. Điểm cấu trúc thêm thông tin ngoài số mũi tên, và tương quan riêng phần cùng bốn nhóm ở trên kiểm đúng điều đó.
- Bot đơn giản nên tương quan cao là điều dễ đoán trước. Mỗi mũi tên bị chắn là một cơ hội chạm sai, và bàn càng chật thì bot càng phải nhìn qua nhiều mũi tên bị chắn. Benchmark cho thấy điểm cấu trúc bám đúng mức phơi ra đó. Nó không cho thấy người thật thấy những màn đó khó theo cùng thứ tự. Muốn biết điều đó cần người chơi thật.
- Bot chỉ thua theo một con đường: vội nên nhìn sót vật chắn. Bot chưa thua lần nào vì hết giờ, nên benchmark không nói gì về áp lực thời gian. Bot cũng không bị ảnh hưởng bởi độ gấp khúc, nên phần điểm gấp khúc chưa được kiểm.
- Xác suất nhìn sót đã đổi một lần. Giá trị đầu tiên là 1% cộng 0,5% cho mỗi ô. Với giá trị đó, tỷ lệ thua trung vị chỉ 0,8% và 54 màn chưa thua lần nào, quá sát 0 để xếp hạng các màn. Khi đó tương quan là +0,88 (số mũi tên +0,87, riêng phần +0,58). Công thức của bộ đo độ khó và các ngưỡng đã chốt trước lần chạy đầu tiên và không đổi.
