# CO₂ Studio

**Lab Procedure Guide · Đề tài 26110 · Phiên bản 2.0.0**

Ứng dụng mô phỏng điều chế và nhận biết khí CO₂ bằng Unity và thực tế tăng cường (AR).

![Bọt khí đi từ bình tam giác qua ống dẫn vào cốc nước vôi trong CO₂ Studio](Docs/Images/phan-ung.png)

## 1. Tổng quan

CO₂ Studio cho phép người học tự sắp xếp các thao tác trong một thí nghiệm ảo. Khi giấm tiếp xúc với baking soda, bọt khí xuất hiện trong bình. Nếu gắn ống dẫn kịp thời, người học sẽ thấy khí đi sang cốc và nước vôi chuyển từ trong sang đục. Có thể làm lại lượt tiếp theo và thay đổi thời điểm nối ống để so sánh kết quả.

Ứng dụng mở thẳng vào bàn thí nghiệm. Thanh trên chọn môi trường. Nút ở góc dưới bên trái chọn cách thực hành.

| Vị trí | Lựa chọn | Tác dụng |
| --- | --- | --- |
| Phía trên | **Bàn 3D** | Xoay và phóng to bộ dụng cụ trong phòng thí nghiệm ảo. Dùng được khi không có camera hay thẻ in. |
| Phía trên | **Quét AR** | Đặt bộ dụng cụ lên một thẻ ảnh qua camera. Có thể chuyển qua lại với Bàn 3D mà vẫn giữ bước đang thực hiện. |
| Góc dưới bên trái | **Hướng dẫn** | Làm theo vòng sáng, tên dụng cụ và gợi ý ngắn tại từng bước. |
| Góc dưới bên trái | **Tự làm** | Tự chọn hóa chất và thứ tự thao tác. Có thêm nước cất để thử đối chứng. Đổi chế độ sẽ bắt đầu lượt mới. |

Một lượt gồm **5 bước thực hành**, **3 câu hỏi tại các bước 2, 4, 5** và phần ôn tập tự chọn gồm **3 câu**. Màu chất lỏng, hạt khí và phần trăm khí trong cốc là các giá trị minh họa của mô hình.

[Quá trình xây dựng](#quy-trinh) · [Cài môi trường](#cai-dat) · [Chạy trong Unity](#chay-unity) · [Thao tác](#thao-tac) · [Bản chạy sẵn](#tai-ve) · [Tự đóng gói](#dong-goi) · [Khắc phục lỗi](#xu-ly-loi)

<a id="quy-trinh"></a>
## 2. Quá trình xây dựng sản phẩm

### Bước 1. Xác định mục tiêu và trình tự thí nghiệm

Từ yêu cầu của đề tài, nhóm chia thí nghiệm thành hai việc cần quan sát. Trong bình tam giác, giấm và baking soda sinh ra CO₂. Trong cốc, CO₂ đi qua nước vôi tạo kết tủa trắng. Hai phương trình được đặt dưới nút **ⓘ** để người học mở khi cần.

| Vị trí | Phương trình mô phỏng | Dấu hiệu trên màn hình |
| --- | --- | --- |
| Bình tam giác | NaHCO₃ + CH₃COOH → CH₃COONa + H₂O + CO₂↑ | Gói bột rơi xuống, bọt khí đi lên. |
| Cốc nước vôi | CO₂ + Ca(OH)₂ → CaCO₃↓ + H₂O | Bọt khí đi ra ở đầu ống, dung dịch đục dần. |

Từ hai hiện tượng đó, nhóm xác định thứ tự chuẩn bị dung dịch, thả bột, gắn ống và quan sát. Mỗi bước có một thao tác hợp lệ, một dấu hiệu hoàn tất và điều kiện chuyển bước. Nội dung câu hỏi, đáp án và thời lượng được lưu trong [StepContent.asset](Assets/Lab/StepContent.asset) để có thể điều chỉnh trong Inspector.

### Bước 2. Thiết lập dự án Unity

1. Dùng Unity **6000.6.4f1** và hệ thống dựng hình Universal Render Pipeline (URP). Thiết lập chất lượng riêng cho máy tính và điện thoại.
2. Dùng Input System để nhận chuột và cảm ứng, dùng uGUI để hiển thị các nút trên mô hình.
3. Khai báo gói Vuforia Engine trong [Packages/manifest.json](Packages/manifest.json). Gói cài đặt định dạng `.tgz` nằm trong dự án và được quản lý bằng Git LFS.
4. Chọn [LabProcedure.unity](Assets/Scenes/LabProcedure.unity) làm cảnh khởi động duy nhất trong [danh sách cảnh của bản dựng](ProjectSettings/EditorBuildSettings.asset).

### Bước 3. Thiết lập thẻ ảnh và camera

- Dùng một ảnh nhận diện tên `tamgiac` cho cả bàn. [Bộ dữ liệu Vuforia](Assets/StreamingAssets/Vuforia/) gồm `BinhTamGiac_Ar.xml` và `BinhTamGiac_Ar.dat`. Chiều rộng khai báo là **0,20 m**, tương ứng cạnh ngang 20 cm trên thẻ in.
- Đặt một camera cho Bàn 3D. Khi người dùng chọn Quét AR trên Android, [TargetStatusRelay.cs](Assets/Lab/TargetStatusRelay.cs) xin quyền camera, khởi động Vuforia và báo trạng thái nhận diện thẻ.
- Trong bản Windows chạy độc lập, [DesktopScanner.cs](Assets/Lab/DesktopScanner.cs) đọc hình từ webcam, tìm vùng có màu phù hợp rồi so mẫu bên trong với ảnh thẻ. Đây là bộ nhận diện riêng cho thẻ của dự án. Trong Unity Editor và trên Android, đường quét dùng Vuforia.
- Khi mất dấu thẻ, ứng dụng ẩn dụng cụ, tạm dừng thời gian và hoạt ảnh của lượt. Khi nhận lại thẻ, người học tiếp tục tại bước đang làm.

### Bước 4. Dựng bộ dụng cụ và chất lỏng

[LabGeometry.cs](Assets/Lab/LabGeometry.cs) tạo hình bình và cốc bằng cách xoay đường biên của từng vật quanh trục đứng. [LabBench.cs](Assets/Lab/LabBench.cs) đặt bình tam giác bên trái, cốc bên phải, thêm miệng bình, vạch chia, bóng tiếp xúc, gói bột và ca rót. Cả hai môi trường dùng chung bộ dụng cụ này.

[LiquidController.cs](Assets/Lab/LiquidController.cs) điều khiển mực chất lỏng, độ nghiêng mặt thoáng khi rót và độ đục của nước vôi. [Glass.shader](Assets/Lab/Resources/Glass.shader) tạo phản sáng trên thủy tinh. [LiquidWobble.shader](Assets/Shader/LiquidWobble.shader) hiển thị phần chất lỏng bên dưới mặt thoáng.

### Bước 5. Lập trình thao tác và điều kiện chuyển bước

[DropZone.cs](Assets/Lab/DropZone.cs) xác định người dùng đang chạm vào thân bình, miệng bình hay cốc. [LabManager.cs](Assets/Lab/LabManager.cs) nhận lệnh chọn, chạm hoặc kéo thả rồi chuyển cho [LabRun.cs](Assets/Lab/LabRun.cs) xử lý.

Ví dụ, khi chọn **Ống dẫn**, vị trí đích là miệng bình tam giác. Nếu người học thả đúng, nút và ống được gắn vào bình. Nếu thả sai trong chế độ Tự làm, ứng dụng chỉ ra vị trí cần sửa. Nút **Thử lại** khôi phục trạng thái trước thao tác và giữ số lỗi đã ghi nhận.

### Bước 6. Mô phỏng phản ứng theo thời gian

[ReactionSimulator trong LabTypes.cs](Assets/Lab/LabTypes.cs) theo dõi lượng khí còn lại, lượng đã thoát ra ngoài và lượng đi vào cốc. [ReactionEffects.cs](Assets/Lab/ReactionEffects.cs) dùng các giá trị này để điều khiển bọt khí trong bình, dọc ống và trong cốc.

- Một lần rót kéo dài khoảng **2,2 giây**. Sau khi thả bột vào giấm, mô hình có độ trễ **1,5 giây** trước khi khí bắt đầu thoát.
- Ở chế độ Hướng dẫn, khi khoảng một phần tư lượng khí đã thoát mà ống chưa gắn, mô hình tạm giữ phần khí còn lại để người học tìm đúng vị trí.
- Ở chế độ Tự làm, nối ống muộn có thể làm thất thoát hơn nửa lượng khí. Cốc sẽ ít đục hơn. Phần quan sát kéo dài khoảng **6 giây**.

### Bước 7. Thiết kế giao diện và ghi nhận kết quả

Bộ điều khiển [StudioView.cs](Assets/Lab/StudioView.cs) xử lý góc nhìn, thao tác kéo để xoay và thu phóng. Giao diện đặt lựa chọn môi trường ở trên, dụng cụ ở dưới và gợi ý cạnh vật cần chạm. Câu hỏi xuất hiện sát mép dưới để người học vẫn nhìn thấy hiện tượng.

[HUDController.cs](Assets/Lab/HUDController.cs), [HUDLab.cs](Assets/Lab/HUDLab.cs) và [HUDResults.cs](Assets/Lab/HUDResults.cs) phụ trách bố cục, tương tác và kết quả. [SessionLogger.cs](Assets/Lab/SessionLogger.cs) tạo nhật ký CSV cục bộ cho từng lượt, ghi lại thời gian, lỗi, câu trả lời và kết quả ôn tập.

### Bước 8. Kiểm tra từng phần và chạy xuyên suốt

Trước khi xuất ứng dụng, công cụ [LabBuilder.cs](Assets/Lab/Editor/LabBuilder.cs) kiểm tra liên kết giữa cảnh, camera, dữ liệu bài học và các mẫu đối tượng. [LabChecks.cs](Assets/Lab/Editor/LabChecks.cs) kiểm tra cả trình tự đúng, mất dấu thẻ, làm lại bước và sáu nhóm lỗi. Sau đó [LabPlayback.cs](Assets/Lab/LabPlayback.cs) chạy một lượt tự động trên Windows bằng thao tác bấm, kéo thả và trả lời câu hỏi. Kết quả cụ thể nằm ở [mục kiểm thử](#kiem-thu).

<a id="cai-dat"></a>
## 3. Cài môi trường phát triển trên Windows

Phần này dành cho người muốn mở, chỉnh sửa hoặc biên dịch dự án. Các bước dưới đây thực hiện trên Windows 64 bit.

### 3.1. Cài Git, Git LFS và lấy dự án

1. Cài [Git cho Windows](https://git-scm.com/downloads/win) và [Git LFS](https://git-lfs.com/). Git LFS tải nội dung thật của các tệp lớn trong kho.
2. Mở PowerShell tại thư mục muốn lưu dự án. Dùng các lệnh sau để lấy đúng nhánh phát hành.

```powershell
git --version
git lfs version
git lfs install
git clone --branch release-co2-studio-v2 --single-branch https://github.com/CUWNHAAJT/My-Unity-Project.git CO2Studio
Set-Location .\CO2Studio
git lfs pull
git branch --show-current
(Get-Item .\Packages\com.ptc.vuforia.engine-11.4.4.tgz).Length
```

Kết quả của hai lệnh cuối cần là `release-co2-studio-v2` và `138293552` byte. Nếu gói Vuforia chỉ có vài trăm byte, máy đang giữ tệp trỏ Git LFS. Đóng Unity nếu đã mở, chạy lại `git lfs pull` rồi kiểm tra dung lượng.

Khi lấy mã nguồn qua GitHub, ưu tiên lệnh clone ở trên. Tùy [cấu hình lưu trữ Git LFS của kho](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/managing-repository-settings/managing-git-lfs-objects-in-archives-of-your-repository), nút **Code → Download ZIP** có thể chỉ tải tệp trỏ.

Nếu nhận **gói đầy đủ đã giải nén** và thư mục đã có `Assets`, `Packages`, `ProjectSettings` cùng gói Vuforia đúng dung lượng, có thể chuyển sang bước 3.2.

### 3.2. Cài Unity Editor và các gói trong dự án

1. Cài [Unity Hub cho Windows](https://docs.unity.com/en-us/hub/install-hub-win-mac), đăng nhập và kích hoạt giấy phép Unity phù hợp.
2. Mở trang [Unity 6000.6.4f1](https://unity.com/releases/editor/whats-new/6000.6.4f1), chọn cài qua Hub. Đối chiếu phiên bản với [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
3. Trong [cửa sổ Projects của Unity Hub](https://docs.unity.com/en-us/hub/project-manage), chọn **Add → Add project from disk**. Chọn thư mục chứa đồng thời `Assets`, `Packages` và `ProjectSettings`.
4. Mở dự án bằng đúng Editor. Giữ kết nối mạng trong lần đầu để Unity tải các gói phụ thuộc. Chờ Unity hoàn tất nhập tài nguyên và biên dịch C#.
5. Mở **Window → Package Management → Package Manager**, chọn **In Project** và đối chiếu bảng sau. Nếu Vuforia chưa hiện, kiểm tra tệp `.tgz` ở bước 3.1 trước khi cài thêm bất kỳ gói nào.

| Gói | Phiên bản | Vai trò |
| --- | --- | --- |
| Universal Render Pipeline | `17.6.0` | Hiển thị bàn, thủy tinh, chất lỏng và hiệu ứng |
| Input System | `1.20.0` | Nhận chuột, phím và cảm ứng |
| Unity UI (uGUI) | `2.6.0` | Vẽ các nút, câu hỏi và màn hình kết quả |
| Vuforia Engine | `11.4.4` | Nhận diện ảnh trong Unity Editor và trên Android |

### 3.3. Cấu hình Vuforia để tự chạy AR

Bàn 3D có thể chạy trước khi cấu hình khóa. Để quét bằng Vuforia trong Editor hoặc xuất bản Android của riêng bạn, thực hiện các bước sau.

1. Chuẩn bị **App License Key** hợp lệ của nhóm theo [hướng dẫn Vuforia cho Unity](https://developer.vuforia.com/library/vuforia-engine/getting-started/development-environments/getting-started-vuforia-engine-unity/).
2. Trong cửa sổ **Project**, chọn `Assets/Resources/VuforiaConfiguration.asset`. Điền khóa vào **App License Key** trong **Inspector** và lưu cấu hình cục bộ. Mã nguồn phát hành để trống khóa. Sau khi cấu hình, chỉ giữ giá trị này trên máy phát triển.
3. Mở cảnh chính, chọn **ImageTarget** và kiểm tra bộ dữ liệu `BinhTamGiac_Ar`, mục tiêu `tamgiac` và chiều rộng `0.2`. Để ứng dụng tự kích hoạt camera và thẻ khi chuyển sang Quét AR.
4. Trước khi đưa thay đổi lên Git, kiểm tra `git status` và loại cấu hình có khóa cá nhân khỏi phần chuẩn bị commit. Giữ khóa và tệp ký ứng dụng trên máy của người phụ trách bản dựng.

### 3.4. Bổ sung công cụ khi cần xuất Android

Có thể bỏ qua mục này nếu chỉ dùng Bàn 3D trong Editor hoặc chạy dự án trên Windows.

1. Trong Unity Hub, vào **Installs**, mở menu quản lý của Editor `6000.6.4f1` rồi chọn **Add modules**.
2. Chọn **Android Build Support** và hai thành phần con **Android SDK & NDK Tools**, **OpenJDK**. Hoàn thành các bước cài đặt của Hub. Xem [hướng dẫn cài bộ Android cho Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/getting-started/sdksetup/install-dependencies).
3. Trong Unity, mở **Edit → Preferences → External Tools → Android**, kiểm tra các đường dẫn JDK, SDK, NDK và Gradle. Ưu tiên công cụ đi cùng Editor.
4. Kiểm tra **CMake 3.22.1**, **SDK Platform 36** và **Build Tools 36.0.0** trong SDK mà Unity đang sử dụng. Nếu thiếu, dùng SDK Manager để bổ sung vào chính thư mục SDK đó.

<details>
<summary>Cấu hình đã dùng để tạo phiên bản 2.0.0</summary>

| Thành phần | Phiên bản đã dùng |
| --- | --- |
| OpenJDK | 17.0.18 |
| SDK Command-line Tools / Platform Tools | 16.0 / 37.0.1 |
| Android SDK Platforms | API 34 và 36, bản dựng nhắm API 36 |
| Android Build Tools | 36.0.0 |
| Android NDK | r27c · 27.2.12479018 |
| CMake | 3.22.1 |
| Gradle | 9.3.1 |

Khi chuẩn bị bản dựng, bộ Android được bổ sung vào `Editor\Data\PlaybackEngines\AndroidPlayer`. Lần kiểm tra đầu tiên báo thiếu CMake. Sau khi bổ sung bản 3.22.1, Unity nhận đủ công cụ để biên dịch ARM64. Các phiên bản trong bảng giúp đối chiếu khi gặp lỗi trên máy khác.

</details>

<a id="chay-unity"></a>
## 4. Chạy trực tiếp từ mã nguồn

1. Trong cửa sổ **Project**, mở **Assets → Scenes → LabProcedure.unity**.
2. Chọn **Lab 26110 → Configure project** trên thanh menu Unity. Lệnh này kiểm tra dữ liệu, thiết lập cảnh và chạy bài kiểm tra logic. Mở **Console** để tìm dòng `[LabTest] Scene setup complete, checks passed 49`.
3. Chọn thẻ **Game** rồi nhấn **Play ▶**. Màn hình đúng sẽ có bình tam giác bên trái, cốc bên phải, nút **Bàn 3D** đang sáng và đồng hồ **00:00**.
4. Thử bấm vào gợi ý **Rót giấm vào bình**. Nếu ca nghiêng, mực chất lỏng dâng và vòng sáng chuyển sang cốc, thao tác đầu tiên đã hoạt động.
5. Muốn thử giao diện dọc, đặt kích thước thẻ Game thành `414 × 828`. Với bố cục ngang, dùng `1280 × 760`. Nhấn lại **Play** để dừng.

Để thử AR trong Editor, chuẩn bị webcam và [thẻ in](TeachingKit/01_The_quet_AR.pdf), hoàn tất mục 3.3 rồi chọn **Quét AR** trong thẻ Game. Đưa cả bốn góc thẻ vào khung hình. Có thể chọn lại **Bàn 3D** bất kỳ lúc nào khi đang thực hành.

<a id="thao-tac"></a>
## 5. Thực hiện một lượt thí nghiệm

Ở **Hướng dẫn**, có thể bấm trực tiếp vào gợi ý hoặc dụng cụ đang có vòng sáng. Để tự thao tác, chọn một ô ở thanh dưới rồi chạm vật đích, hoặc kéo ô đó và thả lên đúng vị trí. Chờ hoạt ảnh kết thúc trước khi thực hiện bước kế tiếp.

| Bước | Thao tác trên bàn | Dấu hiệu để đi tiếp |
| --- | --- | --- |
| 1 · Rót giấm | Chọn **Giấm** rồi chạm vào bình tam giác bên trái. | Giấm dâng trong bình. Vòng sáng chuyển sang cốc. |
| 2 · Chuẩn bị cốc | Chọn **Nước vôi** rồi chạm vào cốc bên phải. | Khi rót xong, xác nhận nước vôi dùng để **Nhận biết CO₂**. |
| 3 · Thả bột | Đưa **Baking soda** vào bình bên trái. | Gói bột rơi xuống. Chuẩn bị nối ống ngay khi ô **Ống dẫn** sáng. |
| 4 · Nối ống | Chọn **Ống dẫn** rồi chạm đúng **miệng bình** bên trái. | Nút và ống tự gắn. Xác nhận đầu ống bên cốc cần **Ngập trong dung dịch**. |
| 5 · Quan sát | Theo dõi đường đi của bọt khí và màu nước vôi. | Chọn **Nước vôi vẩn đục trắng** để xem kết quả. |

| Bắt đầu lượt | Câu hỏi tại bước 2 | Kết quả của một lượt |
| :---: | :---: | :---: |
| ![Bàn 3D và thanh hóa chất](Docs/Images/ban-3d.png) | ![Câu hỏi về tác dụng của nước vôi](Docs/Images/cau-hoi.png) | ![Thời gian, số lỗi và phần trăm khí trong cốc](Docs/Images/ket-qua.png) |

*Ba ảnh trên được chụp từ ứng dụng Windows ở kích thước dọc 414 × 828.*

### Điều khiển và luyện tập

- **Đổi góc nhìn** bằng cách kéo vùng trống trên Bàn 3D. Lăn bánh xe chuột, chụm hoặc tách hai ngón tay, hoặc dùng **− / +** để thu phóng. Nút hình tâm ngắm đưa camera về góc ban đầu.
- **Thử một lỗi** bằng cách đổi sang **Tự làm**, chọn **Giấm** rồi chạm vào cốc bên phải. Chọn **Thử lại** để sửa thao tác. Số lỗi của lượt vẫn được giữ. Nút mũi tên tròn ở phía trên sẽ hỏi xác nhận trước khi bắt đầu lại toàn bộ.
- **Ôn tập** bằng cách chọn **Ôn tập 3 câu** tại màn hình kết quả. Mỗi câu có phản hồi sau khi chọn. Nhấn **Câu tiếp theo** hoặc **Xem điểm** ở câu cuối.

<details>
<summary>Sáu nhóm lỗi trong chế độ Tự làm</summary>

| Mã trong nhật ký | Tình huống | Cách xử lý trong mô phỏng |
| --- | --- | --- |
| L1 | Chọn sai vật đích, lặp thao tác hoặc rót nước vôi khi bình còn trống | Kiểm tra lại bình, cốc và miệng bình trước khi thả. |
| L2 | Thả bột vào bình khô | Chuẩn bị giấm trong bình trước. |
| L3 | Phản ứng bắt đầu khi cốc chưa sẵn sàng | Rót nước vôi trước khi thả bột. |
| L4 | Nối ống muộn, khí thoát nhiều | Thử lại từ bước thả bột và gắn ống sớm hơn. |
| L5 | Đậy nút trước khi thả bột | Thả gói bột rồi mới gắn ống. |
| L6 | Dùng nước cất thay giấm | Quan sát trường hợp không sinh khí, sau đó thử lại bằng giấm. |

</details>

### Xem lịch sử và lấy dữ liệu

Chọn biểu tượng danh sách ở phía trên hoặc **Xem dữ liệu** sau khi hoàn thành. Màn hình **Lịch sử** hiển thị tối đa năm lượt gần nhất. Chọn **CSV** ở dòng cần lấy. Muốn có cả điểm ôn tập, hãy hoàn thành ba câu trước khi xuất.

- Trên Windows, ứng dụng mở thư mục nhật ký. Có thể dán `%USERPROFILE%\AppData\LocalLow\Lab26110\CO2 Studio\Lab26110` vào thanh địa chỉ của File Explorer.
- Trên Android, ứng dụng xuất bản sao vào `Download/Lab26110`.
- Mỗi dòng CSV là một sự kiện. Cột `session` nhận diện lượt, `event` ghi thao tác, `active_s` ghi thời gian đã tính trong lượt, `mistakes` đếm lỗi thao tác và `wrong_checks` đếm lần trả lời sai ở các câu giữa bài. Dòng `score` chứa điểm ôn tập. Khi đổi môi trường trong lúc làm, tìm sự kiện `space`.

<a id="tai-ve"></a>
## 6. Chạy bản đã đóng gói trên máy tính và điện thoại

Để mọi người thử ngay mà không cần cài Unity, phiên bản 2.0.0 đã được đóng gói cho **Windows 64 bit** và **Android ARM64**. Nếu đang đọc trên GitHub, dùng liên kết tải trực tiếp ở cột giữa. Nếu đã nhận bộ đầy đủ, mở tệp ở cột cuối.

| Cần dùng | Tải từ GitHub | Vị trí trong bộ đầy đủ |
| --- | --- | --- |
| Máy tính Windows | [Tải bộ Windows · 49,1 MiB](https://github.com/CUWNHAAJT/My-Unity-Project/raw/refs/heads/release-co2-studio-v2/Downloads/CO2Studio-Windows.zip) | [Downloads/CO2Studio-Windows.zip](Downloads/CO2Studio-Windows.zip) |
| Điện thoại Android | [Tải APK · 73,9 MiB](https://github.com/CUWNHAAJT/My-Unity-Project/raw/refs/heads/release-co2-studio-v2/Downloads/CO2Studio.apk) | [Downloads/CO2Studio.apk](Downloads/CO2Studio.apk) |
| Thẻ AR để in | [Tải thẻ A4](https://github.com/CUWNHAAJT/My-Unity-Project/raw/refs/heads/release-co2-studio-v2/TeachingKit/01_The_quet_AR.pdf) | [TeachingKit/01_The_quet_AR.pdf](TeachingKit/01_The_quet_AR.pdf) |

### 6.1. Windows

1. Tải `CO2Studio-Windows.zip`, bấm chuột phải và chọn **Extract All / Giải nén tất cả**.
2. Mở thư mục **CO2 Studio**, bấm đúp **CO2Studio.exe**. Giữ nguyên `CO2Studio_Data`, `MonoBleedingEdge`, `D3D12` và các tệp DLL bên cạnh.
3. Vào **Bàn 3D** và thực hiện [năm bước ở mục 5](#thao-tac). Khi dùng webcam, chọn **Quét AR** và đưa thẻ trước camera.

### 6.2. Android

1. Chuẩn bị điện thoại Android **10 trở lên**, bộ xử lý **ARM64**, hỗ trợ **OpenGL ES 3** và có camera nếu dùng AR.
2. Tải hoặc chuyển `CO2Studio.apk` sang điện thoại. Mở tệp bằng ứng dụng quản lý tệp rồi chọn **Cài đặt**. Nếu Android hỏi quyền cài từ nguồn này, chỉ cho phép ứng dụng đang mở tệp sau khi đã kiểm tra nguồn tải. Có thể tắt lại quyền sau khi cài.
3. Mở **CO2 Studio**. Chọn **Bàn 3D** để thao tác ngay, hoặc **Quét AR** để dùng camera. Cấp quyền camera khi hệ thống hỏi.
4. Giữ điện thoại dọc. Hướng camera vào thẻ cho đến khi bình và cốc xuất hiện. Tiếp tục theo [mục 5](#thao-tac).

### 6.3. Chuẩn bị thẻ quét

In [PDF thẻ AR](TeachingKit/01_The_quet_AR.pdf) trên **A4 ngang**, chọn **Actual size / 100%**. Dùng thước kiểm tra cạnh ngang ảnh dài **20 cm**, vạch chuẩn bên dưới dài **5 cm**. Đặt giấy trên mặt phẳng đủ sáng, tránh lóa và giữ trọn bốn góc thẻ trong hình. Dùng [ảnh mẫu](Assets/Lab/Resources/Art/target.jpg) để đối chiếu đúng hình bình tam giác trên nền vàng.

<a id="dong-goi"></a>
## 7. Tự tạo lại bản chạy từ Unity

Sau khi dự án đã chạy được ở mục 4, thoát Play Mode và lưu cảnh. Nếu ứng dụng đang mở từ chính thư mục đầu ra, hãy đóng ứng dụng trước khi ghi bản dựng mới.

| Thao tác | Windows | Android |
| --- | --- | --- |
| Mở **File → Build Profiles** | Chọn Windows, kiến trúc x86-64 | Chọn Android, kiểm tra công cụ ở mục 3.4 và khóa ở mục 3.3 |
| Kích hoạt nền tảng | Chọn **Switch Profile** nếu cần và chờ Unity hoàn tất | Chọn **Switch Profile** nếu cần và chờ Unity hoàn tất |
| Chạy lệnh của dự án | **Lab 26110 → Build Windows** | **Lab 26110 → Build Android** |
| Tìm kết quả trong thư mục gốc | `Builds/Windows/CO2Studio.exe` cùng thư mục dữ liệu | `Builds/CO2Studio.apk` |

Công cụ tự chọn cảnh chính, chạy kiểm tra rồi gọi quy trình dựng ứng dụng của Unity. Bản Android dùng IL2CPP, ARM64, OpenGL ES 3, API tối thiểu 29 và API đích 36. Mã gói là `vn.lab26110.co2.studio`, phiên bản `2.0.0`, mã phiên bản `2`.

**Khi gửi bản Windows**, nén cả thư mục chạy cùng các thư viện. Loại thư mục ảnh và dữ liệu thử `QA` cùng thư mục sao lưu có tên chứa `BackUpThisFolder`. **Khi gửi bản Android**, gửi APK và PDF thẻ quét. Thư mục `Builds` chứa kết quả mới trên máy. Thư mục `Downloads` chứa những tệp đã kiểm tra và chọn để phân phối.

<a id="kiem-thu"></a>
## 8. Kiểm thử và phạm vi xác nhận

| Hạng mục | Kết quả của phiên bản 2.0.0 |
| --- | --- |
| Quy trình thí nghiệm và xử lý lỗi | 49 kiểm tra logic đạt khi cấu hình cảnh. |
| Windows | 102 kiểm tra tự động đạt ở từng bố cục 1280 × 760 và 414 × 828. Có kiểm tra kéo thả, chuyển môi trường, mất dấu, ôn tập, lưu CSV và thử lại. |
| Gói Windows sau giải nén | Đối chiếu đủ 192 tệp với thư mục chạy. Chạy lại từ EXE đã giải nén và đạt 102 kiểm tra. |
| Nhận diện ảnh trên Windows | Nhận được ảnh thẻ gốc và ảnh thu nhỏ lệch tâm. Loại được ảnh vàng trơn. |
| APK | Unity tạo APK thành công. Đã kiểm tra chữ ký, căn chỉnh dữ liệu, kiến trúc ARM64, quyền camera, cảnh chính và hai tệp dữ liệu Vuforia. |

**Phần cần thử trên thiết bị thật** gồm cài và chạy APK, cấp quyền camera, quét thẻ in, làm mất dấu rồi đưa thẻ trở lại, thao tác cảm ứng và xuất CSV trên Android. Webcam thật trên Windows cũng cần kiểm tra riêng. Các lượt tự động dùng ảnh mẫu và tín hiệu nhận diện mô phỏng.

<details>
<summary>Chạy lại bài kiểm tra Windows và đối chiếu mã SHA-256</summary>

Mở PowerShell trong thư mục có `CO2Studio.exe` và có quyền ghi tệp. Đóng phiên đang chạy trước khi bắt đầu.

```powershell
.\CO2Studio.exe -labTest -screen-width 1280 -screen-height 760 -screen-fullscreen 0 -force-d3d11
```

Ứng dụng tự thao tác và thoát khi hoàn tất. Mở `QA/pass.txt` cạnh EXE để xem kết quả của lần chạy mới. Cùng thư mục có ảnh chụp từng bước và nhật ký thử. Thay chiều rộng, chiều cao lần lượt bằng `414` và `828` để kiểm tra cửa sổ dọc.

Để đối chiếu hai tệp phát hành, mở PowerShell ở thư mục gốc dự án và so sánh kết quả với [Downloads/SHA256SUMS.txt](Downloads/SHA256SUMS.txt).

```powershell
Get-FileHash -Algorithm SHA256 -LiteralPath .\Downloads\CO2Studio-Windows.zip
Get-FileHash -Algorithm SHA256 -LiteralPath .\Downloads\CO2Studio.apk
```

</details>

<a id="xu-ly-loi"></a>
## 9. Khắc phục lỗi thường gặp

| Dấu hiệu | Việc nên kiểm tra |
| --- | --- |
| Unity báo thiếu `com.ptc.vuforia.engine` | Chạy `git lfs pull` tại thư mục gốc, kiểm tra lại dung lượng gói ở mục 3.1 rồi mở lại Editor. |
| Nhấn Play nhưng không thấy bàn | Kiểm tra tên cảnh đang mở là `LabProcedure.unity`, chuyển sang thẻ **Game** và xem lỗi đầu tiên trong **Console**. |
| Unity báo thiếu CMake hoặc SDK | Kiểm tra thư mục SDK ở **External Tools**. Bổ sung CMake 3.22.1 và Platform 36 vào cùng SDK. |
| EXE báo thiếu DLL hoặc thư mục dữ liệu | Giải nén lại toàn bộ ZIP rồi chạy EXE bên trong thư mục đã giải nén. |
| APK hay ZIP tải về chỉ có vài trăm byte | Dùng liên kết tải trực tiếp ở mục 6. Nếu đang dùng Git, chạy `git lfs pull`. |
| Không mở được camera | Kiểm tra quyền camera, đóng ứng dụng khác đang dùng webcam và bấm nút thử lại bên cạnh ảnh thẻ. Nếu tự dựng bản AR, kiểm tra mục 3.3. |
| Camera mở nhưng chưa thấy dụng cụ | Kiểm tra đúng ảnh, kích thước in, ánh sáng và bốn góc thẻ. Chuyển sang **Bàn 3D** để tiếp tục lượt đang làm. |
| Không gắn được ống | Chờ gói bột rơi xong rồi chạm **miệng bình bên trái**. Chạm thân bình sẽ không gắn được nút. |

## 10. Tài liệu đi kèm và nguồn tham khảo

- [Bắt đầu với bộ thực hành](TeachingKit/00_Bat_dau.txt) · [Hướng dẫn giấy](TeachingKit/02_Huong_dan_giay.pdf) · [Phiếu đánh giá](TeachingKit/03_Phieu_danh_gia.pdf) · [Ghi chú sư phạm](TeachingKit/05_Ghi_chu_su_pham.pdf).
- Tải [bảng tổng hợp](TeachingKit/04_Tong_hop.html) về máy rồi mở bằng trình duyệt để nhập kết quả. Tệp này dành cho người tổ chức buổi đánh giá.
- Giao diện tham khảo cách bố trí dụng cụ trong [video AR Chemistry Lab](https://www.youtube.com/watch?v=WzikXYOd0E8). Hình nền phòng thí nghiệm và bộ biểu tượng nằm trong [thư mục Art](Assets/Lab/Resources/Art/).
- Dự án dùng phông Be Vietnam Pro có bổ sung ký tự phục vụ hiển thị công thức. Xem [giấy phép SIL Open Font License](Assets/Lab/Resources/Art/OFL.txt).
