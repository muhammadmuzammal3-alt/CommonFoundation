import React from "react";

const ToggleRTL = (props) => {
  const { rtl, changeToLTR, changeToRTL } = props;

  return (
    <label className="toggle-btn customizer__toggle" htmlFor="direction_toggle">
      <input
        className="toggle-btn__input"
        type="checkbox"
        name="direction_toggle"
        id="direction_toggle"
        checked={rtl.direction === "rtl"}
        onChange={rtl.direction === "rtl" ? changeToLTR : changeToRTL}
      />
      <span className="toggle-btn__input-label" />
      <span>RTL mode</span>
    </label>
  );
};

export default ToggleRTL;
