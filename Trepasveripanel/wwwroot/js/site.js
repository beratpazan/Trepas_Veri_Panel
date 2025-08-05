// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// === Örnek Genel JavaScript Kodu ===

// DOM içeriği tamamen yüklendiğinde çalışacak bir fonksiyon
document.addEventListener('DOMContentLoaded', function () {
    console.log("Trepas Portal: JavaScript yüklendi ve DOM hazır!");

    // Başarılı veya hata mesajlarını otomatik gizleme (isteğe bağlı)
    // Bu, TempData mesajlarının belirli bir süre sonra kaybolmasını sağlar.
    const successAlert = document.querySelector('.alert-success');
    const errorAlert = document.querySelector('.alert-danger');

    if (successAlert) {
        setTimeout(() => {
            successAlert.style.display = 'none';
        }, 5000); // 5 saniye sonra gizle
    }

    if (errorAlert) {
        setTimeout(() => {
            errorAlert.style.display = 'none';
        }, 7000); // 7 saniye sonra gizle (hata mesajları biraz daha uzun kalabilir)
    }

    // Genel bir buton tıklama efekti (eğer Tailwind class'ları yeterli değilse)
    // Bu, tüm .btn class'ına sahip butonlara uygulanır.
    document.querySelectorAll('.btn').forEach(button => {
        button.addEventListener('click', function () {
            // Tıklama anında hafif bir animasyon ekleyebiliriz
            this.classList.add('scale-95'); // Tailwind class'ı ile küçültme
            setTimeout(() => {
                this.classList.remove('scale-95');
            }, 100);
        });
    });

    // Header'daki navigasyon linklerine hover efekti ekleyebiliriz (eğer CSS yeterli değilse)
    // Ancak bu tür görsel efektler genellikle CSS ile daha iyi yönetilir.
    // const navLinks = document.querySelectorAll('.header-nav-right a');
    // navLinks.forEach(link => {
    //     link.addEventListener('mouseover', function() {
    //         this.style.textDecoration = 'underline';
    //     });
    //     link.addEventListener('mouseout', function() {
    //         this.style.textDecoration = 'none';
    //     });
    // });
});

// === Fonksiyon Örnekleri ===

// Basit bir hoş geldin mesajı gösteren fonksiyon
function showWelcomeMessage(username) {
    alert(`Hoş geldiniz, ${username}!`);
}

// Bir input alanının içeriğini temizleyen fonksiyon
function clearInputField(elementId) {
    const inputElement = document.getElementById(elementId);
    if (inputElement) {
        inputElement.value = '';
    }
}

// Bu fonksiyonları HTML içinde çağırabilirsin, örneğin:
// <button onclick="showWelcomeMessage('Admin');">Mesaj Göster</button>