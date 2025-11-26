+ CONTINUTE YOUR WORK:
+ hiểu hàm chạy xung quanh player
+ cross giựt giựt ???
+ code nốt enemy đi bộ tấn công nữa là được => next project
+ đéo hiểu sao cái ảnh trong window pointer cùng một scale mà đcm nó vẫn cái to cái nhỏ :) đéo hiểu sao (lại phải chỉnh tay)

+ NHỮNG THỨ MỚI HỌC ĐƯỢC TRONG UNITY
1. Envent action khi 2 hoặc nhiều hàm Update liên quan tới nhau
2. có nhiều cấch tạo ra một mẫu (ném vào một class, ném vào một file scripts rồi các file scripts đso được ném vào từng GameObejct thì chúng nó sẽ thành của riêng)
3. lưu ý chung và riêng (chung là GameObject trong Inspector là chung, còn các scripts được ném vào từng GameObject một khi khởi tạo sẽ tạo mới cho chính chúng)
4. GameObject vẫn chạy được file scripts không kế thừa từ monobehaviour
5. nếu hiện tại mà EventArgs là T loại Generic thì chưa biết truyền gì vào cho nó thì cứ cho thêm một tham só T CustomEventArgs rồi bên trong thì gán nó vào là ok 

+ NHỮNG THỨ CHƯA LÀM ĐƯỢC Ở HIỆN TẠI
1. nhảy và animation của nó, nhưng đây là game thuộc dạng top down nên cái này làm sau trong một game khác
2. không thể làm được animation vũ khí đồng bộ khi chạy đồng bộ với animation khi chạy vì PPU nó khác nhau => sự thay đổi vị trí giữa các khác frame khác nhau không thể khớp được (@@@)
3. đổi súng bằng cách ấn 1 2

+ CÁC LƯU Ý 
1. animation phải cùng kích thước
2. nếu không phải chuyển animation thì phải để ý kích thước để xem phạm vi hoạt động có trùng với aniamtion còn lại không ?

+ NHỮNG THỨ MUỐN LÀM
1. Khi quái bay xung quanh thì nó biết giữa nó và người chơi bị block => tránh block đấy ra
2. State Machine chưa làm ở Project này nên trạng thái hơi rối không thể phát triển thêm
3. 

// STAND FOR
(@@@) == không quan trọng