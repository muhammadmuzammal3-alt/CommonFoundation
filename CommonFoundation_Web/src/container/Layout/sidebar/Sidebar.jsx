import React, { useState } from "react";
import classNames from "classnames";
import Scrollbar from "react-smooth-scrollbar";
import ContextMenu from "./contextMenu";
import SidebarContent from "./SidebarContent";

const Sidebar = (props) => {
  const {
    changeToDark,
    changeToLight,
    changeMobileSidebarVisibility,
    sidebar,
  } = props;

  const sidebarClass = classNames({
    sidebar: true,
    "sidebar--show": sidebar.show,
    "sidebar--collapse": sidebar.collapse,
  });

  const [showRemoveLink, setShowRemoveLink] = useState(false);

  const [dropDown, setDropdown] = useState(false);

  const [dropdownPosition, setDropdownPosition] = useState({
    xPos: "0px",
    yPos: "0px",
  });

  return (
    <>
      <div className={sidebarClass}>
        <button
          className="sidebar__back"
          type="button"
          onClick={changeMobileSidebarVisibility}
        />
        <Scrollbar className="sidebar__scroll scroll relative-position">
          <div className="sidebar__wrapper sidebar__wrapper--desktop">
            <SidebarContent
              onClick={() => {}}
              changeToDark={changeToDark}
              changeToLight={changeToLight}
              sidebarCollapse={sidebar.collapse}
              MENUITEMS={props.MENUITEMS}
              isFavouriteList={props.isFavouriteList}
              setDropdownPosition={setDropdownPosition}
              setDropdown={setDropdown}
              setShowRemoveLink={setShowRemoveLink}
            />
          </div>
          <div className="sidebar__wrapper sidebar__wrapper--mobile">
            <SidebarContent
              onClick={changeMobileSidebarVisibility}
              changeToDark={changeToDark}
              changeToLight={changeToLight}
              MENUITEMS={props.MENUITEMS}
              isFavouriteList={props.isFavouriteList}
              setDropdownPosition={setDropdownPosition}
              setDropdown={setDropdown}
              setShowRemoveLink={setShowRemoveLink}
            />
          </div>
        </Scrollbar>
        <ContextMenu
          dropdownPosition={dropdownPosition}
          dropDown={dropDown}
          setDropdown={setDropdown}
          showRemoveLink={showRemoveLink}
        />
      </div>
    </>
  );
};

export default Sidebar;
