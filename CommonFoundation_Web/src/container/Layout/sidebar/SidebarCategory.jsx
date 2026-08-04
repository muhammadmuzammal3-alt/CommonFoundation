import React, { useState } from "react";
import { Collapse } from "reactstrap";
import classNames from "classnames";
import { useTranslation } from "react-i18next";

const SidebarCategory = ({ title, icon, isNew, children, sidebarCollapse }) => {
  const { t } = useTranslation("common");

  const [isCollapsed, setIsCollapsed] = useState(false);

  const categoryClass = classNames({
    "sidebar__category-wrap": true,
    "sidebar__category-wrap--open": isCollapsed,
    "sidebar__link sidebar__category": true,
  });

  const collapseSidebar = () => {
    setIsCollapsed(!isCollapsed);
  };

  return (
    <div className={sidebarCollapse ? "sidebar-collapse-wrapper" : ""}>
      <button className={categoryClass} type="button" onClick={collapseSidebar}>
        {icon || ""}
        <p className="sidebar__link-title">
          {t(title)}
          {isNew && <span className="sidebar__category-new" />}
        </p>
        <span className="sidebar__category-icon lnr lnr-chevron-right" />
      </button>
      <Collapse
        isOpen={sidebarCollapse || isCollapsed}
        className="sidebar__submenu-wrap"
      >
        <ul className="sidebar__submenu">
          <div>{children}</div>
        </ul>
      </Collapse>
    </div>
  );
};

export default SidebarCategory;
