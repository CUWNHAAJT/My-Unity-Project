# Lab Procedure Guide • 26110

Ứng dụng Unity hướng dẫn điều chế và nhận biết CO₂. Người học quét một thẻ ảnh, thực hiện 5 bước, trả lời 3 câu chặn bước và làm 3 câu ôn tập. Mô phỏng định tính, các con số về khí và thời gian phản ứng dùng cho bài học.

## Mở dự án

1. Dùng Unity Hub mở thư mục chứa `Assets`, `Packages` và `ProjectSettings` với Unity 6000.6.4f1. Mã nguồn ban đầu dùng 6000.6.0f1. Bản này được lưu bằng bản vá cài sẵn trên máy. Nếu lấy từ Git, chạy `git lfs pull` để nhận tệp Vuforia 11.4.4 trong Packages.
2. Mở `Assets/Scenes/LabProcedure.unity`. Bấm Play, chọn Bàn 3D hoặc Camera AR. Scene mẫu ban đầu được giữ để đối chiếu. Chỉ LabProcedure nằm trong danh sách build.
3. Để xuất Android, cần Android Build Support cùng SDK, NDK r27c, CMake 3.22.1, OpenJDK 17 và mạng khi Gradle lấy thư viện lần đầu. Chuyển Build Profiles sang Android rồi chọn **Lab 26110 → Build Android**. Đầu ra là `Builds/LabProcedureGuide.apk` cho Android 10 trở lên, ARM64, OpenGL ES 3 và IL2CPP. Đây là bản cài thử cho lớp học, sử dụng chữ ký phát triển.
4. Để xuất Windows x64, chuyển Build Profiles sang Windows rồi chọn **Lab 26110 → Build Windows**. Chế độ Bàn 3D dùng chuột hoặc màn hình cảm ứng. Phần AR dùng Vuforia, phụ thuộc hỗ trợ camera trên thiết bị.
5. Để chạy kiểm thử giao diện trên Windows, thêm đối số `-labTest` khi chạy tệp thực thi trong một thư mục có quyền ghi. Ảnh, CSV thử và dấu hoàn tất được ghi vào thư mục QA cạnh tệp chạy. Các bài thử logic chạy trước khi build trong menu dự án. Chúng dùng bộ nội dung và thông số mặc định nên cần cập nhật nếu sửa đáp án hoặc tốc độ.

Gói nguồn dùng cấu hình Vuforia của dự án ban đầu. Nếu phát hành bằng tài khoản khác, đặt giấy phép riêng trong Vuforia Configuration. Không công bố khóa hoặc tải lại các tệp giấy phép tạm Unity tạo ra. Không đưa thư mục Library, Temp, work, Builds hoặc thông tin người tham gia lên Git.

## Thành phần

- `Assets/Lab/StepContent.asset` chứa nội dung tiếng Việt, đáp án và các hằng số. Nếu sửa nội dung hãy đồng bộ tờ giấy trong TeachingKit.
- `LabManager` điều phối màn hình, chế độ, camera, đồng hồ và kết quả. `LabRun` kiểm tra thứ tự, giữ trạng thái thực của dụng cụ, ghi nhận lỗi và khôi phục bước. `ReactionSimulator` dùng nghiệm hàm mũ cho lượng khí còn lại sau thời gian trễ. Khi lắp chậm trong Tự làm, khí mất qua miệng bình, lượng kết tủa giảm.
- `TargetStatusRelay` mở Vuforia khi vào Camera AR. Chỉ trạng thái TRACKED cho phép thao tác. Nếu mất dấu hoặc tạm rời ứng dụng, bàn ảo được ẩn và sự kiện được ghi lại. Chỉ đưa camera trở lại thẻ khi đã sẵn sàng.
- `DropZone` và `TouchSurface` xử lý chọn rồi chạm hoặc kéo từ thanh công cụ. `LabBench`, `LabGeometry`, `LiquidController` và `ReactionEffects` tạo hình học, chất lỏng, hạt và hoạt ảnh tại thời điểm chạy. Các prefab bình, cốc, ống lưu thông số và điểm đặt. Hình học được dựng theo biên dạng để mặt nước khớp thân bình. Mô hình FBX ban đầu vẫn còn trong SampleScene.
- `HUDController`, `HUDLab`, `HUDResults` dùng uGUI và Input System. Thanh bước luôn ở trên. Màu hỗ trợ được dùng cùng nhãn chữ và mũi tên.
- `SessionLogger` tạo một CSV theo mã ngẫu nhiên mỗi lượt. Cột active_s là thời gian của bàn thực hành sau khi nhận thẻ, có tính thời gian trả lời checkpoint, không tính lúc mất thẻ, mở bảng phụ hoặc chạy nền. step_s tính từ lúc chuyển bước gần nhất. Thời lượng từng bước nằm ở dòng step_end. mistakes đếm lỗi thao tác và wrong_checks đếm đáp án sai. Các dòng quiz và score được thêm sau phần ôn tập. Thời gian trên cột utc giúp đối chiếu thứ tự sự kiện.
- `TeachingKit` gồm thẻ, tờ hướng dẫn, các phiếu so sánh và bảng tổng hợp ngoại tuyến. Bảng chỉ nạp lượt Guided-AR đã có dòng complete. Thời gian học của cả hai nhóm nên đo thêm từ đầu bằng cùng một đồng hồ để so sánh công bằng.

## Quyết định cho lớp học

Chế độ Hướng dẫn tạm giữ phản ứng khi đã thoát khoảng 25% khí mà người mới vẫn đang tìm miệng bình. Tự làm dùng tốc độ bình thường và báo L4 sau khi mất hơn một nửa khí. Các màu và hạt là tín hiệu minh họa. CO₂ thực tế không màu. Chế độ đối chứng dùng nước cất, không đưa HCl vào quy trình.

Chia nhỏ quy trình và đặt hướng dẫn cạnh dụng cụ giúp giảm việc phải chuyển sự chú ý giữa hình và chữ. Hướng dẫn làm nổi bật vùng đích rồi Tự làm gỡ gợi ý. Câu hỏi giữa các bước và cuối bài giúp người học tự nhớ lại. Hai nhóm dùng cùng bài đo trước và sau bên ngoài ứng dụng. Không lấy điểm ôn tập trong app thay cho thước đo chung.

## Nguồn và quyền sử dụng

- [Dự án nền của nhóm](https://github.com/CUWNHAAJT/My-Unity-Project), commit `e86d9c3`. Dùng lại Image Target tamgiac và shader LiquidWobble.
- [Yale–New Haven Teachers Institute, Unit 00.06.04](https://teachersinstitute.yale.edu/curriculum/units/2000/6/00.06.04/3) cho nguyên tắc tạo khí và kiểm tra bằng nước vôi.
- [Vuforia 11.4.4, vòng đời trong Unity](https://developer.vuforia.com/library/vuforia-engine/getting-started/vuforia-engine-api/vuforia-engine-api-unity/) và [các nền tảng hỗ trợ](https://developer.vuforia.com/library/vuforia-engine/platform-support/supported-versions/).
- [AR Chemistry Lab](https://www.youtube.com/watch?v=WzikXYOd0E8) tham khảo thao tác trên giao diện dọc. Minh họa và biểu tượng của giao diện mới được vẽ riêng.
- Phông Be Vietnam Pro, bản dùng trong dự án đổi tên nội bộ thành Lab Viet và bổ sung 3 ký tự mũi tên. Xem giấy phép SIL OFL trong `Assets/Lab/Resources/Art/OFL.txt`.
- John Brooke (1996), SUS – A quick and dirty usability scale. Phiếu tiếng Việt được diễn đạt phục vụ lớp học, chưa thẩm định bản dịch.
