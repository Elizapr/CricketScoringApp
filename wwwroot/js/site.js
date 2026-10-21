// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
document.addEventListener("alpine:init", () => {
  Alpine.data("registerForm", () => ({
    errors: {},
    showPassword: false,
    submitting: false,

    validate(event) {
      const data = Object.fromEntries(new FormData(event.target));
      const errors = {};

      if (!data.FirstName?.trim()) errors.FirstName = "First name is required.";
      if (!data.LastName?.trim()) errors.LastName = "Last name is required.";

      if (!data.Email?.trim()) errors.Email = "Email is required.";
      else if (!/^\S+@\S+\.\S+$/.test(data.Email))
        errors.Email = "Enter a valid email address.";

      if (!data.Password) errors.Password = "Password is required.";
      else if (data.Password.length < 6)
        errors.Password = "Use at least 6 characters.";

      if (data.ConfirmPassword !== data.Password)
        errors.ConfirmPassword = "Passwords do not match.";

      this.errors = errors;

      if (Object.keys(errors).length > 0) {
        event.preventDefault(); // stop the post, show the messages
        return;
      }
      this.submitting = true; // lets the post go through
    },
  }));

  Alpine.data("loginForm", () => ({
    errors: {},
    submitting: false,

    validate(event) {
      const data = Object.fromEntries(new FormData(event.target));
      const errors = {};

      if (!data.Email?.trim()) errors.Email = "Email is required.";
      if (!data.Password) errors.Password = "Password is required.";

      this.errors = errors;

      if (Object.keys(errors).length > 0) {
        event.preventDefault();
        return;
      }
      this.submitting = true;
    },
  }));
});
