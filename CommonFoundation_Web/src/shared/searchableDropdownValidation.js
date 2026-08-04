//add class
export function addInvalidationClass(...args) {
  args.forEach((val, index) => {
    if (val === null || val === "") {
      setTimeout(() => {
        let x = document.getElementsByClassName(
          "react-select__control css-1s2u09g-control"
        )[index];
        if (x) {
          x.classList.add("validation-class");
        }
      }, [50]);
    }
  });
}

export function checkOnBlurValidation(e, selectionType, index) {
  if (
    e.target.value === "" &&
    (selectionType === null || selectionType === "")
  ) {
    setTimeout(() => {
      let x = document.getElementsByClassName(
        "react-select__control css-1s2u09g-control"
      )[index];
      if (x) {
        x.classList.add("validation-class");
      }
    }, [50]);
  }
}
// ------------------------------------------------------------------

function getElement(className) {
  return document.getElementsByClassName(className);
}

//add property onBlur case
export function addInvalidationProperty(...args) {
  const [selectionType, index] = args;

  if (selectionType && selectionType.length === 0) {
    for (let i = 0; i <= index; i++) {
      setTimeout(() => {
        let x = getElement("css-p4iasq-control")[i];
        if (x && (x.textContent === "Select..." || x.textContent === "")) {
          x.style.setProperty("border-color", "#dc3545", "important");
        }
      }, [50]);
    }
  }
}

//remove property onMenuOpen case
export function removeValidationProperty(selectionType, index) {
  if (selectionType && selectionType.length === 0) {
    setTimeout(() => {
      let x = getElement("css-rwbyzc-control")[index];
      if (x) {
        x.removeAttribute("style");
      }
    }, [30]);
  }
}

//remove property on clearFilter
export function clearProperty() {
  var Element = getElement("css-p4iasq-control");
  for (const i in Element) {
    if (Element[i].removeAttribute) {
      Element[i].removeAttribute("style");
    }
  }
}
