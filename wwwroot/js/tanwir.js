// ================= TRANSLATION DICTIONARY =================
const translations = {
    ar: {
        nav_home: "الرئيسية", nav_about: "من نحن",
        nav_services: "خدماتنا", nav_why: "لماذا نحن",
        nav_contact: "اتصل بنا"
    },
    en: {
        nav_home: "Home", nav_about: "About Us",
        nav_services: "Services", nav_why: "Why Us",
        nav_contact: "Contact"
    }
};

// ================= HEADER =================
const header = document.getElementById('main-header');
window.addEventListener('scroll', () => {
    if (window.scrollY > 50) {
        header.classList.add('scrolled');
    } else {
        header.classList.remove('scrolled');
    }
});

// ================= SCROLL REVEAL =================
function reveal() {
    var reveals = document.querySelectorAll(".reveal");
    var windowHeight = window.innerHeight;
    for (var i = 0; i < reveals.length; i++) {
        var elementTop = reveals[i].getBoundingClientRect().top;
        if (elementTop < windowHeight - 150) {
            reveals[i].classList.add("active");
        }
    }
}
window.addEventListener("scroll", reveal);
reveal();

// ================= MOBILE MENU =================
const burger = document.querySelector('.burger');
const navMenu = document.querySelector('.nav-menu');
if (burger) {
    burger.addEventListener('click', () => {
        navMenu.classList.toggle('active');
    });
}

// ================= DARK MODE =================
const themeToggle = document.getElementById('theme-toggle');
if (themeToggle) {
    const themeIcon = themeToggle.querySelector('i');
    themeToggle.addEventListener('click', () => {
        const currentTheme = document.documentElement.getAttribute('data-theme');
        const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
        document.documentElement.setAttribute('data-theme', newTheme);
        themeIcon.className = newTheme === 'dark' ? 'fas fa-sun' : 'fas fa-moon';
    });
}

// ================= LANGUAGE =================
let currentLang = 'ar';
const langBtn = document.getElementById('lang-toggle');
if (langBtn) {
    langBtn.addEventListener('click', () => {
        currentLang = currentLang === 'ar' ? 'en' : 'ar';
        const html = document.documentElement;
        if (currentLang === 'en') {
            html.setAttribute('dir', 'ltr');
            html.setAttribute('lang', 'en');
            document.getElementById('lang-text').textContent = "العربية";
        } else {
            html.setAttribute('dir', 'rtl');
            html.setAttribute('lang', 'ar');
            document.getElementById('lang-text').textContent = "English";
        }
    });
}

// ================= CAROUSEL =================
let slideIndex = 0;
const slides = document.querySelectorAll('.carousel-slide');

function moveSlide(n) {
    if (slides.length === 0) return;
    slides[slideIndex].classList.remove('active');
    slideIndex = (slideIndex + n + slides.length) % slides.length;
    slides[slideIndex].classList.add('active');
}

if (slides.length > 0) {
    setInterval(() => { moveSlide(1); }, 5000);
}

document.addEventListener('keydown', (e) => {
    if (e.key === 'ArrowLeft') moveSlide(1);
    if (e.key === 'ArrowRight') moveSlide(-1);
});

// ================= FOOTER YEAR =================
const yearEl = document.getElementById('year');
if (yearEl) yearEl.textContent = new Date().getFullYear();

// ================= MODAL =================
function closeModal() {
    const modal = document.getElementById('successModal');
    if (modal) modal.style.display = 'none';
}