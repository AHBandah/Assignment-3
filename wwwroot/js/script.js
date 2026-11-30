var secondPicture = false;
function changePicture() {
    var picture = document.getElementById("homePicture");
    var text = document.getElementById("welcomeText");
    secondPicture = !secondPicture;
    picture.src = secondPicture ? "/images/study.svg" : "/images/books.svg";
    picture.alt = secondPicture ? "Open study book" : "Textbooks";
    text.textContent = secondPicture ? "Share books with other students" : "Find your next textbook";
}
function validateSignup() {
    var password = document.getElementById("Password").value;
    var confirm = document.getElementById("ConfirmPassword").value;
    var error = document.getElementById("signupError");
    if (password.length < 8 || password !== confirm) {
        error.textContent = "Use at least 8 characters and make sure the passwords match.";
        return false;
    }
    error.textContent = "";
    return true;
}
