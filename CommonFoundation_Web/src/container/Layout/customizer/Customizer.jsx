import React, { useState } from "react";
import classNames from "classnames";
import CloseIcon from "mdi-react/CloseIcon";
import ToggleRTL from "./ToggleRTL";

const Customizer = (props) => {
  const { customizer, rtl, changeToRTL, changeToLTR } = props;

  const [open, setOpen] = useState(false);

  const handleOpen = () => {
    setOpen(!open);
  };

  const customizerClass = classNames({
    customizer__wrap: true,
    "customizer__wrap--open": open,
  });

  return (
    <div className="customizer">
      <button className="customizer__btn" type="button" onClick={handleOpen}>
        <i
          style={{
            fontSize: "15px",
            color: "#4ce1b6",
          }}
          class="fas fa-sliders-h"
        />
      </button>
      <div className={customizerClass} hidden={!open}>
        <div className="customizer__title-wrap">
          <h5>Theme Customizer</h5>
          <button
            className="customizer__close-btn"
            type="button"
            onClick={handleOpen}
          >
            <CloseIcon />
          </button>
        </div>
        <ToggleRTL
          customizer={customizer}
          changeToRTL={changeToRTL}
          changeToLTR={changeToLTR}
          rtl={rtl}
        />
      </div>
    </div>
  );
};
export default Customizer;
