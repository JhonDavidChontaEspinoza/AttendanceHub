export const logoutAction = async () => {
  try {
    localStorage.removeItem("auth_user");
    localStorage.removeItem("auth_permissions");
  } catch {
    // Ignore errors
  }
  console.log("Logged out successfully");
  window.location.href = "/login";
};
