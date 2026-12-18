# CO₂ Studio 3.0.0

**Đề tài 26110 · Lab Procedure Guide · Unity và Vuforia**

CO₂ Studio mô phỏng cách tạo và nhận biết khí CO₂. Người dùng cầm chai giấm, rót nước vôi, thả gói baking soda rồi lắp ống dẫn. Khi khí đi từ bình tam giác sang cốc, nước vôi dần vẩn đục. Toàn bộ quy trình diễn ra trên một mặt bàn, với một gợi ý ngắn cho mỗi bước.

![Người dùng nghiêng chai giấm trên miệng bình và điều chỉnh tốc độ rót](Docs/Images/rot-giam.png)

**[Tải bộ đầy đủ](https://media.githubusercontent.com/media/CUWNHAAJT/My-Unity-Project/release-co2-studio-v3/Downloads/CO2Studio-3.0.0.zip)** · [Android APK](https://media.githubusercontent.com/media/CUWNHAAJT/My-Unity-Project/release-co2-studio-v3/Downloads/CO2Studio.apk) · [Windows ZIP](https://media.githubusercontent.com/media/CUWNHAAJT/My-Unity-Project/release-co2-studio-v3/Downloads/CO2Studio-Windows.zip) · [Thẻ quét AR](TeachingKit/01_The_quet_AR.pdf) · [Hướng dẫn giấy](TeachingKit/02_Huong_dan_giay.pdf)

Bạn muốn **dùng ngay ứng dụng**? Xem [cách chạy trên điện thoại và máy tính](#chay-san), sau đó thử [một lượt thí nghiệm](#thuc-hanh). Bạn muốn **tự làm từ đầu hoặc sửa mã nguồn**? Bắt đầu từ [cài công cụ](#cai-dat) rồi đi theo từng bước bên dưới.

| Phần | Nội dung |
| --- | --- |
| [1. Tổng quan](#tong-quan) | Hai môi trường, hai cách thực hành và kết quả cần quan sát |
| [2. Chuẩn bị máy](#cai-dat) | Git, Git LFS, Unity, công cụ Android và Vuforia |
| [3. Mở dự án](#mo-du-an) | Lấy đúng nhánh, cấu hình thẻ, chạy trong Editor |
| [4. Trình tự xây dựng](#xay-dung) | Từ cảnh Unity đầu tiên đến thao tác, phản ứng, giao diện và nhật ký |
| [5. Thực hành](#thuc-hanh) | Cầm, kéo, rót, lắp ống, quan sát và ôn tập |
| [6. Tạo bản chạy](#tu-dung) | Tự xuất EXE và APK từ Unity |
| [7. Cài ứng dụng có sẵn](#chay-san) | Chạy trên Windows và Android, in thẻ và quét |
| [8. Đánh giá](#danh-gia) | Đọc CSV, tổ chức so sánh với hướng dẫn giấy |
| [9. Kiểm thử](#kiem-thu) | Những gì đã kiểm tra, danh sách thử trên điện thoại |
| [10. Khắc phục lỗi](#go-loi) | Các lỗi thường gặp và cách xử lý |

<a id="tong-quan"></a>
## 1. Sản phẩm hoạt động như thế nào?

Mở ứng dụng sẽ thấy **Bàn 3D**. Hai lựa chọn ở đầu màn hình thay đổi nơi đặt bộ dụng cụ.

| Môi trường | Hình ảnh trên màn hình | Khi nào dùng |
| --- | --- | --- |
| **Bàn 3D** | Dụng cụ tự xuất hiện trong phòng thí nghiệm ảo. Có thể xoay góc nhìn và thu phóng. | Chưa có camera, cần làm quen hoặc muốn luyện tập nhanh. |
| **Quét AR** | Dụng cụ xuất hiện trên thẻ hình bình tam giác sau khi camera nhận ra thẻ. Mất dấu thẻ sẽ tạm dừng tiến trình. | Thực hành với một tờ thẻ đặt trên bàn thật. |

**Nút góc dưới bên trái** điều khiển mức hỗ trợ trong cả hai môi trường.

- **Hướng dẫn** đánh dấu dụng cụ kế tiếp bằng vòng sáng. Khi bạn nhấc dụng cụ, vòng sáng chuyển đến nơi cần đặt. Ứng dụng giữ lại một phần khí để bạn có thời gian tìm ống dẫn.
- **Tự làm** cho phép chuẩn bị hai dung dịch theo thứ tự tùy chọn, thử nước cất và quan sát hậu quả khi lắp ống quá muộn. Ứng dụng phản hồi khi gặp lỗi và cho thử lại.
- Bạn có thể đổi môi trường giữa lượt. Khi đổi mức hỗ trợ, hộp lựa chọn cho biết tiến độ có được giữ hay lượt mới sẽ bắt đầu. Ví dụ, đổi sang Hướng dẫn khi đang dùng nước cất sẽ bắt đầu lại.

Sau bước quan sát, bạn có thể xem bài học hoặc làm sáu câu ôn tập. Có thể xem giải thích từng câu và làm lại riêng những câu sai. Màu dung dịch, số bọt khí và thời gian phản ứng là các giá trị minh họa trong mô phỏng.

![Bàn 3D với hai chai, bình tam giác, cốc, gói bột và bộ dẫn khí](Docs/Images/ban-3d.png)

<a id="cai-dat"></a>
## 2. Cài công cụ trên máy Windows từ đầu

Phần này dành cho người mở mã nguồn bằng Unity. Để chạy EXE hoặc APK đã tạo sẵn, bạn có thể chuyển đến [phần 7](#chay-san).

### 2.1. Cài Git và Git LFS

1. Cài [Git cho Windows](https://git-scm.com/downloads/win). Nếu đã cài, mở PowerShell và chạy `git --version` để kiểm tra.
2. Cài [Git Large File Storage](https://git-lfs.com/) nếu lệnh `git lfs version` chưa hoạt động. Git LFS quản lý gói Vuforia và các tệp cài đặt dung lượng lớn.
3. Mở cửa sổ PowerShell mới, chạy lần lượt các lệnh sau. Lệnh cuối đăng ký Git LFS cho tài khoản hiện tại.

```powershell
git --version
git lfs version
git lfs install
```

Nếu dùng mã nguồn nằm trong bộ đầy đủ đã giải nén, có thể bỏ qua Git. Thư mục `Unity` trong bộ đó đã chứa gói Vuforia thực.

### 2.2. Cài Unity và trình soạn thảo C#

1. Tải [Unity Hub](https://unity.com/download), cài đặt và đăng nhập bằng Unity ID. Kích hoạt giấy phép phù hợp trong Hub.
2. Dùng [trang tải Unity 6000.6.4f1](https://unity.com/releases/editor/whats-new/6000.6.4f1) và chọn cài qua Unity Hub. Phiên bản dự án được lưu trong [ProjectVersion.txt](ProjectSettings/ProjectVersion.txt).
3. Để sửa C#, có thể cài Visual Studio 2022 với nhóm công cụ **Game development with Unity**, hoặc dùng trình soạn thảo C# quen thuộc. Khi dùng bản chạy sẵn, bạn không cần cài trình soạn thảo.
4. Nếu cần xuất APK, đánh dấu **Android Build Support**, **Android SDK & NDK Tools** và **OpenJDK**. Nếu Editor đã cài, mở **Installs**, chọn biểu tượng cài đặt bên cạnh Editor rồi chọn **Add modules**. [Hướng dẫn cài bộ Android cho Unity 6.6](https://docs.unity.com/en-us/engine/6000.6/manual/platform-specific/android/getting-started/sdksetup/install-dependencies).
5. Chờ Unity Hub hoàn tất. Mở **Installs** và kiểm tra phiên bản Editor cùng mô-đun Android. Để xuất Windows bằng Mono trên máy Windows, dùng hỗ trợ Windows đi kèm Editor.

### 2.3. Kiểm tra bộ công cụ Android

Trong Unity, mở **Edit → Preferences → External Tools → Android**. Ưu tiên các công cụ đi cùng Editor. Đường dẫn gốc thường nằm tại `<thư mục Unity Editor>\Data\PlaybackEngines\AndroidPlayer`.

| Công cụ đã dùng | Phiên bản | Công việc |
| --- | --- | --- |
| OpenJDK | 17.0.18 | Chạy các công cụ Java và Gradle |
| SDK Platform | Android API 36 | Biên dịch ứng dụng nhắm tới API 36 |
| SDK Build Tools | 36.0.0 | Đóng gói, đọc thông tin và kiểm tra chữ ký APK |
| SDK Platform Tools | 37.0.1 | Kết nối điện thoại qua ADB khi cần |
| Android NDK | 27.2.12479018, r27c | Biên dịch mã C++ do IL2CPP tạo ra cho ARM64 |
| CMake | 3.22.1 | Hỗ trợ bước biên dịch thư viện native |
| Gradle | 9.3.1 | Tạo ứng dụng Android từ dự án do Unity sinh ra |

Nếu thiếu CMake hoặc Platform 36, bổ sung bằng SDK Manager vào đúng thư mục SDK mà Unity đang dùng. Kiểm tra các thư mục `SDK\cmake\3.22.1`, `SDK\platforms\android-36` và `SDK\build-tools\36.0.0`. Khi có nhiều bản SDK trên máy, đối chiếu đường dẫn trong **External Tools** trước khi cài thêm.

<a id="mo-du-an"></a>
## 3. Lấy mã nguồn, cấu hình và chạy lần đầu

### 3.1. Lấy đúng nhánh

**Cách A · Dùng GitHub**

Mở PowerShell trong thư mục muốn lưu dự án. Các lệnh dưới đây lấy riêng nhánh phát hành. Lần tải đầu chỉ lấy tệp lớn trong `Packages` để tránh tải cả ba bộ cài khi bạn chỉ muốn sửa mã.

```powershell
$env:GIT_LFS_SKIP_SMUDGE = "1"
git clone --single-branch --branch release-co2-studio-v3 https://github.com/CUWNHAAJT/My-Unity-Project.git CO2Studio
Remove-Item Env:\GIT_LFS_SKIP_SMUDGE
Set-Location .\CO2Studio
git lfs pull --include="Packages/*.tgz"
git branch --show-current
(Get-Item .\Packages\com.ptc.vuforia.engine-11.4.4.tgz).Length
```

Kết quả mong đợi là `release-co2-studio-v3` và `138293552` byte. Nếu gói chỉ có vài trăm byte, đó là tệp trỏ tới nội dung Git LFS. Kiểm tra kết nối và chạy lại lệnh `git lfs pull` trước khi mở Unity. Khi cần tải thêm tất cả bản chạy, dùng `git lfs pull` không kèm bộ lọc.

**Cách B · Dùng bộ đầy đủ**

Giải nén `CO2Studio-3.0.0.zip` vào một đường dẫn ngắn, ví dụ `E:\DoAn`. Mở thư mục `CO2Studio-3.0.0\Unity`. Kiểm tra có đủ `Assets`, `Packages` và `ProjectSettings`. Bạn có thể bắt đầu tại bước 3.2.

### 3.2. Mở dự án bằng Unity Hub

1. Mở **Projects → Add → Add project from disk**. Chọn thư mục chứa ba thư mục vừa nêu.
2. Mở bằng **6000.6.4f1**. Lần đầu, Unity cần tạo thư mục `Library`, nhập tài nguyên và tải các phụ thuộc. Giữ kết nối mạng trong bước này.
3. Mở **Window → Package Management → Package Manager → In Project**. Đối chiếu [manifest.json](Packages/manifest.json) và [packages-lock.json](Packages/packages-lock.json).

| Gói | Phiên bản | Vai trò |
| --- | --- | --- |
| Vuforia Engine | 11.4.4 | Nhận diện Image Target trong Unity và Android |
| Universal Render Pipeline | 17.6.0 | Hiển thị môi trường, dụng cụ, kính và chất lỏng |
| Input System | 1.20.0 | Nhận chuột và thao tác cảm ứng |
| Unity UI | 2.6.0 | Nút bấm, hướng dẫn, kết quả và ôn tập |

Vuforia được khai báo bằng `file:com.ptc.vuforia.engine-11.4.4.tgz`. Khi gói có đủ dung lượng và Package Manager đã nhận phiên bản 11.4.4, không cần nhập thêm bản khác.

### 3.3. Chạy Bàn 3D trước

1. Trong **Project**, mở [Assets/Scenes/LabProcedure.unity](Assets/Scenes/LabProcedure.unity).
2. Trong **Hierarchy**, kiểm tra có `Lab Procedure Guide`, `Bàn 3D`, `ARCamera`, `ImageTarget` và `EventSystem`. Camera AR và thẻ được kích hoạt khi người dùng chọn quét.
3. Chọn **Lab 26110 → Configure project**. Lệnh này kiểm tra tham chiếu, đặt cảnh khởi động và chạy các phép kiểm tra quy trình. Xem dòng `[LabTest] Scene setup complete` trong **Console**.
4. Chuyển sang **Game**, nhấn **Play**. Chai giấm có vòng sáng và bộ đếm ban đầu là `00:00`. Kéo thử chai đến bình. Nhấn **Play** lần nữa để dừng.

### 3.4. Thiết lập Vuforia để tự chạy AR từ mã nguồn

1. Đăng nhập cổng nhà phát triển Vuforia. Tạo hoặc chọn giấy phép ứng dụng của nhóm theo [hướng dẫn Vuforia cho Unity](https://developer.vuforia.com/library/vuforia-engine/getting-started/development-environments/getting-started-vuforia-engine-unity/).
2. Mở cấu hình Vuforia trong Unity. Trong dự án này, tài nguyên cấu hình nằm tại `Assets/Resources/VuforiaConfiguration.asset`. Dán **App License Key** vào trường tương ứng, lưu cục bộ và giữ **Delayed Initialization** bật.
3. Chọn **ImageTarget**. Kiểm tra cơ sở dữ liệu `BinhTamGiac_Ar`, mục tiêu `tamgiac`, chiều rộng `0,20 m`. Hai tệp dữ liệu có trong [Assets/StreamingAssets/Vuforia](Assets/StreamingAssets/Vuforia).
4. Dùng [thẻ AR](TeachingKit/01_The_quet_AR.pdf) tại [phần 7.3](#the-quet). Trong Editor, chọn webcam thích hợp ở phần cấu hình Play Mode của Vuforia rồi nhấn **Play → Quét AR**.
5. Khi chia sẻ mã, giữ khóa trên máy dựng. Kiểm tra `git status` và danh sách tệp chuẩn bị commit. Tránh đưa cấu hình có khóa, kho khóa ký ứng dụng hoặc mật khẩu lên GitHub.

Mã nguồn phát hành để trống trường giấy phép. Bản APK đã được dựng với cấu hình của dự án. Người cài APK không phải nhập khóa. Chế độ Bàn 3D hoạt động độc lập với camera.

<a id="xay-dung"></a>
## 4. Trình tự xây dựng sản phẩm từ đầu

Phần này giải thích cách các thành phần được tạo và kết nối. Nếu đã mở dự án ở phần 3, dùng từng bước để lần theo mã nguồn trong Unity. Cảnh và các prefab đã có sẵn.

### Bước 1 · Chia thí nghiệm thành năm bước

Đầu tiên, xác định vật đang cầm, nơi cần đặt và dấu hiệu cho thấy thao tác đã xong. Mỗi bước có một điều kiện chuyển tiếp trong [LabRun.cs](Assets/Lab/LabRun.cs). Nội dung tiếng Việt, phương trình, câu trả lời và thông số thời gian nằm trong [StepContent.asset](Assets/Lab/StepContent.asset).

| Bước | Điều kiện hoàn thành | Hình ảnh cần thấy |
| --- | --- | --- |
| 1. Chuẩn bị giấm | Đã rót đủ phần giấm vào bình tam giác | Mực chất lỏng trong bình dâng lên |
| 2. Chuẩn bị nước vôi | Đã rót nước vôi vào cốc | Cốc có dung dịch trong |
| 3. Thả bột | Gói baking soda đã rơi vào bình | Gói bột đi qua cổ bình, sau một khoảng trễ xuất hiện bọt |
| 4. Nối ống | Nút nằm trên miệng bình, đầu còn lại ngập trong cốc | Ống nối hai dụng cụ và khí di chuyển qua ống |
| 5. Quan sát | Đủ thời gian quan sát và có đủ khí vào cốc | Nước vôi vẩn đục, bảng hoàn thành xuất hiện |

Các mốc kiểm tra dựa vào thao tác và trạng thái dụng cụ. Người học không bị ngắt giữa quy trình để làm trắc nghiệm.

### Bước 2 · Dựng cảnh Unity và gắn các thành phần

1. Nền dự án dùng Unity 6.6 và Universal Render Pipeline. Tạo một cảnh cho cả hai môi trường để có thể đổi qua lại mà giữ tiến độ.
2. Thêm camera Bàn 3D để hiển thị không gian ảo. Thêm `ARCamera` và `ImageTarget` của Vuforia để hiển thị nội dung theo tờ thẻ.
3. Đặt `EventSystem` với `InputSystemUIInputModule` để tiếp nhận sự kiện chuột và cảm ứng. Tạo đối tượng `Lab Procedure Guide` chứa [LabManager](Assets/Lab/LabManager.cs) và [TargetStatusRelay](Assets/Lab/TargetStatusRelay.cs).
4. Trong Inspector của `LabManager`, liên kết dữ liệu `StepContent`, camera 3D, thành phần theo dõi thẻ, shader chất lỏng và ảnh `target.jpg`. Liên kết bốn prefab theo thứ tự `ReactionFlask`, `LimeBeaker`, `DeliveryTube`, `LabHUD` trong [Assets/Lab/Prefabs](Assets/Lab/Prefabs).
5. Lưu thành `LabProcedure.unity` và đặt cảnh này vào [danh sách cảnh khởi động](ProjectSettings/EditorBuildSettings.asset). [LabBuilder.cs](Assets/Lab/Editor/LabBuilder.cs) thực hiện các bước cấu hình và kiểm tra liên kết khi tạo bản chạy.

### Bước 3 · Đặt mô hình lên bàn thật và bàn ảo

- **Với AR trên Android**, ảnh bình tam giác được đăng ký làm Image Target, đặt tên `tamgiac` và khai báo kích thước thật. Khi Vuforia báo đã nhận ra thẻ, bộ dụng cụ được gắn vào hệ tọa độ của thẻ. Khi mất dấu, ứng dụng ẩn dụng cụ và dừng đồng hồ. Khi nhận lại thẻ, ứng dụng tiếp tục lượt hiện có.
- **Với bản EXE Windows**, [DesktopScanner.cs](Assets/Lab/DesktopScanner.cs) lấy hình từ webcam, so khớp mẫu thẻ, xác định vị trí và góc đặt bộ dụng cụ. Đây là đường xử lý webcam riêng cho bản Windows. Play Mode trong Unity sử dụng Vuforia.
- **Với Bàn 3D**, [StudioView.cs](Assets/Lab/StudioView.cs) đặt camera, hiển thị phòng thí nghiệm, xử lý xoay và thu phóng. Khung ngang xếp dụng cụ dọc mặt bàn. Khung dọc đưa chai, gói bột và ống dẫn thành hàng gần người dùng hơn.

![Thử nhận diện thẻ bằng khung hình mô phỏng trên Windows](Docs/Images/quet-ar.png)

*Ảnh trên được tạo bằng khung hình thử đưa qua bộ nhận diện thẻ của bản Windows. Việc quét tờ giấy thật trên điện thoại cần kiểm tra riêng.*

### Bước 4 · Tạo hình dụng cụ và vật liệu

1. [LabGeometry.cs](Assets/Lab/LabGeometry.cs) dựng thân bình, cổ chai và cốc bằng cách xoay đường biên quanh trục đứng. Kích thước nhập bằng milimét được quy đổi sang mét trong Unity.
2. [LabBench.cs](Assets/Lab/LabBench.cs) bố trí bình, cốc, miệng bình, vạch chia, bóng và vùng nhận thao tác. [BenchProps.cs](Assets/Lab/BenchProps.cs) tạo chai có nắp và nhãn, túi bột, ống, giá đỡ và dòng chất lỏng.
3. Kính trong, nắp, giấy và chữ trên nhãn dùng các shader riêng trong [Resources](Assets/Lab/Resources). [LiquidWobble.shader](Assets/Shader/LiquidWobble.shader) và [LiquidController.cs](Assets/Lab/LiquidController.cs) điều khiển mực nước, dao động khi di chuyển và độ đục của nước vôi.

Các prefab là điểm gắn thành phần. Phần lớn hình học được dựng khi chạy nên cần nhấn **Play** để thấy trọn bộ dụng cụ.

### Bước 5 · Biến thao tác chạm thành hành động trên mô hình

[TouchSurface.cs](Assets/Lab/TouchSurface.cs) nhận vị trí ngón tay hoặc chuột. Một tia từ camera đi qua điểm chạm giúp xác định vật được cầm. [DropZone.cs](Assets/Lab/DropZone.cs) phân biệt thân bình, miệng bình và cốc.

- Khi kéo chai đến đúng đích và giữ, chai tự nghiêng. Kéo lên cao hơn làm dòng chảy nhanh hơn. Nhả tay khi dòng đang chảy sẽ giữ phần đã rót để tiếp tục sau.
- Khi thả nhanh đúng đích, ứng dụng hoàn thành một lần rót. Chạm lần lượt vào dụng cụ và đích cũng thực hiện được thao tác này.
- Khi kéo bình hoặc cốc, vị trí mới được giới hạn trên mặt bàn để hai vật không chồng lên nhau. Khi lắp ống, vị trí hai đầu được tính lại theo khoảng cách hiện tại giữa bình và cốc.
- Khi mất thẻ, mở hộp thoại hay chuyển môi trường, thao tác cầm đang thực hiện được xử lý để tránh làm rơi nhầm vật khi trở lại.

### Bước 6 · Đồng bộ phản ứng, hình ảnh và âm thanh

Trong bình, giấm cung cấp axit axetic. Khi tiếp xúc với baking soda, phản ứng tạo khí CO₂.

**NaHCO₃ + CH₃COOH → CH₃COONa + H₂O + CO₂↑**

Khí đi qua ống và sục vào cốc nước vôi. Kết tủa canxi cacbonat làm dung dịch vẩn đục.

**CO₂ + Ca(OH)₂ → CaCO₃↓ + H₂O**

[ReactionSimulator trong LabTypes.cs](Assets/Lab/LabTypes.cs) tính phần khí còn lại, phần đã thoát và phần đã đi vào cốc theo thời gian. Cài đặt của bài có độ trễ ban đầu 1,5 giây và thời gian quan sát 6 giây. Trong Tự làm, nếu hơn nửa lượng khí đã thoát trước khi nối ống, ứng dụng cảnh báo người dùng.

[ReactionEffects.cs](Assets/Lab/ReactionEffects.cs) hiển thị bọt khí tại bình và cốc, cùng các hạt di chuyển trong ống. [BenchAudio.cs](Assets/Lab/BenchAudio.cs) tạo tiếng chạm, tiếng rót và tiếng sủi bọt theo trạng thái hiện tại. Có thể tắt âm bằng biểu tượng sóng âm trên thanh trên.

![Ống dẫn đã được gắn và bọt khí đi vào cốc nước vôi](Docs/Images/phan-ung.png)

### Bước 7 · Tách phần thực hành khỏi bài học

[HUDController.cs](Assets/Lab/HUDController.cs) điều chỉnh giao diện theo vùng hiển thị an toàn. [HUDLab.cs](Assets/Lab/HUDLab.cs) hiển thị dụng cụ, bước hiện tại, tiến độ rót và phản hồi lỗi. [HUDResults.cs](Assets/Lab/HUDResults.cs) chỉ mở phần bài học, ôn tập và kết quả khi quy trình đã hoàn thành.

Sáu câu hỏi lấy từ hai nhóm dữ liệu trong `StepContent`. Mỗi đáp án có giải thích. Sau lần làm đầu, người dùng có thể chọn số câu để xem lại hoặc làm lại đúng các câu sai. Điểm hiển thị được cập nhật sau khi sửa.

### Bước 8 · Ghi nhật ký và kiểm tra trước khi đóng gói

[SessionLogger.cs](Assets/Lab/SessionLogger.cs) tạo nhật ký khi bắt đầu tương tác với dụng cụ. [LabChecks.cs](Assets/Lab/Editor/LabChecks.cs) kiểm tra các quy tắc của quy trình. [LabPlayback.cs](Assets/Lab/LabPlayback.cs) thử một lượt trên giao diện Windows, từ chọn chai đến sửa câu sai và bắt đầu lượt mới. Cách tự chạy lại ở [phần 9](#kiem-thu).

<a id="thuc-hanh"></a>
## 5. Hướng dẫn một lượt thực hành

### 5.1. Thử với Bàn 3D

1. Chọn **Bàn 3D** và **Hướng dẫn**. Tìm chai nắp cam có nhãn **GIẤM**.
2. Nhấn giữ chai, kéo đến **bình tam giác**, giữ cho dòng giấm chảy. Thử thả tay khi thanh rót đang ở giữa, rồi kéo lại chai để hoàn thành.
3. Kéo chai nắp xanh **NƯỚC VÔI** đến **cốc thủy tinh**. Rót đến khi gợi ý chuyển sang gói bột.
4. Kéo gói tím **BAKING SODA** vào bình tam giác. Chờ gói rơi qua cổ bình.
5. Nhấc bộ **ống dẫn** khỏi giá và kéo nút đến miệng bình. Quan sát đầu ống còn lại nằm dưới mặt nước vôi.
6. Theo dõi bọt khí và màu nước vôi. Khi xuất hiện **Hoàn tất thí nghiệm**, chọn **Xem bài học** để ôn hai phản ứng hoặc **Ôn tập 6 câu** để tự kiểm tra.
7. Chọn đáp án rồi đọc giải thích. Sau câu cuối, chọn **Xem kết quả**. Nếu có câu sai, dùng nút làm lại các câu sai. Chọn **Thực hành lại** để mở một lượt mới.

| Muốn làm gì | Cách thao tác |
| --- | --- |
| Rót nhanh một lần | Kéo và thả nhanh chai vào đích hoặc chạm chai rồi chạm bình hay cốc |
| Chỉnh tốc độ | Giữ chai ở vùng nhận, kéo lên để tăng và hạ xuống để giảm |
| Dừng giữa chừng | Thả khi dòng đang chảy, sau đó dùng lại đúng chai |
| Dời bình hay cốc | Kéo thân vật trước khi lắp ống và khi không có thao tác rót đang chạy |
| Đổi góc nhìn 3D | Kéo khoảng trống trên bàn. Dùng con lăn, hai ngón tay hoặc nút cộng và trừ để thu phóng |
| Trở về góc mặc định | Bấm biểu tượng tâm ngắm ở dưới bên phải |
| Làm lại từ đầu | Bấm mũi tên tròn ở trên và xác nhận **Bắt đầu lại** |

### 5.2. Thử một tình huống sai

Chọn **Tự làm**. Thử dùng chai nước cất thay giấm, chuẩn bị cốc nước vôi rồi thả bột. Quan sát bình và đọc phản hồi. Chọn **Thử lại** để sửa bước sai. Thử thêm một lượt gắn ống quá muộn để so sánh độ đục. Ứng dụng ghi nhận lỗi thao tác riêng với kết quả ôn tập.

| Xem lại kiến thức | Đọc giải thích từng đáp án |
| --- | --- |
| ![Bài học và hai phương trình](Docs/Images/bai-hoc.png) | ![Phản hồi khi chọn sai](Docs/Images/cau-hoi.png) |

![Ví dụ kết quả một lượt thử tự động và nút làm lại câu sai](Docs/Images/ket-qua.png)

<a id="tu-dung"></a>
## 6. Tự tạo EXE và APK từ Unity

### 6.1. Chuẩn bị chung

1. Thoát **Play Mode**, lưu cảnh và mở **File → Build Profiles**.
2. Kiểm tra cảnh duy nhất cần bật là `Assets/Scenes/LabProcedure.unity`. Chọn nền tảng cần dựng và dùng **Switch Platform** hoặc **Switch Profile** nếu Unity yêu cầu.
3. Chọn **Lab 26110 → Configure project**. Kiểm tra Console. Xử lý lỗi đỏ trước khi xuất.
4. Cấu hình phiên bản nằm trong [LabBuilder.cs](Assets/Lab/Editor/LabBuilder.cs) và [ProjectSettings.asset](ProjectSettings/ProjectSettings.asset). Khi phát hành bản kế tiếp, thay cả tên phiên bản và mã phiên bản Android trong hàm `Setup` trước khi dựng.

### 6.2. Windows 64 bit

1. Chọn Windows, kiến trúc Intel 64 bit. Đảm bảo đang dùng mục tiêu Standalone Windows 64.
2. Chọn **Lab 26110 → Build Windows**. Chờ Console báo `[LabTest] StandaloneWindows64 Succeeded errors 0`.
3. Mở `Builds\Windows\CO2Studio.exe`. Thử kéo một chai, xoay bàn và chạy hết quy trình.
4. Đóng ứng dụng. Đưa EXE, `CO2Studio_Data`, `MonoBleedingEdge`, `D3D12`, các tệp DLL và thành phần chạy đi kèm vào cùng một thư mục **CO2 Studio**. Bỏ thư mục kiểm thử `QA` và thư mục có tên chứa `BackUpThisFolder`.
5. Nén cả thư mục thành `CO2Studio-Windows.zip`. Giải nén sang vị trí khác rồi chạy lại để chắc chắn các thư viện đi kèm đầy đủ.

### 6.3. Android

1. Kiểm tra công cụ ở phần 2.3 và giấy phép Vuforia ở phần 3.4. Chọn **Android** trong Build Profiles và chuyển sang nền tảng này.
2. Đối chiếu cấu hình Android sau khi chạy **Configure project**.

| Mục | Giá trị của bản 3.0.0 |
| --- | --- |
| Tên hiển thị | CO2 Studio |
| Application Identifier | `vn.lab26110.co2.studio` |
| Version / Bundle Version Code | `3.0.0` / `3` |
| Minimum API Level | Android 10, API 29 |
| Target API Level | API 36 |
| Scripting Backend / CPU | IL2CPP / ARM64 |
| Graphics API / Hướng màn hình | OpenGL ES 3 / Dọc |
| Loại bản dựng | APK cài trực tiếp |

3. Chọn **Lab 26110 → Build Android**. Lệnh tạo APK, tắt xuất App Bundle và chạy kiểm tra dự án trước khi biên dịch.
4. Chờ Unity hoàn thành các bước chuyển mã, biên dịch native và chạy Gradle. Kết quả nằm ở `Builds\CO2Studio.apk`. Dòng kết thúc mong đợi là `[LabTest] Android Succeeded errors 0`.
5. Khi muốn cài cập nhật lên bản đã có, cần cùng mã ứng dụng và chữ ký tương thích. Giữ kho khóa ký ở nơi riêng. Bản đính kèm phục vụ cài thử trong phạm vi đồ án.

Để kiểm tra tệp vừa dựng, mở PowerShell ở thư mục dự án. Thay dòng đầu bằng đường dẫn AndroidPlayer trên máy của bạn. Các lệnh sử dụng bộ SDK đi cùng Unity.

```powershell
$android = 'E:\Unity\Editors\Editor\Data\PlaybackEngines\AndroidPlayer'
$env:JAVA_HOME = Join-Path $android 'OpenJDK'
$bt = Join-Path $android 'SDK\build-tools\36.0.0'
$apk = '.\Builds\CO2Studio.apk'
& "$bt\aapt.exe" dump badging $apk
& "$bt\apksigner.bat" verify --verbose $apk
& "$bt\zipalign.exe" -c -P 16 -v 4 $apk
```

Kiểm tra tên gói, phiên bản, `arm64-v8a`, quyền `android.permission.CAMERA`, kết quả xác minh chữ ký và căn chỉnh tệp. Các bước trên kiểm tra cấu trúc APK. Vẫn cần cài và quét thử trên thiết bị thật.

### 6.4. Ghép thành bộ bàn giao và kiểm tra

1. Tạo thư mục `CO2Studio-3.0.0`. Chép `CO2Studio.apk` vào thư mục này và đặt toàn bộ bản Windows đã thử ở bước 6.2 trong thư mục con `Windows`.
2. Tạo thư mục con `Unity` từ mã nguồn phát hành. Giữ đủ `Assets` cùng các tệp `.meta`, `Packages`, `ProjectSettings` và tài nguyên đi kèm dự án. Đối chiếu dung lượng gói Vuforia ở phần 3.1. Để trống khóa Vuforia trong mã nguồn gửi đi. Loại thư mục tạm, nhật ký cá nhân và kho khóa ký.
3. Chép `TeachingKit` và `Docs/Images` vào bộ bàn giao, đặt README ở cấp ngoài cùng. Trong README dùng khi ngoại tuyến, liên kết chạy trỏ tới APK và EXE vừa chép, liên kết mã nguồn bắt đầu bằng `Unity/`. Xuất thêm bản HTML để mở bằng trình duyệt và thử các liên kết khi đã ngắt mạng.
4. Tính mã SHA-256 cho từng tệp trong bộ, ghi vào `SHA256SUMS.txt` rồi nén cả thư mục. Giải nén sang thư mục mới và đối chiếu mã của từng tệp. Để kiểm tra riêng APK, mở PowerShell tại thư mục đã giải nén và chạy hai dòng dưới đây. Chuỗi 64 ký tự ở hai dòng kết quả phải giống nhau, bất kể viết hoa hay viết thường.

```powershell
(Get-FileHash .\CO2Studio.apk -Algorithm SHA256).Hash
Select-String -Path .\SHA256SUMS.txt -Pattern '  CO2Studio\.apk$'
```

5. Khi chia sẻ trên GitHub, đặt APK, ZIP Windows và ZIP đầy đủ trong `Downloads`. Tạo danh sách mã riêng cho các tệp tải. Kiểm tra `git lfs ls-files` có đủ ba tệp và gói Vuforia. Dùng `git branch --show-current` để xác nhận đúng nhánh phát hành trước khi đẩy mã. Tải lại từng tệp từ nhánh đó và so sánh với bản trên máy.

<a id="chay-san"></a>
## 7. Dùng bản đã đóng gói

| Nhu cầu | Tệp cần lấy |
| --- | --- |
| Cài trên điện thoại | [CO2Studio.apk](Downloads/CO2Studio.apk) |
| Chạy trên máy tính | [CO2Studio-Windows.zip](Downloads/CO2Studio-Windows.zip) |
| Nhận cả ứng dụng, tài liệu và mã Unity | [CO2Studio-3.0.0.zip](Downloads/CO2Studio-3.0.0.zip) |
| In ảnh dùng để quét | [01_The_quet_AR.pdf](TeachingKit/01_The_quet_AR.pdf) |
| Đối chiếu tệp tải về | [SHA256SUMS.txt](Downloads/SHA256SUMS.txt) |

Các liên kết tải ở đầu trang lấy trực tiếp nội dung Git LFS. Nếu mở một tệp trên GitHub, chọn **Download raw file**. Với bộ đầy đủ, giải nén cả thư mục trước khi mở ứng dụng.

### 7.1. Trên điện thoại Android

1. Dùng điện thoại Android 10 trở lên, CPU ARM64 và hỗ trợ OpenGL ES 3. Chuẩn bị camera sau nếu muốn dùng Quét AR. Không cần điện thoại để chạy Bàn 3D trên máy tính.
2. Tải `CO2Studio.apk` trực tiếp xuống điện thoại hoặc chép tệp từ máy tính qua USB vào **Download**. Trong bộ đầy đủ, APK nằm ngay trong thư mục chính.
3. Mở ứng dụng **Tệp** trên điện thoại, chọn APK rồi chọn **Cài đặt**. Nếu Android yêu cầu, chỉ cho phép ứng dụng đang mở tệp cài từ nguồn này khi đã xác nhận đúng tệp của nhóm. Có thể thu hồi quyền đó ngay sau khi cài. Xem [hướng dẫn của Android](https://support.google.com/android/answer/9457058?hl=vi).
4. Mở **CO2 Studio**. Thử **Bàn 3D** trước. Dùng ngón tay kéo chai giấm vào bình và giữ đến khi thấy dòng chảy.
5. Muốn dùng AR, chọn **Quét AR**, cấp quyền camera khi được hỏi và thực hiện theo phần 7.3.

### 7.2. Trên máy tính Windows

1. Với ZIP Windows, chọn **Extract All** rồi mở thư mục **CO2 Studio**. Với bộ đầy đủ, mở thư mục **Windows**.
2. Bấm đúp **CO2Studio.exe**. Giữ nguyên các tệp DLL và thư mục dữ liệu cạnh EXE.
3. Dùng chuột trái để kéo chai, bình và cốc. Kéo vùng trống để xoay, cuộn con lăn để thu phóng.
4. Chọn **Quét AR** nếu có webcam. Khi chưa có webcam, vẫn có thể hoàn thành cả lượt ở **Bàn 3D**.

<a id="the-quet"></a>
### 7.3. In và quét thẻ

**Thẻ để quét** là tờ A4 ngang có hình bình tam giác trên nền vàng viền đen. **Hướng dẫn giấy** là tờ A4 dọc trình bày năm bước để đọc và đối chiếu khi đánh giá.

1. In [thẻ AR](TeachingKit/01_The_quet_AR.pdf) ở tỉ lệ **100% / Actual size**. Để nguyên viền ảnh. Cạnh ngang phần ảnh cần dài 20 cm và đoạn kiểm tra dài 5 cm.
2. Đặt tờ giấy phẳng, đủ sáng, tránh bóng tay và phản chiếu.
3. Chọn **Quét AR**. Hướng camera vào đủ bốn góc thẻ. Giữ máy ổn định cho đến khi bộ dụng cụ hiện ra.
4. Giữ thẻ trong khung hình khi kéo chai trên màn hình. Nếu thẻ khuất, đưa camera về thẻ. Khi cần, chuyển sang Bàn 3D để tiếp tục.
5. Dùng lại quy trình ở phần 5. Nếu muốn ghi nhận một lượt dành cho nhóm so sánh AR, hãy giữ nguyên môi trường và mức hỗ trợ suốt lượt đo.

<a id="danh-gia"></a>
## 8. Nhật ký và so sánh với hướng dẫn giấy

### 8.1. Tìm nhật ký của một lượt

Bấm biểu tượng **Lịch sử** ở góc trên, chọn **CSV** cạnh lượt cần lấy. Màn hình liệt kê tối đa năm lượt gần nhất.

- Trên Windows, ứng dụng mở thư mục nhật ký. Đường dẫn thông thường là `%USERPROFILE%\AppData\LocalLow\Lab26110\CO2 Studio\Lab26110`.
- Trên Android, tìm bản xuất trong `Download/Lab26110`.
- Trong CSV, dòng `complete` ghi thời gian thao tác tích lũy và số lỗi khi hoàn thành năm bước. Dòng `quiz` lưu từng đáp án. Dòng `score` đầu tiên ghi điểm ôn tập đầu tiên. Các lần sửa sai có thể sinh thêm dòng `score`.
- `active_s` tính bằng giây, `mistakes` là số lỗi thao tác, `wrong_checks` là số lần trả lời sai tích lũy. `escaped` và `absorbed` là các giá trị mô phỏng. Nhật ký CSV không chứa hình ảnh hay âm thanh.

### 8.2. Tổ chức một buổi so sánh

1. Người điều phối đọc trang 1 của [phiếu đánh giá](TeachingKit/03_Phieu_danh_gia.pdf). Trang này chứa đáp án. Điền thông tin liên hệ và thời hạn lưu dữ liệu trước khi phát phiếu đồng ý.
2. Quy trình đề xuất 10 người chia đều hai nhóm. Chỉ ghi nhận kết quả sau khi người tham gia đồng ý. Dùng mã A01 đến A05 và B01 đến B05.
3. Cả hai nhóm làm bài trước học. Nhóm A đọc [hướng dẫn giấy](TeachingKit/02_Huong_dan_giay.pdf). Nhóm B thực hiện **Quét AR + Hướng dẫn**, hoàn tất năm bước rồi đọc bài học. Để phần ôn tập trong ứng dụng sau bài đo chung.
4. Cả hai nhóm thực hiện bài xếp thẻ, vẽ ống và bài sau học theo cùng quy trình. Nhóm B trả lời thêm phiếu trải nghiệm. Dùng điểm trước và sau trên phiếu để đối chiếu hai nhóm.
5. Tải [bảng tổng hợp](TeachingKit/04_Tong_hop.html), mở bằng trình duyệt trên máy và nhập dữ liệu. Dùng **Nạp CSV** cho từng người nhóm B. Nếu người đó chưa làm trọn phần ôn tập, cột sai ôn tập được để trống.
6. Chọn **Lưu bản sao** để giữ dữ liệu JSON và **Xuất CSV** để mở trong Excel. Xem thêm [ghi chú sư phạm](TeachingKit/05_Ghi_chu_su_pham.pdf).

Bộ tài liệu cung cấp quy trình và biểu mẫu trống. Chưa có kết quả người tham gia để kết luận mức cải thiện học tập.

<a id="kiem-thu"></a>
## 9. Kiểm thử và phạm vi xác nhận

| Hạng mục | Đã kiểm tra |
| --- | --- |
| Unity | 59 kiểm tra về quy trình, lỗi, điều khiển tốc độ rót, lượng khí và nội dung ôn tập |
| Windows | 144 kiểm tra trong mỗi lượt tự động ở khung ngang 1360 × 780 và dọc 430 × 828, gồm chạy lại từ gói Windows đã giải nén |
| Nhận diện thẻ | Ảnh thẻ chuẩn và khung ảnh thử, khả năng chọn bốn dụng cụ, mất và nhận lại thẻ, giữ tiến độ khi đổi môi trường |
| Android | Dựng APK, kiểm tra thông tin ứng dụng, chữ ký, căn chỉnh, quyền camera, thư viện ARM64 và dữ liệu thẻ |

**Cần xác nhận trên thiết bị thật** gồm cài APK, cấp quyền, độ ổn định của Vuforia khi quét tờ giấy, thao tác cảm ứng và hiệu năng. Kiểm tra khung dọc trên Windows chỉ giúp rà bố cục. Chưa xác nhận bằng điện thoại Android hoặc webcam với thẻ in thật.

### Chạy lại kiểm tra Windows

Đóng ứng dụng, mở PowerShell trong thư mục chứa EXE đã giải nén và có quyền ghi. Dùng lệnh sau để chạy thử tự động ở chế độ ẩn.

```powershell
Start-Process -WindowStyle Hidden -FilePath '.\CO2Studio.exe' -ArgumentList '-labTest -screen-width 1360 -screen-height 780 -screen-fullscreen 0 -logFile player-test.log' -Wait
Get-Content .\QA\pass.txt
```

Ứng dụng tự thao tác, ghi ảnh và CSV thử vào `QA` rồi thoát. Kết quả mong đợi là `144 player assertions passed`. Muốn thử khung dọc, đổi kích thước thành `430` và `828`. Không đưa CSV thử vào bảng kết quả người tham gia.

### Danh sách thử lần đầu trên Android

- [ ] Cài và mở ứng dụng. Bàn 3D xuất hiện trước khi yêu cầu camera.
- [ ] Rót dở, thả tay, rót tiếp và di chuyển cốc. Kiểm tra lượng đã rót được giữ lại.
- [ ] Quét thẻ, che rồi đưa lại thẻ. Kiểm tra đúng bước đang thực hiện.
- [ ] Gắn ống, quan sát nước vôi và mở bài học sau khi hoàn tất.
- [ ] Làm sáu câu, cố ý sai một câu rồi thử lại riêng câu đó.
- [ ] Xuất CSV và kiểm tra thư mục Download. Ghi mẫu điện thoại và phiên bản Android khi báo lỗi.

<a id="go-loi"></a>
## 10. Khắc phục lỗi thường gặp

| Hiện tượng | Cách xử lý |
| --- | --- |
| APK hoặc ZIP chỉ vài trăm byte | Dùng liên kết tải ở đầu trang. Nếu đã clone, chạy `git lfs pull`. |
| Unity báo thiếu Vuforia | Đóng Editor, kiểm tra dung lượng gói `.tgz` theo phần 3.1 rồi mở lại dự án. |
| Bấm Play nhưng bàn trống | Kiểm tra `LabProcedure.unity`, nhấn **Configure project** và đọc lỗi đầu tiên trong Console. |
| Unity thiếu SDK, NDK hoặc CMake | Kiểm tra **External Tools** và các phiên bản ở phần 2.3. |
| APK báo không thể cài | Kiểm tra Android 10+, ARM64, tệp tải đủ và chữ ký của ứng dụng đã cài. Nếu phải gỡ bản cũ vì khác chữ ký, xuất nhật ký cần giữ trước khi gỡ. |
| EXE thiếu DLL | Giải nén lại toàn bộ thư mục và chạy EXE tại chỗ. |
| Không mở được camera | Kiểm tra quyền camera, đóng phần mềm đang giữ webcam, thử lại. Nếu tự build, kiểm tra khóa Vuforia. |
| Có hình camera nhưng thiếu dụng cụ | Đối chiếu đúng thẻ nền vàng, bốn góc và ánh sáng. Đưa máy xa hơn nếu một phần thẻ ra ngoài khung. |
| Chai không rót hoặc không lắp được ống | Kiểm tra bước hiện tại và phần rót đang dở. Chờ gói bột rơi xong rồi kéo nút đến miệng bình. |
| Bảng tổng hợp từ chối CSV | Chọn lượt hoàn thành chỉ dùng Hướng dẫn và Quét AR. Tệp có đổi chế độ giữa chừng vẫn dùng để xem lại cá nhân. |

## Tài nguyên

- [Mã nguồn và nhánh phát hành](https://github.com/CUWNHAAJT/My-Unity-Project/tree/release-co2-studio-v3) · [Hướng dẫn nhanh](TeachingKit/00_Bat_dau.txt).
- [Video tham khảo cách bố trí không gian thực hành](https://www.youtube.com/watch?v=WzikXYOd0E8) · [Tài nguyên giao diện](Assets/Lab/Resources/Art).
- Dự án dùng phông Be Vietnam Pro có bổ sung ký tự công thức. Xem [giấy phép SIL Open Font License](Assets/Lab/Resources/Art/OFL.txt).
