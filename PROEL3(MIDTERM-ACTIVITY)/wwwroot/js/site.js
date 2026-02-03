// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

    // Valid credentials (hardcoded for demonstration)
    const validUsers = [
    {email: "admin@example.com", password: "password123" },
    {email: "user@example.com", password: "user123" }
    ];

    function login() {
        // Get input values
        const email = document.getElementById("emailInput").value;
    const password = document.getElementById("passwordInput").value;
    const messageBox = document.getElementById("messageBox");

    // Clear previous messages
    messageBox.style.display = "none";

    // Check if fields are empty
    if (email === "" || password === "") {
        showMessage("Please enter both email and password.", "error");
    return;
        }

        // Check credentials
        const user = validUsers.find(u => u.email === email && u.password === password);

    if (user) {
        // Login successful
        showMessage("Login successful! Welcome back.", "success");

    // Store user info in localStorage
    localStorage.setItem("loggedInUser", email);

    // Optional: Redirect to another page after 1 second
    setTimeout(function() {
        window.location.href = "/LandingPage"; // Change to your desired page
            }, 1500);
        } else {
        // Login failed
        showMessage("Invalid email or password. Please try again.", "error");
        }
    }

    function showMessage(message, type) {
        const messageBox = document.getElementById("messageBox");
    messageBox.textContent = message;
    messageBox.style.display = "block";

    if (type === "error") {
        messageBox.style.color = "red";
        } else if (type === "success") {
        messageBox.style.color = "green";
        }
    }

    function togglePassword() {
        const passwordField = document.getElementById("passwordInput");
    const checkbox = document.getElementById("showPasswordCheckbox");

    if (checkbox.checked) {
        passwordField.type = "text";
        } else {
        passwordField.type = "password";
        }
    }

    // Allow Enter key to submit
    document.addEventListener("DOMContentLoaded", function() {
        document.getElementById("passwordInput").addEventListener("keypress", function (event) {
            if (event.key === "Enter") {
                login();
            }
        });

    document.getElementById("emailInput").addEventListener("keypress", function(event) {
            if (event.key === "Enter") {
        login();
            }
        });
    });


