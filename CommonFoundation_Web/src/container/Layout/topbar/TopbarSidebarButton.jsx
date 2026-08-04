import React from "react";
import PropTypes from "prop-types";

const TopbarSidebarButton = ({
  changeMobileSidebarVisibility,
  changeSidebarVisibility,
}) => (
  <div>
    <button
      className="topbar__button topbar__button--desktop navbar_hamburger"
      type="button"
      onClick={changeSidebarVisibility}
    >
      <i className="fas fa-bars  sidebar-button-color topbar__button-icon"></i>
    </button>
    <button
      className="topbar__button topbar__button--mobile navbar_hamburger"
      type="button"
      onClick={changeMobileSidebarVisibility}
    >
      <i className="fas fa-bars   sidebar-button-color pt-4 topbar__button-icon"></i>
    </button>
  </div>
);

TopbarSidebarButton.propTypes = {
  changeMobileSidebarVisibility: PropTypes.func.isRequired,
  changeSidebarVisibility: PropTypes.func.isRequired,
};

export default TopbarSidebarButton;
