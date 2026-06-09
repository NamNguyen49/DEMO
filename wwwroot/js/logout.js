/**
 * Logout functionality for MRDRequestVTT system
 * Follows Material Design 3 guidelines: show success message first, then redirect
 */

function logout() {
    Swal.fire({
        icon: 'success',
        title: 'Đăng xuất thành công!',
        text: 'Bạn đã đăng xuất khỏi hệ thống.',
        confirmButtonColor: '#007bff',
        background: '#fff',
        color: '#333',
        iconColor: '#007bff',
        timer: 2000,
        timerProgressBar: true,
        showConfirmButton: false
    }).then(() => {
        // Redirect to login page after showing success message
        window.location.href = '/MRDRequestVTT/Login';
    });
}