export const NumberFormatFieldValidation = (value, requiredId) => {
  let x = document.getElementById(requiredId);
  if (value === null || value === undefined) {
    if (x) {
      x.classList.add("validation-class");
    }
  } else {
    if (x.className.includes("validation-class"))
      x.classList.remove("validation-class");
  }
};
