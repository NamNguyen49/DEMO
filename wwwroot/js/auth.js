function checkAuth() {
    let userData = localStorage.getItem("userData");

    if (!userData) {
        console.warn(" Không tìm thấy userData trong localStorage! Chuyển hướng về login...");
        window.location.href = "../DGNS/login";
        return;
    }

    try {
        userData = JSON.parse(userData);

        if (!userData || typeof userData !== "object" || !userData.id) {
            throw new Error("❌ Dữ liệu userData không hợp lệ!");
        }


    } catch (error) {
        console.error("❌ Lỗi khi đọc userData:", error);
        localStorage.removeItem("userData");
        window.location.href = "../DGNS/login";
    }
}



document.addEventListener("DOMContentLoaded", checkAuth);

function handleLogout() {
    Swal.fire({
        title: "Bạn có chắc muốn đăng xuất?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Đăng xuất",
        cancelButtonText: "Hủy"
    }).then((result) => {
        if (result.isConfirmed) {

            localStorage.clear();

            Swal.fire({
                icon: "success",
                title: "Đăng xuất thành công!",
                timer: 1500,
                showConfirmButton: false
            }).then(() => {
                window.location.href = "../DGNS/login";
            });
        }
    });
}


document.addEventListener("DOMContentLoaded", function () {
    var logoutBtn = document.getElementById("logout-btn");

    if (logoutBtn) {
        logoutBtn.addEventListener("click", function (event) {
            event.preventDefault();
            handleLogout();
        });
    }
});


