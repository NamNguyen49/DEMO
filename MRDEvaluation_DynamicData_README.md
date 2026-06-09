# MRDEvaluation - Hệ thống Dữ liệu Động

## Tổng quan

Hệ thống MRDEvaluation đã được cập nhật để sử dụng dữ liệu động với localStorage thay vì dữ liệu tĩnh. Điều này cho phép:

- **Quản lý dữ liệu thực tế**: Thêm, sửa, xóa các bản ghi
- **Lưu trữ cục bộ**: Dữ liệu được lưu trong localStorage của trình duyệt
- **Tương tác động**: Các thay đổi được phản ánh ngay lập tức trên giao diện
- **Không cần backend**: Hoạt động hoàn toàn ở frontend

## Cấu trúc Dữ liệu

### 1. Ranks (Cấp bậc)

```javascript
{
  id: 1,
  name: "Giám đốc",
  code: "M3",
  level: "1",
  description: "Cấp quản lý cao nhất",
  status: "active",
  employeeCount: 1
}
```

### 2. Content Groups (Nhóm tiêu chí)

```javascript
{
  id: 1,
  name: "Thành quả",
  description: "Đánh giá kết quả công việc và đóng góp",
  icon: "fas fa-trophy",
  criteriaCount: 4,
  salary: 20,
  bonus: 30
}
```

### 3. Criteria (Tiêu chí đánh giá)

```javascript
{
  id: 1,
  name: "Mục tiêu hàng năm",
  group: "Thành quả",
  description: "Hoàn thành mục tiêu bản thân...",
  weight: 3,
  scale: "0-4",
  status: "active",
  salary: 5,
  bonus: 7
}
```

### 4. Evaluations (Đánh giá)

```javascript
{
  id: 1,
  employeeName: "Nguyễn Văn A",
  department: "IT",
  rank: "Nhân viên",
  evaluator: "Trưởng phòng IT",
  date: "2025-01-15",
  status: "completed",
  totalScore: 4.5,
  details: []
}
```

### 5. Users (Người dùng)

```javascript
{
  id: 1,
  username: "admin",
  name: "Administrator",
  email: "admin@mrd.com",
  role: "admin",
  department: "IT",
  status: "active"
}
```

## Cách sử dụng

### 1. Khởi tạo dữ liệu

Dữ liệu mặc định sẽ được tự động tạo khi lần đầu truy cập. Nếu muốn reset dữ liệu:

```javascript
mrdDataManager.clearAllData();
```

### 2. Thêm dữ liệu mới

#### Thêm cấp bậc:

```javascript
const newRank = mrdDataManager.addRank({
  name: "Trưởng phòng mới",
  code: "M2",
  level: "3",
  description: "Quản lý cấp phòng",
  status: "active",
  employeeCount: 5,
});
```

#### Thêm nhóm tiêu chí:

```javascript
const newGroup = mrdDataManager.addContentGroup({
  name: "Kỹ năng mềm",
  description: "Đánh giá kỹ năng giao tiếp, teamwork",
  icon: "fas fa-users",
  salary: 15,
  bonus: 20,
});
```

#### Thêm tiêu chí:

```javascript
const newCriteria = mrdDataManager.addCriteria({
  name: "Kỹ năng thuyết trình",
  group: "Kỹ năng mềm",
  description: "Khả năng trình bày ý tưởng",
  weight: 3,
  scale: "0-4",
  status: "active",
  salary: 0,
  bonus: 0,
});
```

### 3. Cập nhật dữ liệu

```javascript
// Cập nhật cấp bậc
mrdDataManager.updateRank(1, {
  name: "Giám đốc điều hành",
  employeeCount: 2,
});

// Cập nhật nhóm tiêu chí
mrdDataManager.updateContentGroup(1, {
  salary: 25,
  bonus: 35,
});

// Cập nhật tiêu chí
mrdDataManager.updateCriteria(1, {
  weight: 4,
  description: "Mô tả mới...",
});
```

### 4. Xóa dữ liệu

```javascript
// Xóa cấp bậc
mrdDataManager.deleteRank(1);

// Xóa nhóm tiêu chí
mrdDataManager.deleteContentGroup(1);

// Xóa tiêu chí
mrdDataManager.deleteCriteria(1);
```

### 5. Tìm kiếm và lọc

```javascript
// Tìm kiếm cấp bậc
const ranks = mrdDataManager.getRanks();
const filteredRanks = mrdDataManager.searchData(ranks, "Giám đốc", ["name"]);

// Lọc theo trạng thái
const activeRanks = mrdDataManager.filterData(ranks, { status: "active" });

// Sắp xếp theo tên
const sortedRanks = mrdDataManager.sortData(ranks, "name", "asc");
```

### 6. Xuất/Nhập dữ liệu

```javascript
// Xuất tất cả dữ liệu
const allData = mrdDataManager.exportData();
console.log(JSON.stringify(allData, null, 2));

// Nhập dữ liệu
mrdDataManager.importData(importedData);
```

## Các trang đã được cập nhật

### 1. Dashboard (index.cshtml)

- Thống kê động từ localStorage
- Danh sách đánh giá thực tế
- Tiến độ hoàn thành tính toán động
- Danh sách phòng ban từ dữ liệu

### 2. Ranks (Ranks.cshtml)

- Danh sách cấp bậc từ localStorage
- Thống kê tính toán động
- Chức năng thêm/sửa/xóa cấp bậc
- Tìm kiếm và lọc

### 3. Content (Content.cshtml)

- Nhóm tiêu chí và tiêu chí từ localStorage
- Thống kê động
- Chức năng quản lý đầy đủ
- Tìm kiếm và lọc theo nhóm

## Lưu ý quan trọng

1. **Dữ liệu cục bộ**: Dữ liệu chỉ lưu trong trình duyệt hiện tại
2. **Không đồng bộ**: Dữ liệu không đồng bộ giữa các trình duyệt/thiết bị
3. **Giới hạn dung lượng**: localStorage có giới hạn ~5-10MB
4. **Xóa dữ liệu**: Dữ liệu sẽ bị mất khi xóa cache trình duyệt

## Mở rộng trong tương lai

1. **Backend Integration**: Kết nối với database thực tế
2. **API Endpoints**: Tạo REST API cho các thao tác CRUD
3. **Authentication**: Hệ thống xác thực người dùng
4. **Data Export**: Xuất dữ liệu ra Excel/PDF
5. **Real-time Updates**: Cập nhật thời gian thực với WebSocket

## Hỗ trợ

Nếu gặp vấn đề hoặc cần hỗ trợ, vui lòng:

1. Kiểm tra console browser để xem lỗi JavaScript
2. Xác nhận file `mrd-evaluation-data.js` đã được load
3. Kiểm tra localStorage có dữ liệu hay không
4. Thử reset dữ liệu bằng `mrdDataManager.clearAllData()`
