import React from "react";
import { Link } from "react-router-dom";
import { useTranslation } from "react-i18next";
import AccountDropdown from "./AccountDropdown";
import TopbarSidebarButton from "./TopbarSidebarButton";
import ApplicationsDropdown from "./ApplicationsDropdown";

const Topbar = (props) => {
  const { t } = useTranslation("common");

  const { changeMobileSidebarVisibility, changeSidebarVisibility } = props;

  return (
    <div className="topbar">
      <div className="topbar__left">
        <TopbarSidebarButton
          changeMobileSidebarVisibility={changeMobileSidebarVisibility}
          changeSidebarVisibility={changeSidebarVisibility}
        />
        <Link to="/dashboard" onClick={(event) => event.preventDefault()}>
          <h3 className="navbar_title">{t("unixfor_platform")}</h3>
        </Link>
      </div>
      <div className="topbar__right">
        <div className="topbar__right-search">
          <div className="dropdown_container">
            <ApplicationsDropdown {...props} />
            <AccountDropdown {...props} />
          </div>
        </div>
      </div>
    </div>
  );
};

export default Topbar;
