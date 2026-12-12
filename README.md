# Lab Procedure Guide 26110 — Điều chế và nhận biết CO₂

Ứng dụng tiếng Việt chạy bằng Unity. Bài học có 5 bước thực hành, 3 câu hỏi trong lúc làm và 3 câu ôn tập cuối bài. Bạn có thể dùng chuột trên máy tính hoặc dùng camera điện thoại để đặt dụng cụ lên một thẻ ảnh.

## 1. Mở ngay trên máy tính khi chưa có Android

1. Trong thư mục nhận sản phẩm, mở `Windows` rồi bấm đúp **LabProcedureGuide.exe**. Trên máy này cũng có thể mở `E:\LabProcedureGuide-AR\Builds\Windows\LabProcedureGuide.exe`. Nếu nhận tệp `Lab26110_Windows.zip`, hãy chọn **Extract All / Giải nén tất cả** trước. Giữ nguyên các thư mục và tệp DLL đi kèm.
2. Bấm **Bắt đầu bài học → Xem dụng cụ → Chọn chế độ**.
3. Chọn **Hướng dẫn** và **Bàn 3D**, sau đó bấm **Mở bàn 3D**. Máy tính sẽ hiện bình tam giác bên trái và cốc bên phải. Không cần mở Unity, bật webcam hay in thẻ.
4. Dùng chuột trái chọn ô có vạch xanh ở dưới rồi bấm lên đúng dụng cụ ở giữa màn hình. Bạn cũng có thể giữ chuột và kéo ô đó tới dụng cụ rồi thả. Chờ hoạt ảnh kết thúc trước khi chọn ô tiếp theo.

**Lượt đầu nên làm như sau**

| Bước | Bạn thao tác | Dấu hiệu để đi tiếp |
| --- | --- | --- |
| 1. Rót giấm | Chọn **Giấm**, bấm vào thân bình tam giác bên trái. | Ca nghiêng, chất lỏng dâng lên. Khi rót xong, ứng dụng mở bước 2. |
| 2. Rót nước vôi | Chọn **Nước vôi**, bấm vào cốc bên phải. | Cốc đầy khoảng 3/4. Chọn **Nhận biết CO₂** khi được hỏi công dụng của nước vôi. |
| 3. Thả bột | Chọn **Baking soda**, bấm vào bình bên trái. | Gói bột rơi vào bình. Ô Ống dẫn sáng lên. Chuyển ngay sang bước 4. |
| 4. Nối ống | Chọn **Ống dẫn**, bấm đúng **miệng bình bên trái** có vòng xanh. | Nút và ống tự gắn, đầu còn lại đi vào cốc. Chọn **Ngập trong dung dịch**. |
| 5. Quan sát | Đợi khoảng 6 giây. Có thể mở **Giải thích hiện tượng** rồi chọn **Quan sát tiếp**. | Khí đi qua ống, nước vôi đục dần. Chọn **Nước vôi vẩn đục trắng** để xem kết quả. |

Màn hình kết quả cho biết thời gian, số lỗi thao tác, số câu trả lời sai và tỉ lệ khí đã đi vào cốc trong mô phỏng. Bấm **Ôn tập 3 câu**, chọn một đáp án mỗi câu, đọc giải thích rồi bấm **Câu tiếp theo** hoặc **Xem điểm**. Nếu muốn giữ cả điểm ôn tập, chọn **Xuất CSV kèm điểm** ở màn cuối.

Để thử tính năng báo lỗi, bấm **Thử chế độ Tự làm → Mở bàn 3D**, chọn **Giấm** rồi bấm nhầm vào cốc bên phải. Ứng dụng báo **L1**. Bấm **Làm lại bước này** rồi rót vào bình bên trái. Bộ đếm vẫn giữ số lỗi đã mắc.

- Nút hình quyển sách mở lại hai phương trình. Nút mũi tên tròn bắt đầu lại cả lượt sau khi xác nhận.
- Mũi tên quay lại hoặc phím **Esc** mở lựa chọn rời bàn. Bấm **Tiếp tục thực hành** nếu muốn ở lại.
- Khi cần gửi cho bạn khác dùng Windows, gửi cả `Lab26110_Windows.zip`. Chỉ gửi tệp EXE sẽ thiếu dữ liệu của Unity.

## 2. Các tệp đã bàn giao

| Tệp hoặc thư mục | Dùng khi nào |
| --- | --- |
| `Windows/LabProcedureGuide.exe` | Chạy trực tiếp trên Windows 64 bit. |
| `Lab26110_Windows.zip` | Mang bản Windows sang máy khác. |
| `LabProcedureGuide.apk` | Cài thử trên Android 10 trở lên, bộ xử lý ARM64, hỗ trợ OpenGL ES 3. |
| `01_The_quet_AR.pdf` | In thẻ để camera nhận diện khi dùng AR. |
| `Lab26110_Unity.zip` | Mã nguồn đã kèm gói Vuforia, mở bằng Unity để sửa hoặc xuất lại. |
| `Lab26110_Tai_lieu.zip` | Thẻ, hướng dẫn giấy, phiếu đánh giá, bảng tổng hợp ngoại tuyến và ghi chú cho lớp học. Các tệp này cũng có trong `TeachingKit` của mã nguồn. |
| `README.md` | Cách dùng, quá trình thực hiện và cách mở lại dự án. |

## 3. Các bước đã thực hiện trên máy này

### Bước 1. Đọc yêu cầu và xem dự án gốc

Đọc file Word **Kế hoạch thống nhất Đề tài 26110 Lab Procedure Guide**. Chốt một thí nghiệm điều chế và nhận biết CO₂ trên một thẻ ảnh. Xem [video AR Chemistry Lab](https://www.youtube.com/watch?v=WzikXYOd0E8) để tham khảo bố cục dọc và thao tác chọn dụng cụ ở cạnh dưới.

Kiểm tra [kho mã nguồn của nhóm](https://github.com/CUWNHAAJT/My-Unity-Project). Bản gốc đã có camera AR, một ảnh nhận diện, mô hình bình, phần hiển thị chất lỏng và các nút thử hóa chất. Phần cần phát triển tiếp là toàn bộ luồng học, các bước tương tác, mô phỏng phản ứng, bắt lỗi, kiểm tra và lưu kết quả.

### Bước 2. Lấy mã nguồn và tách nhánh

Đặt dự án ở `E:\LabProcedureGuide-AR` để còn đủ chỗ cho Unity tải thư viện và biên dịch. Bắt đầu từ commit `e86d9c3` của nhánh `main`. Có thể lấy lại **bản gốc** trên máy mới bằng các lệnh sau.

```powershell
git clone https://github.com/CUWNHAAJT/My-Unity-Project.git E:\LabProcedureGuide-AR
Set-Location E:\LabProcedureGuide-AR
git lfs pull
git switch -c feature/lab-procedure-ar e86d9c3
```

Git LFS dùng để lấy đủ tệp Vuforia dung lượng lớn. Mã mới được lưu trên nhánh cục bộ **feature/lab-procedure-ar**. Nhánh `main` được giữ nguyên. Chưa đẩy nhánh mới lên GitHub. Để lấy **bản đã làm xong**, mở thư mục trên ổ E hoặc giải nén `Lab26110_Unity.zip`. Không cần chạy lại các lệnh trên.

### Bước 3. Kiểm tra phần có sẵn và bổ sung bộ xuất Android

Máy đã có Unity Hub, Unity Editor và bộ xuất Windows. Dự án gốc ghi Unity `6000.6.0f1`. Bản đã làm dùng bản vá `6000.6.4f1` có sẵn tại `E:\Unity\Editors\Editor\Unity.exe`. Dự án dùng URP 17.6.0 để dựng hình, Input System 1.20.0 để nhận chuột và cảm ứng, uGUI 2.6.0 để vẽ giao diện. Vuforia Engine 11.4.4 được lấy từ gói `Packages/com.ptc.vuforia.engine-11.4.4.tgz` trong dự án.

Unity thiếu **Android Build Support**. Sau khi bạn đồng ý điều khoản SDK và NDK của Google, mình đã thực hiện các bước sau.

1. Đọc danh sách mô-đun của bản Unity đang cài trong `E:\Unity\Editors\modules.json`, tải gói Android tương ứng và kiểm tra kích thước, mã kiểm tra của gói.
2. Trình cài đặt thông thường dừng giữa chừng. Mình đã giải nén mô-đun chính thức vào `E:\Unity\Editors\Editor\Data\PlaybackEngines\AndroidPlayer` và bổ sung các công cụ bên dưới đúng thư mục của Unity.
3. Chạy thử quá trình xuất APK. Khi Unity báo thiếu CMake, bổ sung CMake 3.22.1. Dùng thư mục tạm và bộ nhớ đệm Gradle trên ổ E trong các lần biên dịch.
4. Cho Unity và Gradle lấy các thư viện cần thiết ở lần chạy đầu. Kiểm tra lại bằng cách xuất APK thật.

| Thành phần trong bộ Android | Phiên bản | Công dụng |
| --- | --- | --- |
| OpenJDK | 17.0.18 | Chạy công cụ Java và Gradle. |
| SDK Command-line Tools | 16.0 | Quản lý thành phần Android SDK. |
| SDK Platform Tools | 37.0.1 | Có công cụ ADB để kết nối điện thoại. |
| SDK Platforms | API 34 và 36 | Thư viện Android. Bản APK dùng API đích 36. |
| SDK Build Tools | 36.0.0 | Đóng gói, đọc thông tin và kiểm tra chữ ký APK. |
| NDK | r27c, 27.2.12479018 | Biên dịch phần mã gốc ARM64 do Unity tạo. |
| CMake | 3.22.1 | Hỗ trợ biên dịch thư viện Android. |
| Gradle đi kèm Unity | 9.3.1 | Kết hợp mã, tài nguyên và thư viện để tạo APK. |

Các công cụ trên phục vụ việc xuất bản. Để thử trên Windows, chỉ cần làm mục 1.

### Bước 4. Tạo cảnh chính cho ứng dụng

1. Giữ lại `Assets/Scenes/SampleScene.unity` và các mô hình cũ để nhóm có thể đối chiếu.
2. Tạo `Assets/Scenes/LabProcedure.unity` từ cảnh gốc. Giữ camera Vuforia, ảnh nhận diện, ánh sáng và hệ thống nhận thao tác. Bỏ giao diện thử ba nút khỏi cảnh mới. Chỉ đưa cảnh mới vào danh sách xuất bản.
3. Dùng lại bộ dữ liệu `BinhTamGiac_Ar.xml` và `.dat` trong `Assets/StreamingAssets/Vuforia`. Vuforia tìm ảnh tên `tamgiac`, rộng 0,2 mét. Từ đúng ảnh này, tạo thẻ A4 để in.
4. Thêm một camera riêng cho **Bàn 3D**. Chế độ này dựng sẵn hai dụng cụ trước mặt người học nên vẫn luyện được bài khi chưa có Android.
5. Chuyển Vuforia sang khởi động khi người dùng chọn **Camera AR**. Ứng dụng yêu cầu quyền camera khi cần. Khi nhận được thẻ, bàn hiện theo vị trí thẻ. Khi mất dấu, ứng dụng ẩn bàn và dừng đồng hồ, hoạt ảnh cùng phản ứng. Khi nhận lại thẻ, ứng dụng tiếp tục bước đang làm.

### Bước 5. Làm giao diện và dựng dụng cụ

- Tạo các màn thư viện, mục tiêu bài học, dụng cụ, chọn chế độ, quét thẻ, thực hành, kết quả, ôn tập và lịch sử. Màn thực hành có tiến độ ở trên, dụng cụ ở dưới và vùng giữa để quan sát.
- Vẽ bộ biểu tượng và hình minh họa riêng. Dùng phông Be Vietnam Pro để chữ Việt và công thức hóa học hiện đúng, bổ sung ba ký tự mũi tên. Bố cục tính theo kích thước màn hình và vùng hiển thị an toàn.
- Dựng bình tam giác, cốc, khay, vạch chia, ca rót, gói bột, nút và ống cong. Dùng cùng biên dạng cho thành bình và khối chất lỏng bên trong để mực nước khớp với hình dáng bình.
- Đặt vùng chạm riêng cho thân bình, miệng bình và cốc. Khi bấm hoặc thả chuột, chương trình chiếu từ vị trí con trỏ vào mô hình 3D để biết người dùng đang chọn vật nào.
- Dùng lại shader `LiquidWobble` của nhóm để nước dâng và dao động khi rót. Điều chỉnh cách vẽ lớp nước để thấy bọt khí và phần ống ngập trong cốc. Tạo hiệu ứng bọt trong bình, khí chạy dọc ống và nước vôi chuyển dần sang trắng đục.

### Bước 6. Xử lý thứ tự thao tác, phản ứng và các lỗi

Trong **Hướng dẫn**, chương trình mở đúng ô cần dùng và đánh dấu đích bằng vòng sáng cùng mũi tên. Bước 1 và 3 tự chuyển khi hoạt ảnh xong. Bước 2, 4 và 5 có câu hỏi. Nếu chọn sai, ứng dụng giải thích và cho chọn lại.

Trong **Tự làm**, các ô đều mở và có thêm **Nước cất** để thử đối chứng. Ứng dụng ghi nhận sáu nhóm lỗi.

| Mã | Tình huống | Cách sửa |
| --- | --- | --- |
| L1 | Đổ nhầm dụng cụ hoặc lặp thao tác đã làm. | Kiểm tra lại chất và vị trí nhận. |
| L2 | Thả bột khi bình còn khô. | Rót giấm trước khi thả bột. |
| L3 | Thả bột trước khi có nước vôi để hứng khí. | Chuẩn bị cốc nước vôi trước. |
| L4 | Nối ống quá muộn, thất thoát nhiều khí. | Thực hiện lại từ lúc thả bột và nối ống sớm. |
| L5 | Đậy nút khi chưa thả bột. | Thả bột rồi mới đậy nút. |
| L6 | Dùng nước cất thay giấm. Bột tan nhưng không tạo CO₂. | Đổi về giấm ở bình phản ứng. |

Nút **Làm lại bước này** khôi phục trạng thái cần thiết để sửa lỗi. Một số tình huống còn có **Tiếp tục quan sát hậu quả** để xem ảnh hưởng của việc làm sai.

Mô phỏng dùng 10 đơn vị khí quy ước. Gói giấy làm chậm phản ứng khoảng 1,5 giây. Sau đó khí sinh ra nhanh lúc đầu và chậm dần, với hằng số thời gian 6 giây. Khí sinh ra trước khi nối ống được tính là thất thoát. Khí dẫn vào cốc quyết định độ đục, đạt mức tối đa theo mô hình ở 6 đơn vị. Chế độ Hướng dẫn tạm giữ phản ứng khi đã mất khoảng 25% khí để người mới kịp lắp ống. Chế độ Tự làm cảnh báo khi mất quá 50%.

Các giá trị này dùng để minh họa bài học. Màu và hạt giúp theo dõi đường đi của khí. CO₂ thực tế không màu. Bọt chỉ cho biết có khí sinh ra. Trong bài này, kết tủa trắng CaCO₃ làm nước vôi vẩn đục là dấu hiệu để nhận biết CO₂.

### Bước 7. Làm phần kết quả, lưu nhật ký và chuẩn bị tệp dùng trên lớp

1. Thêm đồng hồ, bộ đếm lỗi, câu hỏi giữa bài, bài ôn tập và giải thích từng đáp án.
2. Mỗi lượt ghi một tệp CSV có mã phiên riêng. Tệp lưu bước, thao tác, thời điểm, đáp án, số lỗi và lượng khí mô phỏng. Không cần nhập tên người học.
3. Tạo thẻ in, hướng dẫn giấy cùng quy trình, phiếu đánh giá và `04_Tong_hop.html` để xử lý dữ liệu khi nhóm tổ chức thử nghiệm. Bảng có thể mở bằng trình duyệt khi ngoại tuyến. Bảng chỉ nhập tự động những lượt **Guided-AR** đã hoàn tất để so sánh với hướng dẫn giấy. Dữ liệu luyện trên Bàn 3D vẫn đọc được bằng Excel.
4. Dùng thêm công cụ hỗ trợ khi tạo tài nguyên và kiểm tra tệp. Đã bổ sung fontTools để xử lý phông chữ và jsdom để thử bảng tổng hợp trong thư mục tạm của dự án. Dùng Sharp để xuất biểu tượng, ReportLab và pypdf để tạo và kiểm tra bản in. Các công cụ này không cần cài trên máy người dùng.

### Bước 8. Xuất sản phẩm và chạy kiểm tra

- Cấu hình tên **Lab Procedure Guide**, phiên bản **1.0.0**, mã gói Android `vn.lab26110.co2`. Xuất APK màn hình dọc dùng ARM64, IL2CPP và OpenGL ES 3. Đây là bản cài thử ký bằng khóa phát triển.
- Xuất thêm bản Windows 64 bit từ cùng mã nguồn để người học dùng chuột. Bản Windows mặc định chọn Bàn 3D. Khởi động lần đầu ở cửa sổ dọc 424 × 800, có thể kéo để đổi kích thước.
- Chạy bộ kiểm tra trước khi xuất, thử trực tiếp tệp chạy Windows bằng kịch bản tự động và xem ảnh chụp từng màn hình. Sửa kịch bản thử để chờ nút mới hiển thị trước khi bấm, xử lý lỗi khi đóng ứng dụng giữa bài và kiểm tra lại khả năng nhìn thấy bọt khí.
- Kiểm tra chữ ký, thông tin phiên bản, quyền camera, cấu trúc APK, thư viện Vuforia và so sánh bộ dữ liệu thẻ trong APK với bản gốc. Đóng gói riêng bản chạy Windows, mã nguồn và bộ tệp dùng trên lớp.

## 4. Cài và dùng AR khi có điện thoại Android

1. Chuyển `LabProcedureGuide.apk` sang điện thoại. Mở tệp để cài. Nếu Android yêu cầu, chỉ cho phép ứng dụng quản lý tệp đang dùng cài gói này và tắt quyền đó sau khi cài xong.
2. In `01_The_quet_AR.pdf` trên A4 ngang ở **100% / Actual size**. Đo cạnh ngang của ảnh phải được **20 cm**, vạch kiểm tra dưới ảnh dài **5 cm**. Tránh chọn chế độ tự co để vừa trang.
3. Đặt thẻ trên mặt bàn phẳng, đủ sáng, tránh lóa. Mở **Lab Procedure Guide**, vào bài như mục 1, chọn **Hướng dẫn → Camera AR → Quét thẻ AR**. Cấp quyền camera khi được hỏi.
4. Giữ máy dọc, hướng vào đủ bốn góc của ảnh. Khi thấy bình và cốc trên thẻ, thao tác như mục 1 bằng ngón tay. Chỉ cần một thẻ cho cả bài.
5. Nếu hiện **Đã tạm dừng**, đưa thẻ trở lại trong khung. Nếu đã từ chối quyền camera, mở cài đặt quyền của ứng dụng, cho phép camera rồi chọn **Thử lại camera**. Có thể chọn **Dùng bàn 3D** để mở lượt mới khi chưa quét được.

## 5. Mở lại kết quả

- Ở thư viện, bấm biểu tượng **đồng hồ** góc trên bên phải để xem nhật ký. Mỗi lần mở bàn tạo một tệp, kể cả lượt rời giữa chừng. Lượt hoàn tất có dòng `complete`.
- Trên Windows, bấm **Xuất nhật ký CSV** để mở thư mục chứa tệp. Có thể dán đường dẫn sau vào thanh địa chỉ File Explorer.

```text
%USERPROFILE%\AppData\LocalLow\Lab26110\Lab Procedure Guide\Lab26110
```

- Trên Android, chức năng xuất được lập trình để lưu bản sao vào `Download/Lab26110`. Nếu cần cả điểm cuối bài, xuất sau khi đã bấm **Xem điểm**.
- Mở CSV bằng Excel. Nếu chữ Việt bị lỗi hoặc tất cả dữ liệu dồn vào một cột, dùng **Data → From Text/CSV**, chọn UTF-8 và dấu phẩy.

| Cột hoặc sự kiện | Ý nghĩa |
| --- | --- |
| `session`, `utc`, `mode` | Mã lượt, thời điểm theo giờ UTC và chế độ. Ví dụ `Guided-3D` là Hướng dẫn trên bàn 3D. |
| `active_s` | Số giây thực hành từ lúc có bàn, gồm thời gian trả lời câu hỏi giữa bài. Loại trừ lúc mất thẻ, mở bảng phụ hoặc đưa ứng dụng xuống nền. |
| `step_s` ở dòng `step_end` | Số giây của bước vừa hoàn thành. |
| `mistakes`, `wrong_checks` | Số lỗi thao tác và số lần trả lời sai giữa bài. |
| `escaped`, `absorbed` | Lượng khí đã thoát và đã đi vào cốc, theo đơn vị mô phỏng. |
| `quiz`, `score` | Đáp án ôn tập và điểm cuối bài ở cột `detail`. |

## 6. Mở mã nguồn, sửa bài và xuất lại

### Mở đúng dự án

1. Trên máy này mở **Unity Hub → Projects → Add → Add project from disk** và chọn `E:\LabProcedureGuide-AR`. Nếu dự án đã có trong danh sách, mở trực tiếp. Khi dùng gói nguồn trên máy khác, giải nén rồi chọn thư mục `Lab26110` có đủ `Assets`, `Packages` và `ProjectSettings`.
2. Chọn Unity **6000.6.4f1**. Lần mở đầu Unity cần thời gian nhập tài nguyên và có thể cần mạng để tải các gói còn thiếu.
3. Mở **Assets → Scenes → LabProcedure.unity** rồi bấm **Play**. Chọn **Bàn 3D** để thử bằng chuột trong Editor. Giao diện và phần lớn mô hình được dựng lúc chạy nên khi chưa bấm Play sẽ chưa thấy đủ dụng cụ.
4. Muốn sửa nội dung, thoát Play, tìm **Assets → Lab → StepContent.asset**. Chọn tệp rồi sửa hướng dẫn, câu hỏi, đáp án hoặc thông số trong Inspector. Đáp án đúng dùng số 0, 1, 2 tương ứng A, B, C. Nếu đổi đáp án hoặc thời lượng, chỉnh lại kịch bản kiểm thử tương ứng.

### Mã nằm ở đâu

Tất cả các tệp sau nằm trong `Assets/Lab`.

| Tệp | Việc phụ trách |
| --- | --- |
| `LabManager.cs` | Chuyển màn hình, mở lượt, tạm dừng và tính điểm ôn tập. |
| `LabRun.cs`, `LabTypes.cs` | Quy trình 5 bước, kiểm tra đáp án, xử lý lỗi và tính lượng khí. |
| `TargetStatusRelay.cs` | Mở Vuforia, xin quyền camera và nhận tín hiệu nhận diện thẻ. |
| `TouchSurface.cs`, `DropZone.cs` | Nhận thao tác chạm, kéo thả và xác định vị trí trên dụng cụ. |
| `LabBench.cs`, `LabGeometry.cs`, `Apparatus.cs`, `Prefabs/` | Vị trí, kích thước, hình học và hoạt ảnh của dụng cụ. |
| `LiquidController.cs`, `ReactionEffects.cs` | Mực chất lỏng, độ đục, bọt khí và đường đi của khí. |
| `HUDController.cs`, `HUDLab.cs`, `HUDResults.cs` | Màn hình bài học, bảng hướng dẫn khi thực hành, kết quả và lịch sử. |
| `SessionLogger.cs` | Ghi và xuất nhật ký CSV. |
| `Editor/LabBuilder.cs`, `Editor/LabChecks.cs`, `LabPlayback.cs` | Cấu hình bản xuất, kiểm tra logic và chạy thử giao diện Windows. |

### Xuất lại bằng Unity

1. Thoát Play và lưu thay đổi. Mở **File → Build Profiles**, chọn Windows hoặc Android rồi chuyển sang nền tảng đó. Chờ Unity chuyển xong.
2. Với Windows, chọn **Lab 26110 → Build Windows**. Kết quả nằm ở `Builds/Windows/LabProcedureGuide.exe`. Khi chuyển máy, chép cả thư mục Windows, bỏ thư mục có chữ `BackUpThisFolder_ButDontShipItWithYourGame`.
3. Với Android, chọn **Lab 26110 → Build Android**. Kết quả nằm ở `Builds/LabProcedureGuide.apk`. Nếu xuất trên máy khác, cần bộ Android Build Support đúng bản Unity và các thành phần ở mục 3. Kiểm tra **Edit → Preferences → External Tools** nếu Unity không tìm thấy JDK, SDK hoặc NDK.
4. Hai lệnh xuất bản tự kiểm tra quy trình trước khi biên dịch. Có thể chạy riêng phần cấu hình và kiểm tra bằng **Lab 26110 → Configure project**. Lệnh này cũng đặt lại cấu hình xuất của dự án.

Nếu Unity báo thiếu Vuforia, kiểm tra `Packages/com.ptc.vuforia.engine-11.4.4.tgz`. Tệp đầy đủ có 138.293.552 byte. Nếu lấy từ Git mà chỉ thấy tệp văn bản rất nhỏ, chạy `git lfs pull` trong thư mục dự án. Gói nguồn đã kèm tệp đầy đủ.

Dự án dùng cấu hình Vuforia có sẵn của nhóm. Khi đổi tài khoản hoặc phát hành cho bên khác, kiểm tra giấy phép trong Vuforia Configuration. Giữ riêng khóa và các tệp giấy phép tạm Unity tạo ra. Tránh công khai gói mã nguồn có cấu hình giấy phép.

## 7. Phần đã kiểm tra và phần còn chờ thiết bị

- **Logic** — 49 kiểm tra tự động đạt, gồm thứ tự, khóa thao tác, sáu nhóm lỗi, làm lại, tạm dừng khi mất thẻ và tính lượng khí.
- **Windows** — Đã giải nén gói Windows và chạy 88 kiểm tra tự động ở từng kích thước cửa sổ 424 × 800, 390 × 844 và 1280 × 720. Đã thử chọn và bấm, kéo thả, trả lời sai rồi sửa, hoàn thành 5 bước, kiểm tra bọt khí ở hai dụng cụ, làm quiz, đọc lại CSV, báo lỗi L1, làm lại và rời bàn. Tín hiệu mất thẻ được giả lập trong bài kiểm tra.
- **APK** — Unity xuất thành công. Đã kiểm tra chữ ký, cấu trúc, thư viện ARM64, khai báo quyền camera và dữ liệu nhận diện thẻ trong gói.
- **Chưa kiểm tra trên điện thoại thật** — Chưa có máy Android để cài APK, xác nhận Vuforia khởi động, đo độ ổn định khi quét thẻ, thử cảm ứng và xuất CSV vào thư mục tải xuống. Chưa tổ chức thử nghiệm với người học. Các phiếu đi kèm để trống.

Để tự chạy lại kiểm tra Windows, mở PowerShell trong thư mục chứa tệp EXE và chạy lệnh sau. Thư mục này cần cho phép ghi tệp.

```powershell
.\LabProcedureGuide.exe -labTest -screen-width 424 -screen-height 800 -screen-fullscreen 0 -force-d3d11
```

Ứng dụng tự thao tác rồi thoát. Xem `QA/pass.txt` của lần chạy mới nhất, ảnh chụp và CSV thử trong thư mục `QA` cạnh EXE. Khi học bình thường chỉ cần bấm đúp tệp EXE.

## 8. Nguồn tham khảo và phông chữ

- [Dự án nền của nhóm](https://github.com/CUWNHAAJT/My-Unity-Project) và [video tham khảo giao diện](https://www.youtube.com/watch?v=WzikXYOd0E8).
- [Yale–New Haven Teachers Institute, Unit 00.06.04](https://teachersinstitute.yale.edu/curriculum/units/2000/6/00.06.04/3) về thí nghiệm tạo và nhận biết khí.
- [Vuforia Engine trong Unity](https://developer.vuforia.com/library/vuforia-engine/getting-started/vuforia-engine-api/vuforia-engine-api-unity/) và [các nền tảng được hỗ trợ](https://developer.vuforia.com/library/vuforia-engine/platform-support/supported-versions/).
- Be Vietnam Pro, phiên bản chỉnh sửa đặt tên nội bộ Lab Viet. Giấy phép SIL OFL tại `Assets/Lab/Resources/Art/OFL.txt`.
- Phiếu trải nghiệm tham khảo John Brooke (1996), *SUS – A quick and dirty usability scale*. Bản tiếng Việt dùng trong lớp, chưa thẩm định bản dịch.
